Imports System.Globalization
Imports System.Text.RegularExpressions

Public Module SaisieDecimale

    ''' <summary>
    ''' Lit un nombre tapé par l'utilisateur, avec une virgule ou un point comme séparateur
    ''' décimal, quelle que soit la culture du poste. Une saisie vide donne Nothing.
    ''' </summary>
    ''' <returns>False si le texte n'est pas un nombre : il ne faut alors rien enregistrer.</returns>
    Public Function TryLireDecimal(texte As String, ByRef valeur As Decimal?) As Boolean
        valeur = Nothing
        Dim nettoye As String = Regex.Replace(If(texte, ""), "\s", "").Replace(","c, "."c)
        If nettoye = "" Then Return True

        Dim lu As Decimal
        If Not Decimal.TryParse(nettoye, NumberStyles.AllowLeadingSign Or NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, lu) Then
            Return False
        End If
        valeur = lu
        Return True
    End Function

End Module
