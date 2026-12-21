# Tests Pester 5 du module d'installation. Lancer depuis la racine du dépôt :
#   Invoke-Pester install/tests
# Seules les fonctions sans effet de bord sont testées ici ; le démarrage du
# conteneur et l'appel à l'API sont couverts par le scénario de bout en bout.

BeforeAll {
    Import-Module (Join-Path $PSScriptRoot '..\Oasis.Installation.psm1') -Force
}

Describe 'New-SecretAleatoire' {
    It 'tire 50 secrets distincts de 32 lettres ou chiffres' {
        $secrets = 1..50 | ForEach-Object { New-SecretAleatoire }
        $secrets | ForEach-Object { $_ | Should -MatchExactly '^[A-Za-z0-9]{32}$' }
        ($secrets | Sort-Object -Unique -CaseSensitive).Count | Should -Be 50
    }

    It 'respecte la longueur demandée' {
        (New-SecretAleatoire -Longueur 48).Length | Should -Be 48
    }
}

Describe 'New-EmpreinteMotDePasse' {
    BeforeAll {
        $clair = 'motdepasse-de-test'
        $empreinte = New-EmpreinteMotDePasse -MotDePasse (ConvertTo-SecureString $clair -AsPlainText -Force)
    }

    It 'a la forme attendue par MotDePasse.vb' {
        $empreinte | Should -MatchExactly '^PBKDF2\$200000\$[A-Za-z0-9+/=]{24}\$[A-Za-z0-9+/=]{44}$'
    }

    It 'se recalcule à partir de son sel' {
        $parties = $empreinte.Split('$')
        $sel = [Convert]::FromBase64String($parties[2])
        $kdf = New-Object Security.Cryptography.Rfc2898DeriveBytes($clair, $sel, 200000, [Security.Cryptography.HashAlgorithmName]::SHA256)
        try { [Convert]::ToBase64String($kdf.GetBytes(32)) | Should -BeExactly $parties[3] }
        finally { $kdf.Dispose() }
    }

    It 'refuse un mot de passe de moins de 8 caractères' {
        { New-EmpreinteMotDePasse -MotDePasse (ConvertTo-SecureString 'court' -AsPlainText -Force) } |
            Should -Throw -ExpectedMessage '*8 caract*'
    }
}

Describe 'Get-VarianteImage' {
    It 'associe <NumeroBuild> à <Variante>' -ForEach @(
        @{ NumeroBuild = 20348; Variante = 'ltsc2022' }
        @{ NumeroBuild = 26100; Variante = 'ltsc2025' }
    ) {
        Get-VarianteImage -NumeroBuild $NumeroBuild | Should -BeExactly $Variante
    }

    It 'refuse le build <NumeroBuild>' -ForEach @(
        @{ NumeroBuild = 17763 }
        @{ NumeroBuild = 22631 }
    ) {
        { Get-VarianteImage -NumeroBuild $NumeroBuild } | Should -Throw -ExpectedMessage '*Windows Server 2022 ou 2025*'
    }
}

Describe 'New-ChaineConnexion' {
    It 'suit le gabarit des contraintes globales' {
        $chaine = New-ChaineConnexion -Serveur oasis.exemple.fr -Compte oasis_client -MotDePasse abc
        $chaine | Should -BeExactly 'Data Source=oasis.exemple.fr;Initial Catalog=oasis;persist security info=True;user id=oasis_client;password=abc;encrypt=true;trustServerCertificate=false;MultipleActiveResultSets=True'
        $chaine | Should -BeLike '*trustServerCertificate=false*'
    }
}

