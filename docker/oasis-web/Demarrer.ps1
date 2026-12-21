# Point d'entrée du conteneur : prépare les documents et HTTPS, puis passe la main à ServiceMonitor.
# Rejoué à chaque redémarrage du conteneur : chaque étape doit pouvoir se refaire.
$ErrorActionPreference = 'Stop'
Import-Module WebAdministration

$site = 'Default Web Site'
$upload = 'C:\oasis\upload'
$pfx = 'C:\oasis\certificat\oasis.pfx'

# 0. Le nom du serveur désigne l'hôte, qui porte SQL Server et dont le certificat porte ce nom.
# docker run --add-host n'a pas d'effet sur un conteneur Windows : on écrit le fichier hosts.
# La passerelle du réseau nat est l'hôte ; relue à chaque démarrage, elle suit un changement d'adresse.
if (-not $env:ServeurOasis) { throw "Variable ServeurOasis absente : le conteneur ne saurait pas joindre SQL Server." }
$hote = (Get-NetRoute -DestinationPrefix '0.0.0.0/0' -ErrorAction SilentlyContinue | Sort-Object RouteMetric | Select-Object -First 1).NextHop
if (-not $hote -or $hote -eq '0.0.0.0') {
    throw "Aucune passerelle par défaut dans le conteneur : impossible de faire désigner l'hôte (SQL Server) par $env:ServeurOasis. Vérifiez que le conteneur est sur le réseau nat de Docker."
}
$fichierHosts = "$env:SystemRoot\System32\drivers\etc\hosts"
$motifNom = '\s' + [regex]::Escape($env:ServeurOasis) + '\s*$'
$lignes = @(Get-Content -Path $fichierHosts | Where-Object { $_ -notmatch $motifNom }) + "$hote $env:ServeurOasis"
Set-Content -Path $fichierHosts -Value $lignes -Encoding ASCII
Write-Host "$env:ServeurOasis désigne l'hôte $hote."

# 1. Documents : IIS_IUSRS (donc le pool d'applications) a Modification sur le volume.
New-Item -ItemType Directory -Force -Path (Join-Path $upload 'SousEpisode') | Out-Null
# Sous Stop, PS 5.1 lèverait sur la première ligne d'erreur redirigée, avant le message complet.
$ErrorActionPreference = 'Continue'
$sortie = & icacls $upload /grant '*S-1-5-32-568:(OI)(CI)M' 2>&1
$ErrorActionPreference = 'Stop'
if ($LASTEXITCODE -ne 0) { throw "icacls n'a pas pu donner Modification à IIS_IUSRS sur $upload (code $LASTEXITCODE) : $($sortie -join ' ')" }

# 2. Certificat et liaison HTTPS.
if (-not (Test-Path $pfx)) { throw "Certificat absent : $pfx. Montez le dossier certificat de l'hôte sur C:\oasis\certificat." }
if (-not $env:OASIS_PFX_MOTDEPASSE) { throw "Variable OASIS_PFX_MOTDEPASSE absente : impossible d'ouvrir $pfx." }
$mdp = ConvertTo-SecureString $env:OASIS_PFX_MOTDEPASSE -AsPlainText -Force
# Un PFX peut porter sa chaîne : on garde le certificat qui a la clé privée.
$cert = Import-PfxCertificate -FilePath $pfx -CertStoreLocation Cert:\LocalMachine\My -Password $mdp |
    Where-Object HasPrivateKey | Select-Object -First 1
if (-not $cert) { throw "$pfx ne contient aucun certificat avec sa clé privée." }

if ($cert.Issuer -eq $cert.Subject) {
    # Certificat auto-signé : SQL Server le présente aussi, et trustServerCertificate=false exige d'y croire.
    Write-Warning "Certificat auto-signé ($($cert.Subject)) : ajouté aux autorités racines de ce conteneur seulement."
    $racine = New-Object Security.Cryptography.X509Certificates.X509Store 'Root', 'LocalMachine'
    $racine.Open('ReadWrite')
    try { $racine.Add((New-Object Security.Cryptography.X509Certificates.X509Certificate2 (, $cert.RawData))) }
    finally { $racine.Close() }
}

# Au redémarrage, la liaison et l'enregistrement http.sys de la fois précédente sont encore là :
# on les refait, le PFX a pu changer.
if (Get-WebBinding -Name $site -Protocol https -Port 443) {
    Remove-WebBinding -Name $site -Protocol https -Port 443 -IPAddress '*'
}
# Au premier démarrage il n'y a rien à supprimer : le code de sortie non nul est normal, ne pas le tester.
& netsh http delete sslcert ipport=0.0.0.0:443 | Out-Null
New-WebBinding -Name $site -Protocol https -Port 443 -IPAddress '*'
(Get-WebBinding -Name $site -Protocol https -Port 443).AddSslCertificate($cert.Thumbprint, 'My')
if (Get-WebBinding -Name $site -Protocol http -Port 80) {
    Remove-WebBinding -Name $site -Protocol http -Port 80 -IPAddress '*'
}
Write-Host "HTTPS sur le port 443 avec le certificat $($cert.Thumbprint) ($($cert.Subject))."

# 3. ServiceMonitor recopie l'environnement du processus dans le pool : le mot de passe du PFX n'y va pas.
Remove-Item Env:OASIS_PFX_MOTDEPASSE

# 4. Les autres variables alimentent les configuration builders d'Oasis_Web.
& C:\ServiceMonitor.exe w3svc
exit $LASTEXITCODE
