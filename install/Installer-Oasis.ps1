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

# Le certificat couvre-t-il ce nom, directement ou par un joker d'un seul niveau ?
function Test-NomCertificat($Certificat, [string]$Nom) {
    foreach ($dns in $Certificat.DnsNameList) {
        $n = $dns.Unicode
        if ($n -eq $Nom) { return $true }
        $point = $Nom.IndexOf('.')
        if ($n.StartsWith('*.') -and $point -gt 0 -and $Nom.Substring($point) -eq $n.Substring(1)) { return $true }
    }
    $false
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
            -Uri 'https://raw.githubusercontent.com/microsoft/Windows-Containers/Main/helpful_tools/Install-DockerCE/install-docker-ce.ps1'
        # Son code de sortie ne dit rien : on juge sur la présence du service.
        & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $installeur -NoRestart | Out-Host
        if (-not (Get-Service -Name docker -ErrorAction SilentlyContinue)) { throw "Docker CE ne s'est pas installé : voir la sortie ci-dessus." }
    }
    else { Write-Info 'Moteur Docker déjà installé.' }
    if ((Get-Service -Name docker).Status -ne 'Running') { Start-Service -Name docker }

    # Docker crée le réseau nat à son démarrage : on attend son interface.
    $nat = $null
    for ($i = 0; $i -lt 30 -and -not $nat; $i++) {
        $nat = Get-NetIPAddress -InterfaceAlias 'vEthernet (nat)' -AddressFamily IPv4 -ErrorAction SilentlyContinue | Select-Object -First 1
        if (-not $nat) { Start-Sleep -Seconds 2 }
    }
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
    $baseExiste = (Get-ValeurSql master "SELECT CASE WHEN DB_ID(N'oasis') IS NULL THEN 0 ELSE 1 END") -eq '1'
    Write-Info "SQL Server (instance par défaut) et sqlcmd présents, base oasis $(if ($baseExiste) { 'déjà créée' } else { 'à créer' })."

    # ------------------------------------------------------------------
    Write-Etape 2 'Questions'

    if (-not $ServeurOasis) { $ServeurOasis = Read-Valeur ServeurOasis 'Nom public du serveur (ServeurOasis)' }
    if (-not $Image) {
        if (-not $Version) { $Version = Read-Valeur Version "Version de l'image oasis-web (par exemple 1.4.0)" }
        $Image = "ghcr.io/synovora/oasis-web:$Version-$variante"
    }
    if (-not $PostesAutorises) {
        $reponse = Read-Valeur PostesAutorises 'Postes autorisés sur le port 1433 (adresses ou plages CIDR, séparées par des virgules)'
        $PostesAutorises = @($reponse -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
    }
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
    if (-not (Test-NomCertificat $certPfx $ServeurOasis)) { throw "Le certificat de $CheminPfx ne couvre pas le nom $ServeurOasis." }
    if ($certPfx.NotAfter -lt (Get-Date)) { throw "Le certificat de $CheminPfx a expiré le $($certPfx.NotAfter)." }

    if (-not $GemBoxLicense) { $GemBoxLicense = Read-Valeur GemBoxLicense 'Licence GemBox.Document (GemBoxLicense)' }
    if (-not $MailDomainesAutorises) { $MailDomainesAutorises = Read-Valeur MailDomainesAutorises "Domaines autorisés pour l'envoi de mails (MailDomainesAutorises)" }
    if (-not $PSBoundParameters.ContainsKey('UrlPortailPublique')) {
        $UrlPortailPublique = Read-Valeur UrlPortailPublique 'URL publique du portail patient (Entrée pour laisser vide)' -Facultatif
    }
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
    New-Item -ItemType Directory -Force -Path $dossierHote | Out-Null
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
        New-Item -ItemType Directory -Force -Path $dossierTmp | Out-Null
        Set-AclSecrets $dossierTmp -Dossier
        # 02b et 02c ne sont pas encore publiés : passés seulement s'ils sont là.
        $scripts = '00-base-et-logins.sql', '01-schema.sql', '02-referentiels.sql', '02b-drc.sql',
                   '02c-medicaments.sql', '03-comptes-sql.sql', '04-premier-utilisateur.sql'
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
            $copie = Join-Path $dossierTmp $nom
            try {
                # UTF-16 avec BOM : sqlcmd lit alors les accents sans option de page de codes.
                [IO.File]::WriteAllText($copie, $texte, [Text.Encoding]::Unicode)
                Write-Info "$nom..."
                Invoke-Sql -Base $(if ($nom -like '00-*') { 'master' } else { 'oasis' }) -Fichier $copie |
                    ForEach-Object { Write-Info "  $_" }
            }
            finally { Remove-Item -LiteralPath $copie -Force -ErrorAction SilentlyContinue }
        }
        $baseCreee = $true
    }

    # Les deux contrôles de 03 : refus posés sur oasis_client et tables qu'il peut vider.
    $refus = Get-ValeurSql oasis "SELECT COUNT(*) FROM sys.database_permissions WHERE grantee_principal_id = DATABASE_PRINCIPAL_ID('oasis_client') AND state_desc = 'DENY'"
    $supprimables = Get-ValeurSql oasis "SELECT COUNT(*) FROM sys.database_permissions WHERE grantee_principal_id = DATABASE_PRINCIPAL_ID('oasis_client') AND permission_name = 'DELETE' AND state_desc = 'GRANT' AND class = 1"
    # Neuf refus : huit colonnes de 03, section 3, plus DELETE sur oa_utilisateur.
    if ($refus -ne '9' -or $supprimables -ne '19') {
        throw "Contrôle de 03-comptes-sql.sql : $refus refus (9 attendus) et $supprimables tables supprimables (19 attendues) pour oasis_client. Rejouez 03-comptes-sql.sql sur la base oasis."
    }
    Write-Info 'Droits de oasis_client conformes : 9 refus, 19 tables supprimables.'

    # ------------------------------------------------------------------
    Write-Etape 5 "Dossiers de l'hôte"

    foreach ($nom in 'upload', 'clickonce', 'certificat') {
        New-Item -ItemType Directory -Force -Path (Join-Path $dossierHote $nom) | Out-Null
    }
    # Le conteneur pose ce droit de son côté ; sur un montage Windows, il peut falloir aussi celui de l'hôte.
    Invoke-Externe icacls @((Join-Path $dossierHote 'upload'), '/grant', '*S-1-5-32-568:(OI)(CI)M') | Out-Null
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

    $idInstance = (Get-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL').MSSQLSERVER
    $cleReseau = "HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\$idInstance\MSSQLServer\SuperSocketNetLib"
    $redemarrerSql = $false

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
    if ($actuel -and $actuel.HasPrivateKey -and $actuel.NotBefore -lt $maintenant -and $actuel.NotAfter -gt $maintenant -and (Test-NomCertificat $actuel $ServeurOasis)) {
        Write-Info "SQL Server présente déjà un certificat valide pour $ServeurOasis."
    }
    else {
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
        $dependants = @(Get-Service -Name MSSQLSERVER -DependentServices | Where-Object Status -eq 'Running')
        Restart-Service -Name MSSQLSERVER -Force
        $dependants | Start-Service
        Write-Info 'SQL Server redémarré.'
    }

    # Sans -C : le certificat doit être reconnu par ce serveur sous le nom ServeurOasis.
    $verification = $null
    for ($i = 0; $i -lt 6; $i++) {
        try { Invoke-Externe sqlcmd @('-S', $ServeurOasis, '-N', '-E', '-b', '-l', '15', '-Q', 'SELECT 1') | Out-Null; $verification = 'ok'; break }
        catch { $verification = $_.Exception.Message; Start-Sleep -Seconds 5 }
    }
    if ($verification -ne 'ok') { throw "Connexion chiffrée à SQL Server sous le nom $ServeurOasis impossible : $verification" }
    Write-Info "Connexion chiffrée à SQL Server sous le nom $ServeurOasis vérifiée."

    # ------------------------------------------------------------------
    Write-Etape 7 'Pare-feu'

    $plages = Get-PlagesPareFeu -PostesAutorises $PostesAutorises -SousReseauNat $sousReseauNat
    Remove-NetFirewallRule -DisplayName 'Oasis HTTPS' -ErrorAction SilentlyContinue
    Remove-NetFirewallRule -DisplayName 'Oasis SQL' -ErrorAction SilentlyContinue
    New-NetFirewallRule -DisplayName 'Oasis HTTPS' -Direction Inbound -Protocol TCP -LocalPort 443 -Action Allow | Out-Null
    New-NetFirewallRule -DisplayName 'Oasis SQL' -Direction Inbound -Protocol TCP -LocalPort 1433 -RemoteAddress $plages -Action Allow | Out-Null
    Write-Info "443 ouvert à tous, 1433 ouvert à $($plages -join ', ')."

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
        Start-ConteneurOasis -Image $Image -ServeurOasis $ServeurOasis -AdresseHote $adresseHote -CheminEnv $cheminEnv
        Write-Info "Conteneur oasis-web démarré sur $Image."
    }

    # ------------------------------------------------------------------
    Write-Etape 9 'Contrôle'

    # D'abord sans identifiants jusqu'au 401 (le site répond et la base aussi) : des essais
    # répétés avec le premier compte pendant le démarrage pourraient le verrouiller.
    $code = $null
    $dernier = ''
    $limite = (Get-Date).AddMinutes(5)
    while ((Get-Date) -lt $limite) {
        try {
            $code = Test-ApiOasis -ServeurOasis $ServeurOasis
            if ($code -eq 401) { break }
            $dernier = "code HTTP $code"
        }
        catch { $dernier = $_.Exception.Message }
        Start-Sleep -Seconds 10
    }
    if ($code -ne 401) { throw "POST https://$ServeurOasis/api/login ne répond pas 401 au bout de 5 minutes ($dernier). Voir : docker logs oasis-web" }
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
    Write-Host "Échec à l'étape $script:etape : $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