Describe 'Get-PlagesPareFeu' {
    It 'ajoute le sous-réseau NAT aux postes autorisés' {
        $plages = Get-PlagesPareFeu -PostesAutorises @('192.168.1.0/24') -SousReseauNat '172.20.0.0/16'
        $plages | Should -Be @('192.168.1.0/24', '172.20.0.0/16')
    }

    It 'refuse <Libelle>' -ForEach @(
        @{ Libelle = 'une liste vide'; Postes = @() }
        @{ Libelle = 'Any'; Postes = @('Any') }
        @{ Libelle = '*'; Postes = @('*') }
        @{ Libelle = '0.0.0.0/0'; Postes = @('0.0.0.0/0') }
        @{ Libelle = 'une adresse mal formée'; Postes = @('300.1.1.1') }
        @{ Libelle = '0.0.0.0/1'; Postes = @('0.0.0.0/1') }
        @{ Libelle = '128.0.0.0/1'; Postes = @('128.0.0.0/1') }
        @{ Libelle = '0.0.0.0'; Postes = @('0.0.0.0') }
        @{ Libelle = '10.0.0.0/7'; Postes = @('10.0.0.0/7') }
    ) {
        { Get-PlagesPareFeu -PostesAutorises $Postes -SousReseauNat '172.20.0.0/16' } |
            Should -Throw -ExpectedMessage '*oasis_client*'
    }

    It 'accepte une plage en /8' {
        Get-PlagesPareFeu -PostesAutorises @('10.0.0.0/8') -SousReseauNat '172.20.0.0/16' |
            Should -Be @('10.0.0.0/8', '172.20.0.0/16')
    }
}

Describe 'Get-SousReseau' {
    It '<Adresse>/<Prefixe> donne <Attendu>' -ForEach @(
        @{ Adresse = '172.20.17.1'; Prefixe = 20; Attendu = '172.20.16.0/20' }
        @{ Adresse = '10.1.2.3'; Prefixe = 8; Attendu = '10.0.0.0/8' }
        @{ Adresse = '192.168.1.77'; Prefixe = 32; Attendu = '192.168.1.77/32' }
        @{ Adresse = '192.168.1.77'; Prefixe = 25; Attendu = '192.168.1.0/25' }
    ) {
        Get-SousReseau -Adresse $Adresse -Prefixe $Prefixe | Should -Be $Attendu
    }

    It 'refuse une adresse IPv6' {
        { Get-SousReseau -Adresse 'fe80::1' -Prefixe 16 } | Should -Throw
    }
}

Describe 'Test-NomCertificat' {
    It 'accepte le nom exact, sans tenir compte de la casse' {
        Test-NomCertificat -NomsDns @('autre.fr', 'Oasis.Exemple.FR') -Nom 'oasis.exemple.fr' | Should -BeTrue
    }

    It 'accepte un joker sur un seul niveau' {
        Test-NomCertificat -NomsDns @('*.exemple.fr') -Nom 'oasis.exemple.fr' | Should -BeTrue
    }

    It 'refuse un joker pour <Nom>' -ForEach @(
        @{ Nom = 'a.oasis.exemple.fr' }
        @{ Nom = 'exemple.fr' }
    ) {
        Test-NomCertificat -NomsDns @('*.exemple.fr') -Nom $Nom | Should -BeFalse
    }

    It 'refuse un autre nom' {
        Test-NomCertificat -NomsDns @('oasis.exemple.fr') -Nom 'autre.exemple.fr' | Should -BeFalse
        Test-NomCertificat -NomsDns @() -Nom 'oasis.exemple.fr' | Should -BeFalse
    }
}

Describe 'Installer-Oasis.ps1' {
    BeforeAll { $chemin = Join-Path $PSScriptRoot '..\Installer-Oasis.ps1' }

    It 'se lit sans erreur de syntaxe sous cette version de PowerShell' {
        $erreurs = $null
        [Management.Automation.Language.Parser]::ParseFile($chemin, [ref]$null, [ref]$erreurs) | Out-Null
        $erreurs | Should -BeNullOrEmpty
    }
}

Describe 'Mettre-A-Jour-Oasis.ps1' {
    BeforeAll { $chemin = Join-Path $PSScriptRoot '..\Mettre-A-Jour-Oasis.ps1' }

    It 'se lit sans erreur de syntaxe sous cette version de PowerShell' {
        $erreurs = $null
        [Management.Automation.Language.Parser]::ParseFile($chemin, [ref]$null, [ref]$erreurs) | Out-Null
        $erreurs | Should -BeNullOrEmpty
    }
}

