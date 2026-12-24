Imports System.Reflection
Imports System.Xml.Linq
Imports Telerik.WinControls.UI

''' <summary>
''' Nom et mode d'emploi d'un écran, lus dans Aide\Aide.xml : c'est ce fichier qu'il
''' faut compléter, sans toucher au code. Le titre sert aussi aux messages d'erreur, à
''' l'indicateur d'attente et aux fenêtres qui n'en ont pas.
''' </summary>
Public NotInheritable Class AideEcran

    Public ReadOnly Property Titre As String
    Public ReadOnly Property But As String
    Public ReadOnly Property Etapes As IReadOnlyList(Of String)
    Public ReadOnly Property Astuces As IReadOnlyList(Of String)

    Private Shared ReadOnly _ecrans As Lazy(Of Dictionary(Of String, AideEcran)) =
        New Lazy(Of Dictionary(Of String, AideEcran))(AddressOf Lire)

    Private Sub New(titre As String, but As String, etapes As IEnumerable(Of String), astuces As IEnumerable(Of String))
        Me.Titre = titre
        Me.But = but
        Me.Etapes = etapes.ToList()
        Me.Astuces = astuces.ToList()
    End Sub

    ''' <summary>Jamais Nothing : un écran absent du fichier reçoit une aide générale.</summary>
    Public Shared Function Pour(ecran As Type) As AideEcran
        Dim aide As AideEcran = Nothing
        If _ecrans.Value.TryGetValue(ecran.Name, aide) Then Return aide
        Return New AideEcran("Oasis", "", {}, {})
    End Function

    ''' <summary>Empêche un retour à la ligne entre un guillemet, « : », « ? »… et le mot qu'il accompagne.</summary>
    Public Shared Function Insecable(texte As String) As String
        Return System.Text.RegularExpressions.Regex.Replace(If(texte, ""), "(?<=«) | (?=[»:;?!])", ChrW(160))
    End Function

    Private Shared Function Lire() As Dictionary(Of String, AideEcran)
        Dim assemblage = Assembly.GetExecutingAssembly()
        Dim nom = assemblage.GetManifestResourceNames().First(Function(n) n.EndsWith("Aide.xml", StringComparison.Ordinal))
        Using flux = assemblage.GetManifestResourceStream(nom)
            Return XDocument.Load(flux).Root.Elements("ecran").ToDictionary(
                Function(x) x.Attribute("nom").Value,
                Function(x) New AideEcran(x.Attribute("titre").Value,
                                          If(x.Element("but") Is Nothing, "", Nettoyer(x.Element("but").Value)),
                                          x.Elements("etape").Select(Function(v) Nettoyer(v.Value)),
                                          x.Elements("astuce").Select(Function(v) Nettoyer(v.Value))))
        End Using
    End Function

    ''' <summary>Les retours à la ligne du fichier ne sont que de la mise en page.</summary>
    Private Shared Function Nettoyer(texte As String) As String
        Return String.Join(" ", texte.Split({" "c, vbCr(0), vbLf(0), vbTab(0)}, StringSplitOptions.RemoveEmptyEntries))
    End Function

End Class

