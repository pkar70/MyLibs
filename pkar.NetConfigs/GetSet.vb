
Imports Microsoft.Extensions.Configuration

Public Module GetSet

    Private _settingsGlobal As IConfigurationRoot
    Private Const ScopePrefix As String = "Pkar.Scope:"

#Region "Inits"

    ''' <summary>
    ''' initialization of library - fully customisable IConfigurationRoot
    ''' </summary>
    ''' <param name="settings"></param>
    <Obsolete("Use InitSettings (without 'Lib' prefix)")>
    Public Sub LibInitSettings(settings As IConfigurationRoot)
        _settingsGlobal = settings
    End Sub

    ''' <summary>
    ''' initialization of library - fully customisable IConfigurationRoot
    ''' </summary>
    ''' <param name="settings"></param>
    Public Sub InitSettings(settings As IConfigurationRoot)
        _settingsGlobal = settings
    End Sub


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

#If NETSTANDARD2_0_OR_GREATER Then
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

        Dim sAppName As String = JsonRwConfigurationProvider.GetAppName

        Debug.WriteLine("InitSettings v2 2")

        Dim dictionaryOfEnvVars As IDictionary = Environment.GetEnvironmentVariables()
        If bUseEnvVars AndAlso dictionaryOfEnvVars IsNot Nothing Then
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

    Private Sub SettingsCheckInit()
        If _settingsGlobal IsNot Nothing Then Return

        Debug.WriteLine("Settings calls without LibInitSettings, using only temporary values")

        Dim cmdLineArgs As List(Of String) = Environment.GetCommandLineArgs.ToList
        InitSettings("", False, "", Nothing, Nothing, IO.Path.GetTempFileName, Nothing, False, cmdLineArgs)


    End Sub
#Else

    Private Sub SettingsCheckInit()
        If _settingsGlobal IsNot Nothing Then Return

        Debug.WriteLine("Nuget.Configs call without InitSettings, using only temporary values")
        InitSettings("", False, "", Nothing, Nothing, IO.Path.GetTempFileName, Nothing, False, Nothing)

    End Sub
#End If

#End Region

