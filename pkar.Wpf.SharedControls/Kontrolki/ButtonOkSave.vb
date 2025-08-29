#If PK_WPF Then
Public Class ButtonOkSave
    Inherits Button

    '<local:pButton Content="OK" HorizontalAlignment="Center" />

    Public Sub New()
        Content = "OK"
        HorizontalAlignment = HorizontalAlignment.Center

#If PK_WPF Then
        ToolTip = "Zapisz dane i zamknij stronę"
#Else
        ToolTipService.SetToolTip(Me, "Zapisz dane i zamknij stronę")
#End If

    End Sub
End Class

#end if