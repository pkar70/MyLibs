#If PK_WPF Then


''' <summary>
''' zwykłe aliasowanie na MenuItem
''' </summary>
Public Class MenuFlyoutItem
    Inherits MenuItem

    Public Property Text
        Get
            Return Me.Header
        End Get
        Set(value)
            Me.Header = value
        End Set
    End Property

    Public Sub New()
        MyBase.New
    End Sub



End Class

'Public Class MenuFlyoutItem
'    Inherits MenuFlyoutItem
'    ' W UWP nie ma potrzeby nic robić, bo MenuFlyoutItem jest już zdefiniowany w UWP
'    ' i działa tak jak powinien. W WPF trzeba go zdefiniować samemu.
'    Public Sub New()
'        MyBase.New
'    End Sub
'End Class

#End If