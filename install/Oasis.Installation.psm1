# Fonctions partagées par Installer-Oasis.ps1 et Mettre-A-Jour-Oasis.ps1.
# Compatible Windows PowerShell 5.1. Testé par install/tests/Oasis.Installation.Tests.ps1.

$script:NomConteneur = 'oasis-web'
$script:DossierHote = 'C:\ProgramData\Oasis'

function New-SecretAleatoire {
    param([int]$Longueur = 32)
    $alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789'
    # Rejet des octets >= 248 (4 x 62) pour que chaque caractère soit équiprobable.
    $limite = 256 - (256 % $alphabet.Length)
    $rng = New-Object Security.Cryptography.RNGCryptoServiceProvider
    $octet = New-Object byte[] 1
    $resultat = New-Object Text.StringBuilder
    try {
        while ($resultat.Length -lt $Longueur) {
            $rng.GetBytes($octet)
            if ($octet[0] -lt $limite) { [void]$resultat.Append($alphabet[$octet[0] % $alphabet.Length]) }
        }
    }
    finally { $rng.Dispose() }
    $resultat.ToString()
}

# Même algorithme que Oasis_Common/Module/MotDePasse.vb :
# PBKDF2$200000$<sel base64>$<empreinte base64>, PBKDF2-SHA256, sel de 16 octets, empreinte de 32.
function New-EmpreinteMotDePasse {
    param([Parameter(Mandatory)][Security.SecureString]$MotDePasse)
    $bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($MotDePasse)
    try { $clair = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr) }
    if ($clair.Length -lt 8) { throw "Choisissez au moins 8 caractères." }

    $sel = New-Object byte[] 16
    $rng = New-Object Security.Cryptography.RNGCryptoServiceProvider
    try { $rng.GetBytes($sel) } finally { $rng.Dispose() }
    $kdf = New-Object Security.Cryptography.Rfc2898DeriveBytes($clair, $sel, 200000, [Security.Cryptography.HashAlgorithmName]::SHA256)
    try { 'PBKDF2$200000$' + [Convert]::ToBase64String($sel) + '$' + [Convert]::ToBase64String($kdf.GetBytes(32)) }
    finally { $kdf.Dispose() }
}

function Get-VarianteImage {
    param([Parameter(Mandatory)][int]$NumeroBuild)
    switch ($NumeroBuild) {
        20348 { return 'ltsc2022' }
        26100 { return 'ltsc2025' }
    }
    throw "Ce système (build $NumeroBuild) n'est pas pris en charge. Oasis_Web s'installe sur Windows Server 2022 ou 2025."
}

function New-ChaineConnexion {
    param(
        [Parameter(Mandatory)][string]$Serveur,
        [Parameter(Mandatory)][string]$Compte,
        [Parameter(Mandatory)][string]$MotDePasse
    )
    # shortcut: mot de passe non échappé ; les secrets tirés par New-SecretAleatoire n'ont ni ; ni guillemet.
    "Data Source=$Serveur;Initial Catalog=oasis;persist security info=True;user id=$Compte;password=$MotDePasse;encrypt=true;trustServerCertificate=false;MultipleActiveResultSets=True"
}

function Get-PlagesPareFeu {
    param(
        [Parameter(Mandatory)][AllowNull()][AllowEmptyCollection()][string[]]$PostesAutorises,
        [Parameter(Mandatory)][string]$SousReseauNat
    )
    $risque = "chaque poste reçoit le mot de passe d'oasis_client, le port 1433 ne doit donc s'ouvrir qu'aux postes Oasis."
    if (-not $PostesAutorises -or $PostesAutorises.Count -eq 0) {
        throw "Indiquez les postes autorisés (-PostesAutorises, adresses ou plages CIDR) : $risque"
    }
    foreach ($plage in $PostesAutorises) {
        $valide = $false
        if ($plage -match '^(\d{1,3})\.(\d{1,3})\.(\d{1,3})\.(\d{1,3})(?:/(\d{1,2}))?$') {
            $octetsValides = @($Matches[1], $Matches[2], $Matches[3], $Matches[4] | Where-Object { [int]$_ -le 255 }).Count -eq 4
            # Plus large qu'un /8, ou partant de 0.0.0.0, on peut revenir à ouvrir 1433 à tout Internet (0.0.0.0/1 + 128.0.0.0/1).
            $prefixeValide = (-not $Matches[5]) -or ([int]$Matches[5] -ge 8 -and [int]$Matches[5] -le 32)
            $adresseNonNulle = ([int]$Matches[1] + [int]$Matches[2] + [int]$Matches[3] + [int]$Matches[4]) -gt 0
            $valide = $octetsValides -and $prefixeValide -and $adresseNonNulle
        }
        if (-not $valide) {
            throw "Plage refusée pour le port 1433 : '$plage'. Donnez une adresse IPv4 ou une plage CIDR de /8 à /32 ; $risque"
        }
    }
    @($PostesAutorises) + $SousReseauNat
}

