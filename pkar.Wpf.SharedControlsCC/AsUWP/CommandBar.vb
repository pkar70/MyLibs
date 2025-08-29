
Imports pkar.DotNetExtensions

#If PK_WPF Then


Public Class CommandBar
    Inherits StackPanel


    Private _ClosedDisplayIcons As Boolean = True
    Private _NotClosed As Boolean = False

    Public Property ClosedDisplayMode As String
        Get
            Return If(_ClosedDisplayIcons, "Closed", "Minimal")
        End Get
        Set(value As String)
            _ClosedDisplayIcons = value.EqualsCI("Closed")
            UstawWidzialnosc()
        End Set
    End Property

    Public Sub New()
        MyBase.New

        Orientation = Orientation.Horizontal
        HorizontalAlignment = System.Windows.HorizontalAlignment.Right
    End Sub

    Public Overrides Sub EndInit()
        MyBase.EndInit()

        Dim rozwijacz As New AppBarButton With {.Icon = "⋯", .Label = "", .IsCompact = True}
        AddHandler rozwijacz.Click, AddressOf Rozwijanie_Click
        Me.Children.Add(rozwijacz)

        UstawWidzialnosc()
    End Sub

    Private Sub UstawWidzialnosc()
        If Me.Children Is Nothing Then Return

        For Each oChild In Me.Children
            Dim oABButt As AppBarButton = TryCast(oChild, AppBarButton)
            If oABButt Is Nothing Then Continue For

            If oABButt.Icon = "⋯" Then Continue For

            If _NotClosed Then
                oABButt.Visibility = System.Windows.Visibility.Visible
                oABButt.IsCompact = False
            Else
                If _ClosedDisplayIcons Then
                    oABButt.Visibility = System.Windows.Visibility.Visible
                    oABButt.IsCompact = True
                Else
                    oABButt.Visibility = System.Windows.Visibility.Collapsed
                End If
            End If

        Next
    End Sub

    Private Sub Rozwijanie_Click(sender As Object, data As System.Windows.RoutedEventArgs)
        _NotClosed = Not _NotClosed
        UstawWidzialnosc()
    End Sub
End Class

' H:\Home\PIOTR\VStudio\_Vs2017\MyLibs\pkar.UWP.SharedControls\CommandBar.vb(74,14): error BC31447: Class 'CommandBar' cannot reference itself in Inherits clause
'Public Class CommandBar
'    Inherits CommandBar
'    ' W UWP nie ma potrzeby nic robić, bo CommandBar jest już zdefiniowany w UWP
'    ' i działa tak jak powinien. W WPF trzeba go zdefiniować samemu.
'    Public Sub New()
'        MyBase.New
'    End Sub
'End Class

#End If