Describe 'Get-InterfaceNatDocker' {
    It 'rend l''interface nat et n''attend pas quand elle existe' {
        Mock -ModuleName Oasis.Installation Get-NetIPAddress { [pscustomobject]@{ IPAddress = '172.20.16.1'; PrefixLength = 20 } }
        Mock -ModuleName Oasis.Installation Start-Sleep {}
        (Get-InterfaceNatDocker).IPAddress | Should -Be '172.20.16.1'
        Should -Invoke -ModuleName Oasis.Installation Start-Sleep -Times 0 -Exactly
    }

    It 'rend $null après les essais si l''interface n''apparaît pas' {
        Mock -ModuleName Oasis.Installation Get-NetIPAddress { $null }
        Mock -ModuleName Oasis.Installation Start-Sleep {}
        Get-InterfaceNatDocker -Essais 3 | Should -BeNullOrEmpty
        Should -Invoke -ModuleName Oasis.Installation Start-Sleep -Times 3 -Exactly
    }
}

Describe 'Wait-ApiOasis' {
    It 'est prêt dès le 401' {
        Mock -ModuleName Oasis.Installation Test-ApiOasis { 401 }
        (Wait-ApiOasis -ServeurOasis 'x' -DelaiSecondes 5).Pret | Should -BeTrue
    }

    It 'compte un autre code comme pas prêt, puis accepte le 401' {
        $script:appels = 0
        Mock -ModuleName Oasis.Installation Test-ApiOasis { $script:appels++; if ($script:appels -lt 3) { 500 } else { 401 } }
        Mock -ModuleName Oasis.Installation Start-Sleep {}
        (Wait-ApiOasis -ServeurOasis 'x' -DelaiSecondes 60).Pret | Should -BeTrue
    }

    It 'échoue au délai en gardant la dernière cause, exception comprise' {
        Mock -ModuleName Oasis.Installation Test-ApiOasis { throw 'connexion refusée' }
        $r = Wait-ApiOasis -ServeurOasis 'x' -DelaiSecondes 1 -PauseSecondes 1
        $r.Pret | Should -BeFalse
        $r.Dernier | Should -Match 'connexion refusée'
    }
}

Describe 'Fichier d''environnement' {
    It 'rend les valeurs intactes après un aller-retour' {
        $valeurs = @{
            OasisCryptoKey                           = 'a=b"c'
            'Oasis_WF.My.MySettings.oasisConnection' = 'Data Source=x;password=y'
        }
        $texte = ConvertTo-FichierEnvironnement -Valeurs $valeurs
        $relu = ConvertFrom-FichierEnvironnement -Texte $texte
        $relu.Count | Should -Be 2
        $relu['OasisCryptoKey'] | Should -BeExactly 'a=b"c'
        $relu['Oasis_WF.My.MySettings.oasisConnection'] | Should -BeExactly 'Data Source=x;password=y'
    }

    It 'écrit une ligne CLE=valeur par clé, clés triées' {
        $texte = ConvertTo-FichierEnvironnement -Valeurs @{ B = '2'; A = '1' }
        ($texte -split "`r?`n" | Where-Object { $_ }) | Should -Be @('A=1', 'B=2')
    }

    It 'refuse une valeur sur plusieurs lignes' {
        { ConvertTo-FichierEnvironnement -Valeurs @{ Cle = "a`nb" } } | Should -Throw -ExpectedMessage '*plusieurs lignes*'
    }

    It 'refuse le nom de variable <Cle>' -ForEach @(
        @{ Cle = 'Ma Cle' }
        @{ Cle = ' Cle' }
        @{ Cle = 'Cle ' }
        @{ Cle = "Ma`tCle" }
        @{ Cle = "Cle`n" }
    ) {
        { ConvertTo-FichierEnvironnement -Valeurs @{ $Cle = 'x' } } | Should -Throw -ExpectedMessage '*Nom de variable invalide*'
    }
}

