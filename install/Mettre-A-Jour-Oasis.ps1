<#
.SYNOPSIS
    Met à jour le conteneur oasis-web vers une nouvelle image, avec retour arrière automatique.

.DESCRIPTION
    A lancer en administrateur sur le serveur installé par Installer-Oasis.ps1. L'image est téléchargée,
    si elle n'est pas déjà sur le serveur, avant toute modification. Si le nouveau conteneur ne répond pas 401 sur /api/login en 120 secondes, son
    journal est enregistré dans C:\ProgramData\Oasis\echec-<date>.log et l'image précédente est relancée.

    Codes de sortie : 0 la nouvelle version répond, 1 retour arrière réussi, 2 le retour arrière
    a échoué aussi, 3 échec avant toute modification (arguments, conteneur absent, téléchargement).

.EXAMPLE
    .\install\Mettre-A-Jour-Oasis.ps1 -Version 1.5.0
#>
param(
    [string]$Version,
    [string]$Image
)

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'Oasis.Installation.psm1') -Force

$dossierHote = 'C:\ProgramData\Oasis'
$cheminEnv = Join-Path $dossierHote 'oasis-web.env'

# Lance un programme externe et rend sa sortie ; lève une exception s'il échoue.
function Invoke-Externe {
    param([Parameter(Mandatory)][string]$Programme, [string[]]$Arguments = @())
    $ErrorActionPreference = 'Continue'
    $sortie = @(& $Programme @Arguments 2>&1 | ForEach-Object { "$_" })
    if ($LASTEXITCODE -ne 0) { throw "$Programme a échoué (code $LASTEXITCODE) : $($sortie -join [Environment]::NewLine)" }
    $sortie
}

# Relance l'image donnée et attend le 401 ; rend $true s'il vient.
function Start-EtAttendre([string]$ImageCible) {
    Stop-ConteneurOasis
    Start-ConteneurOasis -Image $ImageCible -ServeurOasis $serveur -AdresseHote $adresseHote -CheminEnv $cheminEnv
    (Wait-ApiOasis -ServeurOasis $serveur -DelaiSecondes 120).Pret
}

try {
    if ([bool]$Version -eq [bool]$Image) { throw "Indiquez exactement un des deux : -Version ou -Image." }
    if (-not $Image) {
        $variante = Get-VarianteImage -NumeroBuild ([Environment]::OSVersion.Version.Build)
        $Image = "ghcr.io/synovora/oasis-web:$Version-$variante"
    }
    if (-not (Test-Path -LiteralPath $cheminEnv)) { throw "$cheminEnv est introuvable. Lancez d'abord Installer-Oasis.ps1." }
    $serveur = (ConvertFrom-FichierEnvironnement -Texte ([IO.File]::ReadAllText($cheminEnv)))['ServeurOasis']
    if (-not $serveur) { throw "$cheminEnv ne contient pas ServeurOasis." }

    $ErrorActionPreference = 'Continue'
    $imageAvant = @(& docker inspect oasis-web --format '{{.Config.Image}}' 2>$null)
    $codeInspect = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    if ($codeInspect -ne 0 -or -not $imageAvant[0]) { throw "Le conteneur oasis-web n'existe pas. Lancez d'abord Installer-Oasis.ps1." }
    $imageAvant = $imageAvant[0]

    $nat = Get-InterfaceNatDocker
    if (-not $nat) { throw "Interface « vEthernet (nat) » introuvable : le réseau nat de Docker n'est pas créé." }
    $adresseHote = $nat.IPAddress

    Write-Host "Image actuelle : $imageAvant"
    # Comme l'installeur : une image déjà présente n'est pas retéléchargée (une image construite
    # sur place n'existe dans aucun registre, docker pull échouerait).
    if (Invoke-Externe docker @('images', '-q', $Image)) {
        Write-Host "$Image est déjà présente sur ce serveur."
    }
    else {
        Write-Host "Téléchargement de $Image (l'ancienne version reste en service)."
        Invoke-Externe docker @('pull', $Image) | Out-Null
    }
}
catch {
    Write-Host "Mise à jour impossible, rien n'a été modifié : $($_.Exception.Message)" -ForegroundColor Red
    exit 3
}

$cause = ''
try {
    Write-Host "Démarrage de $Image."
    if (Start-EtAttendre $Image) {
        Write-Host "Oasis répond sur https://$serveur avec $Image." -ForegroundColor Green
        exit 0
    }
    $cause = "pas de réponse 401 en 120 secondes"
}
catch { $cause = $_.Exception.Message }

Write-Host "La nouvelle version ne fonctionne pas : $cause" -ForegroundColor Red
try {
    $journal = Join-Path $dossierHote ('echec-{0}.log' -f (Get-Date -Format 'yyyyMMdd-HHmmss'))
    $ErrorActionPreference = 'Continue'
    # Le dossier est réservé aux administrateurs par l'installeur : on ne le crée pas avec des droits plus larges.
    & docker logs oasis-web 2>&1 | ForEach-Object { "$_" } | Out-File -LiteralPath $journal -Encoding UTF8
    $ErrorActionPreference = 'Stop'
    Write-Host "Journal du conteneur : $journal"
}
catch { Write-Host "Journal du conteneur non enregistré : $($_.Exception.Message)" -ForegroundColor Yellow }
$ErrorActionPreference = 'Stop'

try {
    Write-Host "Retour arrière vers $imageAvant."
    if (Start-EtAttendre $imageAvant) {
        Write-Host "Retour arrière réussi : $imageAvant répond de nouveau." -ForegroundColor Yellow
        exit 1
    }
    Write-Host "Retour arrière échoué : $imageAvant ne répond pas 401 en 120 secondes. Voir : docker logs oasis-web" -ForegroundColor Red
}
catch { Write-Host "Retour arrière échoué : $($_.Exception.Message)" -ForegroundColor Red }
exit 2
