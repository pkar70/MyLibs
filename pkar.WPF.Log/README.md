
 This is UI related methods/extensions for my pkar.Log nuget.

# Class pkar.UI.Log

    CrashMessageExit(sTxt As String, exMsg As String)
    CrashMessageExit(sTxt As String, ex As Exception, Optional bWithStack As Boolean = False)

    SetAppStartTimestamp()
    SetAppExitTimestamp()

    InitGlobalExceptionHandler()    // works for UWP apps

# class pkar.UI.LogExtensions


    Window.CrashMessageShowAsync
    Window.CheckEventLogAsync  // for WPF apps
    Page.CheckEventLogAsync  // for WPF apps, after Page.Loaded 

## two for testing
    TextBox.AttachLogTextBox(Optional ByVal maxlines As Integer = 5000)
    Window.ShowLogWindow


# użycie

    Imports pkar.UI.Log

    AddHandler Application.Current.Exit, AddressOf App_Exit

    Private Sub App_Exit(sender As Object, e As ExitEventArgs)
        SetAppExitTimestamp()
    End Sub

