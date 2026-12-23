Imports System.Configuration
Imports System.ComponentModel
Imports System.Reflection
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports Oasis_Common
Imports Telerik.WinForms.Documents.FormatProviders.Pdf

''' <summary>
''' Accélère l'export PDF de Telerik, sans en changer le contenu.
'''
''' Pour chaque caractère, GlyphMappings.TryGetGlyphId recrée la police et interroge
''' Windows : 10 910 appels pour 118 réponses différentes sur une ordonnance de deux
''' pages, soit 11 des 13 secondes de l'export. Telerik n'offre ni réglage ni point
''' d'extension. Pendant l'export seulement, les premiers octets de cette fonction sont
''' donc remplacés en mémoire par un saut vers TryGetGlyphIdMemorise, qui appelle la
''' fonction d'origine une seule fois par police et par caractère.
'''
''' L'export normal de Telerik est utilisé :
'''  - pour toute autre version de Telerik que VersionConnue ;
'''  - si la mise en place, sa vérification ou l'export accéléré échoue : le PDF est alors
'''    refait normalement et l'accélération reste coupée jusqu'à la fermeture ;
'''  - si App.config contient la clé CacheGlyphesPdf avec la valeur false.
''' </summary>
Friend NotInheritable Class CacheGlyphesPdf

    'Telerik.WinControls.RichTextEditor.dll 2022.2.622.40. Avant de changer cette valeur,
    'comparer des PDF produits avec et sans l'accélération.
    Private Shared ReadOnly VersionConnue As New Guid("1f8c4e2a-a6b0-4c43-a816-42308036af37")

    Private Const TailleSaut As Integer = 12
    Private Const PAGE_EXECUTE_READWRITE As UInteger = &H40

    Private Shared ReadOnly verrou As New Object
    Private Shared ReadOnly reponses As New Dictionary(Of Tuple(Of Object, Integer), Tuple(Of Boolean, UShort))

    Private Shared desactive As Boolean
    Private Shared fonction As MethodInfo           'GlyphMappings.TryGetGlyphId ; Nothing tant que rien n'est préparé
    Private Shared adresse As IntPtr
    Private Shared octetsOrigine As Byte()
    Private Shared octetsSaut As Byte()
    Private Shared protectionOrigine As UInteger
    Private Shared enPlace As Boolean
    Private Shared nombreAppels As Integer

    Private Sub New()
    End Sub

    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function VirtualProtect(adresse As IntPtr, taille As UIntPtr, protection As UInteger, ByRef ancienne As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("kernel32.dll")>
    Private Shared Function GetCurrentProcess() As IntPtr
    End Function

    <DllImport("kernel32.dll")>
    Private Shared Function FlushInstructionCache(processus As IntPtr, adresse As IntPtr, taille As UIntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ''' <summary>Exécute exporter en l'accélérant si possible, sinon tel quel.</summary>
    Public Shared Function Executer(exporter As Func(Of Byte())) As Byte()
        If exporter Is Nothing Then Throw New ArgumentNullException(NameOf(exporter))
        If Not EstPermis() Then Return exporter()

        Dim pdf As Byte() = Nothing
        SyncLock verrou
            'Export lancé pendant un autre, sur le même thread : déjà accéléré
            If enPlace Then Return exporter()
            Try
                Poser()
                pdf = exporter()
            Catch ex As Exception
                Desactiver(ex)
            Finally
                Retirer()
            End Try
        End SyncLock
        Return If(pdf, exporter())
    End Function

    Private Shared Function EstPermis() As Boolean
        Return Not desactive AndAlso
            IntPtr.Size = 8 AndAlso
            Not String.Equals(ConfigurationManager.AppSettings("CacheGlyphesPdf"), "false", StringComparison.OrdinalIgnoreCase) AndAlso
            GetType(PdfFormatProvider).Assembly.ManifestModule.ModuleVersionId = VersionConnue
    End Function

    Private Shared Sub Poser()
        Dim premiereFois = fonction Is Nothing
        If premiereFois Then Preparer()

        Dim cle As Object = Nothing, instance As Object = Nothing
        Dim attendu As Tuple(Of Boolean, UShort) = Nothing
        If premiereFois Then
            Dim espace = fonction.DeclaringType.Assembly.GetType("Telerik.WinForms.Documents.FormatProviders.Pdf.RadPdf.PdfFontKey", throwOnError:=True)
            cle = Activator.CreateInstance(espace, "Verdana")
            instance = Activator.CreateInstance(fonction.DeclaringType)
            attendu = Interroger(instance, cle, AscW("é"c))
        End If

        If Not VirtualProtect(adresse, New UIntPtr(CUInt(TailleSaut)), PAGE_EXECUTE_READWRITE, protectionOrigine) Then Throw New Win32Exception()
        enPlace = True
        Ecrire(octetsSaut)

        If premiereFois Then
            Dim appelsAvant = nombreAppels
            Dim obtenu = Interroger(instance, cle, AscW("é"c))
            If nombreAppels = appelsAvant OrElse Not obtenu.Equals(attendu) Then
                Throw New InvalidOperationException("La vérification de l'accélération a échoué.")
            End If
        End If
    End Sub

    Private Shared Sub Retirer()
        If Not enPlace Then Return
        Ecrire(octetsOrigine)
        enPlace = False
        Dim ignoree As UInteger
        VirtualProtect(adresse, New UIntPtr(CUInt(TailleSaut)), protectionOrigine, ignoree)
    End Sub

    Private Shared Sub Preparer()
        Dim cible = GetType(PdfFormatProvider).Assembly.
            GetType("Telerik.WinForms.Documents.FormatProviders.Pdf.Fonts.GlyphMappings", throwOnError:=True).
            GetMethod("TryGetGlyphId")
        Dim remplacante = GetType(CacheGlyphesPdf).GetMethod(NameOf(TryGetGlyphIdMemorise), BindingFlags.Instance Or BindingFlags.NonPublic)

        adresse = AdresseDuCode(cible)
        octetsOrigine = New Byte(TailleSaut - 1) {}
        Marshal.Copy(adresse, octetsOrigine, 0, TailleSaut)

        'mov rax, adresse ; jmp rax
        octetsSaut = New Byte() {&H48, &HB8}.
            Concat(BitConverter.GetBytes(AdresseDuCode(remplacante).ToInt64())).
            Concat(New Byte() {&HFF, &HE0}).ToArray()
        fonction = cible
    End Sub

    ''' <summary>Adresse du code compilé, au-delà des relais (jmp) que le runtime place devant.</summary>
    Private Shared Function AdresseDuCode(methode As MethodInfo) As IntPtr
        RuntimeHelpers.PrepareMethod(methode.MethodHandle)
        Dim position = methode.MethodHandle.GetFunctionPointer()
        While Marshal.ReadByte(position) = &HE9
            position = New IntPtr(position.ToInt64() + 5 + Marshal.ReadInt32(position, 1))
        End While
        'Relais d'une autre forme : trop court pour y écrire le saut
        If {&HE8, &HFF, &HCC}.Contains(Marshal.ReadByte(position)) Then
            Throw New NotSupportedException("Code compilé introuvable pour " & methode.Name & ".")
        End If
        Return position
    End Function

    Private Shared Sub Ecrire(octets As Byte())
        Marshal.Copy(octets, 0, adresse, octets.Length)
        FlushInstructionCache(GetCurrentProcess(), adresse, New UIntPtr(CUInt(octets.Length)))
    End Sub

    Private Shared Function Interroger(instance As Object, cle As Object, unicode As Integer) As Tuple(Of Boolean, UShort)
        Dim arguments As Object() = {cle, unicode, 0US}
        Dim trouve = CBool(fonction.Invoke(instance, arguments))
        Return Tuple.Create(trouve, CUShort(arguments(2)))
    End Function

    ''' <summary>
    ''' Exécutée à la place de GlyphMappings.TryGetGlyphId, dont elle a la signature. Me est
    ''' donc ici un GlyphMappings : ne pas utiliser de membre d'instance.
    ''' </summary>
    <MethodImpl(MethodImplOptions.NoInlining)>
    Private Function TryGetGlyphIdMemorise(cle As Object, unicode As Integer, <Out> ByRef glyphe As UShort) As Boolean
        nombreAppels += 1
        Dim question = Tuple.Create(cle, unicode)
        Dim reponse As Tuple(Of Boolean, UShort) = Nothing
        If Not reponses.TryGetValue(question, reponse) Then
            Ecrire(octetsOrigine)
            Try
                reponse = Interroger(Me, cle, unicode)
            Finally
                Ecrire(octetsSaut)
            End Try
            reponses.Add(question, reponse)
        End If
        glyphe = reponse.Item2
        Return reponse.Item1
    End Function

    Private Shared Sub Desactiver(cause As Exception)
        desactive = True
        Try
            StandardDao.SansNouvelEssai(Function()
                                            CreateLog("Accélération PDF coupée, export normal utilisé : " & cause.Message, NameOf(CacheGlyphesPdf), Log.EnumTypeLog.ERREUR.ToString, userLog)
                                            Return True
                                        End Function)
        Catch ex As Exception
            'Le journal est facultatif : le PDF doit sortir quand même
        End Try
    End Sub

End Class
