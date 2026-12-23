<#
.SYNOPSIS
    Essai de bout en bout de l'installation d'un serveur Oasis : installation, dépôt de document,
    relance, mise à jour, retour arrière, renouvellement du certificat et refus d'une plage trop large.
.DESCRIPTION
    A lancer en administrateur, sous Windows PowerShell 5.1, sur une machine jetable qui porte
    SQL Server en instance par défaut, sqlcmd et Docker, avec l'image oasis-web déjà construite.
    Écrit dans le fichier hosts, dans C:\ProgramData\Oasis et dans les magasins de certificats :
    jamais sur un serveur réel. Lève une exception au premier contrôle qui échoue.
.EXAMPLE
    .\.github\scripts\Essai-Installation.ps1 -Image oasis-web:essai -Variante ltsc2022
#>
param(
    [Parameter(Mandatory)][string]$Image,
    [Parameter(Mandatory)][ValidateSet('ltsc2022', 'ltsc2025')][string]$Variante
)
$ErrorActionPreference = 'Stop'
$racine = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$installeur = Join-Path $racine 'install\Installer-Oasis.ps1'
$miseAJour = Join-Path $racine 'install\Mettre-A-Jour-Oasis.ps1'
Import-Module (Join-Path $racine 'install\Oasis.Installation.psm1') -Force
Add-Type -AssemblyName System.Net.Http

$serveur = 'oasis.test'
$dossierHote = 'C:\ProgramData\Oasis'
$cheminEnv = Join-Path $dossierHote 'oasis-web.env'
$travail = Join-Path ([IO.Path]::GetTempPath()) ('essai-oasis-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $travail | Out-Null

$identifiant = 'essai.installation'
$motDePasse = ConvertTo-SecureString (New-SecretAleatoire -Longueur 20) -AsPlainText -Force
$motDePassePfx = ConvertTo-SecureString (New-SecretAleatoire) -AsPlainText -Force
# Fournie par l'essai pour que l'installeur ne l'affiche pas, et masquée dans le journal de la CI.
$cleCrypto = New-SecretAleatoire
Write-Output "::add-mask::$cleCrypto"
# Modèle de document : le nom que SousEpisodeSousType.getFilenameServer donne au client, sans ligne en base.
$nomDocument = '\Templates\SousEpisodeType_1_SousType_1.DOCX'
$fichierHote = Join-Path $dossierHote 'upload\Templates\SousEpisodeType_1_SousType_1.DOCX'
$contenuDocument = [Text.Encoding]::UTF8.GetBytes("Document d'essai $(Get-Date -Format o)")

function Affirmer([bool]$Condition, [string]$Message) {
    if (-not $Condition) { throw "ÉCHEC : $Message" }
    Write-Host "OK : $Message" -ForegroundColor Green
}

function Write-Titre([string]$Texte) {
    Write-Host ''
    Write-Host "===== $Texte =====" -ForegroundColor Cyan
}

# Lance un script d'installation dans ce processus (les SecureString ne passent pas par -File),
# recopie sa sortie au fil de l'eau et rend son code de sortie et sa sortie.
function Invoke-ScriptOasis([string]$Chemin, [hashtable]$Parametres) {
    $global:LASTEXITCODE = 0
    $ErrorActionPreference = 'Continue'
    & $Chemin @Parametres *>&1 | ForEach-Object { "$_" } | Tee-Object -Variable lignes | Write-Host
    [pscustomobject]@{ Code = $global:LASTEXITCODE; Sortie = ($lignes -join "`n") }
}

# Client HTTP comme celui d'ApiOasis.vb : Basic dans l'en-tête, Accept JSON, certificat validé.
function New-ClientOasis {
    $client = New-Object Net.Http.HttpClient
    $client.BaseAddress = New-Object Uri "https://$serveur"
    $client.Timeout = [TimeSpan]::FromSeconds(30)
    $jeton = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes("${identifiant}:$((New-Object Net.NetworkCredential('', $motDePasse)).Password)"))
    $client.DefaultRequestHeaders.Authorization = New-Object Net.Http.Headers.AuthenticationHeaderValue('Basic', $jeton)
    $client.DefaultRequestHeaders.Accept.Add((New-Object Net.Http.Headers.MediaTypeWithQualityHeaderValue 'application/json'))
    $client
}

