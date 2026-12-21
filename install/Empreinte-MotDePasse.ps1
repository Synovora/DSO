# Calcule l'empreinte d'un mot de passe Oasis au format attendu par
# Oasis_Common/Module/MotDePasse.vb : PBKDF2$200000$<sel base64>$<empreinte base64>
# (PBKDF2-SHA256, 200 000 tours, sel aléatoire de 16 octets, empreinte de 32 octets).
# Le mot de passe est saisi masqué et n'est écrit nulle part.
param([string]$MotDePasse)

if (-not $MotDePasse) {
    $s = Read-Host "Nouveau mot de passe Oasis" -AsSecureString
    $b = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($s)
    try { $MotDePasse = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($b) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($b) }
}
if ($MotDePasse.Length -lt 8) { throw "Choisissez au moins 8 caracteres." }

$sel = New-Object byte[] 16
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($sel)
$kdf = New-Object Security.Cryptography.Rfc2898DeriveBytes($MotDePasse, $sel, 200000, [Security.Cryptography.HashAlgorithmName]::SHA256)
$empreinte = 'PBKDF2$200000$' + [Convert]::ToBase64String($sel) + '$' + [Convert]::ToBase64String($kdf.GetBytes(32))
$kdf.Dispose()
$empreinte
