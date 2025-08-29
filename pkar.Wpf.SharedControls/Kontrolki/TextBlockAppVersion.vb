Imports pkar.UI.Extensions

#If PK_WPF Then

#If Not NETFX_CORE And Not PK_WPF Then
' assume WinUI3
Imports Microsoft.UI.Xaml
#End If

' AsAppVers wymaga wersji ui.extensions x.0.16

Public Class TextBlockAppVersion
    Inherits Controls.TextBlock
    Public Sub New()
        MyBase.New

#If DEBUG Then
        Me.AsAppVers(True)
#Else
        Me.AsAppVers(false)
#End If

    End Sub
End Class


Public Class TextBoxAppVersion
    Inherits TextBox

    Public Sub New()
        MyBase.New

#If DEBUG Then
        Me.AsAppVers(True)
#Else
        Me.AsAppVers(false)
#End If

        Me.IsReadOnly = True
        Me.BorderThickness = New Thickness(0)
    End Sub

End Class

#end if