#If PK_WPF Then

''' <summary>
''' zwykłe aliasowanie na ContextMenu
''' </summary>
Public Class MenuFlyout
    Inherits ContextMenu

    Public Sub New()
        MyBase.New
    End Sub

End Class

'H:\Home\PIOTR\VStudio\_Vs2017\MyLibs\pkar.UWP.SharedControls\CommandBar.vb(74,14): error BC31447: Class 'CommandBar' cannot reference itself in Inherits clause
'Public Class MenuFlyout
'    Inherits MenuFlyout
'    ' W UWP nie ma potrzeby nic robić, bo MenuFlyout jest już zdefiniowany w UWP
'    ' i działa tak jak powinien. W WPF trzeba go zdefiniować samemu.
'    Public Sub New()
'        MyBase.New
'    End Sub
'End Class

#End If