
' klasa upraszczająca implementację kolejnych klas - "kryje" różnicę pomiędzy Config.Binder w zależności od wersji tegoż Bindera

Imports MsExtConf = Microsoft.Extensions.Configuration

Public MustInherit Class Provider14_20Base
#If NETSTANDARD1_4 Then
    Inherits MsExtConf.ConfigurationProvider
#Else
    Implements MsExtConf.IConfigurationProvider

    Protected Data As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
#End If


#If NETSTANDARD2_0_OR_GREATER OrElse NET7_0_OR_GREATER Then
    Public Overridable Function TryGet(key As String, ByRef value As String) As Boolean Implements MsExtConf.IConfigurationProvider.TryGet
        Return Data.TryGetValue(key, value)
    End Function

    Public Overridable Function GetChildKeys(earlierKeys As IEnumerable(Of String), parentPath As String) As IEnumerable(Of String) Implements MsExtConf.IConfigurationProvider.GetChildKeys
        Return Data.Keys
    End Function

    Private ReadOnly _reloadToken As New Microsoft.Extensions.Primitives.CancellationChangeToken(New Threading.CancellationToken(False))

    Public Function GetReloadToken() As Microsoft.Extensions.Primitives.IChangeToken Implements MsExtConf.IConfigurationProvider.GetReloadToken
        Return _reloadToken
    End Function

#End If
    Public MustOverride Sub Load_Main()

#If NETSTANDARD2_0_OR_GREATER OrElse NET7_0_OR_GREATER Then
    Public Sub Load() Implements MsExtConf.IConfigurationProvider.Load
#Else
    Public Overrides Sub Load()
#End If
        Load_Main()
    End Sub

    Public MustOverride Sub Set_Main(key As String, value As String)

#If NETSTANDARD2_0_OR_GREATER OrElse NET7_0_OR_GREATER Then
    Public Sub [Set](key As String, value As String) Implements MsExtConf.IConfigurationProvider.Set
#Else
    Public Overrides Sub [Set](key As String, value As String)
#End If
        Set_Main(key, value)
    End Sub
End Class

