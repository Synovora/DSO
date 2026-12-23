# Oasis_Web en conteneur Windows et installation scriptée

Date : 2026-12-20. Branche : `dev`.

## But

Installer Oasis sur un serveur Windows doit devenir simple et reproductible. Aujourd'hui,
`install/README.md` décrit une procédure manuelle : scripts SQL passés un à un dans SSMS, IIS
configuré à la main, `Web.config` rempli à la main, certificat lié à la main.

Dans un premier temps, un seul serveur héberge tous les établissements, pour le prototypage. Plus
tard, chaque établissement aura son propre serveur, et le déploiement d'un nouvel établissement
doit alors tenir en quelques actions. La personne qui installe est aussi celle qui administre
SQL Server sur ces serveurs.

## Objectifs

- Une image `oasis-web:<version>` construite par la CI, la même pour tous les serveurs.
- Un script `Installer-Oasis.ps1` qui, sur un Windows Server où SQL Server est installé, monte une
  installation complète : base créée par le kit `install/`, secrets tirés au sort, conteneur
  démarré, contrôle final.
- Une mise à jour du serveur web qui se fait d'une commande avec une nouvelle version, et un retour
  arrière qui se fait d'une commande avec l'ancienne.
- Aucun secret dans l'image ni dans le dépôt : chaînes de connexion, `OasisCryptoKey` et licence
  GemBox viennent de la configuration du serveur.
- Les documents déposés et les fichiers ClickOnce survivent au remplacement du conteneur.

## Hors périmètre

- **SQL Server en conteneur.** Microsoft ne publie plus d'image SQL Server pour conteneurs
  Windows, et Windows Server ne fait pas tourner proprement des conteneurs Linux à côté de
  conteneurs Windows. Thériaque, installé par son éditeur, doit en plus partager l'instance
  d'`oasis`. SQL Server reste donc une installation Windows classique.
- **Le client lourd.** Il reste distribué en ClickOnce. Le conteneur sert seulement les fichiers
  publiés.
- **Une publication du client par établissement.** `ServeurOasis`, `OasisCryptoKey` et les URL
  ClickOnce sont figés dans chaque publication du client. Rendre cela configurable par
  établissement est un chantier séparé, à traiter après celui-ci.
- **Les évolutions de schéma sur une base existante.** Le kit `install/` crée une base neuve ; le
  dépôt ne porte pas de scripts d'évolution (voir `install/README.md`).
- **Le paquet SSIS** (`Oasis_IS`) et **OasisAdmini**.
- **Un portage vers ASP.NET Core.**

## Ce qui serait un échec

- Une image qui contient un secret, ou un secret commité. Le dépôt est public.
- Des documents de patients perdus lors d'une mise à jour ou d'une suppression du conteneur.
- Une installation qui demande plus d'étapes manuelles qu'aujourd'hui.
- Un changement de la réponse de `/api/login`, qui casserait les clients déployés.

## Contraintes

- `Oasis_Web` est en ASP.NET MVC5 et Web API 2 sur .NET Framework 4.7.2. Il ne tourne que dans un
  conteneur Windows.
- La version de l'image de base doit correspondre au système de l'hôte : `ltsc2022` sur Windows
  Server 2022, `ltsc2025` sur 2025. Sinon il faut l'isolation Hyper-V, plus lourde.
- Les postes clients ouvrent une connexion SQL directe vers l'instance (port 1433) avec le compte
  `oasis_client`. Le conteneur ne change rien à ce flux, mais l'installation doit le laisser
  ouvert.
- Les chaînes de connexion utilisent `encrypt=true;trustServerCertificate=false`. Le nom de serveur
  écrit dans la chaîne doit correspondre au certificat de SQL Server, depuis le conteneur comme
  depuis les postes.
- `OasisCryptoKey` du serveur doit être identique à celle publiée dans le client.
- Les noms des chaînes de connexion contiennent des points
  (`Oasis_WF.My.MySettings.oasisConnection`). Le code les lit sous ce nom, il ne change pas.
- Clés lues par le serveur dans `appSettings` : `ServeurOasis`, `OasisCryptoKey`,
  `FileUploadLocation`, `MailDomainesAutorises`, `MailSecuriteSmtp`, `UrlPortailPublique`,
  `GemBoxLicense`, `DureeLienPortailHeures`, ainsi que les paramètres métier lus par
  `Oasis_Common` (`IdUserAuto`, `FonctionEmetteurAutoId`, etc.).

## Approches étudiées

**A. `Oasis_Web` en conteneur Windows, piloté par un script d'installation (retenue).** La CI
construit et pousse une image versionnée. Un script PowerShell prépare la base avec le kit
`install/`, écrit la configuration du serveur et démarre le conteneur. Avantages : le même
artefact, testé en CI, tourne partout ; une mise à jour ou un retour arrière se fait d'une
commande ; chaque serveur est identique. Inconvénients : images Windows lourdes (plusieurs Go),
image liée à la version de l'hôte, moteur Docker à installer sur chaque serveur, diagnostic d'IIS
en conteneur moins confortable.