Describe 'Set-ValeurScriptSql' {
    BeforeAll {
        $chemin = Join-Path $PSScriptRoot '..\00-base-et-logins.sql'
        $texte = (Get-Content -LiteralPath $chemin -TotalCount 30 -Encoding UTF8) -join "`r`n"
    }

    It 'remplace le littéral en doublant les apostrophes' {
        $resultat = Set-ValeurScriptSql -Texte $texte -Variable mdpWeb -Valeur "a'b"
        $resultat | Should -Match ([regex]::Escape("DECLARE @mdpWeb    NVARCHAR(128) = N'a''b';"))
        $resultat | Should -Match ([regex]::Escape("DECLARE @mdpClient NVARCHAR(128) = N'MOT_DE_PASSE_OASIS_CLIENT';"))
    }

    It 'garde les $ de la valeur tels quels' {
        Set-ValeurScriptSql -Texte $texte -Variable mdpClient -Valeur 'x$1$0' |
            Should -Match ([regex]::Escape("N'x`$1`$0';"))
    }

    It 'refuse une variable absente' {
        { Set-ValeurScriptSql -Texte $texte -Variable inconnue -Valeur 'x' } | Should -Throw -ExpectedMessage '*@inconnue*'
    }
}

Describe 'Get-SecretsInstallation' {
    BeforeAll {
        $chemin = Join-Path $TestDrive 'oasis-web.env'
        function Write-FichierSecrets([string[]]$Sauf = @()) {
            $valeurs = @{
                'Oasis_WF.My.MySettings.oasisConnection'       = New-ChaineConnexion -Serveur s -Compte oasis_web -MotDePasse 'Web123'
                'Oasis_WF.My.MySettings.oasisConnectionClient' = New-ChaineConnexion -Serveur s -Compte oasis_client -MotDePasse 'Client456'
                OasisCryptoKey                                 = 'cle=crypto"existante'
            }
            foreach ($cle in $Sauf) { $valeurs.Remove($cle) }
            [IO.File]::WriteAllText($chemin, (ConvertTo-FichierEnvironnement -Valeurs $valeurs))
        }
    }

    BeforeEach {
        Remove-Item -LiteralPath $chemin -ErrorAction SilentlyContinue
    }

    It 'reprend les secrets d''un fichier existant (base présente : <BaseExiste>)' -ForEach @(
        @{ BaseExiste = $true }
        @{ BaseExiste = $false }
    ) {
        Write-FichierSecrets
        $secrets = Get-SecretsInstallation -CheminEnv $chemin -BaseExiste $BaseExiste
        $secrets.MotDePasseWeb | Should -BeExactly 'Web123'
        $secrets.MotDePasseClient | Should -BeExactly 'Client456'
        $secrets.OasisCryptoKey | Should -BeExactly 'cle=crypto"existante'
        $secrets.Nouveaux | Should -BeFalse
    }

    It 'accepte une -CleCrypto identique à celle du fichier' {
        Write-FichierSecrets
        (Get-SecretsInstallation -CheminEnv $chemin -BaseExiste $true -CleCrypto 'cle=crypto"existante').OasisCryptoKey |
            Should -BeExactly 'cle=crypto"existante'
    }

    It 'refuse une -CleCrypto différente de celle du fichier' {
        Write-FichierSecrets
        { Get-SecretsInstallation -CheminEnv $chemin -BaseExiste $true -CleCrypto 'autre-cle' } |
            Should -Throw -ExpectedMessage 'La clé fournie diffère*oasis-web.env*fait foi*'
    }

    It 'refuse un fichier sans <Cle>' -ForEach @(
        @{ Cle = 'Oasis_WF.My.MySettings.oasisConnection'; Message = '*ne contient pas Oasis_WF.My.MySettings.oasisConnection. Restaurez oasis-web.env*' }
        @{ Cle = 'Oasis_WF.My.MySettings.oasisConnectionClient'; Message = '*ne contient pas Oasis_WF.My.MySettings.oasisConnectionClient. Restaurez oasis-web.env*' }
        @{ Cle = 'OasisCryptoKey'; Message = '*ne contient pas OasisCryptoKey. Restaurez oasis-web.env*' }
    ) {
        Write-FichierSecrets -Sauf $Cle
        { Get-SecretsInstallation -CheminEnv $chemin -BaseExiste $true } | Should -Throw -ExpectedMessage $Message
    }

    It 'tire de nouveaux secrets pour une première installation' {
        $secrets = Get-SecretsInstallation -CheminEnv $chemin -BaseExiste $false
        $secrets.MotDePasseWeb | Should -MatchExactly '^[A-Za-z0-9]{32}$'
        $secrets.MotDePasseClient | Should -MatchExactly '^[A-Za-z0-9]{32}$'
        $secrets.MotDePasseClient | Should -Not -Be $secrets.MotDePasseWeb
        $secrets.OasisCryptoKey | Should -Not -BeNullOrEmpty
        $secrets.Nouveaux | Should -BeTrue
    }

    It 'reprend telle quelle la clé de chiffrement fournie' {
        $secrets = Get-SecretsInstallation -CheminEnv $chemin -BaseExiste $false -CleCrypto 'cle-partagee=1'
        $secrets.OasisCryptoKey | Should -BeExactly 'cle-partagee=1'
        $secrets.Nouveaux | Should -BeTrue
    }

    It 'refuse une base existante sans fichier de secrets' {
        { Get-SecretsInstallation -CheminEnv $chemin -BaseExiste $true } | Should -Throw -ExpectedMessage '*oasis-web.env*'
    }
}

