# Installation d'Oasis à partir de zéro

Ce dossier contient tout ce qu'il faut pour monter une installation neuve : base SQL Server, serveur
`Oasis_Web` et client lourd. Il ne sert pas à faire évoluer une base existante : le dépôt décrit
toujours l'état courant complet, et une base se crée en rejouant ces scripts dans l'ordre.

| Fichier | Rôle |
|---|---|
| `00-base-et-logins.sql` | Crée la base `oasis`, le schéma `oasis` et les connexions `oasis_web` et `oasis_client`. |
| `01-schema.sql` | Tables, vues, procédures, contraintes et index. |
| `02-referentiels.sql` | Paramétrage sans lequel l'application ne démarre pas, un exemple d'organisation et le compte technique `systeme`. |
| `02b-drc.sql` | Dictionnaire des résultats de consultation (DRC). |
| `02c-medicaments.sql` | Référentiel médicaments, quand il est présent (voir « Référentiels publics »). |
| `03-comptes-sql.sql` | Utilisateurs de base, droits et refus (colonnes secrètes, comptes utilisateurs, suppressions). |
| `04-premier-utilisateur.sql` | Premier compte pour se connecter au client. |
| `05-index.sql` | Index des colonnes de recherche (patient, épisode…). Rejouable : à passer aussi sur une base existante, en heure creuse. |
| `Empreinte-MotDePasse.ps1` | Calcule l'empreinte d'un mot de passe Oasis pour `04`. |
| `Nettoyer-Export-Schema.ps1` | Régénère `01` depuis un export SSMS. |
| `Lire-Temps-Attente.sql` | Résume les temps d'attente relevés sur les postes (lecture seule). |
| `Exporter-Referentiels.sql`, `Construire-Referentiels.ps1` | Régénèrent `02`, `02b` et `02c` depuis une base existante. |

## Installation par conteneur

`Installer-Oasis.ps1` monte un serveur complet en une commande : la base `oasis` (scripts `00` à
`04`), les secrets, le certificat de SQL Server, le pare-feu et le conteneur `oasis-web`. C'est la
voie à suivre ; la procédure IIS manuelle reste décrite plus bas, sous « Sans conteneur ».

### Prérequis

- Windows Server 2022 ou 2025, rien d'autre : l'image est choisie d'après la version du système
  (`ltsc2022` ou `ltsc2025`), et le script refuse un autre système.
- SQL Server en **instance par défaut** (`MSSQLSERVER`, port 1433) sur le même serveur, avec
  `sqlcmd`, et le compte Windows qui lance le script `sysadmin`. Une instance nommée est refusée.
  Si l'instance n'accepte que l'authentification Windows (son réglage par défaut), le script la
  passe en authentification mixte, que demandent `oasis_web` et `oasis_client`, et la redémarre.
- Un PFX pour le nom public du serveur (`ServeurOasis`), avec sa clé privée, valide et dont le nom
  couvre `ServeurOasis`. Il doit contenir **toute la chaîne** (intermédiaires et racine) si le
  certificat vient d'une autorité interne : le conteneur approuve les racines qu'il y trouve, sans
  quoi il refuse le certificat que présente SQL Server.
- `ServeurOasis` résolu par les postes, vers l'adresse du serveur sur le réseau local pour les
  postes sur site (DNS interne). Sur le serveur lui-même, le script ajoute au fichier hosts une
  ligne `127.0.0.1 <ServeurOasis> # Oasis` si le nom n'y figure pas.
- Un shell PowerShell ouvert en administrateur. Le script active la fonctionnalité Windows
  Conteneurs et installe Docker CE (script de Microsoft) s'ils manquent. Si Windows demande un
  redémarrage, le script sort avec le code 3010 : redémarrez, puis relancez la même commande.
- Un accès à `ghcr.io` sans identifiants : le paquet `oasis-web` doit être public (voir plus bas).

### Installer

```powershell
.\install\Installer-Oasis.ps1 -ServeurOasis oasis.exemple.fr -Version 1.4.0 -CheminPfx C:\certs\oasis.pfx
```

Un paramètre obligatoire absent est demandé au clavier. Avec `-SansQuestion`, il est refusé à la
place : le script n'interroge jamais, et les secrets se passent en `SecureString`
(`$mdp = Read-Host -AsSecureString`).

