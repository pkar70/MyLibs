
Imports pkar.UI.Extensions

#If NETFX_CORE Then
Public NotInheritable Class AppBarButtOpenWeb
#Else
    Public Class AppBarButtOpenWeb
#End If

#If PK_WPF Then
    Inherits AppBarButton
#Else
    Inherits Controls.AppBarButton
#End If

    ''' <summary>
    ''' link do strony internetowej, która ma zostać otwarta po kliknięciu przycisku
    ''' </summary>
    ''' <remarks>Jeśli nie jest ustawiony, to zostanie otwarta strona domowa przeglądarki</remarks>
    ''' <returns></returns>
    Public Property Uri As Uri

    Public Sub New()
        MyBase.New

#If PK_WPF Then
        Icon = "Controls.Symbol.Globe"
#Else
        Icon = New Controls.SymbolIcon(Controls.Symbol.Globe)
#End If
        Label = "Open Web"

        AddHandler Me.Click, AddressOf PojdzDoWWW

    End Sub

    Private Sub PojdzDoWWW(sender As Object, e As RoutedEventArgs)
        Uri.OpenBrowser
    End Sub
End Class
