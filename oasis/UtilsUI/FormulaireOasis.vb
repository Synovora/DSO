Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions
Imports Telerik.WinControls.UI

''' <summary>
''' Base de tous les formulaires d'Oasis : charge le thème et applique l'apparence
''' commune (voir ThemeOasis), signale les attentes (voir Attente) et donne accès à
''' l'aide de l'écran par F1 ou par le « ? » de la barre de titre (voir AideEcran).
''' Un nouvel écran hérite de cette classe, pas de RadForm, et a son entrée dans Aide.xml.
''' </summary>
Public Class FormulaireOasis
    Inherits RadForm

    Private _ouverture As IDisposable
    Private _voilee As Boolean
    Private _misEnForme As Boolean

    Public Sub New()
        If Not EnConception Then ThemeOasis.Initialiser()
    End Sub

    ''' <summary>
    ''' L'apparence est posée juste avant la création de la fenêtre : une fois les contrôles créés,
    ''' chaque déplacement repasse par Windows et l'ouverture de la synthèse durait le double.
    ''' </summary>
    Protected Overrides Sub SetVisibleCore(value As Boolean)
        If value AndAlso Not EnConception AndAlso Not DesignMode Then MettreEnForme()
        MyBase.SetVisibleCore(value)
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If _ouverture IsNot Nothing Then Voiler(True)
    End Sub

    ''' <summary>
    ''' Toujours avant le Load de l'écran : les couleurs que celui-ci choisit selon les
    ''' données passent donc après, et restent.
    ''' </summary>
    Private Sub MettreEnForme()
        If _misEnForme Then Return
        _misEnForme = True
        _ouverture = Attente.Operation("Ouverture de « " & AideEcran.Pour(Me.GetType()).Titre & " »")
        Try
            ThemeOasis.Appliquer(Me)
            MettreEnPage()
            AjouterBoutonAide()
        Catch
            FinOuverture()
            Throw
        End Try
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        If EnConception OrElse DesignMode Then
            MyBase.OnLoad(e)
            Return
        End If
        MettreEnForme()
        Try
            Voiler(True)
            ' Des champs ne prennent leur hauteur définitive qu'une fois créés : reprendre l'alignement,
            ' sauf si l'écran a sa propre disposition.
            If Not ADispositionPropre() Then Alignement.Aligner(Me)
            MyBase.OnLoad(e)
        Catch
            FinOuverture()
            Voiler(False)
            Throw
        End Try
        If EstNomInterne(Me.Text) Then Me.Text = AideEcran.Pour(Me.GetType()).Titre
    End Sub

    ''' <summary>Disposition propre à un écran, posée après le thème et avant son Load (voir MiseEnPage).</summary>
    Protected Overridable Sub MettreEnPage()
    End Sub

    Private Function ADispositionPropre() As Boolean
        Dim methode = Me.GetType().GetMethod("MettreEnPage", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Return methode IsNot Nothing AndAlso methode.DeclaringType IsNot GetType(FormulaireOasis)
    End Function

    ''' <summary>
    ''' La fenêtre reste masquée par Windows jusqu'à ce que son contenu soit dessiné : elle
    ''' apparaît d'un coup, au lieu de se remplir bloc par bloc. Sans effet si Windows refuse.
    ''' </summary>
    Private Sub Voiler(oui As Boolean)
        If oui = _voilee OrElse Not IsHandleCreated Then Return
        _voilee = oui
        If Not oui Then RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, &H180)   ' UPDATENOW, ALLCHILDREN
        DwmSetWindowAttribute(Handle, 13, If(oui, 1, 0), 4)   ' DWMWA_CLOAK
    End Sub

    <DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(hWnd As IntPtr, attribut As Integer, ByRef valeur As Integer, taille As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function RedrawWindow(hWnd As IntPtr, zone As IntPtr, region As IntPtr, options As UInteger) As Boolean
    End Function

    Protected Overrides Sub OnShown(e As EventArgs)
        Voiler(False)
        MyBase.OnShown(e)
        FinOuverture()
        If Not EnConception Then Attente.Demarrer()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        FinOuverture()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub FinOuverture()
        If _ouverture Is Nothing Then Return
        _ouverture.Dispose()
        _ouverture = Nothing
    End Sub

    ''' <summary>Titre laissé par le concepteur (« RadFWkfDemandeAvis », « none »), qui ne dit rien à l'utilisateur.</summary>
    Private Shared Function EstNomInterne(titre As String) As Boolean
        Return String.IsNullOrWhiteSpace(titre) OrElse titre = "none" OrElse Regex.IsMatch(titre.Trim(), "^(RadF|Frm|Fm)\w+$")
    End Function

    ''' <summary>Un « ? » à gauche des boutons Réduire, Agrandir et Fermer.</summary>
    Private Sub AjouterBoutonAide()
        If FormElement Is Nothing OrElse FormElement.TitleBar Is Nothing OrElse Not ControlBox Then Return
        Dim bouton As New RadButtonElement("?") With {
            .ToolTipText = "Aide de cet écran (F1)",
            .MinSize = New Size(32, 0),
            .Font = New Font("Segoe UI Semibold", 9.75F),
            .ForeColor = Palette.AccentTexte,
            .ShowBorder = False
        }
        bouton.ButtonFillElement.BackColor = Color.Transparent
        AddHandler bouton.Click, Sub() FenetreAide.Basculer(Me)
        FormElement.TitleBar.SystemButtons.Children.Insert(0, bouton)
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.F1 Then
            FenetreAide.Basculer(Me)
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ''' <summary>Vrai dans le concepteur de Visual Studio, y compris pendant le constructeur.</summary>
    Private Shared ReadOnly Property EnConception As Boolean
        Get
            Return LicenseManager.UsageMode = LicenseUsageMode.Designtime
        End Get
    End Property

End Class