| Paramètre | Rôle |
|---|---|
| `-ServeurOasis` | Nom public du serveur. Le PFX doit le couvrir ; SQL Server présente le même nom. |
| `-CheminPfx`, `-MotDePassePfx` | Certificat du site et son mot de passe (`SecureString`). |
| `-Version` ou `-Image` | L'un des deux est requis à la première installation. `-Version 1.4.0` donne `ghcr.io/synovora/oasis-web:1.4.0-<variante>` ; `-Image` désigne une image complète, par exemple une image construite sur place. Relancé sans l'un ni l'autre, le script garde l'image du conteneur en place ; avec une autre image, il prévient avant de la remplacer. |
| `-PostesAutorises` | Adresses ou plages CIDR autorisées sur le port 1433, séparées par des virgules. Par défaut, le sous-réseau local du serveur. |
| `-GemBoxLicense`, `-MailDomainesAutorises`, `-UrlPortailPublique` | Valeurs de configuration d'`Oasis_Web` (voir la [référence](../README.md#configuration-reference)), facultatives : chacune peut rester vide. Non fournies, elles reprennent la valeur de `oasis-web.env` s'il existe. |
| `-OasisCryptoKey` | Clé existante à reprendre. Absente, une clé est tirée au hasard. |
| `-NomEtablissement`, `-PremierIdentifiant`, `-PremierPrenom`, `-PremierNom`, `-PremierMotDePasse` | Établissement et premier compte, demandés seulement si la base `oasis` n'existe pas encore. Le mot de passe compte 8 caractères au moins. |
| `-SansQuestion` | Ne rien demander. |

Le port 1433 s'ouvre aux postes Oasis parce que chaque poste reçoit le mot de passe d'`oasis_client`
et ouvre sa propre connexion à SQL Server. Pour cette raison, `-PostesAutorises` refuse
`0.0.0.0`, `Any` et tout préfixe plus court que `/8`. Le sous-réseau du réseau `nat` de Docker
est ajouté d'office : le conteneur en a besoin.

Le script se déroule en neuf étapes (prérequis, questions, secrets, base, dossiers, certificat de
SQL Server, pare-feu, conteneur, contrôle) et saute ce qui est déjà fait. Relancé, il ne touche
pas à une base existante : `00` à `04` ne sont rejouées que si la base `oasis` n'existe pas. Si
l'installation de la base s'arrête en route, la base est incomplète : le message demande de la
supprimer (`DROP DATABASE oasis`) avant de relancer.

Ce que l'installation crée sur le serveur :

- Le dossier `C:\ProgramData\Oasis`, réservé aux Administrateurs et à SYSTEM, avec `oasis-web.env`
  (tous les secrets), `certificat\oasis.pfx`, `upload` (les documents), `clickonce` (le site
  ClickOnce, servi sans authentification sous `/clickonce`) et `tmp`.
- Dans SQL Server : TCP activé sur le port 1433 et, si l'instance n'a pas de certificat valide pour
  `ServeurOasis`, le PFX du site lui est lié (SQL Server redémarre alors).
- Trois règles de pare-feu : `Oasis HTTPS` (443, ouvert à tous), `Oasis SQL` (1433, limité à
  `-PostesAutorises` et au réseau `nat`) et `Oasis SQL conteneurs` (1433, limité à l'interface
  `vEthernet (nat)`, qui tient si Docker change de sous-réseau).
- La ligne `127.0.0.1 <ServeurOasis> # Oasis` dans le fichier hosts, si le nom n'y était pas.
- Le conteneur `oasis-web` (`--restart unless-stopped`, port 443), qui monte `upload`, `clickonce`
  et `certificat` (lecture seule).

Codes de sortie : **0** installation vérifiée (`POST /api/login` sans identifiants répond 401 et,
pour une base neuve, le premier compte se connecte), **3010** redémarrage nécessaire, **1** échec,
avec l'étape en cause dans le message.

Si `-OasisCryptoKey` n'est pas fourni, la clé tirée est affichée une seule fois : reportez-la dans
`oasis/App.config` avant de publier le client (voir « 3. Client lourd »). Elle reste ensuite dans
`oasis-web.env`.

### Renouveler le certificat

Relancez `Installer-Oasis.ps1` avec le nouveau PFX, sans `-Version` ni `-Image` :

