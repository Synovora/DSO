<#
.SYNOPSIS
    Installe un serveur Oasis complet : base SQL Server, secrets, certificat, pare-feu et conteneur oasis-web.

.DESCRIPTION
    A lancer en administrateur sur un Windows Server 2022 ou 2025 qui porte déjà SQL Server en
    instance par défaut. Relancé, le script saute ce qui est déjà fait et le dit.
    Tout paramètre obligatoire absent est demandé, sauf avec -SansQuestion.

    Codes de sortie : 0 installation vérifiée, 3010 redémarrage nécessaire, 1 échec.

.EXAMPLE
    .\install\Installer-Oasis.ps1 -ServeurOasis oasis.exemple.fr -Version 1.4.0 -PostesAutorises 192.168.1.0/24
#>
param(
    [string]$ServeurOasis,
    [string]$NomEtablissement,
    [string]$CheminPfx,
    [Security.SecureString]$MotDePassePfx,
    [string]$Version,
    [string]$Image,
    [string[]]$PostesAutorises,
    [string]$PremierIdentifiant,
    [string]$PremierPrenom,
    [string]$PremierNom,
    [Security.SecureString]$PremierMotDePasse,
    [string]$OasisCryptoKey,
    [string]$GemBoxLicense,
    [string]$MailDomainesAutorises,
    [string]$UrlPortailPublique,
    [switch]$SansQuestion
)

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'Oasis.Installation.psm1') -Force
# La propriété DnsNameList des certificats repose sur une classe de ce module : on le charge d'office.
Import-Module Microsoft.PowerShell.Security

$dossierHote = 'C:\ProgramData\Oasis'
$cheminEnv = Join-Path $dossierHote 'oasis-web.env'
$dossierTmp = Join-Path $dossierHote 'tmp'
$administrateurs = '*S-1-5-32-544'
$systeme = '*S-1-5-18'
$script:etape = 'avant la première étape'

function Write-Etape([int]$Numero, [string]$Nom) {
    $script:etape = "[$Numero/9] $Nom"
    Write-Host ''
    Write-Host $script:etape -ForegroundColor Cyan
}

function Write-Info([string]$Message) { Write-Host "  $Message" }

# Lance un programme externe et rend sa sortie ; lève une exception s'il échoue.
# Sous Stop, PS 5.1 lèverait sur la première ligne d'erreur redirigée, avant le code de sortie.
function Invoke-Externe {
    param([Parameter(Mandatory)][string]$Programme, [string[]]$Arguments = @())
    $ErrorActionPreference = 'Continue'
    $sortie = @(& $Programme @Arguments 2>&1 | ForEach-Object { "$_" })
    if ($LASTEXITCODE -ne 0) {
        throw "$Programme a échoué (code $LASTEXITCODE) : $($sortie -join [Environment]::NewLine)"
    }
    $sortie
}

function Invoke-Sql {
    param([string]$Base = 'master', [string]$Requete, [string]$Fichier)
    # -x : aucune substitution de variables sqlcmd, un $( dans une valeur reste du texte.
    $arguments = @('-S', 'localhost', '-E', '-b', '-C', '-x', '-d', $Base)
    if ($Fichier) { $arguments += @('-i', $Fichier) }
    else { $arguments += @('-h', '-1', '-W', '-Q', "SET NOCOUNT ON; $Requete") }
    Invoke-Externe sqlcmd $arguments
}

function Get-ValeurSql([string]$Base, [string]$Requete) {
    $lignes = @(Invoke-Sql -Base $Base -Requete $Requete | Where-Object { $_.Trim() })
    if ($lignes.Count -eq 0) { return '' }
    $lignes[-1].Trim()
}

function Set-AclSecrets([string]$Chemin, [switch]$Dossier) {
    $heritage = if ($Dossier) { '(OI)(CI)' } else { '' }
    Invoke-Externe icacls @($Chemin, '/inheritance:r', '/grant:r', "${administrateurs}:${heritage}F", "${systeme}:${heritage}F") | Out-Null
}

function ConvertTo-Clair([Security.SecureString]$Valeur) {
    (New-Object Net.NetworkCredential('', $Valeur)).Password
}

function Test-CertificatPourNom($Certificat, [string]$Nom) {
    Test-NomCertificat -NomsDns @($Certificat.DnsNameList | ForEach-Object { $_.Unicode }) -Nom $Nom
}

# Passe un script SQL depuis une copie dans le dossier verrouillé, supprimée quoi qu'il arrive :
# mots de passe et empreinte ne passent jamais par une ligne de commande.
function Invoke-ScriptSqlTemporaire([string]$Nom, [string]$Texte, [string]$Base) {
    $copie = Join-Path $dossierTmp $Nom
    try {
        # UTF-16 avec BOM : sqlcmd lit alors les accents sans option de page de codes.
        [IO.File]::WriteAllText($copie, $Texte, [Text.Encoding]::Unicode)
        Write-Info "$Nom..."
        Invoke-Sql -Base $Base -Fichier $copie | ForEach-Object { Write-Info "  $_" }
    }
    finally { Remove-Item -LiteralPath $copie -Force -ErrorAction SilentlyContinue }
}

