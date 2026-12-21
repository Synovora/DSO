# Oasis_Web en conteneur Windows et installation scriptée : plan de mise en œuvre

> **Pour les agents :** SOUS-COMPÉTENCE REQUISE : superpowers:subagent-driven-development (recommandé)
> ou superpowers:executing-plans, tâche par tâche. Les étapes utilisent des cases (`- [ ]`).

**But :** livrer une image `oasis-web` construite par la CI et deux scripts, `Installer-Oasis.ps1` et
`Mettre-A-Jour-Oasis.ps1`, qui montent et mettent à jour un serveur Windows complet.

**Architecture :** `Oasis_Web` lit ses secrets dans des variables d'environnement grâce aux
configuration builders. Toute la logique sans effet de bord des scripts (secrets, chaînes,
fichier d'environnement, plages du pare-feu, choix de la variante) vit dans un module PowerShell
testé avec Pester. Les deux scripts ne font qu'enchaîner les étapes. La CI construit l'image, puis
déroule installation, mise à jour et retour arrière de bout en bout sur un runner Windows.

**Technologies :** .NET Framework 4.7.2, IIS, `mcr.microsoft.com/dotnet/framework/aspnet:4.8`,
Docker sur Windows Server, PowerShell 5.1 (Windows PowerShell, présent partout), Pester 5,
`sqlcmd`, GitHub Actions, GitHub Container Registry.

**Spécification :** `docs/superpowers/specs/2026-12-20-oasis-web-conteneur-design.md`

## Contraintes globales

- Rien ne se compile ni ne s'exécute sur le Mac de développement : chaque vérification se fait
  dans la CI après un push sur `dev`. Le dire, ne jamais prétendre qu'un build a réussi en local.
- Scripts compatibles **Windows PowerShell 5.1** : pas de `?.`, `??`, `-Parallel`, ni de
  `ConvertFrom-Json -AsHashtable`.
- Identifiants, messages et commentaires en français ; règles d'écriture de `CLAUDE.md` (pas de
  tiret cadratin, aucune mention d'outil ou d'assistant dans les commits).
- Variantes d'image : `ltsc2022` (Windows Server 2022, build 20348) et `ltsc2025` (Windows
  Server 2025, build 26100). Tout autre système est refusé.
- Registre : `ghcr.io/synovora/oasis-web`, paquet public. Étiquettes `<version>-<variante>` sur
  tag `web-v<version>`, `dev-<sha court>-<variante>` sur `dev`. Jamais `latest`.
- Dossiers de l'hôte : `C:\ProgramData\Oasis\{upload,clickonce,certificat}`, secrets dans
  `C:\ProgramData\Oasis\oasis-web.env`, lisible par Administrateurs et SYSTEM seulement.
- Dans le conteneur : site IIS par défaut `C:\inetpub\wwwroot`, documents `C:\oasis\upload`,
  ClickOnce `C:\inetpub\wwwroot\clickonce`, certificat `C:\oasis\certificat\oasis.pfx`.
- Chaînes de connexion : `Data Source=<ServeurOasis>;Initial Catalog=oasis;persist security
  info=True;user id=<compte>;password=<mdp>;encrypt=true;trustServerCertificate=false;MultipleActiveResultSets=True`.
- SQL Server : instance par défaut sur l'hôte, port 1433. Instance nommée refusée.
- Port 1433 : jamais ouvert à `Any`. Le sous-réseau NAT des conteneurs y est toujours ajouté.
- `/api/login` ne change pas de forme.

## Points d'attention

1. **Relancer l'installation après un échec partiel** (redémarrage pour la fonctionnalité
   Conteneurs, coupure après la création de la base) : les secrets de `oasis-web.env` sont
   réutilisés, jamais retirés. Une base `oasis` présente sans `oasis-web.env` arrête le script
   avec un message clair, plutôt que de tirer des mots de passe qui ne correspondraient plus aux
   connexions SQL. Test : Tâche 2, `Get-SecretsInstallation`.
2. **Valeurs fournies par un humain dans le fichier d'environnement** (`OasisCryptoKey` collée
   avec `=` ou `"`, licence GemBox) : elles ressortent intactes, et un retour à la ligne est
   refusé. Test : Tâche 2, `ConvertTo-FichierEnvironnement`.