**B. Même script, IIS installé directement sur l'hôte.** Le script installe IIS et ASP.NET,
déploie un paquet Web Deploy construit par la CI et configure le site. Plus léger et classique
pour .NET Framework, mais le serveur garde un état et une mise à jour ratée se répare à la main.
Le script d'installation et l'externalisation des secrets sont communs à A et B : si les
conteneurs Windows posent problème au prototype, on bascule vers B sans perdre ce travail.

**C. Conteneurs Linux.** Suppose de réécrire `Oasis_Web` en ASP.NET Core. Écartée : c'est un
projet à part, sans rapport avec la facilité d'installation.

L'approche A a été choisie, parce que la cible est un serveur par établissement avec des mises à
jour régulières, et qu'une image versionnée qu'on remplace ou annule d'une commande vaut alors
son coût.

## Conception

### Vue d'ensemble

```
 Poste                         Windows Server (un par établissement, à terme)
 ┌───────────┐   HTTPS 443   ┌──────────────────────────┐        ┌──────────────────┐
 │ Client    │──────────────▶│ conteneur oasis-web      │───────▶│ SQL Server       │
 │ WinForms  │  API, ClickOnce│ IIS + Oasis_Web          │  1433  │ (installé sur    │
 │ (ClickOnce)│  portail      │ volumes : upload,        │        │  l'hôte)         │
 │           │               │   clickonce, certificat  │        │ oasis + Theriak  │
 │           │───────────────────── SQL direct 1433 ──────────────▶                  │
 └───────────┘               └──────────────────────────┘        └──────────────────┘
```

### L'image

- `docker/oasis-web/Dockerfile` à partir de `mcr.microsoft.com/dotnet/framework/aspnet:4.8.1`, en
  deux variantes : `-windowsservercore-ltsc2022` (Windows Server 2022) et `-ltsc2025` (Windows
  Server 2025), construites sur les runners `windows-2022` et `windows-2025`. Windows Server 2019
  n'est pas pris en charge : GitHub ne fournit plus de runner pour le construire. Choix du
  rédacteur.
- Elle contient le résultat de la publication d'`Oasis_Web` en Release, copié dans le site IIS par
  défaut. Elle est construite à partir de la sortie MSBuild produite par la CI, pas compilée dans
  le conteneur.
- Le `Web.config` de l'image est le `Oasis_Web/Web.config` suivi par Git, qui ne contient que des
  valeurs de remplacement (`SQLSERVER_HOST`, `DB_PASSWORD_WEB`, …). `Web.config.example` n'est
  qu'un extrait et ne convient pas : il manque les handlers et les redirections d'assemblies.
- Les secrets et les valeurs propres au serveur arrivent par variables d'environnement, lues par
  les configuration builders de .NET Framework
  (`Microsoft.Configuration.ConfigurationBuilders.Environment`, mode `Strict`) sur `appSettings`
  et `connectionStrings`. Une variable qui porte le nom exact d'une clé en remplace la valeur. Hors
  conteneur, rien ne change : sans variable, la valeur du fichier s'applique.
- Le dossier des documents est `C:\oasis\upload` dans le conteneur, monté depuis l'hôte, avec le
  sous-dossier `SousEpisode` créé au démarrage s'il manque. L'identité du pool d'applications y a
  l'écriture.
- Le dossier ClickOnce est servi sous `/clickonce/`, monté depuis l'hôte. Ses fichiers
  (`.application`, `.manifest`, `.deploy`) sont servis grâce aux types MIME par défaut d'IIS, ce que
  vérifie la CI.
- HTTPS se termine dans IIS, à l'intérieur du conteneur. Au démarrage, un script d'entrée importe
  le certificat PFX monté depuis l'hôte (mot de passe en variable d'environnement), le lie au port
  443, puis passe la main à `ServiceMonitor.exe`, comme le fait l'image de base.

### Publication de l'image

- Un job de la CI construit les deux variantes après le job de build existant et les pousse dans
  GitHub Container Registry sous `ghcr.io/synovora/oasis-web`, en paquet **public** : l'image ne
  contient aucun secret et le code est déjà public, et ainsi les serveurs n'ont pas de jeton de
  registre à garder. Choix du rédacteur.
- Étiquettes : la version (par exemple `1.4.0`) sur un tag Git `web-v1.4.0`, et `dev-<sha court>`
  sur la branche `dev`, suffixées par la variante (`1.4.0-ltsc2022`). Pas d'étiquette `latest` : un serveur installe toujours une version
  explicite.

### Le script d'installation

`install/Installer-Oasis.ps1`, lancé en administrateur sur le serveur. Il est idempotent : relancé,
il saute ce qui est déjà fait et le dit.