# Plage CIDR qui contient une adresse IPv4 : '172.20.17.1' et 20 donnent '172.20.16.0/20'.
function Get-SousReseau {
    param(
        [Parameter(Mandatory)][string]$Adresse,
        [Parameter(Mandatory)][ValidateRange(0, 32)][int]$Prefixe
    )
    $octets = ([Net.IPAddress]$Adresse).GetAddressBytes()
    if ($octets.Count -ne 4) { throw "Adresse IPv4 attendue : '$Adresse'." }
    for ($i = 0; $i -lt 4; $i++) {
        $bits = [Math]::Max(0, [Math]::Min(8, $Prefixe - 8 * $i))
        $octets[$i] = $octets[$i] -band (256 - [int][Math]::Pow(2, 8 - $bits))
    }
    ($octets -join '.') + "/$Prefixe"
}

# Un des noms DNS d'un certificat couvre-t-il ce nom, exactement ou par un joker d'un seul niveau ?
function Test-NomCertificat {
    param(
        [Parameter(Mandatory)][AllowEmptyCollection()][string[]]$NomsDns,
        [Parameter(Mandatory)][string]$Nom
    )
    $point = $Nom.IndexOf('.')
    foreach ($n in $NomsDns) {
        if ($n -eq $Nom) { return $true }
        if ($n.StartsWith('*.') -and $point -gt 0 -and $Nom.Substring($point) -eq $n.Substring(1)) { return $true }
    }
    $false
}

function ConvertTo-FichierEnvironnement {
    param([Parameter(Mandatory)][Collections.IDictionary]$Valeurs)
    $lignes = foreach ($cle in ([string[]]$Valeurs.Keys | Sort-Object)) {
        $valeur = [string]$Valeurs[$cle]
        if ($cle -notmatch '^[^=#\s][^=\s]*\z') { throw "Nom de variable invalide dans le fichier d'environnement : '$cle'." }
        if ($valeur -match '[\r\n]') { throw "La valeur de $cle tient sur plusieurs lignes : le fichier d'environnement ne l'accepte pas." }
        "$cle=$valeur"
    }
    ($lignes -join "`r`n") + "`r`n"
}

function ConvertFrom-FichierEnvironnement {
    param([Parameter(Mandatory)][AllowEmptyString()][string]$Texte)
    $valeurs = @{}
    foreach ($ligne in ($Texte -split "`r?`n")) {
        if ($ligne -eq '' -or $ligne.StartsWith('#')) { continue }
        $i = $ligne.IndexOf('=')
        if ($i -le 0) { throw "Ligne illisible dans le fichier d'environnement : '$ligne'." }
        $valeurs[$ligne.Substring(0, $i)] = $ligne.Substring($i + 1)
    }
    $valeurs
}

function Set-ValeurScriptSql {
    param(
        [Parameter(Mandatory)][string]$Texte,
        [Parameter(Mandatory)][string]$Variable,
        [Parameter(Mandatory)][AllowEmptyString()][string]$Valeur
    )
    $motif = "(DECLARE\s+@$([regex]::Escape($Variable))\s+NVARCHAR\(\w+\)\s*=\s*N')(?:[^']|'')*(';)"
    $nombre = ([regex]::Matches($Texte, $motif, 'IgnoreCase')).Count
    if ($nombre -ne 1) { throw "Le script SQL devrait déclarer @$Variable une fois, il le fait $nombre fois." }
    $litteral = $Valeur.Replace("'", "''")
    # Évaluateur plutôt que chaîne de remplacement : un $ dans la valeur resterait sinon interprété.
    [regex]::Replace($Texte, $motif, { param($m) $m.Groups[1].Value + $litteral + $m.Groups[2].Value }, 'IgnoreCase')
}