# Ouvre une connexion comme le fait le conteneur ; rend $null si elle réussit, le message sinon.
function Test-ConnexionSql([string]$Chaine, [int]$Essais = 6) {
    $erreur = $null
    for ($i = 0; $i -lt $Essais; $i++) {
        $connexion = New-Object Data.SqlClient.SqlConnection $Chaine
        try { $connexion.Open(); return $null }
        catch { $erreur = $_.Exception.Message; Start-Sleep -Seconds 5 }
        finally { $connexion.Dispose() }
    }
    $erreur
}

function Restart-Sql {
    $dependants = @(Get-Service -Name MSSQLSERVER -DependentServices | Where-Object Status -eq 'Running')
    Restart-Service -Name MSSQLSERVER -Force
    $dependants | Start-Service
}

# Paramètre absent : posé en question, ou refusé avec -SansQuestion.
function Read-Valeur {
    param([string]$Nom, [string]$Question, [switch]$Secret, [switch]$Facultatif)
    if ($SansQuestion) {
        if ($Facultatif) { return $null }
        throw "Paramètre -$Nom absent : il est obligatoire avec -SansQuestion."
    }
    if ($Secret) {
        $valeur = Read-Host -Prompt $Question -AsSecureString
        if ($valeur.Length -eq 0) { if ($Facultatif) { return $null }; throw "-$Nom ne peut pas être vide." }
        return $valeur
    }
    $valeur = Read-Host -Prompt $Question
    if (-not $valeur -and -not $Facultatif) { throw "-$Nom ne peut pas être vide." }
    $valeur
}