# ApiOasis.uploadFile : multipart, une seule pièce nommée filekey, le nom serveur en nom de fichier.
function Send-Document {
    $client = New-ClientOasis
    try {
        $formulaire = New-Object Net.Http.MultipartFormDataContent
        $formulaire.Add((New-Object Net.Http.StreamContent (New-Object IO.MemoryStream (, $contenuDocument))), 'filekey', $nomDocument)
        $reponse = $client.PostAsync('/api/docfileupload', $formulaire).Result
        [int]$reponse.StatusCode
    }
    finally { $client.Dispose() }
}

# ApiOasis.downloadFile : POST JSON d'un DownloadRequest, les octets en retour avec 202.
function Get-Document {
    $client = New-ClientOasis
    try {
        $corps = New-Object Net.Http.StringContent ((@{ FileName = $nomDocument } | ConvertTo-Json), [Text.Encoding]::UTF8, 'application/json')
        $reponse = $client.PostAsync('/api/docfiledownload', $corps).Result
        Affirmer ([int]$reponse.StatusCode -eq 202) "DocFileDownload répond 202 (reçu $([int]$reponse.StatusCode))"
        $reponse.Content.ReadAsByteArrayAsync().Result
    }
    finally { $client.Dispose() }
}

function Assert-DocumentServi([string]$Quand) {
    $octets = Get-Document
    Affirmer ([Convert]::ToBase64String($octets) -eq [Convert]::ToBase64String($contenuDocument)) "le document déposé se télécharge à l'identique $Quand"
}

function Get-ImageConteneur { (& docker inspect oasis-web --format '{{.Config.Image}}') }

# Les lignes que l'installeur a ajoutées au fichier hosts pour le serveur d'essai.
function Get-EntreesHostsOasis {
    @(Get-Content -Path "$env:SystemRoot\System32\drivers\etc\hosts" | Where-Object { $_ -match "^127\.0\.0\.1 $([regex]::Escape($serveur)) # Oasis$" })
}

# Certificat auto-signé pour le serveur d'essai, approuvé sur cet hôte, exporté en PFX.
function New-PfxEssai([string]$Nom, [int]$Jours) {
    # Clé CAPI : SQL Server et IIS l'acceptent l'un comme l'autre.
    $c = New-SelfSignedCertificate -DnsName $serveur -CertStoreLocation Cert:\LocalMachine\My -KeyExportPolicy Exportable `
        -KeyAlgorithm RSA -KeyLength 2048 -Provider 'Microsoft Enhanced RSA and AES Cryptographic Provider' `
        -TextExtension @('2.5.29.37={text}1.3.6.1.5.5.7.3.1') -NotAfter (Get-Date).AddDays($Jours)
    $chemin = Join-Path $travail "$Nom.pfx"
    Export-PfxCertificate -Cert $c -FilePath $chemin -Password $motDePassePfx | Out-Null
    $cer = Join-Path $travail "$Nom.cer"
    Export-Certificate -Cert $c -FilePath $cer | Out-Null
    Import-Certificate -FilePath $cer -CertStoreLocation Cert:\LocalMachine\Root | Out-Null
    Write-Host "Certificat $($c.Thumbprint) pour $serveur, approuvé sur cet hôte."
    [pscustomobject]@{ Chemin = $chemin; Empreinte = $c.Thumbprint }
}