# Les mots de passe SQL sont relus dans les chaînes de connexion du fichier, seul endroit où ils sont écrits.
function Get-SecretsInstallation {
    param(
        [Parameter(Mandatory)][string]$CheminEnv,
        [Parameter(Mandatory)][bool]$BaseExiste,
        [string]$CleCrypto
    )
    if (Test-Path -LiteralPath $CheminEnv) {
        $fichier = ConvertFrom-FichierEnvironnement -Texte ([IO.File]::ReadAllText($CheminEnv))
        $secrets = @{ Nouveaux = $false; OasisCryptoKey = $fichier['OasisCryptoKey'] }
        $cles = @{ MotDePasseWeb = 'Oasis_WF.My.MySettings.oasisConnection'; MotDePasseClient = 'Oasis_WF.My.MySettings.oasisConnectionClient' }
        foreach ($nom in $cles.Keys) {
            if (-not $fichier[$cles[$nom]]) { throw "$CheminEnv ne contient pas $($cles[$nom]). Restaurez oasis-web.env depuis une sauvegarde." }
            $secrets[$nom] = (New-Object Data.SqlClient.SqlConnectionStringBuilder $fichier[$cles[$nom]]).Password
        }
        if (-not $secrets.OasisCryptoKey) { throw "$CheminEnv ne contient pas OasisCryptoKey. Restaurez oasis-web.env depuis une sauvegarde." }
        if ($CleCrypto -and $CleCrypto -cne $secrets.OasisCryptoKey) {
            throw "La clé fournie diffère de OasisCryptoKey dans $CheminEnv : c'est la clé de oasis-web.env qui fait foi. Pour en changer, modifiez oasis-web.env délibérément (tous les serveurs qui servent les mêmes postes partagent cette clé), puis relancez sans fournir de clé."
        }
        return $secrets
    }
    if ($BaseExiste) {
        throw "La base oasis existe déjà mais $CheminEnv est absent : ses mots de passe SQL sont perdus pour ce script. Restaurez oasis-web.env depuis une sauvegarde, ou supprimez la base si l'installation précédente n'a jamais servi."
    }
    @{
        MotDePasseWeb    = New-SecretAleatoire
        MotDePasseClient = New-SecretAleatoire
        OasisCryptoKey   = $(if ($CleCrypto) { $CleCrypto } else { New-SecretAleatoire })
        Nouveaux         = $true
    }
}

function Start-ConteneurOasis {
    param(
        [Parameter(Mandatory)][string]$Image,
        [string]$CheminEnv = (Join-Path $script:DossierHote 'oasis-web.env')
    )
    & docker run -d --name $script:NomConteneur --restart unless-stopped -p 443:443 `
        --env-file $CheminEnv `
        -v "$script:DossierHote\upload:C:\oasis\upload" `
        -v "$script:DossierHote\clickonce:C:\inetpub\wwwroot\clickonce" `
        -v "$script:DossierHote\certificat:C:\oasis\certificat:ro" `
        $Image | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "docker run a échoué pour l'image $Image (code $LASTEXITCODE)." }
}

# Arrête et supprime le conteneur, pour que Start-ConteneurOasis puisse réutiliser son nom.
function Stop-ConteneurOasis {
    $id = & docker ps -a -q --filter "name=^$script:NomConteneur$"
    if ($LASTEXITCODE -ne 0) { throw "docker ps a échoué (code $LASTEXITCODE)." }
    if (-not $id) { return }
    & docker rm -f $script:NomConteneur | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "Impossible de supprimer le conteneur $script:NomConteneur (code $LASTEXITCODE)." }
}

# Docker crée le réseau nat à son démarrage : on attend son interface (rend l'objet NetIPAddress, ou $null).
function Get-InterfaceNatDocker {
    param([int]$Essais = 30, [int]$PauseSecondes = 2)
    $nat = $null
    for ($i = 0; $i -lt $Essais -and -not $nat; $i++) {
        $nat = Get-NetIPAddress -InterfaceAlias 'vEthernet (nat)' -AddressFamily IPv4 -ErrorAction SilentlyContinue | Select-Object -First 1
        if (-not $nat) { Start-Sleep -Seconds $PauseSecondes }
    }
    $nat
}

# Attend le 401 de Test-ApiOasis sans identifiants (le site et la base répondent) ; tout autre code ou
# exception compte comme « pas prêt ». Sans identifiants : des essais répétés avec un vrai compte le verrouilleraient.
function Wait-ApiOasis {
    param(
        [Parameter(Mandatory)][string]$ServeurOasis,
        [Parameter(Mandatory)][int]$DelaiSecondes,
        [int]$PauseSecondes = 10
    )
    $dernier = ''
    $limite = (Get-Date).AddSeconds($DelaiSecondes)
    while ((Get-Date) -lt $limite) {
        try {
            $code = Test-ApiOasis -ServeurOasis $ServeurOasis
            if ($code -eq 401) { return [pscustomobject]@{ Pret = $true; Dernier = '' } }
            $dernier = "code HTTP $code"
        }
        catch { $dernier = $_.Exception.Message }
        Start-Sleep -Seconds $PauseSecondes
    }
    [pscustomobject]@{ Pret = $false; Dernier = $dernier }
}

# Code HTTP de POST /api/login. Sans identifiants, un compte qui n'existe pas :
# 401 prouve que la base répond, 500 qu'elle ne répond pas.
function Test-ApiOasis {
    param(
        [Parameter(Mandatory)][string]$ServeurOasis,
        [string]$Identifiant,
        [Security.SecureString]$MotDePasse
    )
    if ([bool]$Identifiant -ne [bool]$MotDePasse) { throw "Donnez -Identifiant et -MotDePasse ensemble, ou aucun des deux." }
    if ($Identifiant) {
        $bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($MotDePasse)
        try { $clair = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr) }
        finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr) }
    }
    else {
        $Identifiant = 'verification-installation-' + (New-SecretAleatoire -Longueur 8)
        $clair = New-SecretAleatoire
    }
    $jeton = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes(('{0}:{1}' -f $Identifiant, $clair)))
    # Windows PowerShell 5.1 ne propose pas toujours TLS 1.2 par défaut.
    [Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
    try {
        $reponse = Invoke-WebRequest -Uri "https://$ServeurOasis/api/login" -Method Post -UseBasicParsing -TimeoutSec 15 `
            -Headers @{ Authorization = "Basic $jeton" }
        [int]$reponse.StatusCode
    }
    catch [Net.WebException] {
        if ($null -eq $_.Exception.Response) { throw }
        [int]$_.Exception.Response.StatusCode
    }
}

