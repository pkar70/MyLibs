#If PK_WPF Then
Imports WinControlsBase = System.Windows.Controls
#Else
Imports WinControlsBase = Windows.UI.Xaml.Controls
#End If


#If NETFX_CORE Then
Public NotInheritable Class ButtonAddEntry
#Else
    Public Class ButtonAddEntry
#End If
    Inherits WinControlsBase.Button

    '<Button HorizontalAlignment = "Right" Margin="0,15,5,0" Grid.Row="1" Content="+" Click="uiAddNew_Click" ToolTip="Dodaj"/>

    Public Sub New()
#If PK_WPF Then
        HorizontalAlignment = HorizontalAlignment.Right
#End If
        FontWeight = FontWeights.Bold
        Content = "+"

#If PK_WPF Then
        ToolTip = "Dodaj"
#Else
        ToolTipService.SetToolTip(Me, "Dodaj")
#End If

    End Sub

End Class