Describe 'Test-ApiOasis' {
    It 'refuse <Libelle> sans l''autre, avant tout appel réseau' -ForEach @(
        @{ Libelle = '-Identifiant'; Parametres = @{ Identifiant = 'prenom.nom' } }
        @{ Libelle = '-MotDePasse'; Parametres = @{ MotDePasse = (ConvertTo-SecureString 'motdepasse' -AsPlainText -Force) } }
    ) {
        { Test-ApiOasis -ServeurOasis 'serveur.invalid' @Parametres } |
            Should -Throw -ExpectedMessage '*-Identifiant et -MotDePasse ensemble*'
    }
}

Describe 'Test-WebConfigSansSecret' {
    BeforeAll {
        $chemin = Join-Path $TestDrive 'Web.config'
        $faux = 'Vrai-Mot-De-Passe-42'
        function Get-Chaine([string]$Nom, [string]$MotDePasse) {
            '<add name="Oasis_WF.My.MySettings.{0}" connectionString="Data Source=SQLSERVER_HOST;Initial Catalog=oasis;user id=x;password={1};encrypt=true" providerName="System.Data.SqlClient" />' -f $Nom, $MotDePasse
        }
        function Set-WebConfig([string[]]$Chaines, [string]$Cle = 'CHANGE_ME_32_RANDOM_CHARS_MINIMUM', [string]$GemBox = '') {
            $reglages = '<add key="OasisCryptoKey" value="{0}" /><add key="GemBoxLicense" value="{1}" />' -f $Cle, $GemBox
            Set-Content -Path $chemin -Value ('<?xml version="1.0"?><configuration><appSettings>{0}</appSettings><connectionStrings>{1}</connectionStrings></configuration>' -f $reglages, ($Chaines -join ''))
        }
        $web = Get-Chaine 'oasisConnection' 'DB_PASSWORD_WEB'
        $client = Get-Chaine 'oasisConnectionClient' 'DB_PASSWORD_CLIENT'
    }

    It 'accepte les valeurs de remplacement' {
        Set-WebConfig $web, $client
        { Test-WebConfigSansSecret -Chemin $chemin } | Should -Not -Throw
    }

    It 'refuse un vrai mot de passe dans <Nom>' -TestCases @(
        @{ Nom = 'oasisConnection' }
        @{ Nom = 'oasisConnectionClient' }
    ) {
        $chaines = if ($Nom -eq 'oasisConnection') { (Get-Chaine $Nom $faux), $client } else { $web, (Get-Chaine $Nom $faux) }
        Set-WebConfig $chaines
        { Test-WebConfigSansSecret -Chemin $chemin } | Should -Throw -ExpectedMessage "*mot de passe de Oasis_WF.My.MySettings.$Nom*"
    }

    It 'ne cite jamais le mot de passe trouvé' {
        Set-WebConfig (Get-Chaine 'oasisConnection' $faux), $client
        $message = try { Test-WebConfigSansSecret -Chemin $chemin; '' } catch { $_.Exception.Message }
        $message | Should -Not -BeNullOrEmpty
        $message | Should -Not -BeLike "*$faux*"
    }

    It 'refuse une chaîne de connexion manquante' {
        Set-WebConfig $web
        { Test-WebConfigSansSecret -Chemin $chemin } | Should -Throw -ExpectedMessage '*1 chaînes de connexion, 2 attendues*'
    }

    It 'refuse une troisième chaîne de connexion' {
        Set-WebConfig $web, $client, (Get-Chaine 'autre' 'DB_PASSWORD_WEB')
        { Test-WebConfigSansSecret -Chemin $chemin } | Should -Throw -ExpectedMessage '*3 chaînes de connexion, 2 attendues*'
    }
    It 'refuse une vraie <Nom> sans la citer' -TestCases @(
        @{ Nom = 'OasisCryptoKey'; Cle = 'Vraie-Cle-Crypto-0123456789abcdef'; GemBox = '' }
        @{ Nom = 'GemBoxLicense'; Cle = 'CHANGE_ME_32_RANDOM_CHARS_MINIMUM'; GemBox = 'Vraie-Licence-GemBox' }
    ) {
        Set-WebConfig $web, $client -Cle $Cle -GemBox $GemBox
        $message = try { Test-WebConfigSansSecret -Chemin $chemin; '' } catch { $_.Exception.Message }
        $message | Should -BeLike "*$Nom*"
        $message | Should -Not -BeLike '*Vraie-*'
    }

    It 'refuse un Web.config sans OasisCryptoKey' {
        Set-Content -Path $chemin -Value ('<?xml version="1.0"?><configuration><connectionStrings>{0}</connectionStrings></configuration>' -f ($web + $client))
        { Test-WebConfigSansSecret -Chemin $chemin } | Should -Throw -ExpectedMessage '*OasisCryptoKey absent*'
    }
}

