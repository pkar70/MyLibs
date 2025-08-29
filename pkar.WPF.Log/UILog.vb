
Imports System.Reflection.Metadata
Imports System.Windows
Imports System.Windows.Threading
Imports pkar.UI.Extensions

Public Class Log

#Region "SettingsString 'appFailData' handling"

    ' te funkcje s¹ tutaj, bo u¿ywaj¹ Shutdown/Exit

    ''' <summary>
    ''' Add to CrashLog, and close app
    ''' </summary>
    Public Shared Sub CrashMessageExit(sTxt As String, exMsg As String)
        pkar.Log.CrashMessageAdd(sTxt, exMsg)
        Application.Current.Shutdown()
    End Sub

    ''' <summary>
    ''' Add to CrashLog, and close app
    ''' </summary>
    Public Shared Sub CrashMessageExit(sTxt As String, ex As Exception, Optional bWithStack As Boolean = False)
        pkar.Log.CrashMessageAdd(sTxt, ex)
        Application.Current.Shutdown()
    End Sub

#End Region

#Region "eventlog or similar persistence"
    ' obs³uga EventLog, b¹dŸ odpowiednio innego Ÿród³a informacji o b³êdach pomiêdzy uruchomieniami
    ' tutaj, bo tutaj te¿ kontrola crasha wg tych zmiennych - chodzi o to ¿eby wszystkie odwo³ania do tej zmiennej by³y tutaj

    Public Shared Sub SetAppStartTimestamp()
        pkar.NetConfigs.SetSettingsCurrentDate("lastAppStart")
    End Sub

    Public Shared Sub SetAppExitTimestamp()
        pkar.NetConfigs.SetSettingsCurrentDate("lastAppExit")
    End Sub

#End Region

#Region "UWP global catch"

    ''' <summary>
    ''' Initialize global exception handler for UWP/WPF applications.
    ''' This should be called in the App.xaml.cs or App.xaml.vb file during application startup.
    ''' But, for WPF, probably better is to call Window.CheckEventLog() instead.
    ''' </summary>
    Public Shared Sub InitGlobalExceptionHandler()

        ' Copilot: Note: For non-UWP applications, you might want to use AppDomain.CurrentDomain.UnhandledException instead.
        ' Copilot: For WPF applications, you might want to use AppDomain.CurrentDomain.UnhandledException instead.


#If NETFX_CORE Then
        ' UWP global exception handler initialization
        AddHandler Windows.UI.Xaml.Application.Current.UnhandledException, AddressOf GlobalError
#ElseIf PK_WPF Then
        ' WPF global exception handler initialization
        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf GlobalError
        ' DispatcherUnhandledException is used to catch exceptions that occur on the UI thread. Ale jak on jest nieobs³u¿ony, to pójdzie to powy¿ej.
        'AddHandler Application.Current.DispatcherUnhandledException, AddressOf GlobalErrorDispatcher

#End If

    End Sub

#If False Then
    Private Shared Sub GlobalErrorDispatcher(sender As Object, e As DispatcherUnhandledExceptionEventArgs)
        CrashMessageExit("Global dispatcher catch: ", e.Exception, True)
    End Sub
#End If

    ''' <summary>
    ''' Do wywo³ywania jako handler "last resort", toast z b³êdu; zamyka app
    ''' </summary>
    Private Shared Sub GlobalError(sender As Object, e As UnhandledExceptionEventArgs)
        CrashMessageExit("Global catch: ", e.ExceptionObject, True)
    End Sub


#End Region

End Class
