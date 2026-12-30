Imports System.Reflection
Imports Microsoft.Extensions.Configuration

Public Enum ConfigMode
    Uninitialized
    AutoInitBase
    AutoInitPlatform
    AppInit
End Enum


Partial Public Module GetSet

    Private _ConfigMode As ConfigMode = ConfigMode.Uninitialized

    ''' <summary>
    ''' Return type of initialization of library (by app, by auto-guess mechanism, etc.)
    ''' </summary>
    Public ReadOnly Property ConfigMode As ConfigMode
        Get
            Return _ConfigMode
        End Get
    End Property

    ''' <summary>
    ''' return TRUE if there are some settings (by InitSettings or by auto-init)
    ''' </summary>
    ''' <returns></returns>
    Public Function IsInitialized() As Boolean
        Return _settingsGlobal IsNot Nothing
    End Function


    Private _settingsGlobal As IConfigurationRoot
    Private Const ScopePrefix As String = "Pkar.Scope:"


    ''' <summary>
    ''' initialization of library - fully customisable IConfigurationRoot
    ''' </summary>
    ''' <param name="settings"></param>
    <Obsolete("Use InitSettings (without 'Lib' prefix)")>
    Public Sub LibInitSettings(settings As IConfigurationRoot)
        _settingsGlobal = settings
        _ConfigMode = ConfigMode.AppInit
    End Sub

    ''' <summary>
    ''' initialization of library - fully customisable IConfigurationRoot
    ''' </summary>
    ''' <param name="settings"></param>
    Public Sub InitSettings(settings As IConfigurationRoot)
        _settingsGlobal = settings
        _ConfigMode = ConfigMode.AppInit
    End Sub

#Region "CheckInit, auto-config"

    ' This is autoconfiguration for cases when app doesn't call InitSettings.
    ' Trying to guess config sources
    ' For .Net Standard 1.4 (dedicated to UWP <= 15063, Windows Mobile), it is only temporary JSON file
    ' For .Net Standard 2.0 (dedicated to UWP > 15063, Windows Desktop), it can get INI content from reflection, Environment variables, JSON files (local and roaming), command line arguments
    ' For .Net7-windows (dedicated to WPF, MAUI-win, WinUI3, Uno-Win), same as .Net Standard 2.0
    ' For .Net9-android, it is local JSON file (in app data folder) and INI content from reflection (if available)
    '' For .Net9-ios, same as .Net9-android
    '' For .Net9-web, same as .Net9-android, but local JSON file is in browser local storage (if available)



    Private Sub SettingsCheckInit()
        Static _initLock As New Object

        SyncLock _initLock
            If _settingsGlobal IsNot Nothing Then Return
            SettingsCheckInit_Main()
        End SyncLock
    End Sub

#If NETSTANDARD1_4 Then

        ' version for Windows Mobile (UWP 15063)

        Private Sub SettingsCheckInit_Main()
        If _settingsGlobal IsNot Nothing Then Return

        Debug.WriteLine("Nuget.Configs call without InitSettings, using only temporary values (1.4)")
        InitSettings(sINIcontent:="", bIniUseDebug:=False, applicationName:="",
                        dictionaryOfEnvVars:=Nothing, configSource:=Nothing,
                        localJSONdirName:=IO.Path.GetTempFileName, roamJSONdirNname:=Nothing,
                        bJSONreadOnly:=False, cmdLineArgs:=Nothing)

        _ConfigMode = ConfigMode.AutoInitBase
    End Sub

#ElseIf NETSTANDARD2_0 Then

    ' version for current UWP (desktop)

    Private Sub SettingsCheckInit_Main()
        If _settingsGlobal IsNot Nothing Then Return

        Debug.WriteLine("Settings calls without InitSettings, using only guessed values (2.0)")

        InitSettings(sINIcontent:=TryFindIniContentByReflection, bIniUseDebug:=TryDetectAppIsDebug,
                     applicationName:=GetAppName,
                     dictionaryOfEnvVars:=Environment.GetEnvironmentVariables,
                     configSource:=Nothing,
                     localJSONdirName:=GetDesktopLocalSettingsDirname, roamJSONdirNname:=GetDesktopRoamingSettingsDirname,
                     bJSONreadOnly:=False,
                     cmdLineArgs:=Environment.GetCommandLineArgs.ToList)

        _ConfigMode = ConfigMode.AutoInitBase
    End Sub
#ElseIf NET7_0_OR_GREATER Then

        ' version for WPF, MAUI, WinUI3, Uno Win

        Private Sub SettingsCheckInit_Main()
            If _settingsGlobal IsNot Nothing Then Return

            Dim sIniContent As String = TryFindIniContentByReflection()

            'tu może być multiplatform, więc różne rzeczy różnie dostępne

            ' --- Windows (WinUI3, Uno Windows, MAUI Windows, WPF) ---
            If OperatingSystem.IsWindows() Then

                Debug.WriteLine("Settings calls without InitSettings, guessing (.Net7+)...")

                If Not String.IsNullOrWhiteSpace(sIniContent) Then
                    Debug.WriteLine($"   and using sIniContent (len: {sIniContent.Length}).")
                End If


                ' tak samo jak dla .Net Standard 2.0, ale także WinUI3, MAUI, Uno Windows, WPF
                InitSettings(sINIcontent:=sIniContent, bIniUseDebug:=TryDetectAppIsDebug,
                         applicationName:=GetAppName,
                         dictionaryOfEnvVars:=Environment.GetEnvironmentVariables,
                         configSource:=Nothing,
                         localJSONdirName:=GetDesktopLocalSettingsDirname, roamJSONdirNname:=GetDesktopRoamingSettingsDirname,
                         bJSONreadOnly:=False,
                         cmdLineArgs:=Environment.GetCommandLineArgs.ToList)
            Else

                ' --- Android / iOS / MacCatalyst (MAUI, Uno), web  ---

                If String.IsNullOrWhiteSpace(sIniContent) Then
                    Debug.WriteLine("Settings calls without InitSettings, using only local JSON")
                Else
                    Debug.WriteLine($"Settings calls without InitSettings, using sIniContent (len: {sIniContent.Length}) and local JSON")
                End If

                ' applicationName is not applicable - we don't have Environment variables 
                InitSettings(sINIcontent:=sIniContent,
                        bIniUseDebug:=False,
                        applicationName:=Nothing,
                        dictionaryOfEnvVars:=Nothing,
                        configSource:=Nothing,
                        localJSONdirName:=GetDesktopLocalSettingsDirname,
                        roamJSONdirNname:=Nothing,
                        bJSONreadOnly:=False,
                        cmdLineArgs:=Nothing)
            End If


            _ConfigMode = ConfigMode.AutoInitPlatform

        End Sub

#End If
#End Region

#Region "Helpers (>.Net Std 1.4)"

#If NETSTANDARD2_0_OR_GREATER OrElse NET7_0_OR_GREATER Then

#If NET7_0_OR_GREATER Then
    <System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("For Trim, reflection used to find IniLikeDefaults")>
    <System.Diagnostics.CodeAnalysis.RequiresDynamicCode("For AOT, reflection used to find IniLikeDefaults")>
    Private Function TryFindIniContentByReflection() As String
#Else
    Private Function TryFindIniContentByReflection() As String
#End If

        Try
            Dim asm As Assembly = System.Reflection.Assembly.GetEntryAssembly()
            If asm Is Nothing Then Return ""

            ' nie działa - bo szuka nie po .Name!
            ' Dim t As Type = asm.GetType("IniLikeDefaults", throwOnError:=False, ignoreCase:=False)

            Dim t As Type = Nothing
            For Each typek In asm.DefinedTypes
                Debug.WriteLine("TryFindIniContentByReflection: " & typek.FullName)
                If typek.Name = "IniLikeDefaults" Then
                    t = typek
                    Exit For
                End If
            Next

            If t Is Nothing Then
                For Each subasm As AssemblyName In asm.GetReferencedAssemblies
                    If subasm.Name.ToLowerInvariant.StartsWith("vblib") Then
                        Try
                            asm = Assembly.Load(subasm)
                        Catch ex As Exception
                            Continue For
                        End Try

                        For Each typek In asm.DefinedTypes
                            Debug.WriteLine("TryFindIniContentByReflection: " & typek.FullName)
                            If typek.Name = "IniLikeDefaults" Then
                                t = typek
                                Exit For
                            End If
                        Next
                    End If
                    If t IsNot Nothing Then Exit For
                Next
            End If

            If t Is Nothing Then Return ""

            ' Szukamy publicznego pola const o nazwie sIniContent
            Dim fld = t.GetField("sIniContent",
                             Reflection.BindingFlags.Public Or
                             Reflection.BindingFlags.Static Or
                             Reflection.BindingFlags.FlattenHierarchy)

            ' Pole const jest static, więc wartość pobieramy przez Nothing
            Dim val As Object = fld.GetValue(Nothing)
            If val IsNot Nothing Then
                Dim s As String = TryCast(val, String)
                If Not String.IsNullOrWhiteSpace(s) Then
                    Return s
                End If
            End If

        Catch ex As Exception
            ' W UWP może wystąpić optymalizacja lub brak assembly
            Debug.WriteLine("TryFindIniContentByReflection: " & ex.Message)
        End Try

        Return ""
    End Function

    Public Function GetAppName() As String

#If ANDROID Then
            Try
                Dim context = Android.App.Application.Context
                Dim pm = context.PackageManager
                Dim info = pm.GetApplicationInfo(context.PackageName, 0)
                Dim label = pm.GetApplicationLabel(info)
                Return label?.ToString()
            Catch
                Return ""
            End Try
#ElseIf IOS Then

            ' iOS
            Try
                Dim bundle = Foundation.NSBundle.MainBundle

                ' Potem z głównego InfoDictionary
                Dim info = bundle.InfoDictionary
                If info IsNot Nothing Then
                    Dim disp = info.ValueForKey(New Foundation.NSString("CFBundleDisplayName"))
                    If disp IsNot Nothing Then Return disp.ToString()

                    Dim name = info.ValueForKey(New Foundation.NSString("CFBundleName"))
                    If name IsNot Nothing Then Return name.ToString()
                End If

                Return ""
            Catch
                Return ""
            End Try
#ElseIf web Then
                'webasm
                Try
                    Return WebAssembly.Runtime.InvokeJS("document.title")
                Catch
                    Return Nothing
                End Try
#Else

            Try
                ' dla Uno zawsze będzie NULL, bo nie ma entry assembly
                Dim sAssemblyFullName = System.Reflection.Assembly.GetEntryAssembly().FullName
                Dim oAss As New AssemblyName(sAssemblyFullName)
                Return oAss.Name
            Catch ex As Exception

            End Try

            Return ""
#End If
        End Function

        Public Function TryDetectAppIsDebug() As Boolean
            Try
                Dim entryAsm = System.Reflection.Assembly.GetEntryAssembly()
                ' dla Uno zawsze będzie NULL, bo nie ma entry assembly
                If entryAsm Is Nothing Then Return False

                Dim dbgAttr = CType(entryAsm.GetCustomAttribute(GetType(System.Diagnostics.DebuggableAttribute)),
                                System.Diagnostics.DebuggableAttribute)

                If dbgAttr Is Nothing Then Return False

                ' DEBUG: JIT tracking enabled OR optimizer disabled
                If dbgAttr.IsJITTrackingEnabled Or dbgAttr.IsJITOptimizerDisabled Then
                    Return True
                End If

            Catch ex As Exception
                Debug.WriteLine("TryDetectAppIsDebug: " & ex.Message)
            End Try

            Return False
        End Function

        Public Function GetDesktopLocalSettingsDirname() As String
            Dim sPath As String = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)

            If sPath.ToLowerInvariant.Contains("local" & IO.Path.DirectorySeparatorChar & "packages") Then
                ' UWP = C:\Users\xxx\AppData\Local\Packages\xxx\LocalState)
            Else
                ' WPF = WinUI3 = MAUI = C:\Users\xxx\AppData\Local
                sPath = IO.Path.Combine(sPath, GetAppName)
                IO.Directory.CreateDirectory(sPath)
            End If
            Return sPath
        End Function

        Public Function GetDesktopRoamingSettingsDirname() As String
            ' in UWP, we got C:\Users\pkar\AppData\Roaming as a result of Environment.SpecialFolder.ApplicationData!
            ' so we have to use work-around
            Dim sPath As String = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)

            If sPath.ToLowerInvariant.Contains("local" & IO.Path.DirectorySeparatorChar & "packages") Then
                ' UWP = C:\Users\xxx\AppData\Local\Packages\xxx\LocalState)
                sPath = sPath.Replace("LocalState", "RoamingState")
                Return sPath
            End If

        ' WPF = C:\Users\xxx\AppData\Local 
        ' może po prostu Dim sPath As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) ?
        sPath = sPath.Replace("\Local", "\Roaming")
        sPath = IO.Path.Combine(sPath, GetAppName)
            IO.Directory.CreateDirectory(sPath)
            Return sPath

        End Function


#End If

#End Region


    ''' <summary>
    ''' initialization of library - my order of ConfigurationSources. Some parameters are required as these data is not available in .Net Standard 1.4
    ''' </summary>
    ''' <param name="sINIcontent">(1) INI source; Content of INI file, NULL or "" if you don't want to use it</param>
    ''' <param name="bIniUseDebug">True if [debug] section is to be used ([main] is used always)</param>
    ''' <param name="applicationName">(2) Environment variables; prefix for variables (for UWP, it should be Windows.ApplicationModel.Package.Current.DisplayName), NULL if you don't want to use this source</param>
    ''' <param name="dictionaryOfEnvVars">Dictionary of variables (output from Environment.GetEnvironmentVariables(), unavailable in .Net Standard 1.4)</param>
    ''' <param name="configSource">(3) additional source, can be UWPConfigurationSource; use NULL if you don't want it</param>
    ''' <param name="localJSONdirName">(4) JSON source; folder for local JSON file</param>
    ''' <param name="roamJSONdirNname">folder for roaming JSON file</param>
    ''' <param name="bJSONreadOnly">True if .Set should be ignored (as in Microsoft implementation)</param>
    ''' <param name="cmdLineArgs">(5) CmdLine source, Array of command line arguments (output from Environment.GetCommandLineArgs.ToList, unavailable in .Net Standard 1.4)</param>
    Public Sub InitSettings(sINIcontent As String, bIniUseDebug As Boolean,
                                applicationName As String, dictionaryOfEnvVars As System.Collections.IDictionary,
                                configSource As IConfigurationSource,
                                localJSONdirName As String, roamJSONdirNname As String, bJSONreadOnly As Boolean,
                                cmdLineArgs As List(Of String))

            Dim oBuilder As New ConfigurationBuilder()

            If Not String.IsNullOrWhiteSpace(sINIcontent) Then
                oBuilder = oBuilder.AddIniReleaseDebugSettings(sINIcontent, bIniUseDebug)
            End If

            If Not String.IsNullOrWhiteSpace(applicationName) AndAlso dictionaryOfEnvVars IsNot Nothing Then
                oBuilder = oBuilder.AddEnvironmentVariablesROConfigurationSource(applicationName, dictionaryOfEnvVars) ' Environment.GetEnvironmentVariables, Std 2.0
            End If

            If configSource IsNot Nothing Then
                oBuilder = oBuilder.Add(configSource)
            End If

            If Not String.IsNullOrWhiteSpace(localJSONdirName) OrElse Not String.IsNullOrWhiteSpace(roamJSONdirNname) Then
                oBuilder = oBuilder.AddJsonRwSettings(localJSONdirName, roamJSONdirNname, bJSONreadOnly)
            End If

            If cmdLineArgs IsNot Nothing Then oBuilder = oBuilder.AddCommandLineRO(cmdLineArgs)

            Dim settings As Microsoft.Extensions.Configuration.IConfigurationRoot = oBuilder.Build

            InitSettings(settings)
        End Sub

#If NETSTANDARD2_0_OR_GREATER OrElse NET7_0_OR_GREATER Then
        ''' <summary>
        ''' initialization of library - my order of ConfigurationSources.
        ''' </summary>
        ''' <param name="sINIcontent">(1) INI source; Content of INI file, NULL or "" if you don't want to use it</param>
        ''' <param name="bIniUseDebug">True if [debug] section is to be used ([main] is used always)</param>
        ''' <param name="bUseEnvVars">(2) True if Environment variables should be used (prefixed with app name)</param>
        ''' <param name="configSource">(3) additional source, can be UWPConfigurationSource; use NULL if you don't want it</param>
        ''' <param name="JsonUseTemp">(4) JSON source; True if temporary (per session) file should be used</param>
        ''' <param name="JsonUseLocal">True if local file should be used (UWP: C:\Users\xxx\AppData\Local\Packages\xxx\LocalState, WPF: C:\Users\xxx\AppData\Local\xxx)</param>
        ''' <param name="JsonUseRoam">True if roaming file should be used (UWP: C:\Users\xxx\AppData\Local\Packages\xxx\RoamingState, WPF: C:\Users\xxx\AppData\Roaming\xxx)</param>
        ''' <param name="JsonReadOnly">True if .Set should be ignored (as in Microsoft implementation)</param>
        ''' <param name="bUseCmdLineArgs">(5) CmdLine source, True if should be used, False if not</param>
        Public Sub InitSettings(sINIcontent As String, bIniUseDebug As Boolean,
                                bUseEnvVars As Boolean,
                                configSource As IConfigurationSource,
                                JsonUseTemp As Boolean, JsonUseLocal As Boolean, JsonUseRoam As Boolean,
                                Optional JsonReadOnly As Boolean = False,
                                Optional bUseCmdLineArgs As Boolean = True)


            Debug.WriteLine("InitSettings v2")

            Dim oBuilder As New ConfigurationBuilder()

            Debug.WriteLine("InitSettings v2 1")

            If Not String.IsNullOrWhiteSpace(sINIcontent) Then
                oBuilder = oBuilder.AddIniReleaseDebugSettings(sINIcontent, bIniUseDebug)
            End If


        Debug.WriteLine("InitSettings v2 2")

            Dim dictionaryOfEnvVars As IDictionary = Environment.GetEnvironmentVariables()
        If bUseEnvVars AndAlso dictionaryOfEnvVars IsNot Nothing Then
            Dim sAppName As String = GetAppName()
            oBuilder = oBuilder.AddEnvironmentVariablesROConfigurationSource(sAppName, dictionaryOfEnvVars) ' Environment.GetEnvironmentVariables, Std 2.0
        End If


        Debug.WriteLine("InitSettings v2 3")

            If configSource IsNot Nothing Then
                oBuilder = oBuilder.Add(configSource)
            End If

            Debug.WriteLine("InitSettings v2 4")

            If (JsonUseTemp Or JsonUseLocal Or JsonUseRoam) Then
                oBuilder = oBuilder.AddJsonRwSettings(JsonUseTemp, JsonUseLocal, JsonUseRoam, JsonReadOnly)
            End If

            Debug.WriteLine("InitSettings v2 5")

            Dim cmdLineArgs As List(Of String) = Nothing
            If bUseCmdLineArgs Then cmdLineArgs = Environment.GetCommandLineArgs.ToList
            If cmdLineArgs IsNot Nothing Then oBuilder = oBuilder.AddCommandLineRO(cmdLineArgs)

            Debug.WriteLine("InitSettings v2 6")

            Dim settings As Microsoft.Extensions.Configuration.IConfigurationRoot = oBuilder.Build

            Debug.WriteLine("InitSettings v2 7")

            InitSettings(settings)

            Debug.WriteLine("InitSettings v2 8")

        End Sub


#If NET7_0_OR_GREATER Then
        ''' <summary>
        ''' initialization of library - my order of ConfigurationSources. (1) INI source, taken from reflection
        ''' </summary>
        ''' <param name="bUseEnvVars">(2) True if Environment variables should be used (prefixed with app name)</param>
        ''' <param name="configSource">(3) additional source, can be UWPConfigurationSource; use NULL if you don't want it</param>
        ''' <param name="JsonUseTemp">(4) JSON source; True if temporary (per session) file should be used</param>
        ''' <param name="JsonUseLocal">True if local file should be used (UWP: C:\Users\xxx\AppData\Local\Packages\xxx\LocalState, WPF: C:\Users\xxx\AppData\Local\xxx)</param>
        ''' <param name="JsonUseRoam">True if roaming file should be used (UWP: C:\Users\xxx\AppData\Local\Packages\xxx\RoamingState, WPF: C:\Users\xxx\AppData\Roaming\xxx)</param>
        ''' <param name="JsonReadOnly">True if .Set should be ignored (as in Microsoft implementation)</param>
        ''' <param name="bUseCmdLineArgs">(5) CmdLine source, True if should be used, False if not</param>
        Public Sub InitSettings(bUseEnvVars As Boolean,
                            configSource As IConfigurationSource,
                            JsonUseTemp As Boolean, JsonUseLocal As Boolean, JsonUseRoam As Boolean,
                            Optional JsonReadOnly As Boolean = False,
                            Optional bUseCmdLineArgs As Boolean = True)


            Debug.WriteLine("InitSettings v7")

            Dim oBuilder As New ConfigurationBuilder()

            Debug.WriteLine("InitSettings v7 1")

            Dim sIniContent As String = TryFindIniContentByReflection()
            If Not String.IsNullOrWhiteSpace(sIniContent) Then
                oBuilder = oBuilder.AddIniReleaseDebugSettings(sIniContent, TryDetectAppIsDebug)
            End If

            Dim sAppName As String = GetAppName()

            Debug.WriteLine("InitSettings v7 2")

            Dim dictionaryOfEnvVars As IDictionary = Environment.GetEnvironmentVariables()
            If bUseEnvVars AndAlso dictionaryOfEnvVars IsNot Nothing Then
                oBuilder = oBuilder.AddEnvironmentVariablesROConfigurationSource(sAppName, dictionaryOfEnvVars) ' Environment.GetEnvironmentVariables, Std 2.0
            End If

            Debug.WriteLine("InitSettings v7 3")

            If configSource IsNot Nothing Then
                oBuilder = oBuilder.Add(configSource)
            End If

            Debug.WriteLine("InitSettings v7 4")

            If (JsonUseTemp Or JsonUseLocal Or JsonUseRoam) Then
                oBuilder = oBuilder.AddJsonRwSettings(JsonUseTemp, JsonUseLocal, JsonUseRoam, JsonReadOnly)
            End If

            Debug.WriteLine("InitSettings v7 5")

            Dim cmdLineArgs As List(Of String) = Nothing
            If bUseCmdLineArgs Then cmdLineArgs = Environment.GetCommandLineArgs.ToList
            If cmdLineArgs IsNot Nothing Then oBuilder = oBuilder.AddCommandLineRO(cmdLineArgs)

            Debug.WriteLine("InitSettings v7 6")

            Dim settings As Microsoft.Extensions.Configuration.IConfigurationRoot = oBuilder.Build

            Debug.WriteLine("InitSettings v7 7")

            InitSettings(settings)

            Debug.WriteLine("InitSettings v7 8")

        End Sub
#End If

#End If


        Public Function DumpSettings() As String
        ' GetDebugView(IConfigurationRoot) - ale to od późniejszych .Net, od platform extension 3

        Dim sRet As String = "Dump settings (Nuget pkar.NetConfigs)" & vbCrLf

        If _settingsGlobal Is Nothing Then
            sRet = sRet & "Settings not initialized" & vbCrLf
            Return sRet
        End If

        For Each oSett In _settingsGlobal.AsEnumerable
                sRet = sRet & oSett.Key & vbTab & oSett.Value & vbCrLf
            Next

            Return sRet
        End Function


        Public Enum ConfigScope
            temp
            local
            roam
            machine
            onedrive
        End Enum

    End Module

