Imports System.ComponentModel
Imports Telerik.WinControls.UI

''' <summary>
''' Base de tous les formulaires d'Oasis : charge le thème et applique l'apparence
''' commune (voir ThemeOasis). Un nouvel écran hérite de cette classe, pas de RadForm.
''' </summary>
Public Class FormulaireOasis
    Inherits RadForm

    Public Sub New()
        If Not EnConception Then ThemeOasis.Initialiser()
    End Sub

    ''' <summary>
    ''' L'apparence est posée avant MyBase.OnLoad, qui déclenche le Load de l'écran :
    ''' les couleurs que celui-ci choisit selon les données passent donc après, et restent.
    ''' </summary>
    Protected Overrides Sub OnLoad(e As EventArgs)
        If Not EnConception AndAlso Not DesignMode Then ThemeOasis.Appliquer(Me)
        MyBase.OnLoad(e)
    End Sub

    ''' <summary>Vrai dans le concepteur de Visual Studio, y compris pendant le constructeur.</summary>
    Private Shared ReadOnly Property EnConception As Boolean
        Get
            Return LicenseManager.UsageMode = LicenseUsageMode.Designtime
        End Get
    End Property

End Class