1. **Prérequis** : Windows Server 2022 ou 2025, fonctionnalité Conteneurs, moteur Docker (installé
   s'il manque, avec Docker CE via le script de Microsoft), accès au registre, `sqlcmd`, SQL Server
   installé **sur le même serveur**, en instance par défaut (port 1433), avec un compte
   `sysadmin`. Une instance nommée est refusée avec un message clair.
2. **Questions** : nom de l'établissement, nom public du serveur (`ServeurOasis`), instance SQL,
   chemin du certificat PFX, version de l'image, identifiant et nom du premier utilisateur,
   licence GemBox, `MailDomainesAutorises`, `UrlPortailPublique` (vide par défaut), et
   `OasisCryptoKey` si elle existe déjà. Les paramètres métier (`IdUserAuto`,
   `FonctionEmetteurAutoId`, etc.) gardent les valeurs du `Web.config` de l'image, comme
   aujourd'hui. Toutes
   ces réponses peuvent aussi être passées en paramètres, pour une installation sans interaction.
3. **Base** : si la base `oasis` n'existe pas, il joue `00` à `04` dans l'ordre avec `sqlcmd`, en
   injectant les mots de passe tirés au sort et l'empreinte du premier mot de passe (calculée comme
   `Empreinte-MotDePasse.ps1`). Si elle existe, il ne touche à rien et le signale. Il vérifie les
   deux tableaux de contrôle de `03` (neuf refus, dix-neuf tables supprimables).
4. **Secrets** : mots de passe `oasis_web` et `oasis_client`, et `OasisCryptoKey` si elle n'est pas
   fournie. Une clé fournie est reprise telle quelle : tant que le client a une seule publication,
   tous les serveurs qui la servent partagent sa clé. Ils sont écrits dans `C:\ProgramData\Oasis\oasis-web.env`, lisible seulement par les
   administrateurs et SYSTEM. `OasisCryptoKey` est affichée une fois, pour la publication du
   client.
5. **Dossiers de l'hôte** : `C:\ProgramData\Oasis\upload`, `C:\ProgramData\Oasis\clickonce`,
   `C:\ProgramData\Oasis\certificat`.
6. **Certificat de SQL Server** : les chaînes de connexion visent `ServeurOasis`, avec
   `trustServerCertificate=false`. Si SQL Server n'a pas de certificat valide pour ce nom, le script
   importe le PFX du site web dans le magasin de l'ordinateur, donne au compte de service SQL la
   lecture de la clé privée, déclare le certificat à SQL Server et redémarre le service. Le
   certificat du site doit donc couvrir `ServeurOasis`, ce qui est le cas par construction.
7. **Pare-feu** : 443 ouvert à tous vers le conteneur. 1433 ouvert seulement aux plages
   d'adresses passées au script (`-PostesAutorises`), par défaut le sous-réseau local du serveur.
   Le script refuse `Any` : chaque poste reçoit le mot de passe d'`oasis_client`, et exposer 1433
   à internet expose ce compte. Pour le prototype, qui sert plusieurs établissements, ce sont les
   adresses publiques de ces établissements.
8. **Démarrage** : `docker run -d --name oasis-web --restart unless-stopped -p 443:443` avec le
   fichier d'environnement et les trois volumes. `--add-host` n'a pas d'effet sur un conteneur
   Windows : `Demarrer.ps1` écrit lui-même `<passerelle du réseau NAT> <ServeurOasis>` dans le
   fichier hosts du conteneur, pour qu'il joigne SQL Server sous le nom du certificat sans passer
   par l'adresse publique.
9. **Contrôle** : `POST https://<ServeurOasis>/api/login` sans identifiants doit répondre 401.

### Mise à jour et retour arrière

`install/Mettre-A-Jour-Oasis.ps1 -Version 1.4.1` tire l'image, arrête et supprime le conteneur,
le relance avec la nouvelle étiquette et les mêmes volumes et le même fichier d'environnement,
puis refait le contrôle 401. En cas d'échec du contrôle, il relance l'étiquette précédente. Le
même script avec l'ancienne version sert de retour arrière.

### Le prototype multi-établissements

Le prototype s'installe sur une machine neuve : pas de reprise de l'actuel `api.synovora.com`, ni
de ses documents, ni de ses secrets. Sur ce serveur unique, il y a une seule installation : une base `oasis`, un conteneur.
Les établissements y sont des données (sièges, unités sanitaires, sites), comme aujourd'hui. Le
passage à un serveur par établissement se fait en relançant le même script sur chaque nouveau
serveur.

### Documentation

`install/README.md` décrit la nouvelle procédure en premier ; l'installation manuelle d'IIS reste
documentée comme variante B. `Web.config.example` gagne la déclaration des configuration builders.

## Ce qui est laissé au constructeur

- Le contenu exact du Dockerfile et du script d'entrée.
- La façon d'injecter les mots de passe dans `00` (variables `sqlcmd` ou substitution).
- La forme des messages du script.
- La structure du job de CI, du moment qu'il réutilise la sortie du build existant.
- Dans le test de la CI, le SQL Server Express a un certificat auto-signé : le conteneur de test
  peut y passer `trustServerCertificate=true` par variable d'environnement, jamais l'image.

## Tests

- La CI construit l'image et lance le conteneur sur le runner Windows, contre la base des tests
  d'intégration, puis vérifie le 401 de `/api/login` et qu'un fichier déposé apparaît dans le
  volume.
- Le script d'installation est essayé de bout en bout sur une VM Windows Server 2022 neuve avant
  le prototype.