```powershell
.\install\Installer-Oasis.ps1 -ServeurOasis oasis.exemple.fr -CheminPfx C:\certs\oasis-2027.pfx
```

Le conteneur garde son image. Le PFX est recopié et le conteneur recréé pour le présenter ; SQL
Server passe au nouveau certificat s'il expire plus tard que l'ancien, puis redémarre.

### Publier le paquet `oasis-web` (une seule fois)

La CI publie les images dans le registre GitHub : `<version>-<variante>` quand un tag `web-v<version>`
est poussé, `dev-<sha7>-<variante>` à chaque push sur `dev`, et seulement une fois le test de bout
en bout passé. Après la première publication, ouvrez le paquet `oasis-web` sur GitHub, Package
settings, et rendez-le **public**. Sans cela, le téléchargement anonyme de l'installeur échoue.

### Mettre à jour

```powershell
.\install\Mettre-A-Jour-Oasis.ps1 -Version 1.5.0
```

`-Version` ou `-Image`, exactement l'un des deux. L'image est téléchargée pendant que l'ancienne
version reste en service, puis le conteneur est recréé. S'il ne répond pas 401 sur `/api/login` en
120 secondes, son journal est enregistré dans `C:\ProgramData\Oasis\echec-<date>.log` et l'image
précédente est relancée.

| Code | Sens |
|---|---|
| 0 | La nouvelle version répond. |
| 1 | La nouvelle version ne répond pas ; retour arrière réussi, l'ancienne version tourne. |
| 2 | Le retour arrière a échoué aussi : voir `docker logs oasis-web`. |
| 3 | Échec avant toute modification (arguments, conteneur absent, téléchargement) : rien n'a changé. |

Relancer le script avec l'image déjà en service recrée le conteneur, ce qui relit `oasis-web.env`.

### Secrets et sauvegardes

`oasis-web.env` contient chaque secret : chaînes de connexion de `oasis_web` et `oasis_client`,
`OasisCryptoKey`, licence GemBox, mot de passe du PFX. Son accès est limité aux Administrateurs et à
SYSTEM. Les clés sont celles du `Web.config` : le conteneur les lit comme variables d'environnement
du même nom.

À sauvegarder : la base `oasis` **et** `C:\ProgramData\Oasis\upload` ensemble (les documents sont
sur disque, leurs métadonnées en base), et `oasis-web.env`, sans lequel les clients déjà publiés
ne se connectent plus (`OasisCryptoKey`) et les mots de passe SQL sont perdus.

## Sans conteneur

Les sections suivantes décrivent l'installation à la main : base par `sqlcmd` ou SSMS, puis
`Oasis_Web` sous IIS. La section 1 vaut aussi pour comprendre ce que fait l'installeur ; la section
3 (client lourd) s'applique dans les deux cas.

## Prérequis (sans conteneur)

