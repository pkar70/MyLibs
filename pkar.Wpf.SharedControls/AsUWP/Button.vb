
' defaulty z UWP

#If PK_WPF Then
Imports WinControlsBase = System.Windows.Controls
#Else
Imports WinControlsBase = Windows.UI.Xaml.Controls
#End If

#If NETFX_CORE Then
Public NotInheritable Class Button
#Else
    Public Class Button
#End If
    Inherits WinControlsBase.Button

        Public Sub New()
            MyBase.New

            FontSize = 14
            VerticalAlignment = VerticalAlignment.Center
            HorizontalAlignment = HorizontalAlignment.Center
            Padding = New Thickness(8, 4, 8, 5)
        End Sub

    End Class