''' <summary>
''' Fenêtre d'aide, ouverte par F1 ou par le « ? » de la barre de titre. Elle n'est pas
''' modale : on la garde ouverte à côté de l'écran pendant qu'on suit les étapes.
''' </summary>
Friend NotInheritable Class FenetreAide
    Inherits Form

    Private Const LargeurFenetre As Integer = 440
    Private Const Marge As Integer = 24

    Private Shared _ouverte As FenetreAide

    Private ReadOnly _echelle As Single
    Private ReadOnly _policeTitre As New Font("Segoe UI Semibold", 14.0F)
    Private ReadOnly _policeSection As New Font("Segoe UI Semibold", 9.75F)
    Private ReadOnly _policeTexte As New Font("Segoe UI", 9.75F)
    Private ReadOnly _contenu As Panel
    Private _bas As Integer

    ''' <summary>Ouvre l'aide de cet écran, ou la referme si elle est déjà affichée.</summary>
    Public Shared Sub Basculer(ecran As Form)
        If _ouverte IsNot Nothing Then
            Dim memeEcran = _ouverte.Owner Is ecran
            _ouverte.Close()
            If memeEcran Then Return
        End If
        _ouverte = New FenetreAide(ecran)
        _ouverte.Show(ecran)
    End Sub

    Public Sub New(ecran As Form)
        Using g = Graphics.FromHwnd(IntPtr.Zero)
            _echelle = g.DpiX / 96.0F
        End Using
        Dim aide = AideEcran.Pour(ecran.GetType())

        Text = "Aide"
        BackColor = Palette.Surface
        ForeColor = Palette.Texte
        Font = _policeTexte
        FormBorderStyle = FormBorderStyle.SizableToolWindow
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        KeyPreview = True

        _contenu = New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True}
        Controls.Add(_contenu)
        _bas = E(20)

        Ajouter(aide.Titre, _policeTitre, Palette.AccentTexte)
        If aide.But <> "" Then Ajouter(aide.But, _policeTexte, Palette.Texte, avant:=6)

        If aide.Etapes.Count > 0 Then
            Ajouter("Comment faire", _policeSection, Palette.Texte, avant:=18)
            For i = 0 To aide.Etapes.Count - 1
                AjouterPuce((i + 1) & ".", aide.Etapes(i))
            Next
        End If
        If aide.Astuces.Count > 0 Then
            Ajouter("Bon à savoir", _policeSection, Palette.Texte, avant:=18)
            For Each astuce In aide.Astuces
                AjouterPuce("•", astuce)
            Next
        End If

        Dim boutons = BoutonsExpliques(ecran)
        If boutons.Count > 0 Then
            Ajouter("Boutons de cet écran", _policeSection, Palette.Texte, avant:=18)
            For Each bouton In boutons
                AjouterPuce("•", bouton)
            Next
        End If

        Ajouter("Clavier", _policeSection, Palette.Texte, avant:=18)
        AjouterPuce("•", "F1 : ouvrir ou fermer cette aide")
        AjouterPuce("•", "Tab : passer au champ suivant")
        _contenu.Controls.Add(New Label With {.Top = _bas, .Height = E(20), .Width = 1})
        _bas += E(20)

        ' À droite de l'écran expliqué, sans dépasser le moniteur
        Dim moniteur = Screen.FromControl(ecran).WorkingArea
        ClientSize = New Size(E(LargeurFenetre), Math.Min(_bas, moniteur.Height * 3 \ 4))
        Location = New Point(Math.Max(moniteur.Left, Math.Min(ecran.Right - Width - E(16), moniteur.Right - Width)),
                             Math.Max(moniteur.Top, Math.Min(ecran.Top + E(48), moniteur.Bottom - Height)))
    End Sub

    Private Function E(valeur As Integer) As Integer
        Return CInt(valeur * _echelle)
    End Function

    Private Sub Ajouter(texte As String, police As Font, couleur As Color, Optional avant As Integer = 0, Optional retrait As Integer = 0)
        _bas += E(avant)
        Dim largeur = E(LargeurFenetre - 2 * Marge - retrait) - SystemInformation.VerticalScrollBarWidth
        Dim libelle As New Label With {
            .Text = AideEcran.Insecable(texte), .Font = police, .ForeColor = couleur, .UseMnemonic = False,
            .Left = E(Marge + retrait), .Top = _bas, .MaximumSize = New Size(largeur, 0)
        }
        libelle.Size = libelle.GetPreferredSize(New Size(largeur, 0))
        _contenu.Controls.Add(libelle)
        _bas = libelle.Bottom
    End Sub

    Private Sub AjouterPuce(puce As String, texte As String)
        _bas += E(5)
        _contenu.Controls.Add(New Label With {
            .Text = puce, .Font = _policeTexte, .ForeColor = Palette.AccentTexte, .AutoSize = True, .Left = E(Marge), .Top = _bas
        })
        Ajouter(texte, _policeTexte, Palette.Texte, retrait:=22)
    End Sub

    ''' <summary>
    ''' Les infobulles déjà écrites dans l'écran, pour ses boutons visibles : l'aide de
    ''' chaque écran reste ainsi à jour d'elle-même.
    ''' </summary>
    Private Shared Function BoutonsExpliques(ecran As Form) As List(Of String)
        Dim infobulles = ChampsInfobulles(ecran)
        Dim resultat As New List(Of String)
        If infobulles.Count = 0 Then Return resultat
        For Each controle In Descendants(ecran)
            If Not controle.Visible OrElse Not (TypeOf controle Is ButtonBase OrElse TypeOf controle Is RadButtonBase) Then Continue For
            Dim explication = infobulles.Select(Function(i) i.GetToolTip(controle)).FirstOrDefault(Function(t) t <> "")
            Dim libelle = controle.Text.Replace("&", "").Trim()
            If explication = "" OrElse String.Equals(explication, libelle, StringComparison.CurrentCultureIgnoreCase) Then Continue For
            ' Un bouton sans mot (icône, « + », « > ») n'est reconnaissable que par son explication
            Dim ligne = If(libelle.Count(AddressOf Char.IsLetter) < 3, explication, "« " & libelle & " » : " & explication)
            If Not resultat.Contains(ligne) Then resultat.Add(ligne)
        Next
        Return resultat
    End Function

    Private Shared Function ChampsInfobulles(ecran As Form) As List(Of ToolTip)
        Return ecran.GetType().GetFields(BindingFlags.Instance Or BindingFlags.NonPublic Or BindingFlags.Public).
            Where(Function(c) c.FieldType Is GetType(ToolTip)).
            Select(Function(c) TryCast(c.GetValue(ecran), ToolTip)).
            Where(Function(i) i IsNot Nothing).ToList()
    End Function

    Private Shared Iterator Function Descendants(parent As Control) As IEnumerable(Of Control)
        For Each enfant As Control In parent.Controls
            Yield enfant
            For Each petitEnfant In Descendants(enfant)
                Yield petitEnfant
            Next
        Next
    End Function

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.F1 OrElse keyData = Keys.Escape Then
            Close()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If _ouverte Is Me Then _ouverte = Nothing
        MyBase.OnFormClosed(e)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If _ouverte Is Me Then _ouverte = Nothing
        MyBase.Dispose(disposing)
        If disposing Then
            For Each police In {_policeTitre, _policeSection, _policeTexte}
                police.Dispose()
            Next
        End If
    End Sub

End Class