try {
    # ------------------------------------------------------------------
    Write-Etape 1 'Prérequis'

    $identite = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
    if (-not $identite.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw "Lancez ce script dans une console PowerShell ouverte en administrateur."
    }
    $variante = Get-VarianteImage -NumeroBuild ([Environment]::OSVersion.Version.Build)
    Write-Info "Système pris en charge, image $variante."

    $conteneurs = Get-WindowsFeature -Name Containers
    if ($conteneurs.InstallState -in 'Available', 'Removed') {
        Write-Info 'Activation de la fonctionnalité Conteneurs.'
        $resultat = Install-WindowsFeature -Name Containers
        if (-not $resultat.Success) { throw "L'activation de la fonctionnalité Conteneurs a échoué." }
        if ($resultat.RestartNeeded -ne 'No') {
            Write-Host "La fonctionnalité Conteneurs est activée. Redémarrez puis relancez le même script." -ForegroundColor Yellow
            exit 3010
        }
    }
    elseif ($conteneurs.InstallState -ne 'Installed') {
        Write-Host "La fonctionnalité Conteneurs attend un redémarrage. Redémarrez puis relancez le même script." -ForegroundColor Yellow
        exit 3010
    }
    else { Write-Info 'Fonctionnalité Conteneurs déjà active.' }

    if (-not (Get-Service -Name docker -ErrorAction SilentlyContinue)) {
        Write-Info 'Installation de Docker CE (script de Microsoft).'
        [Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
        $installeur = Join-Path $env:TEMP 'install-docker-ce.ps1'
        $ProgressPreference = 'SilentlyContinue'
        Invoke-WebRequest -UseBasicParsing -OutFile $installeur `
            -Uri 'https://raw.githubusercontent.com/microsoft/Windows-Containers/9fd4c4d85597ce75834f4e1cd21695c34642de3d/helpful_tools/Install-DockerCE/install-docker-ce.ps1'
        # Son code de sortie ne dit rien : on juge sur la présence du service.
        & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $installeur -NoRestart | Out-Host
        if (-not (Get-Service -Name docker -ErrorAction SilentlyContinue)) { throw "Docker CE ne s'est pas installé : voir la sortie ci-dessus." }
        # L'installeur a ajouté docker au PATH de la machine, pas à celui de cette session.
        $env:Path = [Environment]::GetEnvironmentVariable('Path', 'Machine') + ';' + [Environment]::GetEnvironmentVariable('Path', 'User')
    }
    else { Write-Info 'Moteur Docker déjà installé.' }
    if ((Get-Service -Name docker).Status -ne 'Running') { Start-Service -Name docker }

    $nat = Get-InterfaceNatDocker
    if (-not $nat) { throw "Interface « vEthernet (nat) » introuvable : le réseau nat de Docker n'est pas créé." }
    $adresseHote = $nat.IPAddress
    $sousReseauNat = Get-SousReseau -Adresse $nat.IPAddress -Prefixe $nat.PrefixLength
    Write-Info "Réseau des conteneurs $sousReseauNat, hôte $adresseHote."

    if (-not (Get-Service -Name MSSQLSERVER -ErrorAction SilentlyContinue)) {
        if (Get-Service -Name 'MSSQL$*' -ErrorAction SilentlyContinue) {
            throw "Seule une instance SQL Server nommée est installée. Oasis demande l'instance par défaut (MSSQLSERVER, port 1433)."
        }
        throw "SQL Server n'est pas installé sur ce serveur. Installez-le en instance par défaut, puis relancez."
    }
    if ((Get-Service -Name MSSQLSERVER).Status -ne 'Running') { Start-Service -Name MSSQLSERVER }
    if (-not (Get-Command sqlcmd -CommandType Application -ErrorAction SilentlyContinue)) {
        throw "sqlcmd est introuvable. Installez les outils en ligne de commande de SQL Server, puis relancez."
    }
    if ((Get-ValeurSql master "SELECT IS_SRVROLEMEMBER('sysadmin')") -ne '1') {
        throw "Le compte Windows courant n'est pas sysadmin de SQL Server."
    }
    $idInstance = (Get-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL').MSSQLSERVER
    $redemarrerSql = $false
    # oasis_web et oasis_client sont des connexions SQL : l'authentification Windows seule les refuserait.
    if ((Get-ValeurSql master "SELECT SERVERPROPERTY('IsIntegratedSecurityOnly')") -eq '1') {
        Set-ItemProperty -Path "HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\$idInstance\MSSQLServer" -Name LoginMode -Value 2
        $redemarrerSql = $true
        Write-Info "SQL Server passe en authentification mixte (Windows et SQL) ; il redémarrera à l'étape 6."
    }
    $baseExiste = (Get-ValeurSql master "SELECT CASE WHEN DB_ID(N'oasis') IS NULL THEN 0 ELSE 1 END") -eq '1'
    Write-Info "SQL Server (instance par défaut) et sqlcmd présents, base oasis $(if ($baseExiste) { 'déjà créée' } else { 'à créer' })."

    # ------------------------------------------------------------------
    Write-Etape 2 'Questions'

    if (-not $ServeurOasis) { $ServeurOasis = Read-Valeur ServeurOasis 'Nom public du serveur (ServeurOasis)' }
    $imageEnCours = $null
    if (Invoke-Externe docker @('ps', '-a', '-q', '--filter', 'name=^oasis-web$')) {
        $imageEnCours = @(Invoke-Externe docker @('inspect', 'oasis-web', '--format', '{{.Config.Image}}'))[0]
    }
    if (-not $Image -and $Version) { $Image = "ghcr.io/synovora/oasis-web:$Version-$variante" }
    if (-not $Image -and $imageEnCours) {
        $Image = $imageEnCours
        Write-Info "Ni -Version ni -Image : le conteneur oasis-web garde son image, $Image."
    }
    if (-not $Image) {
        $Version = Read-Valeur Version "Version de l'image oasis-web (par exemple 1.4.0)"
        $Image = "ghcr.io/synovora/oasis-web:$Version-$variante"
    }
    if ($imageEnCours -and $Image -ne $imageEnCours) {
        Write-Warning "Le conteneur oasis-web tourne sur $imageEnCours : il sera remplacé par un conteneur sur $Image. Pour une simple mise à jour, préférez Mettre-A-Jour-Oasis.ps1, qui revient en arrière en cas d'échec."
    }
    if (-not $PostesAutorises) {
        # Par défaut, le sous-réseau de l'interface qui porte la route par défaut.
        $route = Get-NetRoute -DestinationPrefix '0.0.0.0/0' -ErrorAction SilentlyContinue |
            Sort-Object { $_.RouteMetric + $_.InterfaceMetric } | Select-Object -First 1
        $local = if ($route) { Get-NetIPAddress -InterfaceIndex $route.InterfaceIndex -AddressFamily IPv4 -ErrorAction SilentlyContinue | Select-Object -First 1 }
        $parDefaut = if ($local) { Get-SousReseau -Adresse $local.IPAddress -Prefixe $local.PrefixLength } else { '' }
        if ($SansQuestion -and $parDefaut) { $PostesAutorises = @($parDefaut) }
        elseif ($SansQuestion) { throw "Paramètre -PostesAutorises absent et sous-réseau local introuvable : indiquez les postes autorisés." }
        else {
            $reponse = Read-Host -Prompt "Postes autorisés sur le port 1433 (adresses ou plages CIDR, séparées par des virgules) [$parDefaut]"
            $PostesAutorises = @(if ($reponse) { $reponse } else { $parDefaut })
        }
    }
    # "a,b" passé par powershell -File arrive en un seul élément.
    $PostesAutorises = @($PostesAutorises | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ })
    # Vérifié dès maintenant, pour ne rien installer avec une plage refusée ; la vraie plage NAT sert à l'étape 7.
    Get-PlagesPareFeu -PostesAutorises $PostesAutorises -SousReseauNat $sousReseauNat | Out-Null

    if (-not $CheminPfx) { $CheminPfx = Read-Valeur CheminPfx 'Chemin du certificat PFX du site' }
    if (-not $MotDePassePfx) { $MotDePassePfx = Read-Valeur MotDePassePfx 'Mot de passe du PFX' -Secret }
    $CheminPfx = (Resolve-Path -LiteralPath $CheminPfx).ProviderPath
    $clairPfx = ConvertTo-Clair $MotDePassePfx
    $collection = New-Object Security.Cryptography.X509Certificates.X509Certificate2Collection
    try { $collection.Import($CheminPfx, $clairPfx, [Security.Cryptography.X509Certificates.X509KeyStorageFlags]::DefaultKeySet) }
    catch { throw "Impossible d'ouvrir $CheminPfx : mot de passe incorrect ou fichier illisible." }
    $certPfx = $collection | Where-Object HasPrivateKey | Select-Object -First 1
    if (-not $certPfx) { throw "$CheminPfx ne contient aucun certificat avec sa clé privée." }
    if (-not (Test-CertificatPourNom $certPfx $ServeurOasis)) { throw "Le certificat de $CheminPfx ne couvre pas le nom $ServeurOasis." }
    if ($certPfx.NotAfter -lt (Get-Date)) { throw "Le certificat de $CheminPfx a expiré le $($certPfx.NotAfter)." }
    if ($certPfx.NotBefore -gt (Get-Date)) { throw "Le certificat de $CheminPfx n'est valable qu'à partir du $($certPfx.NotBefore)." }

    # Facultatifs. Non fournis, ils reprennent la valeur de oasis-web.env s'il existe (un renouvellement
    # de certificat ne doit pas effacer la licence), sinon ils sont demandés ; vides, ils sont permis.
    $envActuel = if (Test-Path -LiteralPath $cheminEnv) { ConvertFrom-FichierEnvironnement -Texte ([IO.File]::ReadAllText($cheminEnv)) } else { $null }
    $questions = [ordered]@{
        GemBoxLicense         = 'Licence GemBox.Document (Entrée pour laisser vide)'
        MailDomainesAutorises = "Domaines autorisés pour l'envoi de mails (Entrée pour laisser vide)"
        UrlPortailPublique    = 'URL publique du portail patient (Entrée pour laisser vide)'
    }
    foreach ($nom in $questions.Keys) {
        if ($PSBoundParameters.ContainsKey($nom)) { continue }
        $valeur = if ($envActuel) { $envActuel[$nom] } else { Read-Valeur $nom $questions[$nom] -Facultatif }
        Set-Variable -Name $nom -Value $valeur
    }
    if (-not $GemBoxLicense) { $GemBoxLicense = '' }
    if (-not $MailDomainesAutorises) { $MailDomainesAutorises = '' }
    if (-not $UrlPortailPublique) { $UrlPortailPublique = '' }
    if (-not $OasisCryptoKey -and -not (Test-Path -LiteralPath $cheminEnv)) {
        $cleSaisie = Read-Valeur OasisCryptoKey 'OasisCryptoKey existante (Entrée pour en tirer une nouvelle)' -Secret -Facultatif
        if ($cleSaisie) { $OasisCryptoKey = ConvertTo-Clair $cleSaisie }
    }

    if (-not $baseExiste) {
        if (-not $NomEtablissement) { $NomEtablissement = Read-Valeur NomEtablissement "Nom de l'établissement" }
        if (-not $PremierIdentifiant) { $PremierIdentifiant = Read-Valeur PremierIdentifiant 'Identifiant du premier utilisateur (prenom.nom)' }
        if (-not $PremierPrenom) { $PremierPrenom = Read-Valeur PremierPrenom 'Prénom du premier utilisateur' }
        if (-not $PremierNom) { $PremierNom = Read-Valeur PremierNom 'Nom du premier utilisateur' }
        if (-not $PremierMotDePasse) {
            $PremierMotDePasse = Read-Valeur PremierMotDePasse 'Mot de passe du premier utilisateur (8 caractères au moins)' -Secret
            $confirmation = Read-Host -Prompt 'Confirmez ce mot de passe' -AsSecureString
            if ((ConvertTo-Clair $PremierMotDePasse) -cne (ConvertTo-Clair $confirmation)) { throw 'Les deux mots de passe saisis diffèrent.' }
        }
        $empreinte = New-EmpreinteMotDePasse -MotDePasse $PremierMotDePasse
    }
    Write-Info "Image $Image, serveur $ServeurOasis."

    # ------------------------------------------------------------------
    # Avant la base : les mots de passe de 00 doivent être écrits avant que les connexions existent.
    Write-Etape 3 "Secrets et fichier d'environnement"

    $secrets = Get-SecretsInstallation -CheminEnv $cheminEnv -BaseExiste $baseExiste -CleCrypto $OasisCryptoKey
    $texteEnv = ConvertTo-FichierEnvironnement -Valeurs @{
        'Oasis_WF.My.MySettings.oasisConnection'       = New-ChaineConnexion -Serveur $ServeurOasis -Compte 'oasis_web' -MotDePasse $secrets.MotDePasseWeb
        'Oasis_WF.My.MySettings.oasisConnectionClient' = New-ChaineConnexion -Serveur $ServeurOasis -Compte 'oasis_client' -MotDePasse $secrets.MotDePasseClient
        'OasisCryptoKey'                               = $secrets.OasisCryptoKey
        'ServeurOasis'                                 = $ServeurOasis
        'GemBoxLicense'                                = $GemBoxLicense
        'MailDomainesAutorises'                        = $MailDomainesAutorises
        'UrlPortailPublique'                           = $UrlPortailPublique
        'OASIS_PFX_MOTDEPASSE'                         = $clairPfx
    }
    # Le dossier de l'hôte est verrouillé en premier (Administrateurs et SYSTEM, sans héritage de
    # ProgramData), même s'il existait déjà : un utilisateur local a pu le créer.
    $dossierCree = -not (Test-Path -LiteralPath $dossierHote)
    New-Item -ItemType Directory -Force -Path $dossierHote | Out-Null
    $acl = Get-Acl -LiteralPath $dossierHote
    $aReprendre = $dossierCree -or -not $acl.AreAccessRulesProtected -or
        $acl.GetOwner([Security.Principal.SecurityIdentifier]).Value -ne 'S-1-5-32-544'
    Set-AclSecrets $dossierHote -Dossier
    if ($aReprendre) {
        # Arborescence d'origine inconnue : propriétaire et droits repris partout, le contenu
        # héritant ensuite du dossier verrouillé. Long sur un gros upload, d'où la condition.
        Invoke-Externe icacls @($dossierHote, '/setowner', $administrateurs, '/T', '/C') | Out-Null
        foreach ($element in Get-ChildItem -LiteralPath $dossierHote -Force) {
            Invoke-Externe icacls @($element.FullName, '/reset', '/T', '/C') | Out-Null
        }
        Write-Info "Droits de $dossierHote repris sur toute l'arborescence."
    }
    # tmp et certificat héritent du dossier verrouillé ; IIS_IUSRS a Modification sur upload à l'étape 5.
    foreach ($dossier in $dossierTmp, (Join-Path $dossierHote 'certificat')) {
        New-Item -ItemType Directory -Force -Path $dossier | Out-Null
        Invoke-Externe icacls @($dossier, '/reset', '/C') | Out-Null
    }
    $envModifie = $false
    $ancienEnv = if (Test-Path -LiteralPath $cheminEnv) { [IO.File]::ReadAllText($cheminEnv) } else { $null }
    if (-not (Test-Path -LiteralPath $cheminEnv)) { [IO.File]::WriteAllText($cheminEnv, '') }
    # Droits posés sur le fichier vide, avant d'y écrire le moindre secret.
    Set-AclSecrets $cheminEnv
    if ($texteEnv -ceq $ancienEnv) {
        Write-Info "$cheminEnv déjà à jour."
    }
    else {
        # Sans BOM : docker lirait sinon le premier nom de variable de travers.
        [IO.File]::WriteAllText($cheminEnv, $texteEnv, (New-Object Text.UTF8Encoding $false))
        $envModifie = $true
        Write-Info "$cheminEnv écrit (Administrateurs et SYSTEM seulement)."
    }
    if ($secrets.Nouveaux -and -not $OasisCryptoKey) {
        Write-Host ''
        Write-Host "  OasisCryptoKey, à reporter dans oasis/App.config pour publier le client." -ForegroundColor Yellow
        Write-Host "  Elle ne sera plus affichée ; elle reste dans $cheminEnv :" -ForegroundColor Yellow
        Write-Host "  $($secrets.OasisCryptoKey)" -ForegroundColor Yellow
    }

    # ------------------------------------------------------------------
    Write-Etape 4 'Base de données'

    $baseCreee = $false
    if ($baseExiste) {
        Write-Info 'La base oasis existe déjà : scripts 00 à 04 non rejoués, rien n''y est modifié.'
    }
    else {
        if ($secrets.Nouveaux) {
            # Secrets neufs mais connexions restées d'une installation abandonnée : 00 ne les
            # toucherait pas, elles prennent les mots de passe qui viennent d'être écrits.
            $alter = @"
DECLARE @mdpWeb    NVARCHAR(128) = N'';
DECLARE @mdpClient NVARCHAR(128) = N'';
DECLARE @sql NVARCHAR(MAX);
IF SUSER_ID(N'oasis_web') IS NOT NULL
BEGIN
    SET @sql = N'ALTER LOGIN oasis_web WITH PASSWORD = ' + QUOTENAME(@mdpWeb, '''') + N';';
    EXEC (@sql);
    PRINT 'Connexion oasis_web existante : mot de passe remplacé.';
END
IF SUSER_ID(N'oasis_client') IS NOT NULL
BEGIN
    SET @sql = N'ALTER LOGIN oasis_client WITH PASSWORD = ' + QUOTENAME(@mdpClient, '''') + N';';
    EXEC (@sql);
    PRINT 'Connexion oasis_client existante : mot de passe remplacé.';
END
"@
            $alter = Set-ValeurScriptSql -Texte $alter -Variable 'mdpWeb' -Valeur $secrets.MotDePasseWeb
            $alter = Set-ValeurScriptSql -Texte $alter -Variable 'mdpClient' -Valeur $secrets.MotDePasseClient
            Invoke-ScriptSqlTemporaire 'connexions-existantes.sql' $alter 'master'
        }
        # 02b et 02c ne sont pas encore publiés : passés seulement s'ils sont là.
        $scripts = '00-base-et-logins.sql', '01-schema.sql', '02-referentiels.sql', '02b-drc.sql',
                   '02c-medicaments.sql', '03-comptes-sql.sql', '04-premier-utilisateur.sql',
                   '05-index.sql'
        try {
            foreach ($nom in $scripts) {
                $source = Join-Path $PSScriptRoot $nom
                if (-not (Test-Path -LiteralPath $source)) {
                    if ($nom -like '02?-*') { Write-Info "$nom absent : ignoré."; continue }
                    throw "$source est introuvable : le kit d'installation est incomplet."
                }
                $texte = [IO.File]::ReadAllText($source)
                if ($nom -like '00-*') {
                    $texte = Set-ValeurScriptSql -Texte $texte -Variable 'mdpWeb' -Valeur $secrets.MotDePasseWeb
                    $texte = Set-ValeurScriptSql -Texte $texte -Variable 'mdpClient' -Valeur $secrets.MotDePasseClient
                }
                if ($nom -like '04-*') {
                    $texte = Set-ValeurScriptSql -Texte $texte -Variable 'login' -Valeur $PremierIdentifiant
                    $texte = Set-ValeurScriptSql -Texte $texte -Variable 'prenom' -Valeur $PremierPrenom
                    $texte = Set-ValeurScriptSql -Texte $texte -Variable 'nom' -Valeur $PremierNom
                    $texte = Set-ValeurScriptSql -Texte $texte -Variable 'empreinte' -Valeur $empreinte
                    # Même lot que 04 : ses RETURN sur erreur sautent aussi ce renommage du siège d'exemple de 02.
                    $texte += "`r`nUPDATE oasis.oa_siege SET oa_siege_description = N'$($NomEtablissement.Replace("'", "''"))' WHERE oa_siege_id = 1;`r`n"
                }
                Invoke-ScriptSqlTemporaire $nom $texte $(if ($nom -like '00-*') { 'master' } else { 'oasis' })
            }
        }
        catch {
            # Une base à moitié remplie passerait ensuite pour installée : on ne la supprime pas
            # d'office, on dit quoi faire.
            throw "$($_.Exception.Message)`r`nLa base oasis créée par cette installation est incomplète. Supprimez-la (DROP DATABASE oasis), corrigez la cause, puis relancez le même script."
        }
        $baseCreee = $true
    }

    # Les deux contrôles de 03 : refus posés sur oasis_client et tables qu'il peut vider.
    $refus = Get-ValeurSql oasis "SELECT COUNT(*) FROM sys.database_permissions WHERE grantee_principal_id = DATABASE_PRINCIPAL_ID('oasis_client') AND state_desc = 'DENY' AND NOT (permission_name = 'UPDATE' AND minor_id > 0 AND major_id = OBJECT_ID('oasis.oa_utilisateur'))"
    $supprimables = Get-ValeurSql oasis "SELECT COUNT(*) FROM sys.database_permissions WHERE grantee_principal_id = DATABASE_PRINCIPAL_ID('oasis_client') AND permission_name = 'DELETE' AND state_desc = 'GRANT' AND class = 1"
    # Douze refus : cinq colonnes illisibles, INSERT, UPDATE et DELETE sur oa_utilisateur, INSERT et
    # UPDATE sur oa_utilisateur_cle_signature et oa_r_profil. Les refus d'UPDATE par colonne d'une base antérieure ne comptent pas.
    if ($refus -ne '12' -or $supprimables -ne '19') {
        throw "Contrôle de 03-comptes-sql.sql : $refus refus (12 attendus) et $supprimables tables supprimables (19 attendues) pour oasis_client. Rejouez 03-comptes-sql.sql sur la base oasis."
    }
    Write-Info 'Droits de oasis_client conformes : 12 refus, 19 tables supprimables.'
    $comptes = Get-ValeurSql oasis "SELECT COUNT(*) FROM oasis.oa_utilisateur WHERE oa_utilisateur_etat = 'A' AND oa_utilisateur_login <> N'systeme'"
    if ($comptes -eq '0') {
        throw "Aucun compte utilisateur actif dans la base oasis : 04-premier-utilisateur.sql n'est pas allé au bout. Si la base n'a jamais servi, supprimez-la (DROP DATABASE oasis) puis relancez le même script ; sinon, rejouez 04-premier-utilisateur.sql rempli (voir install/README.md)."
    }

    # ------------------------------------------------------------------
    Write-Etape 5 "Dossiers de l'hôte"

    foreach ($nom in 'upload', 'clickonce', 'certificat') {
        New-Item -ItemType Directory -Force -Path (Join-Path $dossierHote $nom) | Out-Null
    }
    # upload s'ouvre en modification à IIS_IUSRS, clickonce en lecture ; certificat et tmp gardent
    # l'ACL verrouillée. Le conteneur pose le droit d'upload de son côté, mais sur un montage Windows
    # il peut falloir aussi celui de l'hôte.
    Invoke-Externe icacls @((Join-Path $dossierHote 'upload'), '/grant', '*S-1-5-32-568:(OI)(CI)M') | Out-Null
    # clickonce est public : IIS le sert en anonyme (IUSR), sans quoi il répond 401.
    Invoke-Externe icacls @((Join-Path $dossierHote 'clickonce'), '/grant', '*S-1-5-17:(OI)(CI)RX', '*S-1-5-32-568:(OI)(CI)RX') | Out-Null
    $pfxHote = Join-Path $dossierHote 'certificat\oasis.pfx'
    $pfxModifie = $false
    if ((Test-Path -LiteralPath $pfxHote) -and (Get-FileHash -LiteralPath $pfxHote).Hash -eq (Get-FileHash -LiteralPath $CheminPfx).Hash) {
        Write-Info "Dossiers présents, $pfxHote déjà à jour."
    }
    else {
        Copy-Item -LiteralPath $CheminPfx -Destination $pfxHote -Force
        $pfxModifie = $true
        Write-Info "Dossiers présents, certificat copié dans $pfxHote."
    }

    # ------------------------------------------------------------------
    Write-Etape 6 'Certificat de SQL Server'

    # L'hôte se joint lui-même sous ServeurOasis (SQL Server ici, le site à l'étape 9), sans dépendre du DNS.
    $fichierHosts = "$env:SystemRoot\System32\drivers\etc\hosts"
    $texteHosts = [IO.File]::ReadAllText($fichierHosts)
    if (Test-EntreeHosts -Texte $texteHosts -Nom $ServeurOasis) {
        Write-Info "$ServeurOasis figure déjà dans le fichier hosts de l'hôte."
    }
    else {
        $saut = if ($texteHosts -and -not $texteHosts.EndsWith("`n")) { "`r`n" } else { '' }
        [IO.File]::AppendAllText($fichierHosts, "${saut}127.0.0.1 $ServeurOasis # Oasis`r`n", [Text.Encoding]::ASCII)
        Write-Info "$ServeurOasis ajouté au fichier hosts de l'hôte (127.0.0.1)."
    }

    $cleReseau = "HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\$idInstance\MSSQLServer\SuperSocketNetLib"

    $tcp = Get-ItemProperty -Path "$cleReseau\Tcp"
    $ipAll = Get-ItemProperty -Path "$cleReseau\Tcp\IPAll"
    if ($tcp.Enabled -ne 1 -or $ipAll.TcpPort -ne '1433' -or $ipAll.TcpDynamicPorts) {
        Set-ItemProperty -Path "$cleReseau\Tcp" -Name Enabled -Value 1
        Set-ItemProperty -Path "$cleReseau\Tcp\IPAll" -Name TcpPort -Value '1433'
        Set-ItemProperty -Path "$cleReseau\Tcp\IPAll" -Name TcpDynamicPorts -Value ''
        $redemarrerSql = $true
        Write-Info 'TCP activé sur le port 1433.'
    }

    $empreinteActuelle = [string](Get-ItemProperty -Path $cleReseau).Certificate
    $actuel = if ($empreinteActuelle) { Get-Item -Path "Cert:\LocalMachine\My\$($empreinteActuelle.ToUpperInvariant())" -ErrorAction SilentlyContinue }
    $maintenant = Get-Date
    $valide = $actuel -and $actuel.HasPrivateKey -and $actuel.NotBefore -lt $maintenant -and $actuel.NotAfter -gt $maintenant -and (Test-CertificatPourNom $actuel $ServeurOasis)
    # Renouvellement : un PFX différent qui expire plus tard remplace un certificat encore valide.
    $renouvele = $valide -and $actuel.Thumbprint -ne $certPfx.Thumbprint -and $certPfx.NotAfter -gt $actuel.NotAfter
    if ($valide -and -not $renouvele) {
        Write-Info "SQL Server présente déjà un certificat valide pour $ServeurOasis."
    }
    else {
        if ($renouvele) { Write-Info "Le PFX fourni expire après le certificat actuel de SQL Server ($($actuel.Thumbprint)) : il le remplace." }
        $cert = Import-PfxCertificate -FilePath $CheminPfx -CertStoreLocation Cert:\LocalMachine\My -Password $MotDePassePfx |
            Where-Object HasPrivateKey | Select-Object -First 1
        $cle = [Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPrivateKey($cert)
        $nomCle = if ($cle -is [Security.Cryptography.RSACng]) { $cle.Key.UniqueName }
                  elseif ($cle -is [Security.Cryptography.RSACryptoServiceProvider]) { $cle.CspKeyContainerInfo.UniqueKeyContainerName }
        # shortcut: clés RSA seulement, à étendre si un établissement fournit un certificat ECDSA.
        if (-not $nomCle) { throw "La clé privée du certificat n'est pas une clé RSA : déclarez-le à SQL Server à la main." }
        # Clé CNG ou CAPI selon le PFX : on prend le fichier qui existe.
        $fichierCle = 'Microsoft\Crypto\Keys', 'Microsoft\Crypto\RSA\MachineKeys' |
            ForEach-Object { Join-Path $env:ProgramData "$_\$nomCle" } |
            Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
        if (-not $fichierCle) { throw "Fichier de la clé privée $nomCle introuvable : impossible d'en donner la lecture à SQL Server." }
        Invoke-Externe icacls @($fichierCle, '/grant', 'NT Service\MSSQLSERVER:R') | Out-Null
        Set-ItemProperty -Path $cleReseau -Name Certificate -Value $cert.Thumbprint.ToLowerInvariant()
        $redemarrerSql = $true
        Write-Info "Certificat $($cert.Thumbprint) déclaré à SQL Server."
    }

    if ($redemarrerSql) {
        Restart-Sql
        Write-Info 'SQL Server redémarré.'
    }

    # Même connexion que le conteneur : oasis_web, encrypt=true, trustServerCertificate=false.
    $chaineWeb = (ConvertFrom-FichierEnvironnement -Texte ([IO.File]::ReadAllText($cheminEnv)))['Oasis_WF.My.MySettings.oasisConnection']
    $erreur = Test-ConnexionSql $chaineWeb
    if ($erreur -and -not $redemarrerSql) {
        # Certificat déclaré par un passage précédent arrêté avant le redémarrage, par exemple.
        Write-Info "Connexion refusée ($erreur) : redémarrage de SQL Server et nouvel essai."
        Restart-Sql
        $erreur = Test-ConnexionSql $chaineWeb
    }
    if ($erreur) { throw "Connexion chiffrée de oasis_web à SQL Server sous le nom $ServeurOasis impossible : $erreur" }
    Write-Info "Connexion chiffrée de oasis_web à SQL Server sous le nom $ServeurOasis vérifiée."

    # ------------------------------------------------------------------
    Write-Etape 7 'Pare-feu'

    $plages = Get-PlagesPareFeu -PostesAutorises $PostesAutorises -SousReseauNat $sousReseauNat
    Remove-NetFirewallRule -DisplayName 'Oasis HTTPS' -ErrorAction SilentlyContinue
    Remove-NetFirewallRule -DisplayName 'Oasis SQL' -ErrorAction SilentlyContinue
    Remove-NetFirewallRule -DisplayName 'Oasis SQL conteneurs' -ErrorAction SilentlyContinue
    New-NetFirewallRule -DisplayName 'Oasis HTTPS' -Direction Inbound -Protocol TCP -LocalPort 443 -Action Allow | Out-Null
    New-NetFirewallRule -DisplayName 'Oasis SQL' -Direction Inbound -Protocol TCP -LocalPort 1433 -RemoteAddress $plages -Action Allow | Out-Null
    # Suit l'interface plutôt que la plage : tient si Docker recrée le réseau nat sur un autre sous-réseau.
    New-NetFirewallRule -DisplayName 'Oasis SQL conteneurs' -Direction Inbound -Protocol TCP -LocalPort 1433 -InterfaceAlias 'vEthernet (nat)' -Action Allow | Out-Null
    Write-Info "443 ouvert à tous, 1433 ouvert à $($plages -join ', ') et à l'interface vEthernet (nat)."

    # ------------------------------------------------------------------
    Write-Etape 8 'Démarrage du conteneur'

    if (-not (Invoke-Externe docker @('images', '-q', $Image))) {
        Write-Info "Téléchargement de $Image (plusieurs minutes la première fois)."
        Invoke-Externe docker @('pull', $Image) | Out-Null
    }
    $existant = @(Invoke-Externe docker @('ps', '-a', '--filter', 'name=^oasis-web$', '--format', '{{.Image}}|{{.State}}'))
    if ($existant.Count -gt 0 -and $existant[0] -eq "$Image|running" -and -not $envModifie -and -not $pfxModifie) {
        Write-Info "Le conteneur oasis-web tourne déjà sur $Image avec la même configuration."
    }
    else {
        Stop-ConteneurOasis
        Start-ConteneurOasis -Image $Image -CheminEnv $cheminEnv
        Write-Info "Conteneur oasis-web démarré sur $Image."
    }

    # ------------------------------------------------------------------
    Write-Etape 9 'Contrôle'

    # D'abord sans identifiants jusqu'au 401 (le site répond et la base aussi) : des essais
    # répétés avec le premier compte pendant le démarrage pourraient le verrouiller.
    $attente = Wait-ApiOasis -ServeurOasis $ServeurOasis -DelaiSecondes 300
    if (-not $attente.Pret) { throw "POST https://$ServeurOasis/api/login ne répond pas 401 au bout de 5 minutes ($($attente.Dernier)). Voir : docker logs oasis-web" }
    if ($baseCreee) {
        $code = Test-ApiOasis -ServeurOasis $ServeurOasis -Identifiant $PremierIdentifiant -MotDePasse $PremierMotDePasse
        if ($code -ne 202) { throw "Connexion du premier compte $PremierIdentifiant : code HTTP $code, 202 attendu." }
        Write-Info "Connexion du premier compte $PremierIdentifiant acceptée (202)."
    }
    else { Write-Info "POST /api/login sans identifiants répond 401 : le site et la base répondent." }

    Write-Host ''
    Write-Host "Oasis est installé et répond sur https://$ServeurOasis." -ForegroundColor Green
    exit 0
}
catch {
    Write-Host ''
    $message = $_.Exception.Message
    if ($aReprendre -and $script:etape.StartsWith('[4/9]')) {
        # L'étape 3 a remis les droits d'upload à zéro ; l'étape 5 les rend à IIS_IUSRS.
        $message += "`r`nLes droits de $dossierHote ont été repris à l'étape 3 : le conteneur ne peut plus écrire les documents tant qu'une installation n'est pas allée au bout."
    }
    Write-Host "Échec à l'étape $script:etape : $message" -ForegroundColor Red
    exit 1
}
