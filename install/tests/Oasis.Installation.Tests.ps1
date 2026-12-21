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
    ) {
        { Get-PlagesPareFeu -PostesAutorises $Postes -SousReseauNat '172.20.0.0/16' } |
            Should -Throw -ExpectedMessage '*oasis_client*'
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
        { ConvertTo-FichierEnvironnement -Valeurs @{ Cle = "a`nb" } } | Should -Throw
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
        { Set-ValeurScriptSql -Texte $texte -Variable inconnue -Valeur 'x' } | Should -Throw
    }
}

Describe 'Get-SecretsInstallation' {
    BeforeAll {
        $chemin = Join-Path $TestDrive 'oasis-web.env'
    }

    BeforeEach {
        Remove-Item -LiteralPath $chemin -ErrorAction SilentlyContinue
    }

    It 'reprend les secrets d''un fichier existant' {
        $texte = ConvertTo-FichierEnvironnement -Valeurs @{
            'Oasis_WF.My.MySettings.oasisConnection'       = New-ChaineConnexion -Serveur s -Compte oasis_web -MotDePasse 'Web123'
            'Oasis_WF.My.MySettings.oasisConnectionClient' = New-ChaineConnexion -Serveur s -Compte oasis_client -MotDePasse 'Client456'
            OasisCryptoKey                                 = 'cle=crypto"existante'
        }
        [IO.File]::WriteAllText($chemin, $texte)

        $secrets = Get-SecretsInstallation -CheminEnv $chemin -BaseExiste $true
        $secrets.MotDePasseWeb | Should -BeExactly 'Web123'
        $secrets.MotDePasseClient | Should -BeExactly 'Client456'
        $secrets.OasisCryptoKey | Should -BeExactly 'cle=crypto"existante'
        $secrets.Nouveaux | Should -BeFalse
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