function Get-EmpreinteSql {
    $id = (Get-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL').MSSQLSERVER
    ([string](Get-ItemProperty -Path "HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\$id\MSSQLServer\SuperSocketNetLib").Certificate).ToUpperInvariant()
}

$parametresInstallation = @{
    SansQuestion          = $true
    Image                 = $Image
    ServeurOasis          = $serveur
    PostesAutorises       = @('10.0.0.0/8')
    NomEtablissement      = 'Établissement d''essai'
    PremierIdentifiant    = $identifiant
    PremierPrenom         = 'Essai'
    PremierNom            = 'Installation'
    PremierMotDePasse     = $motDePasse
    GemBoxLicense         = 'FREE-LIMITED-KEY'
    OasisCryptoKey        = $cleCrypto
    MailDomainesAutorises = 'example.org'
    UrlPortailPublique    = ''
}

try {
    Write-Titre 'Préparation : certificat auto-signé'
    # Pas d'entrée hosts ici : l'installeur doit faire désigner l'hôte par $serveur lui-même.
    Affirmer ((Get-EntreesHostsOasis).Count -eq 0) "le fichier hosts ne désigne pas encore $serveur"
    $parametresInstallation.CheminPfx = (New-PfxEssai 'oasis' 30).Chemin
    $parametresInstallation.MotDePassePfx = $motDePassePfx

    Write-Titre '3. Installation'
    $r = Invoke-ScriptOasis $installeur $parametresInstallation
    Affirmer ($r.Code -eq 0) "Installer-Oasis.ps1 se termine avec le code 0 (reçu $($r.Code))"
    Affirmer ((Get-EntreesHostsOasis).Count -eq 1) "l'installeur a ajouté 127.0.0.1 $serveur au fichier hosts"
    Affirmer ((Test-ApiOasis -ServeurOasis $serveur -Identifiant $identifiant -MotDePasse $motDePasse) -eq 202) `
        "POST /api/login avec le premier compte répond 202 : la chaîne de connexion de oasis-web.env (variable à points) est arrivée à l'application"

    Write-Titre 'ClickOnce servi depuis le dossier de l''hôte'
    $application = Join-Path $dossierHote 'clickonce\essai.application'
    [IO.File]::WriteAllText($application, '<?xml version="1.0" encoding="utf-8"?><asmv1:assembly xmlns:asmv1="urn:schemas-microsoft-com:asm.v1" manifestVersion="1.0" />')
    $reponse = Invoke-WebRequest -Uri "https://$serveur/clickonce/essai.application" -UseBasicParsing
    Affirmer ([int]$reponse.StatusCode -eq 200) "GET /clickonce/essai.application répond 200 ($($reponse.Headers['Content-Type']))"

    Write-Titre '4. Dépôt d''un document comme le client'
    $code = Send-Document
    Affirmer ($code -eq 202) "DocFileUpload répond 202 (reçu $code)"
    Affirmer (Test-Path -LiteralPath $fichierHote) "le document est présent sur l'hôte : $fichierHote"
    Assert-DocumentServi 'après le dépôt'

    Write-Titre '5. Installation relancée à l''identique'
    $empreinteAvant = (Get-FileHash -LiteralPath $cheminEnv).Hash
    $r = Invoke-ScriptOasis $installeur $parametresInstallation
    Affirmer ($r.Code -eq 0) "la relance d'Installer-Oasis.ps1 se termine avec le code 0 (reçu $($r.Code))"
    Affirmer ((Get-FileHash -LiteralPath $cheminEnv).Hash -eq $empreinteAvant) "oasis-web.env est inchangé (aucun secret modifié)"
    Affirmer ((Get-EntreesHostsOasis).Count -eq 1) 'le fichier hosts garde une seule entrée pour le serveur'

    Write-Titre '6. Mise à jour vers oasis-web:essai-2'
    & docker tag $Image 'oasis-web:essai-2'
    if ($LASTEXITCODE -ne 0) { throw "docker tag a échoué (code $LASTEXITCODE)." }
    $r = Invoke-ScriptOasis $miseAJour @{ Image = 'oasis-web:essai-2' }
    Affirmer ($r.Code -eq 0) "Mettre-A-Jour-Oasis.ps1 -Image oasis-web:essai-2 se termine avec le code 0 (reçu $($r.Code))"
    Affirmer ((Get-ImageConteneur) -eq 'oasis-web:essai-2') 'le conteneur tourne sur oasis-web:essai-2'
    Assert-DocumentServi 'après la mise à jour'

    Write-Titre '7. Mise à jour vers une image cassée, retour arrière'
    $dossierCassee = Join-Path $travail 'cassee'
    New-Item -ItemType Directory -Path $dossierCassee | Out-Null
    @(
        "FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8.1-windowsservercore-$Variante"
        'ENTRYPOINT ["cmd", "/c", "exit 1"]'
    ) | Set-Content -Path (Join-Path $dossierCassee 'Dockerfile') -Encoding ascii
    & docker build -t 'oasis-web:cassee' $dossierCassee
    if ($LASTEXITCODE -ne 0) { throw "La construction de oasis-web:cassee a échoué (code $LASTEXITCODE)." }
    $r = Invoke-ScriptOasis $miseAJour @{ Image = 'oasis-web:cassee' }
    Affirmer ($r.Code -eq 1) "Mettre-A-Jour-Oasis.ps1 -Image oasis-web:cassee se termine avec le code 1, retour arrière réussi (reçu $($r.Code))"
    Affirmer ((Get-ImageConteneur) -eq 'oasis-web:essai-2') 'le conteneur est revenu sur oasis-web:essai-2'
    Affirmer (Test-Path -LiteralPath $fichierHote) 'le document est toujours sur l''hôte'
    Assert-DocumentServi 'après le retour arrière'

    Write-Titre 'Renouvellement du certificat, sans -Version ni -Image'
    $nouveau = New-PfxEssai 'oasis-renouvele' 60
    $parametresRenouvellement = $parametresInstallation.Clone()
    $parametresRenouvellement.Remove('Image')
    $parametresRenouvellement.CheminPfx = $nouveau.Chemin
    $r = Invoke-ScriptOasis $installeur $parametresRenouvellement
    Affirmer ($r.Code -eq 0) "Installer-Oasis.ps1 avec le nouveau PFX se termine avec le code 0 (reçu $($r.Code))"
    Affirmer ((Get-ImageConteneur) -eq 'oasis-web:essai-2') 'le conteneur garde son image, oasis-web:essai-2'
    Affirmer ((Get-EmpreinteSql) -eq $nouveau.Empreinte) 'SQL Server présente le nouveau certificat'
    $liaison = (& docker exec oasis-web netsh http show sslcert ipport=0.0.0.0:443) -join ' '
    Affirmer ($liaison -match $nouveau.Empreinte) 'le site du conteneur présente le nouveau certificat'
    Assert-DocumentServi 'après le renouvellement'

    Write-Titre '8. Postes autorisés : Any'
    $r = Invoke-ScriptOasis $installeur @{ SansQuestion = $true; Image = 'oasis-web:essai-2'; ServeurOasis = $serveur; PostesAutorises = @('Any') }
    Affirmer ($r.Code -ne 0) "Installer-Oasis.ps1 -PostesAutorises Any échoue (code $($r.Code))"
    Affirmer ($r.Sortie -match 'oasis_client') 'le message de refus cite oasis_client'

    Write-Host ''
    Write-Host 'Essai de bout en bout réussi.' -ForegroundColor Green
}
catch {
    Write-Host ''
    Write-Host '----- docker ps -a -----'
    & docker ps -a 2>&1 | Out-Host
    Write-Host '----- docker logs oasis-web (fin) -----'
    & docker logs --tail 200 oasis-web 2>&1 | Out-Host
    # Les API rendent 500 sans détail : on regarde depuis le conteneur. Noms et messages seulement, aucune valeur.
    $diagnostic = {
        $n = 'Oasis_WF.My.MySettings.oasisConnection'
        $c = [Environment]::GetEnvironmentVariable($n)
        "Variable $n dans le conteneur : $([bool]$c)"
        Import-Module WebAdministration
        $pool = Get-WebConfigurationProperty -PSPath 'MACHINE/WEBROOT/APPHOST' -Name collection `
            -Filter "system.applicationHost/applicationPools/add[@name='DefaultAppPool']/environmentVariables"
        "Variables du pool DefaultAppPool : $((@($pool) | ForEach-Object { $_.name }) -join ', ')"
        try { "oasis.test résolu en $([Net.Dns]::GetHostAddresses('oasis.test') -join ', ')" } catch { "Résolution de oasis.test : $($_.Exception.Message)" }
        $t = New-Object Net.Sockets.TcpClient
        try { $t.Connect('oasis.test', 1433); 'TCP oasis.test:1433 joignable' } catch { "TCP oasis.test:1433 : $($_.Exception.Message)" } finally { $t.Dispose() }
        if ($c) {
            $s = New-Object Data.SqlClient.SqlConnection $c
            try { $s.Open(); 'Connexion SQL de oasis_web ouverte depuis le conteneur' } catch { "Connexion SQL depuis le conteneur : $($_.Exception.Message)" } finally { $s.Dispose() }
        }
        # Page jetable qui refait, dans le pool d'IIS, ce que fait le filtre d'authentification, et
        # montre l'exception qu'il avale. Compte inexistant : seule une ArgumentException est normale.
        @'
<%@ Page Language="VB" %>
<%
Dim b As New System.Data.SqlClient.SqlConnectionStringBuilder(System.Configuration.ConfigurationManager.ConnectionStrings("Oasis_WF.My.MySettings.oasisConnection").ConnectionString)
Response.Write("Chaine vue par l'application : serveur " & b.DataSource & ", compte " & b.UserID & vbCrLf)
Response.Write("Identite du pool : " & System.Security.Principal.WindowsIdentity.GetCurrent().Name & vbCrLf)
Try
    Oasis_Common.ModuleUtilsBase.verifPassword("diagnostic-inexistant", "x")
    Response.Write("verifPassword : aucune exception")
Catch ex As Exception
    Response.Write("verifPassword : " & ex.ToString())
End Try
%>
'@ | Set-Content -Path C:\inetpub\wwwroot\diagnostic-essai.aspx -Encoding UTF8
        'Page de diagnostic dans le pool :'
        $page = (& curl.exe -sk https://localhost/diagnostic-essai.aspx 2>&1) -join "`n"
        # Page d'erreur d'IIS ou d'ASP.NET : le texte seulement, sans styles ni balises.
        $texte = $page -replace '(?s)<style.*?</style>', '' -replace '<[^>]+>', ' ' -replace '&nbsp;', ' ' -replace '&lt;', '<' -replace '&gt;', '>' -replace '&quot;', '"'
        $texte -split "`n" | ForEach-Object { $_.Trim() } | Where-Object { $_ } | Select-Object -First 50
        Remove-Item C:\inetpub\wwwroot\diagnostic-essai.aspx
        Get-EventLog Application -Newest 8 -EntryType Error, Warning -ErrorAction SilentlyContinue |
            ForEach-Object { "Journal $($_.Source) : $($_.Message.Substring(0, [Math]::Min(800, $_.Message.Length)))" }
    }
    Write-Host '----- diagnostic dans le conteneur -----'
    $encode = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($diagnostic.ToString()))
    & docker exec oasis-web powershell -NoProfile -EncodedCommand $encode 2>&1 | Out-Host
    throw
}
finally {
    Remove-Item -Recurse -Force -LiteralPath $travail -ErrorAction SilentlyContinue
}
$global:LASTEXITCODE = 0
