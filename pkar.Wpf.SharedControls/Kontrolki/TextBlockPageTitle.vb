#If Not NETFX_CORE And Not PK_WPF Then
' assume WinUI3
Imports Microsoft.UI.Xaml
#End If

#If NETFX_CORE Then
Public NotInheritable Class TextBlockPageTitle
#Else
Public Class TextBlockPageTitle
#End If
    Inherits Controls.UserControl

    Private _TBlock As Controls.TextBlock

    Public Property Text As String
        Get
            Return _TBlock.Text
        End Get
        Set(value As String)
            _TBlock.Text = value
        End Set
    End Property

    Public Sub New()
        _TBlock = New Controls.TextBlock With
            {
            .FontSize = 20,
            .HorizontalAlignment = HorizontalAlignment.Center
        }
        Me.Content = _TBlock
    End Sub

End Class