#Region "getset"

    ''' <summary>
    ''' set variable sName to value, Roam or local
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="value">new value</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Sub SetSettingsString(sName As String, value As String, Optional bRoam As Boolean = False)
        SettingsCheckInit()

        If bRoam Then value = "[ROAM]" & value

        _settingsGlobal(sName) = value

    End Sub

    ''' <summary>
    ''' appemd text to variable sName, Roam or local. No additional CrLf or similar characters are appended by method.
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="value">string to be appended</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Function AppendSettingsString(sName As String, value As String, Optional bRoam As Boolean = False) As String
        SettingsCheckInit()

        Dim newValue As String = GetSettingsString(sName, "") & value
        SetSettingsString(sName, newValue)
        Return newValue
    End Function


    ''' <summary>
    ''' set variable sName to value, Roam or local
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="value">new value</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Sub SetSettingsInt(sName As String, value As Integer, Optional bRoam As Boolean = False)
        SetSettingsString(sName, value.ToString(System.Globalization.CultureInfo.InvariantCulture), bRoam)
    End Sub


    ''' <summary>
    ''' set variable sName to its current value + delta, Roam or local; returns new value.
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="delta">how big change in variable value should be</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Function AddSettingsInt(sName As String, delta As Integer, Optional iDefault As Integer = 0, Optional bRoam As Boolean = False) As Integer
        Dim newValue As Integer = GetSettingsInt(sName, iDefault) + delta
        SetSettingsInt(sName, newValue, bRoam)

        Return newValue
    End Function


    ''' <summary>
    ''' set variable sName to value, Roam or local
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="value">new value</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Sub SetSettingsBool(sName As String, value As Boolean, Optional bRoam As Boolean = False)
        SetSettingsString(sName, If(value, "True", "False"), bRoam)
    End Sub

    ''' <summary>
    ''' toggles variable sName, Roam or local; returning NEW value
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="value">new value</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Function ToggleSettingsBool(sName As String, value As Boolean, Optional bRoam As Boolean = False) As Boolean
        Dim newValue As Boolean = Not GetSettingsString(sName)
        SetSettingsString(sName, newValue, bRoam)
        Return newValue
    End Function


    ''' <summary>
    ''' set variable sName to value, Roam or local
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="value">new value</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Sub SetSettingsLong(sName As String, value As Long, Optional bRoam As Boolean = False)
        SetSettingsString(sName, value.ToString(System.Globalization.CultureInfo.InvariantCulture), bRoam)
    End Sub

    ''' <summary>
    ''' set variable sName to its current value + delta, Roam or local; returns new value.
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="delta">how big change in variable value should be</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Function AddSettingsLong(sName As String, delta As Long, Optional iDefault As Long = 0, Optional bRoam As Boolean = False) As Long
        Dim newValue As Long = GetSettingsInt(sName, iDefault) + delta
        SetSettingsLong(sName, newValue, bRoam)

        Return newValue
    End Function



    ''' <summary>
    ''' set variable sName to value, Roam or local
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="value">new value</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Sub SetSettingsDate(sName As String, value As DateTimeOffset, Optional bRoam As Boolean = False)
        SetSettingsString(sName, value.ToString("yyyy.MM.dd HH:mm:ss"), bRoam)
    End Sub

    ''' <summary>
    ''' set variable sName to current date, Roam or local
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="bRoam">True if roaming, False if local</param>
    Public Sub SetSettingsCurrentDate(sName As String, Optional bRoam As Boolean = False)
        SetSettingsDate(sName, DateTimeOffset.Now, bRoam)
    End Sub


    Private Function GetSettingsNet(sName As String, sDefault As String)
        SettingsCheckInit()
        Dim sRetVal As String = _settingsGlobal(sName)
        If sRetVal IsNot Nothing Then Return sRetVal

        Return sDefault
        ' https://github.com/dotnet/runtime/blob/main/src/libraries/Microsoft.Extensions.Configuration/src/ConfigurationRoot.cs
        ' widać że zwraca NULL gdy nie trafi na zmienną nigdzie
    End Function

    ''' <summary>
    ''' get variable value (from first source with such variable, counting from last source added to Configuration)
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="sDefault">default value</param>
    ''' <returns></returns>
    Public Function GetSettingsString(sName As String, Optional sDefault As String = "") As String
        Return GetSettingsNet(sName, sDefault)
    End Function

    ''' <summary>
    ''' get variable value (from first source with such variable, counting from last source added to Configuration)
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="iDefault">default value</param>
    ''' <returns></returns>
    Public Function GetSettingsInt(sName As String, Optional iDefault As Integer = 0) As Integer
        Dim sRetVal As String = GetSettingsNet(sName, iDefault.ToString(System.Globalization.CultureInfo.InvariantCulture))
        Dim iRetVal As Integer = 0
        If Integer.TryParse(sRetVal, Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, iRetVal) Then
            Return iRetVal
        End If
        Return iDefault
    End Function

    ''' <summary>
    ''' get variable value (from first source with such variable, counting from last source added to Configuration)
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="bDefault">default value</param>
    ''' <returns></returns>
    Public Function GetSettingsBool(sName As String, Optional bDefault As Boolean = False) As Boolean
        Dim sRetVal As String = GetSettingsNet(sName, If(bDefault, "True", "False"))
        If sRetVal.ToLower = "true" Then Return True
        Return False
    End Function

    ''' <summary>
    ''' get variable value (from first source with such variable, counting from last source added to Configuration)
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="iDefault">default value</param>
    ''' <returns></returns>
    Public Function GetSettingsLong(sName As String, Optional iDefault As Long = 0) As Long
        Dim sRetVal As String = GetSettingsNet(sName, iDefault.ToString(System.Globalization.CultureInfo.InvariantCulture))
        Dim iRetVal As Long = 0
        If Long.TryParse(sRetVal, Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, iRetVal) Then
            Return iRetVal
        End If
        Return iDefault
    End Function

    ''' <summary>
    ''' get variable value (from first source with such variable, counting from last source added to Configuration)
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="sDefault">default value (as string yyyy.MM.dd HH:mm:ss), "" means current date</param>
    ''' <returns></returns>
    Public Function GetSettingsDate(sName As String, Optional sDefault As String = "") As DateTimeOffset
        If sDefault = "" Then sDefault = DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss")
        Dim sRetVal As String = GetSettingsNet(sName, sDefault)
        Dim dRetVal As DateTimeOffset
        If DateTimeOffset.TryParseExact(sRetVal, {"yyyy.MM.dd HH:mm:ss"},
                             Globalization.CultureInfo.InvariantCulture.DateTimeFormat,
                             Globalization.DateTimeStyles.AllowWhiteSpaces, dRetVal) Then
            Return dRetVal
        End If

        Return DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss")
    End Function


    ''' <summary>
    ''' get variable value (from first source with such variable, counting from last source added to Configuration)
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="dDefault">default value</param>
    ''' <returns></returns>
    Public Function GetSettingsDate(sName As String, dDefault As DateTimeOffset) As DateTimeOffset
        Dim sRetVal As String = GetSettingsNet(sName, "")
        If String.IsNullOrWhiteSpace(sRetVal) Then Return dDefault

        Dim dRetVal As DateTimeOffset
        If DateTimeOffset.TryParseExact(sRetVal, {"yyyy.MM.dd HH:mm:ss"},
                             Globalization.CultureInfo.InvariantCulture.DateTimeFormat,
                             Globalization.DateTimeStyles.AllowWhiteSpaces, dRetVal) Then
            Return dRetVal
        End If

        Return DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss")
    End Function

    ''' <summary>
    ''' check if date from settings is older than howOld
    ''' </summary>
    ''' <param name="sName">name of variable</param>
    ''' <param name="howOld">max difference between settingsdate and Now</param>
    ''' <returns>TRUE if settings is not defined, or if date from settings + howOld is older than Date.Now</returns>
    Public Function IsSettingsDateOlder(sName As String, howOld As TimeSpan) As Boolean
        Dim dTestVal As DateTimeOffset = GetSettingsDate(sName, DateTimeOffset.MinValue)
        Return dTestVal.Add(howOld) < DateTimeOffset.Now
    End Function


#End Region

    Public Function DumpSettings() As String
        ' GetDebugView(IConfigurationRoot) - ale to od późniejszych .Net, od platform extension 3

        Dim sRet As String = "Dump settings (Nuget pkar.NetConfigs)" & vbCrLf

        For Each oSett In _settingsGlobal.AsEnumerable
            sRet = sRet & oSett.Key & vbTab & oSett.Value & vbCrLf
        Next

        Return sRet
    End Function

End Module

Public Enum ConfigScope
    temp
    local
    roam
    machine
    onedrive
End Enum