3. **`-PostesAutorises` vide, `Any`, `*`, `0.0.0.0/0` ou mal formé** : refusé avec un message qui
   explique le risque ; le sous-réseau NAT est ajouté. Test : Tâche 2, `Get-PlagesPareFeu`.
4. **Serveur sous Windows Server 2019, Windows 11 ou une préversion** : refus clair qui nomme les
   systèmes pris en charge. Test : Tâche 2, `Get-VarianteImage`.
5. **Les documents survivent à une mise à jour et à un retour arrière** : un fichier déposé avant
   la mise à jour est encore servi après. Test : Tâche 6, scénario de bout en bout.

---

## Structure des fichiers

| Fichier | Rôle |
|---|---|
| `Oasis_Web/packages.config`, `Oasis_Web/Oasis_Web.vbproj`, `Oasis_Web/Web.config` | Configuration builders |
| `install/Oasis.Installation.psm1` | Fonctions pures et fonctions Docker partagées |
| `install/tests/Oasis.Installation.Tests.ps1` | Tests Pester du module |
| `install/Empreinte-MotDePasse.ps1` | Réécrit pour appeler le module |
| `docker/oasis-web/Dockerfile` | Image, paramétrée par la variante |
| `docker/oasis-web/Demarrer.ps1` | Point d'entrée du conteneur |
| `docker/oasis-web/Construire-Image.ps1` | Publication MSBuild puis `docker build` |
| `install/Installer-Oasis.ps1` | Installation complète |
| `install/Mettre-A-Jour-Oasis.ps1` | Mise à jour et retour arrière |
| `.github/workflows/build.yml` | Jobs Pester, image et bout en bout |
| `install/README.md`, `README.md` | Documentation |

---

### Tâche 1 : configuration par variables d'environnement dans Oasis_Web

**Fichiers :**
- Modifier : `Oasis_Web/packages.config`, `Oasis_Web/Oasis_Web.vbproj`, `Oasis_Web/Web.config`

**Interfaces :**
- Produit : toute variable d'environnement qui porte le nom exact d'une clé `appSettings` ou d'une
  chaîne de connexion (par exemple `OasisCryptoKey`,
  `Oasis_WF.My.MySettings.oasisConnection`) en remplace la valeur. Sans variable, la valeur du
  fichier s'applique.

- [ ] **Étape 1 : ajouter les paquets** `Microsoft.Configuration.ConfigurationBuilders.Base` et
  `Microsoft.Configuration.ConfigurationBuilders.Environment`, version 3.0.0, `targetFramework="net472"`,
  dans `packages.config`, et leurs `<Reference>` avec `HintPath` vers `..\packages\…\lib\Net471\…`
  dans le `.vbproj`, à côté des autres références de paquets (projet ancien style, rien n'est
  découvert tout seul).
- [ ] **Étape 2 : déclarer le builder dans `Web.config`.** Dans `<configSections>`, la section
  `configBuilders` (`System.Configuration.ConfigurationBuildersSection, System.Configuration`,
  `restartOnExternalChanges="false" requirePermission="false"`). Puis un bloc
  `<configBuilders><builders>` avec `name="Environnement" mode="Strict"` et le type
  `Microsoft.Configuration.ConfigurationBuilders.EnvironmentConfigBuilder,
  Microsoft.Configuration.ConfigurationBuilders.Environment`. Enfin
  `configBuilders="Environnement"` sur `<appSettings>` et sur `<connectionStrings>`. Ajouter la
  même déclaration dans `Web.config.example` pour que la documentation reste juste.
- [ ] **Étape 3 : vérifier.** Pousser sur `dev`. Attendu : job « Server, library and tests » vert
  (compilation et tests unitaires inchangés). Le comportement en conteneur est vérifié par la
  Tâche 6.
- [ ] **Étape 4 : commit** `Let environment variables override the web settings`.

### Tâche 2 : module d'installation et ses tests

**Fichiers :**
- Créer : `install/Oasis.Installation.psm1`, `install/tests/Oasis.Installation.Tests.ps1`
- Modifier : `install/Empreinte-MotDePasse.ps1` (garde son interface, appelle le module)
- Modifier : `.github/workflows/build.yml` (job `installation-tests`, `windows-latest`,
  `Invoke-Pester install/tests -CI` sous `shell: powershell`, pour tester en 5.1)