- SQL Server 2016 ou plus récent, avec un compte `sysadmin` pour l'installation.
- SQL Server Management Studio (SSMS).
- Windows Server avec IIS et ASP.NET 4.7.2 pour `Oasis_Web`.
- Un certificat TLS pour le nom public du serveur (`ServeurOasis`).
- Visual Studio 2022 et Telerik UI for WinForms pour compiler et publier le client (voir le
  [README principal](../README.md#requirements)).

## 1. Base de données

Dans SSMS, connecté en administrateur, ouvrez et exécutez les scripts **dans l'ordre**. Chacun
s'arrête de lui-même si une vérification échoue.

**`00-base-et-logins.sql`**, sur `master`. Remplacez d'abord les deux mots de passe en tête du
script par deux valeurs distinctes tirées au hasard :

```powershell
-join ((48..57)+(65..90)+(97..122) | Get-Random -Count 32 | ForEach-Object {[char]$_})
```

Notez-les dans un gestionnaire de mots de passe : ils iront dans `Web.config` à l'étape 2. Ne
commitez jamais le script rempli.

**`01-schema.sql`**, puis **`02-referentiels.sql`**, **`02b-drc.sql`** et, s'il existe,
**`02c-medicaments.sql`**, puis **`03-comptes-sql.sql`**, sur `oasis`. Chaque `02` se passe une
seule fois et refuse une base déjà remplie. Les deux tableaux affichés à la fin de `03` doivent
compter douze refus et dix-neuf tables supprimables.

`02` crée un siège, un territoire, une unité sanitaire et un site nommés génériquement : renommez-les
et complétez-les dans le client. Il crée aussi le compte `systeme`, inactif et sans mot de passe,
auteur des lignes de référence ; ne le supprimez pas.

**`04-premier-utilisateur.sql`**, sur `oasis`. Calculez d'abord l'empreinte du mot de passe choisi :

```powershell
powershell -ExecutionPolicy Bypass -File .\install\Empreinte-MotDePasse.ps1
```

Le script demande le mot de passe sans l'afficher et produit une ligne `PBKDF2$200000$…`. Collez-la
dans `@empreinte`, renseignez identifiant, prénom, nom et profil, puis exécutez.

### Classement

`00` crée la base avec le classement par défaut de l'instance. Il doit correspondre à celui de
`01-schema.sql` (indiqué en tête du fichier) : sinon les comparaisons de texte entre colonnes et
tables temporaires échouent. En cas de doute, créez la base vous-même avec le bon classement avant
de lancer `00`, qui la laissera telle quelle.

### Référentiels publics

Les scripts `02` contiennent les nomenclatures ANS (NOS) utiles à Oasis, mais pas les gros
référentiels publics, qui se chargent depuis leur source et se mettent à jour à leur rythme :

- **Annuaire santé (ANS)** : tables `oasis.ans_annuaire_*`, à partir de l'extraction publique de
  l'annuaire santé.
- **Médicaments** : tables `oasis.oa_r_medicament*` et `oa_medicament_gener`. Sans
  `02c-medicaments.sql`, les charger depuis une base existante avec `Exporter-Referentiels.sql`.
- **Base médicamenteuse Thériaque** : base SQL Server distincte, nommée `Theriak` (schéma
  `theriaque`), sur la même instance. Elle est sous licence et s'installe selon la procédure de
  l'éditeur. `oasis_web` et `oasis_client` doivent pouvoir lire son schéma `theriaque` et en
  exécuter les procédures : `03-comptes-sql.sql` pose ces droits si la base existe déjà ; sinon,
  le relancer une fois Thériaque installée.

L'application démarre sans eux, mais la recherche de correspondants et la prescription en
dépendent.

## 2. Serveur `Oasis_Web`

1. Publiez `Oasis_Web` (Visual Studio, profil de publication « Dossier ») et copiez le résultat dans
   le dossier du site IIS.
2. Partez de [`Oasis_Web/Web.config.example`](../Oasis_Web/Web.config.example) pour le `Web.config`
   du site et renseignez :
   - les deux chaînes de connexion, avec `oasis_web` pour `oasisConnection` et `oasis_client` pour
     `oasisConnectionClient`, et les mots de passe de l'étape 1 ;
   - `OasisCryptoKey` : au moins 32 caractères aléatoires, **identique** à celle du client ;
   - `ServeurOasis`, `FileUploadLocation`, `MailDomainesAutorises`, `UrlPortailPublique`,
     `GemBoxLicense` (voir la [référence de configuration](../README.md#configuration-reference)).
3. Créez le dossier des documents (`FileUploadLocation`, par défaut `c:\db\oasis\upload`, avec un
   sous-dossier `SousEpisode`) et donnez l'écriture à l'identité du pool d'applications.
4. Liez le site en HTTPS avec le certificat du nom public.

`trustServerCertificate=false` impose que SQL Server présente un certificat reconnu par le serveur
web. Sans certificat installé sur SQL Server, la connexion échoue : installez-en un plutôt que de
passer la valeur à `true`, puisque la chaîne du client part sur chaque poste.

Contrôle : `POST https://<ServeurOasis>/api/login` sans identifiants doit répondre **401**.

## 3. Client lourd

1. Dans `oasis/App.config`, renseignez `ServeurOasis`, `OasisCryptoKey` (la même que le serveur) et,
   si vous voulez l'écran de maintenance, `MaintenancePasswordSha256` :

   ```powershell
   $p = Read-Host "Mot de passe de maintenance"; -join ([Security.Cryptography.SHA256]::Create().ComputeHash([Text.Encoding]::UTF8.GetBytes($p)) | ForEach-Object { $_.ToString('X2') })
   ```

2. Publiez avec ClickOnce (`PublishUrl`, `InstallUrl`, `UpdateUrl` dans `oasis/Oasis_WF.vbproj`).
3. Installez sur un poste et connectez-vous avec le compte créé par `04`. Créez ensuite les autres
   comptes depuis l'écran Utilisateurs.

Ne commitez pas `App.config` ni `Web.config` remplis : la clé et les mots de passe seraient publiés.

## Après l'installation

- Le compte `sa` ne sert pas à l'application : désactivez-le ou donnez-lui un mot de passe fort.
- Sauvegardez la base et le dossier `FileUploadLocation` ensemble : les documents sont sur disque,
  leurs métadonnées en base.

## Protéger les comptes et les signatures sur une base existante

L'installeur ne rejoue pas les scripts SQL sur une base existante. Tant que la nouvelle version de
`03-comptes-sql.sql` n'y est pas passée, n'importe quel poste peut encore se donner les droits
d'administrateur ou enregistrer une clé de signature. Dans cet ordre :

1. Créez la table `oa_utilisateur_cle_signature` avec son `CREATE TABLE` de `01-schema.sql`. Sans
   elle, le nouveau serveur affiche toute ordonnance signée comme introuvable.
2. Cherchez les ordonnances dont la clé n'est pas enregistrée pour leur signataire. Elles seront
   déclarées invalides après l'étape 3 :

   ```sql
   SELECT O.oa_ordonnance_id, O.oa_ordonnance_date_validation, O.oa_ordonnance_user_validation,
          O.oa_ordonnance_signature_adresse
     FROM oasis.oa_patient_ordonnance O
    WHERE O.oa_ordonnance_signature_adresse <> ''
      AND NOT EXISTS (SELECT 1 FROM oasis.oa_utilisateur U
                       WHERE U.oa_utilisateur_id = O.oa_ordonnance_user_validation
                         AND U.cle_publique = O.oa_ordonnance_signature_adresse)
      AND NOT EXISTS (SELECT 1 FROM oasis.oa_utilisateur_cle_signature C
                       WHERE C.utilisateur_id = O.oa_ordonnance_user_validation
                         AND C.adresse = O.oa_ordonnance_signature_adresse);
   ```

   Chaque ligne est soit une ordonnance signée avant un changement de clé, soit un faux. Le
   prescripteur doit reconnaître les siennes ; ensuite seulement, enregistrez l'ancienne adresse :
   `INSERT INTO oasis.oa_utilisateur_cle_signature VALUES (<id du prescripteur>, '<adresse>', SYSDATETIME());`
3. Mettez à jour le serveur, qui apporte `/api/utilisateur` et la vérification des signatures.
4. Publiez le client et relevez `MinimumRequiredVersion` : une version antérieure écrit les comptes
   directement en base, son écran Utilisateurs échouera après l'étape 5.
5. Rejouez `03-comptes-sql.sql` sur `oasis`. Son contrôle doit compter douze refus.
6. Vérifiez la liste des administrateurs, un poste ayant pu en ajouter :

   ```sql
   SELECT oa_utilisateur_id, oa_utilisateur_login, oa_utilisateur_nom, oa_utilisateur_etat
     FROM oasis.oa_utilisateur WHERE oa_utilisateur_admin = 1;
   ```

## Changer un secret

**Mot de passe `oasis_web` ou `oasis_client`.** `ALTER LOGIN … WITH PASSWORD = …` dans SSMS, mise à
jour de la chaîne correspondante dans le `Web.config` du serveur, recyclage du pool IIS. Les postes
n'ont rien à faire : ils reçoivent la chaîne de `oasis_client` à chaque connexion.

**`OasisCryptoKey`.** Le serveur chiffre avec, les postes déchiffrent avec la copie de leur
`App.config` : elle change donc avec une version du client. Mettez la nouvelle valeur dans les deux
fichiers, relevez `MinimumRequiredVersion` dans `oasis/Oasis_WF.vbproj` pour forcer la mise à jour,
puis déployez serveur et client ensemble. Un poste resté sur l'ancienne version échoue à la
connexion jusqu'à sa mise à jour.

**Clé de signature d'un prescripteur.** `POST /api/signature/cle` avec `Remplacer = true` et un
compte administrateur. Les ordonnances déjà signées restent vérifiables :
l'ancienne adresse est conservée dans `oa_utilisateur_cle_signature`. Si l'ancienne clé a fuité,
supprimez sa ligne de cette table : toutes les ordonnances signées avec elle deviennent invalides.

## Faire évoluer le schéma

Une modification de schéma se fait dans `01-schema.sql` (ou `02`, `03`) et dans le même commit que
le code qui en dépend. Le dépôt ne conserve pas de scripts d'évolution : appliquer la modification
à une base déjà installée relève de l'exploitation, pas du dépôt.

Les tests d'intégration (`IntegrationTest`) construisent leur base avec `01` et `03` : une
modification qui casse l'installation casse aussi la CI.

## Régénérer 01-schema.sql et les scripts 02

Ces fichiers sont tirés d'une base de référence. **Le dépôt est public** : ils ne
doivent contenir ni logins, ni utilisateurs, ni mots de passe, ni données de patients ou de
personnels, ni chemins ou noms de serveurs.

Dans SSMS, clic droit sur la base `oasis`, Tâches, Générer des scripts.

**`01-schema.sql`**

1. **Choisir les objets** : « Sélectionner des objets de base de données spécifiques », puis cocher
   les schémas, tables, vues, procédures stockées, fonctions et types définis par l'utilisateur.
   Ne pas cocher Utilisateurs ni Rôles de base de données (cela évite aussi le `CREATE DATABASE` et
   ses chemins de fichiers).
2. **Options avancées** :
   - Types de données à inclure dans le script : **Schéma uniquement** ;
   - Générer le script des connexions (logins) : **False** ;
   - Générer le script des autorisations au niveau objet : **False** (`03` pose les droits) ;
   - Générer le script du propriétaire : **False** ;
   - Générer le script pour la version du serveur : SQL Server 2016 ;
   - Index, clés, contraintes de vérification, valeurs par défaut, déclencheurs : **True**.
3. Enregistrer dans un seul fichier, en Unicode, hors du dépôt.
4. Le transformer en `01-schema.sql` :

   ```powershell
   .\install\Nettoyer-Export-Schema.ps1 -Source <chemin de l'export>
   ```

   Le script rend la création du schéma `oasis` conditionnelle, remplace les noms à trois parties
   (`oasis.oasis.table`) pour que les vues marchent aussi dans la base de test, retire le schéma
   `m2ss` (vide) et la vue `v_user_full` (inutilisée, et invalide : elle renvoie deux colonnes
   `telephone`), ainsi que les dates de génération et les propriétés SSMA. Il refuse tout export
   qui contient des connexions, des utilisateurs, des droits ou des données.

L'export de production contient aussi environ 300 contraintes `DEFAULT (NULL)` héritées de la
migration depuis MySQL. Elles ne changent rien (une colonne nullable vaut déjà NULL par défaut) et
la version actuelle de `01-schema.sql` ne les reprend pas ; une régénération les ramènera, sans
effet sur le fonctionnement.

**`02-referentiels.sql`, `02b-drc.sql`, `02c-medicaments.sql`**

1. Dans SSMS, sur la base de référence, résultats en grille, exécuter
   `install/Exporter-Referentiels.sql` (lecture seule). Il ne lit que les tables de référence
   listées en tête, sort une instruction `INSERT` par ligne et vide `smtp_params`.
2. Cliquer dans la grille, Ctrl+A, Ctrl+C, puis enregistrer hors du dépôt :

   ```powershell
   Get-Clipboard -Raw | Out-File -Encoding utf8 ..\donnees-export.sql
   .\install\Construire-Referentiels.ps1 -Source ..\donnees-export.sql
   ```

   `Construire-Referentiels.ps1` range les tables dans un ordre compatible avec les clés
   étrangères, ajoute l'exemple d'organisation et le compte `systeme`, et refuse un export qui
   contient une autre table, une adresse mail ou un mot de passe SMTP. Un fichier dont une table
   manque (export interrompu) n'est pas écrit.

Avant de publier `02b` et `02c`, vérifier que la licence du dictionnaire DRC et de la base de
médicaments d'origine permet de les diffuser.

Avant de committer, relire les fichiers : chercher `LOGIN`, `CREATE USER`, `PASSWORD`, `FILENAME`,
le nom du serveur de production et tout nom de personne.
