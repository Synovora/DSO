<#
.SYNOPSIS
    Turns an SSMS "Generate Scripts" schema export into install/01-schema.sql.

.DESCRIPTION
    Run it every time 01-schema.sql is regenerated (see install/README.md).
    It changes only what makes the raw export unfit for a clean install:

      - CREATE SCHEMA [oasis] becomes conditional (00-base-et-logins.sql has
        already created it); the unused [m2ss] schema is dropped;
      - three-part names [oasis].[oasis].x become oasis.x, so the views also
        work in a database with another name (integration tests);
      - the view v_user_full is dropped: U.*, S.*, A.* returns the column
        "telephone" twice, SQL Server can no longer refresh it, and no code
        uses it;
      - "Script Date" stamps, MS_SSMA_SOURCE and view-designer properties are
        removed (noise in diffs); MS_Description comments are kept.

    The script stops if the export contains anything that must never reach
    the repository: logins, users, roles, permissions or data (INSERT).

.EXAMPLE
    .\Nettoyer-Export-Schema.ps1 -Source ..\..\DSO_deploiement\schema-export.sql
#>
param(
    [Parameter(Mandatory = $true)] [string] $Source,
    [string] $Destination = (Join-Path $PSScriptRoot '01-schema.sql')
)

$ErrorActionPreference = 'Stop'
$Source = (Resolve-Path -LiteralPath $Source).ProviderPath

# SSMS saves as UTF-16 ("Unicode") or UTF-8; let .NET detect the BOM.
$reader = New-Object System.IO.StreamReader($Source, [System.Text.Encoding]::UTF8, $true)
try { $texte = $reader.ReadToEnd() } finally { $reader.Close() }
$texte = $texte -replace "`r?`n", "`r`n"

# Split into GO batches.
$lots = @([regex]::Split($texte, '(?im)^\s*GO\s*$\r?\n?') | Where-Object { $_.Trim() -ne '' })

$interdits = '(?i)\b(CREATE\s+LOGIN|CREATE\s+USER|CREATE\s+ROLE|ALTER\s+ROLE|sp_addrolemember|GRANT\s|DENY\s|REVOKE\s|INSERT\s+(INTO\s+)?\[)'
$garder = New-Object System.Collections.Generic.List[string]
$retires = @{}

function Add-Retrait([string] $raison) {
    if ($retires.ContainsKey($raison)) { $retires[$raison]++ } else { $retires[$raison] = 1 }
}

for ($i = 0; $i -lt $lots.Count; $i++) {
    $lot = $lots[$i]

    if ($lot -match $interdits) {
        $message = "Export refused: batch {0} contains '{1}'. Regenerate the export " +
                   "with 'Schema only', without users, roles or permissions."
        throw ($message -f ($i + 1), $Matches[0].Trim())
    }

    if ($lot -match '(?im)^\s*CREATE\s+SCHEMA\s+\[m2ss\]') { Add-Retrait 'schema m2ss'; continue }
    if ($lot -match '(?is)CREATE\s+VIEW\s+\[oasis\]\.\[v_user_full\]') {
        Add-Retrait 'view v_user_full'
        # SET ANSI_NULLS / QUOTED_IDENTIFIER batches just before it are harmless; keep them.
        continue
    }
    if ($lot -match "(?i)sp_addextendedproperty\s+@name=N'(MS_SSMA_SOURCE|MS_DiagramPane\d*|MS_DiagramPaneCount)'") {
        Add-Retrait ("property " + $Matches[1]); continue
    }

    if ($lot -match '(?im)^\s*CREATE\s+SCHEMA\s+\[oasis\]\s*$') {
        $lot = "IF SCHEMA_ID(N'oasis') IS NULL EXEC (N'CREATE SCHEMA [oasis] AUTHORIZATION dbo');`r`n"
    }

    $lot = $lot -replace '(?i)\[?oasis\]?\.\[?oasis\]?\.', 'oasis.'
    $lot = $lot -replace '(?m)(/\*{6} Object:.*?)\s+Script Date: [^*]*(\*{6}/)', '$1 $2'

    $garder.Add($lot.TrimEnd() + "`r`nGO`r`n")
}

$entete = @"
-- 01 - Database schema (tables, views, procedures, defaults, foreign keys).
--
-- Run on the oasis database, after 00-base-et-logins.sql.
-- Generated from an SSMS "Schema only" export, then cleaned by
-- install/Nettoyer-Export-Schema.ps1. Do not edit by hand: regenerate it
-- (install/README.md, section "Regenerer 01-schema.sql").

"@

$resultat = $entete + ($garder -join '')
[System.IO.File]::WriteAllText($Destination, $resultat, (New-Object System.Text.UTF8Encoding($true)))

"Written: $Destination ($($garder.Count) batches)"
foreach ($k in ($retires.Keys | Sort-Object)) { "  removed: {0} x{1}" -f $k, $retires[$k] }
$restants = [regex]::Matches($resultat, '(?i)oasis\]?\.\[?oasis').Count
if ($restants -gt 0) { Write-Warning "$restants three-part name(s) left: check by hand." }