# L'image est publique : le Web.config qu'elle embarque ne doit porter, aux emplacements des
# secrets (chaînes de connexion, OasisCryptoKey, GemBoxLicense), que les valeurs de remplacement.
# Lève une exception sinon, sans jamais citer la valeur trouvée.
function Test-WebConfigSansSecret {
    param([Parameter(Mandatory)][string]$Chemin)
    if (-not (Test-Path $Chemin)) { throw "Web.config introuvable : $Chemin." }
    $attendus = @{
        'Oasis_WF.My.MySettings.oasisConnection'       = 'DB_PASSWORD_WEB'
        'Oasis_WF.My.MySettings.oasisConnectionClient' = 'DB_PASSWORD_CLIENT'
    }
    $xml = [xml](Get-Content -Raw -Path $Chemin)
    $chaines = @($xml.SelectNodes('/configuration/connectionStrings/add'))
    if ($chaines.Count -ne $attendus.Count) { throw "${Chemin} : $($chaines.Count) chaînes de connexion, $($attendus.Count) attendues." }
    foreach ($chaine in $chaines) {
        if (-not $attendus.ContainsKey($chaine.name)) { throw "${Chemin} : chaîne de connexion inattendue $($chaine.name)." }
        $c = New-Object Data.SqlClient.SqlConnectionStringBuilder $chaine.connectionString
        if ($c.DataSource -cne 'SQLSERVER_HOST') { throw "${Chemin} : $($chaine.name) ne pointe pas sur SQLSERVER_HOST." }
        if ($c.Password -cne $attendus[$chaine.name]) { throw "${Chemin} : le mot de passe de $($chaine.name) n'est pas $($attendus[$chaine.name])." }
    }
    $reglages = @{}
    foreach ($add in $xml.SelectNodes('/configuration/appSettings/add')) { $reglages[$add.key] = $add.value }
    foreach ($cle in 'OasisCryptoKey', 'GemBoxLicense') {
        if (-not $reglages.ContainsKey($cle)) { throw "${Chemin} : réglage $cle absent." }
    }
    if (-not $reglages['OasisCryptoKey'].StartsWith('CHANGE_ME')) { throw "${Chemin} : OasisCryptoKey ne vaut pas la valeur de remplacement CHANGE_ME..." }
    if ($reglages['GemBoxLicense'] -ne '') { throw "${Chemin} : GemBoxLicense n'est pas vide." }
}

# Le fichier hosts associe-t-il déjà ce nom à une adresse ? Les commentaires ne comptent pas.
function Test-EntreeHosts {
    param(
        [Parameter(Mandatory)][AllowEmptyString()][string]$Texte,
        [Parameter(Mandatory)][string]$Nom
    )
    foreach ($ligne in ($Texte -split "`r?`n")) {
        $champs = @(($ligne -replace '#.*$', '').Trim() -split '\s+' | Where-Object { $_ })
        if ($champs.Count -ge 2 -and ($champs[1..($champs.Count - 1)] -contains $Nom)) { return $true }
    }
    $false
}
