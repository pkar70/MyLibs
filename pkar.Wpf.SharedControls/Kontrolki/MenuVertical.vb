#If PK_WPF Then


Public Class MenuVertical
    Inherits Menu

#If PK_WPF Then
    Public Overrides Sub OnApplyTemplate()
#ElseIf NETFX_CORE Then
    Protected Overrides Sub OnApplyTemplate()
#End If

        Dim xaml As String = $"
<ItemsPanelTemplate
  xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
        <VirtualizingStackPanel Orientation = 'Vertical' />
</ItemsPanelTemplate>"

        Me.ItemsPanel = TryCast(Markup.XamlReader.Parse(xaml), ItemsPanelTemplate)
    End Sub

End Class

#end if