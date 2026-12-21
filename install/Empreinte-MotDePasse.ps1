# Calcule l'empreinte d'un mot de passe Oasis au format attendu par
# Oasis_Common/Module/MotDePasse.vb : PBKDF2$200000$<sel base64>$<empreinte base64>
# (PBKDF2-SHA256, 200 000 tours, sel aléatoire de 16 octets, empreinte de 32 octets).
# Le mot de passe est saisi masqué et n'est écrit nulle part.
param([string]$MotDePasse)

Import-Module (Join-Path $PSScriptRoot 'Oasis.Installation.psm1') -Force

if ($MotDePasse) { $s = ConvertTo-SecureString $MotDePasse -AsPlainText -Force }
else { $s = Read-Host "Nouveau mot de passe Oasis" -AsSecureString }
New-EmpreinteMotDePasse -MotDePasse $s