**Interfaces (produit) :**
- `New-SecretAleatoire [-Longueur <int> = 32] -> string` : lettres et chiffres seulement, tirés par
  `RNGCryptoServiceProvider`.
- `New-EmpreinteMotDePasse -MotDePasse <SecureString> -> string` : `PBKDF2$200000$<sel b64>$<empreinte b64>`,
  même algorithme que `Oasis_Common/Module/MotDePasse.vb` (SHA-256, 200 000 tours, sel 16 octets,
  32 octets).
- `Get-VarianteImage -NumeroBuild <int> -> string` : `20348` → `ltsc2022`, `26100` → `ltsc2025`,
  sinon exception.
- `New-ChaineConnexion -Serveur <string> -Compte <string> -MotDePasse <string> -> string` : le
  gabarit des contraintes globales.
- `Get-PlagesPareFeu -PostesAutorises <string[]> -SousReseauNat <string> -> string[]`.
- `ConvertTo-FichierEnvironnement -Valeurs <IDictionary> -> string` et
  `ConvertFrom-FichierEnvironnement -Texte <string> -> hashtable` (clés triées, `CLE=valeur` par
  ligne, découpage au premier `=`).
- `Set-ValeurScriptSql -Texte <string> -Variable <string> -Valeur <string> -> string` : remplace le
  littéral de `DECLARE @<Variable> NVARCHAR(n) = N'…';` en doublant les `'`.
- `Get-SecretsInstallation -CheminEnv <string> -BaseExiste <bool> [-CleCrypto <string>] -> hashtable`
  avec les clés `MotDePasseWeb`, `MotDePasseClient`, `OasisCryptoKey`, `Nouveaux` (bool).
