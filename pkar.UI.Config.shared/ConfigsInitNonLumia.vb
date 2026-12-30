
' dla wersji desktopowych tylko


' dla 1.4, używanej dla UWP telefon, nie mamy nic o UI - więc ignoruj cały plik (dla Lumia jest w pkar.UWP.Configs)
#If Not NETSTANDARD1_4 AndAlso Not NETFX_CORE Then
' dla PK_PLAIN7 z Uno/MAUI non-Windows mogą być opłakane skutki


' czyli mamy do wyboru: NETSTANDARD2_0, PK_PLAIN7, PK_WPF, PK_WINUI


    Public Module Configs

#If PK_WPF OrElse PK_WINUI Then

        ''' <summary>
        ''' initialization of library - as a wrapper to pkar.NetConfigs. Used sources: (1) INI source; (2) Environment variables, prefixed with appname; (3) JSON source, roaming and local; (4) command line arguments
        ''' </summary>
        ''' <param name="sINIcontent">INI source; Content of INI file, NULL or "" if you don't want to use it</param>
        ''' <param name="bIniUseDebug">True if [debug] section is to be used ([main] is used always)</param>
        Public Sub InitSettings(sIniContent As String, bIniUseDebug As Boolean)

            ' use cmdline, envVars, JSON local+roam (no temp)
            ' uses .Net Std 2.0 call
            pkar.NetConfigs.InitSettings(sIniContent, bIniUseDebug,
                                     bUseEnvVars:=True, configSource:=Nothing,
                                     JsonUseTemp:=False, JsonUseLocal:=True, JsonUseRoam:=True,)

        End Sub

        ''' <summary>
        ''' initialization of library - as a wrapper to pkar.NetConfigs. Used sources: (1) INI source, from Reflection.sIniContent; (2) Environment variables, prefixed with appname; (3) JSON source, roaming and local; (4) command line arguments
        ''' </summary>
        Public Sub InitSettings()

            ' use cmdline, envVars, JSON local+roam (no temp), 
            ' uses .Net Std 2.0 call
            pkar.NetConfigs.InitSettings(True, Nothing, False, True, True)

        End Sub

#End If

    End Module

' koniec ignorowania pliku dla UWP telefon
#End If