#If PK_WPF Then

Public Class AppBarButton
    Inherits Button

    Private _symbol As New SymbolIcon
    Private _label As New TextBlock

    Public Sub New()
        MyBase.New

        Dim sp As New StackPanel
        sp.Orientation = Orientation.Vertical

        sp.Children.Add(_symbol)
        sp.Children.Add(_label)

        Me.Content = sp
    End Sub

    Public Property Icon As String
        Get
            Return _symbol.Symbol
        End Get
        Set(value As String)
            _symbol.Symbol = value
        End Set
    End Property


    Public Property Label As String
        Get
            Return _label.Text
        End Get
        Set(value As String)
            _label.Text = value
        End Set
    End Property

    Private _IsCompact As Boolean = False
    Public Property IsCompact As Boolean
        Get
            Return _IsCompact
        End Get
        Set(value As Boolean)
            _IsCompact = value
            _label.Visibility = If(_IsCompact, System.Windows.Visibility.Collapsed, System.Windows.Visibility.Visible)
        End Set
    End Property


    ''' <summary>
    ''' Ignored, ale używam tego czasem w UWP
    ''' </summary>
    Public Property AllowFocusOnInteraction As Boolean

End Class



#Else


Public NotInheritable Class AppBarButton
    Inherits Controls.AppBarButton
    ' W UWP nie ma potrzeby nic robić, bo AppBarButton jest już zdefiniowany w UWP
    ' i działa tak jak powinien. W WPF trzeba go zdefiniować samemu.
    Public Sub New()
        MyBase.New
    End Sub
End Class

#End If