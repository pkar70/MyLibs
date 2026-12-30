Imports System.Reflection

Class MainWindow
    Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs)
        Dim cos As String = pkar.NetConfigs.GetSettingsString("klucz")
        If cos = "skrytka" Then
            MessageBox.Show("Success!IniLikeDefaults found by reflection")
        Else
            MessageBox.Show("SORRY! IniLikeDefaults NOT found by reflection")
        End If
    End Sub

#If NET7_0_OR_GREATER Then
    <System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("For Trim, reflection used to find IniLikeDefaults")>
    <System.Diagnostics.CodeAnalysis.RequiresDynamicCode("For AOT, reflection used to find IniLikeDefaults")>
    Private Function TryFindIniContentByReflection() As String
#Else
    Private Function TryFindIniContentByReflection() As String
#End If

        Try
            Dim asm As Assembly = System.Reflection.Assembly.GetEntryAssembly()
            If asm Is Nothing Then Return ""

            Dim t As Type = Nothing
            For Each typek In asm.DefinedTypes
                Debug.WriteLine("TryFindIniContentByReflection: " & typek.FullName)
                If typek.Name = "IniLikeDefaults" Then
                    t = typek
                    Exit For
                End If
            Next

            If t Is Nothing Then
                For Each subasm As AssemblyName In asm.GetReferencedAssemblies
                    If subasm.Name.ToLowerInvariant.StartsWith("vblib") Then
                        Try
                            asm = Assembly.Load(subasm)
                        Catch ex As Exception
                            Continue For
                        End Try
                        t = asm.GetType("IniLikeDefaults", throwOnError:=False, ignoreCase:=False)
                        If t IsNot Nothing Then Exit For
                    End If
                Next
            End If

            If t Is Nothing Then Return ""

            ' Szukamy publicznego pola const o nazwie sIniContent
            Dim fld = t.GetField("sIniContent",
                             Reflection.BindingFlags.Public Or
                             Reflection.BindingFlags.Static Or
                             Reflection.BindingFlags.FlattenHierarchy)

            ' Pole const jest static, więc wartość pobieramy przez Nothing
            Dim val As Object = fld.GetValue(Nothing)
            If val IsNot Nothing Then
                Dim s As String = TryCast(val, String)
                If Not String.IsNullOrWhiteSpace(s) Then
                    Return s
                End If
            End If

        Catch ex As Exception
            ' W UWP może wystąpić optymalizacja lub brak assembly
            Debug.WriteLine("TryFindIniContentByReflection: " & ex.Message)
        End Try

        Return ""
    End Function

End Class

Public Class IniLikeDefaults

    Public Const sIniContent As String = "
[main]
autoset=10
klucz=skrytka
"
End Class
