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
    # Sans DeployDefaultTarget=WebPublish et sans profil, DeployOnBuild fabrique un paquet Web Deploy
    # (obj\Release\Package\Oasis_Web.zip) et ignore PublishUrl. Les chaînes de connexion restent telles
    # quelles (pas de jetons Web Deploy) : les configuration builders les remplacent au démarrage.
    & msbuild (Join-Path $racine 'Oasis_Web\Oasis_Web.vbproj') /p:Configuration=Release /p:DeployOnBuild=true `
        /p:DeployDefaultTarget=WebPublish /p:WebPublishMethod=FileSystem "/p:PublishUrl=$publication" /p:DeleteExistingFiles=true `
        /p:AutoParameterizationWebConfigConnectionStrings=false /nologo /v:minimal
    if ($LASTEXITCODE -ne 0) { throw "La publication d'Oasis_Web a échoué (msbuild, code $LASTEXITCODE)." }

    # L'image est publique : le Web.config publié ne doit porter que les valeurs de remplacement.
    Import-Module (Join-Path $racine 'install\Oasis.Installation.psm1') -Force
    Test-WebConfigSansSecret -Chemin (Join-Path $publication 'Web.config')

    Copy-Item (Join-Path $PSScriptRoot 'Dockerfile'), (Join-Path $PSScriptRoot 'Demarrer.ps1') -Destination $contexte
    & docker build --build-arg "VARIANTE=$Variante" -t $Etiquette $contexte
    if ($LASTEXITCODE -ne 0) { throw "docker build a échoué (code $LASTEXITCODE)." }
}
finally {
    Remove-Item -Recurse -Force -Path $contexte -ErrorAction SilentlyContinue
}
