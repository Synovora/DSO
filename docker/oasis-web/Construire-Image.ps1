<#
.SYNOPSIS
    Publie Oasis_Web en Release puis construit l'image Windows du conteneur.
.DESCRIPTION
    À lancer depuis Windows, msbuild et docker sur le PATH, les paquets NuGet déjà restaurés
    (nuget restore Oasis_WF.sln). La variante doit correspondre au système de l'hôte Docker.
.EXAMPLE
    .\docker\oasis-web\Construire-Image.ps1 -Variante ltsc2022 -Etiquette ghcr.io/synovora/oasis-web:dev-abc1234-ltsc2022
#>
param(
    [Parameter(Mandatory)][ValidateSet('ltsc2022', 'ltsc2025')][string]$Variante,
    [Parameter(Mandatory)][string]$Etiquette
)
$ErrorActionPreference = 'Stop'

foreach ($outil in 'msbuild', 'docker') {
    if (-not (Get-Command $outil -ErrorAction SilentlyContinue)) { throw "$outil est introuvable sur le PATH." }
}

$racine = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$contexte = Join-Path ([IO.Path]::GetTempPath()) ('oasis-web-' + [guid]::NewGuid().ToString('N'))
$publication = Join-Path $contexte 'publication'
New-Item -ItemType Directory -Path $publication | Out-Null
try {
    & msbuild (Join-Path $racine 'Oasis_Web\Oasis_Web.vbproj') /p:Configuration=Release /p:DeployOnBuild=true `
        /p:WebPublishMethod=FileSystem "/p:PublishUrl=$publication" /p:DeleteExistingFiles=true /nologo /v:minimal
    if ($LASTEXITCODE -ne 0) { throw "La publication d'Oasis_Web a échoué (msbuild, code $LASTEXITCODE)." }

    # L'image est publique : le Web.config publié ne doit porter que les valeurs de remplacement.
    $webConfig = Join-Path $publication 'Web.config'
    if (-not (Test-Path $webConfig)) { throw "Web.config absent de la publication ($publication)." }
    $attendus = @{
        'Oasis_WF.My.MySettings.oasisConnection'       = 'DB_PASSWORD_WEB'
        'Oasis_WF.My.MySettings.oasisConnectionClient' = 'DB_PASSWORD_CLIENT'
    }
    $chaines = @(([xml](Get-Content -Raw -Path $webConfig)).configuration.connectionStrings.add)
    if ($chaines.Count -ne $attendus.Count) { throw "Web.config publié : $($chaines.Count) chaînes de connexion, $($attendus.Count) attendues." }
    foreach ($chaine in $chaines) {
        if (-not $attendus.ContainsKey($chaine.name)) { throw "Web.config publié : chaîne de connexion inattendue $($chaine.name)." }
        $c = New-Object Data.SqlClient.SqlConnectionStringBuilder $chaine.connectionString
        # Les valeurs trouvées ne sont jamais affichées : ce pourraient être de vrais secrets.
        if ($c.DataSource -cne 'SQLSERVER_HOST') { throw "Web.config publié : $($chaine.name) ne pointe pas sur SQLSERVER_HOST." }
        if ($c.Password -cne $attendus[$chaine.name]) { throw "Web.config publié : le mot de passe de $($chaine.name) n'est pas $($attendus[$chaine.name])." }
    }

    Copy-Item (Join-Path $PSScriptRoot 'Dockerfile'), (Join-Path $PSScriptRoot 'Demarrer.ps1') -Destination $contexte
    & docker build --build-arg "VARIANTE=$Variante" -t $Etiquette $contexte
    if ($LASTEXITCODE -ne 0) { throw "docker build a échoué (code $LASTEXITCODE)." }
}
finally {
    Remove-Item -Recurse -Force -Path $contexte -ErrorAction SilentlyContinue
}