Describe 'Test-EntreeHosts' {
    BeforeAll {
        $hosts = "# Copyright (c) Microsoft Corp.`r`n#`t127.0.0.1`toasis.exemple.fr`r`n10.0.0.5`tautre.exemple.fr  oasis.exemple.fr # commentaire`r`n"
    }

    It 'trouve un nom parmi plusieurs sur une ligne, sans tenir compte de la casse' {
        Test-EntreeHosts -Texte $hosts -Nom 'OASIS.exemple.fr' | Should -BeTrue
    }

    It 'ignore une ligne commentée' {
        Test-EntreeHosts -Texte "#`t127.0.0.1`toasis.exemple.fr" -Nom 'oasis.exemple.fr' | Should -BeFalse
    }

    It 'ne prend ni un nom plus long ni une adresse pour le nom' {
        Test-EntreeHosts -Texte "127.0.0.1 oasis.exemple.fr.local" -Nom 'oasis.exemple.fr' | Should -BeFalse
        Test-EntreeHosts -Texte "oasis.exemple.fr" -Nom 'oasis.exemple.fr' | Should -BeFalse
    }

    It 'accepte un fichier vide' {
        Test-EntreeHosts -Texte '' -Nom 'oasis.exemple.fr' | Should -BeFalse
    }
}