- `Start-ConteneurOasis -Image <string> -ServeurOasis <string> -AdresseHote <string> [-CheminEnv <string>]`,
  `Stop-ConteneurOasis`, `Test-ApiOasis -ServeurOasis <string> [-Identifiant <string> -MotDePasse <SecureString>] -> int`
  (code HTTP de `POST /api/login` ; sans identifiants réels, envoie un `Authorization: Basic` d'un
  compte inexistant : 401 prouve que la base répond, 500 qu'elle ne répond pas).

- [ ] **Étape 1 : écrire les tests.** Un `Describe` par fonction pure :
  - `New-SecretAleatoire` : 50 tirages de longueur 32, tous `-match '^[A-Za-z0-9]{32}$'`, tous distincts.
  - `New-EmpreinteMotDePasse` : forme `^PBKDF2\$200000\$[A-Za-z0-9+/=]{24}\$[A-Za-z0-9+/=]{44}$` ;
    recalculer avec le sel extrait et `Rfc2898DeriveBytes` redonne la même empreinte.
  - `Get-VarianteImage` : 20348 → `ltsc2022`, 26100 → `ltsc2025`, 17763 et 22631 lèvent une erreur
    dont le message contient `Windows Server 2022 ou 2025`.
  - `New-ChaineConnexion -Serveur oasis.exemple.fr -Compte oasis_client -MotDePasse abc` est égal
    à la chaîne attendue complète, et contient `trustServerCertificate=false`.
  - `Get-PlagesPareFeu` : `@('192.168.1.0/24')` + NAT `172.20.0.0/16` donne les deux ; `@()`,
    `@('Any')`, `@('*')`, `@('0.0.0.0/0')`, `@('300.1.1.1')` lèvent une erreur dont le message
    contient `oasis_client`.
  - Fichier d'environnement : un aller-retour de `@{ OasisCryptoKey = 'a=b"c' ;
    'Oasis_WF.My.MySettings.oasisConnection' = 'Data Source=x;password=y' }` rend les mêmes
    valeurs ; une valeur avec `"`n"` lève une erreur.
  - `Set-ValeurScriptSql` sur les premières lignes réelles de `install/00-base-et-logins.sql` :
    `-Variable mdpWeb -Valeur "a'b"` produit `N'a''b'` ; une variable absente lève une erreur.
  - `Get-SecretsInstallation` : fichier présent → les mêmes valeurs, `Nouveaux = $false` ;
    fichier absent et `BaseExiste = $false` → nouveaux secrets, `Nouveaux = $true`, et
    `-CleCrypto` fournie reprise telle quelle ; fichier absent et `BaseExiste = $true` → erreur
    dont le message contient `oasis-web.env`.
- [ ] **Étape 2 : pousser et constater l'échec** du job `installation-tests` (module absent).
- [ ] **Étape 3 : écrire le module.** `Start-ConteneurOasis` lance
  `docker run -d --name oasis-web --restart unless-stopped -p 443:443 --env-file <CheminEnv>
  --add-host "<ServeurOasis>:<AdresseHote>"` avec les trois volumes des contraintes globales
  (certificat en `:ro`). `CheminEnv` vaut par défaut `C:\ProgramData\Oasis\oasis-web.env`.
- [ ] **Étape 4 : réécrire `Empreinte-MotDePasse.ps1`** en `Import-Module` du module +
  `New-EmpreinteMotDePasse`, même invite et même sortie qu'aujourd'hui.
- [ ] **Étape 5 : pousser, job `installation-tests` vert.**
- [ ] **Étape 6 : commit** `Add the installation module and its tests`.

### Tâche 3 : l'image

**Fichiers :**
- Créer : `docker/oasis-web/Dockerfile`, `docker/oasis-web/Demarrer.ps1`,
  `docker/oasis-web/Construire-Image.ps1`

**Interfaces :**
- Consomme : la Tâche 1.
- Produit : `Construire-Image.ps1 -Variante <ltsc2022|ltsc2025> -Etiquette <string>` ; une image
  qui démarre si `C:\oasis\certificat\oasis.pfx` et `$env:OASIS_PFX_MOTDEPASSE` sont présents et
  écoute en HTTPS sur 443.

- [ ] **Étape 1 : `Construire-Image.ps1`.** `msbuild Oasis_Web\Oasis_Web.vbproj
  /p:Configuration=Release /p:DeployOnBuild=true /p:WebPublishMethod=FileSystem
  /p:PublishUrl=<dossier temporaire> /p:DeleteExistingFiles=true`, puis `docker build
  --build-arg VARIANTE=<variante> -t <etiquette>` avec ce dossier comme contexte de publication.
  Le script échoue si le `Web.config` publié contient autre chose que les valeurs de remplacement
  (`DB_PASSWORD_WEB`, `DB_PASSWORD_CLIENT`, `SQLSERVER_HOST`) aux emplacements des secrets.
- [ ] **Étape 2 : `Dockerfile`.** `ARG VARIANTE` ; `FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-${VARIANTE}` ;
  vider puis remplir `C:\inetpub\wwwroot` avec la publication ; `ENV FileUploadLocation=C:\oasis\upload` ;
  `EXPOSE 443` ; `ENTRYPOINT` sur `Demarrer.ps1`.
- [ ] **Étape 3 : `Demarrer.ps1`.** Dans l'ordre, en s'arrêtant au premier échec avec un message
  qui nomme ce qui manque :
  1. créer `C:\oasis\upload\SousEpisode` s'il manque et donner Modification à `*S-1-5-32-568`
     (IIS_IUSRS) sur `C:\oasis\upload`, avec `icacls` ;
  2. importer `C:\oasis\certificat\oasis.pfx` dans `Cert:\LocalMachine\My` avec
     `$env:OASIS_PFX_MOTDEPASSE`, créer la liaison `https` `*:443` du site par défaut, retirer la
     liaison `http` 80 ;
  3. retirer `OASIS_PFX_MOTDEPASSE` de l'environnement du processus ;
  4. `& C:\ServiceMonitor.exe w3svc` (il recopie les autres variables dans le pool, ce qui
     alimente les configuration builders).
- [ ] **Étape 4 : vérifier** dans la Tâche 6 (aucun hôte de Docker Windows ici).
- [ ] **Étape 5 : commit** `Build Oasis_Web into a Windows container image`.

### Tâche 4 : script d'installation

**Fichiers :**
- Créer : `install/Installer-Oasis.ps1`

**Interfaces :**
- Consomme : le module (Tâche 2), l'image (Tâche 3), les scripts `00` à `04`.
- Produit : paramètres `-ServeurOasis`, `-NomEtablissement`, `-CheminPfx`, `-MotDePassePfx <SecureString>`,
  `-Version`, `-Image` (par défaut `ghcr.io/synovora/oasis-web:<Version>-<variante>`),
  `-PostesAutorises <string[]>`, `-PremierIdentifiant`, `-PremierPrenom`, `-PremierNom`,
  `-PremierMotDePasse <SecureString>`, `-OasisCryptoKey`, `-GemBoxLicense`,
  `-MailDomainesAutorises`, `-UrlPortailPublique`, `-SansQuestion` (switch). Sans `-SansQuestion`,
  tout paramètre obligatoire absent est demandé avec `Read-Host` (`-AsSecureString` pour les
  mots de passe). Code de sortie 0 seulement si le contrôle final réussit.

- [ ] **Étape 1 : écrire le script.** Les étapes 1 à 9 de la spécification, dans cet ordre, chacune
  annoncée par une ligne `[n/9]`, et chacune qui saute ce qui est déjà fait en le disant. Précisions :
  - fonctionnalité Conteneurs absente : l'activer, demander un redémarrage, sortir avec le code 3010
    et la phrase « Redémarrez puis relancez le même script » ; moteur Docker absent : script
    `install-docker-ce.ps1` de `microsoft/Windows-Containers` ;
  - base : `00` à `04` passés avec `sqlcmd -S localhost -E -b -C`, chacun depuis une copie remplie
    par `Set-ValeurScriptSql`, écrite dans `C:\ProgramData\Oasis\tmp` (même ACL que le fichier
    d'environnement) et supprimée dans un `finally` ; les deux contrôles de `03` lus dans la sortie
    (8 refus, 19 tables) ;
  - fichier d'environnement : `Oasis_WF.My.MySettings.oasisConnection`,
    `Oasis_WF.My.MySettings.oasisConnectionClient`, `OasisCryptoKey`, `ServeurOasis`,
    `GemBoxLicense`, `MailDomainesAutorises`, `UrlPortailPublique`, `OASIS_PFX_MOTDEPASSE` ; ACL
    posées avant la première écriture ; `OasisCryptoKey` affichée une seule fois, quand elle est
    nouvelle ;
  - certificat SQL : sauter si la valeur `Certificate` de `SuperSocketNetLib` de l'instance
    `MSSQLSERVER` désigne déjà un certificat valide pour `ServeurOasis` ; sinon importer le PFX
    dans `Cert:\LocalMachine\My`, donner la lecture de sa clé privée à `NT Service\MSSQLSERVER`,
    écrire l'empreinte en minuscules, redémarrer `MSSQLSERVER`, puis vérifier avec
    `sqlcmd -S <ServeurOasis> -N -E -Q "SELECT 1"` (sans `-C` : le certificat doit être reconnu) ;
  - pare-feu : règles `Oasis HTTPS` (443, toutes adresses) et `Oasis SQL` (1433,
    `Get-PlagesPareFeu`), recréées à chaque passage ; le sous-réseau NAT et l'adresse hôte se
    lisent sur l'interface `vEthernet (nat)` ;
  - contrôle final : `Test-ApiOasis` avec le premier compte, attendu 202 ; si la base existait déjà
    (premier compte inconnu du script), sans identifiants, attendu 401.
- [ ] **Étape 2 : vérifier** dans la Tâche 6.
- [ ] **Étape 3 : commit** `Install a whole Oasis server with one script`.

### Tâche 5 : mise à jour et retour arrière

**Fichiers :**
- Créer : `install/Mettre-A-Jour-Oasis.ps1`

**Interfaces :**
- Consomme : `Start-ConteneurOasis`, `Stop-ConteneurOasis`, `Test-ApiOasis`, `Get-VarianteImage`.
- Produit : `-Version <string>` ou `-Image <string>` ; code de sortie 0 si la nouvelle version
  répond, 1 après un retour arrière réussi, 2 si même le retour arrière échoue.

- [ ] **Étape 1 : écrire le script.** Lire l'image courante avec
  `docker inspect oasis-web --format '{{.Config.Image}}'` (erreur claire si le conteneur n'existe
  pas : « Lancez d'abord Installer-Oasis.ps1 »), `ServeurOasis` dans le fichier d'environnement,
  tirer la nouvelle image avant de toucher à l'ancienne, arrêter, relancer, attendre au plus 120 s
  un 401 de `Test-ApiOasis`. En cas d'échec : journal du conteneur dans
  `C:\ProgramData\Oasis\echec-<horodatage>.log`, relance de l'image précédente, nouveau contrôle.
- [ ] **Étape 2 : vérifier** dans la Tâche 6.
- [ ] **Étape 3 : commit** `Update or roll back the web container with one command`.

### Tâche 6 : CI, publication de l'image et essai de bout en bout

**Fichiers :**
- Modifier : `.github/workflows/build.yml`

**Interfaces :**
- Consomme : les Tâches 2 à 5.

- [ ] **Étape 1 : job `image`.** Matrice `{ runner: windows-2022, variante: ltsc2022 }`,
  `{ runner: windows-2025, variante: ltsc2025 }` ; restauration NuGet comme le job `build` ;
  `Construire-Image.ps1`. Pousser seulement sur un tag `web-v*` (étiquette `<version>-<variante>`)
  et sur `dev` (`dev-<sha court>-<variante>`), avec `docker login ghcr.io` et
  `permissions: packages: write` limitée à ce job. Si Docker manque sur `windows-2025`, le job
  échoue en le disant ; il n'est pas ignoré.
- [ ] **Étape 2 : job `bout-en-bout`** sur `windows-2022`, après `image` et seulement si
  `install/01-schema.sql` existe (même garde que le job d'intégration) :
  1. SQL Server Express installé **en instance par défaut** (`INSTANCENAME="MSSQLSERVER"`), par la
     même méthode que le job d'intégration ;
  2. `oasis.test` ajouté au fichier `hosts` de l'hôte ; PFX auto-signé pour `oasis.test`
     (`New-SelfSignedCertificate -DnsName oasis.test`, usage authentification serveur), importé
     aussi dans `Cert:\LocalMachine\Root` pour que `sqlcmd` et `Invoke-WebRequest` lui fassent
     confiance ;
  3. image construite localement, `Installer-Oasis.ps1 -SansQuestion -Image <locale>
     -ServeurOasis oasis.test -PostesAutorises 10.0.0.0/8` avec un premier compte connu ; attendu :
     code 0 ;
  4. dépôt d'un document comme le fait le client (`Oasis_Common/ApiRest/ApiOasis.vb`, route
     `DocFileUpload`) avec ce compte, puis `Test-Path` sur le fichier dans
     `C:\ProgramData\Oasis\upload` ;
  5. `Installer-Oasis.ps1` relancé à l'identique : code 0, aucun secret modifié (empreinte du
     fichier d'environnement identique) ;
  6. image locale réétiquetée `oasis-web:essai-2`, `Mettre-A-Jour-Oasis.ps1 -Image oasis-web:essai-2` :
     code 0 ; le document de l'étape 4 se télécharge toujours (`DocFileDownload`) ;
  7. image `oasis-web:cassee` construite depuis l'image de base avec un `ENTRYPOINT` qui sort en
     erreur ; `Mettre-A-Jour-Oasis.ps1 -Image oasis-web:cassee` : code 1, conteneur revenu sur
     `oasis-web:essai-2`, document toujours présent ;
  8. `-PostesAutorises Any` : code non nul et message qui cite `oasis_client`.
- [ ] **Étape 3 : pousser sur `dev`, les jobs `image` (deux variantes) et `bout-en-bout` verts.**
  Corriger les Tâches 1 à 5 ici si l'essai révèle un défaut, chaque correction dans son propre commit.
- [ ] **Étape 4 : commit** `Build, publish and exercise the web image in CI`.

### Tâche 7 : documentation

**Fichiers :**
- Modifier : `install/README.md`, `README.md` (sections « Requirements » et « Configuration
  reference »), `CLAUDE.md` (le lien mort vers `docs/migrations/2026-08-24-comptes-sql-separes.sql`
  pointe vers `install/03-comptes-sql.sql`)

- [ ] **Étape 1 : `install/README.md`.** En tête, l'installation par conteneur : prérequis (Windows
  Server 2022 ou 2025, SQL Server en instance par défaut sur le même serveur, PFX pour le nom
  public), la commande `Installer-Oasis.ps1` avec ses paramètres, la mise à jour, le retour arrière,
  où sont les secrets et quoi sauvegarder (`C:\ProgramData\Oasis\upload` avec la base, et
  `oasis-web.env`). La procédure IIS manuelle actuelle devient une section « Sans conteneur ».
  Mentionner l'étape manuelle unique côté GitHub : rendre public le paquet `oasis-web` après sa
  première publication.
- [ ] **Étape 2 : `README.md`.** Une ligne dans la référence de configuration : chaque clé peut
  venir d'une variable d'environnement du même nom.
- [ ] **Étape 3 : commit** `Document the containerised installation`.
