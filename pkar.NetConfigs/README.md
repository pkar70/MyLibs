
 This package contains four of my Microsoft.Extensions.Configuration.ConfigurationProvider / ConfigurationSource pairs, and some convenient methods to Get/Set values.

 I was "forced" to make these version when I started to porting my UWP apps to multiplatform, and I wanted analogs of Windows.Storage.ApplicationData.Current..RoamingSettings and .LocalSettings. Also, I want it to work on phones (so it is limited to .Net Standard 1.4, last that works on Windows 10.15063)

 So, I have these requirements:
 * work in Plarform Uno, phones, and Win7 => .Net Standard 1.4
 * have both roam and local settings
 * can use only runtime files, not files in installation package (Android doesn't extract files from package)

  Basic idea: when .Set(variableName, value), and value is prefixed with "[roam]", it sets roaming setting; else sets local setting.

  See also my pkar.uwp|wpf.configs Nuget, as a wrappers with many extensions for UI elements

  Two previous branches of this library were pkar.NetConfigs.1.* (for .Net Standard 1.4) and pkar.NetConfigs.2.* (for .Net Standard 2.0). Since 2026.07, these two branches are merged into one multitargetted Nuget (version 3.*). Current targets are:
  * .Net Standard 1.4 (for phones, i.e. UWP 15063)
  * .Net Standard 2.0 (for desktop UWP, i.e. UWP 16299+)
  * .Net 7.0-Windows (for WPF)
  * .Net 7.0-windows10.0.19041.0 (for WinUI3, Uno-Windows, MAUI-Windows)
  * .Net 9.0-Android, .Net 9.0-iOS (for MAUI and Uno)
   
  Version 1.x and 2.x used Microsoft.Extensions.Configuration 1.1.2, which was last version that works in .Net Standard 1.4; but destroys Entity Framework.
  Version 3.x for .Net Standard 1.4 still uses Configuration 1.12, but other targets uses Binder from Microsoft.Extensions.Configuration 7.0.


# settings methods

## initialization

You can call InitSettings, or use library without init - it can guess some config sources. Practically, you have to call init only on older UWP.

+-----------------------+-------+-------+-----------+-------------+-------------+------------+
| config source         | Std14 | Std20 | .Net7-Win | .Net7-Win10 | .Net9-Andro | .Net9-iOS  |
+-----------------------+-------+-------+-----------+-------------+-------------+------------+
| IniLikeDefaults       |       | YES*  | YES*      | YES*        | YES*        | YES*       |
| environment variables |       | YES   | YES       | YES         | YES*        | YES*       | 
| ConfigSource param    |       |       |           |             |             |            |
| temporary JSON file   | YES   |       |           |             |             |            |
| local JSON file       |       | YES   | YES       | YES         | YES         | YES        | 
| roaming JSON file     |       | YES   | YES       | YES         | YES         | YES        | 
| command line params   |       | YES   | YES       | YES         | YES*        | YES*       | 
+-----------------------+-------+-------+-----------+-------------+-------------+------------+
| platform              | Std14 | Std20 | .Net7-Win | .Net7-Win10 | .Net9-Andro | .Net9-iOS  |
+-----------------------+-------+-------+-----------+-------------+-------------+------------+
| UWP phone             | ++++  |       |           |             |             |            | 
| UWP desktop (16236)   |       | ++++  |           |             |             |            |
| WPF                   |       |       | ++++      |             |             |            |
| WinUI3                |       |       |           | ++++        |             |            |
| Uno on WinUI, windows |       |       |           | ++++        |             |            |
| MAUI windows          |       |       |           | ++++        |             |            |
| MAUI/Uno Android      |       |       |           |             | ++++        |            |
| MAUI/Uno iOS          |       |       |           |             |             | ++++       |
+-----------------------+-------+-------+-----------+-------------+-------------+------------+
| platform              | Std14 | Std20 | .Net7-Win | .Net7-Win10 | .Net9-Andro | .Net9-iOS  |
+-----------------------+-------+-------+-----------+-------------+-------------+------------+

 IniLikeDefaults is auto-used only if it can be found using reflection (so, on UWP, probably only in debug mode).
 Command line parameters and environment variables has no meaning on Android and iOS.


You can init library by using fully customizable IConfigurationRoot

> Sub InitSettings(settings As MsExtConf.IConfigurationRoot)

where settings is result of something like this:

        Dim sAppName As String = Windows.ApplicationModel.Package.Current.DisplayName
        Dim oBuilder As New Microsoft.Extensions.Configuration.ConfigurationBuilder()
        Dim oDict As IDictionary = Environment.GetEnvironmentVariables()
        oBuilder = oBuilder.AddEnvironmentVariablesROConfigurationSource(sAppName, oDict) 
        oBuilder = oBuilder.AddUwpSettings()
        oBuilder = oBuilder.AddJsonRwSettings(Windows.Storage.ApplicationData.Current.LocalFolder.Path,
                        Windows.Storage.ApplicationData.Current.RoamingFolder.Path)
        If aCmdLineArgs IsNot Nothing Then oBuilder = oBuilder.AddCommandLineRO(aCmdLineArgs)
        Dim settings As Microsoft.Extensions.Configuration.IConfigurationRoot = oBuilder.Build
        pkar.NetConfigs.InitSettings(settings As MsExtConf.IConfigurationRoot)

or use simplified form:

        Sub InitSettings(sINIcontent As String, bIniUseDebug As Boolean,
                            applicationName As String, dictionaryOfEnvVars As System.Collections.IDictionary,
                            configSource As MsExtConf.IConfigurationSource,
                            localJSONdirName As String, roamJSONdirNname As String, bJSONreadOnly As Boolean,
                            cmdLineArgs As List(Of String))

as in this call (from UWP):

        #if DEBUG
        pkar.NetConfigs.InitSettings(sINIcontent, True,
        #else
        pkar.NetConfigs.InitSettings(sINIcontent, False,
        #end if
                    Windows.ApplicationModel.Package.Current.DisplayName, Environment.GetEnvironmentVariables(),
                    new UwpConfigurationSource,
                    Windows.Storage.ApplicationData.Current.LocalFolder.Path, Windows.Storage.ApplicationData.Current.RoamingFolder.Path, False,
                    Environment.GetCommandLineArgs.ToList)

or from WPF:

        Dim sAssemblyFullName = System.Reflection.Assembly.GetEntryAssembly().FullName
        Dim oAss As New AssemblyName(sAssemblyFullName)
        Dim sAppName = oAss.Name

        Dim sPathLocal As String = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), sAppName)
        Dim sPathRoam As String = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), sAppName)

        Vblib.InitSettings(
                sAppName, Environment.GetEnvironmentVariables(),
                Nothing,
                sPathLocal, sPathRoam,
                Environment.GetCommandLineArgs.ToList)


You can use NULLs if you don't want particular ConfigurationSource


For .Net Standard 2.0 and above, you can also use simpler form:

    Public Sub InitSettings(sINIcontent As String, bIniUseDebug As Boolean,
                            bUseEnvVars As Boolean,
                            configSource As IConfigurationSource,
                            JsonUseTemp As Boolean, JsonUseLocal As Boolean, JsonUseRoam As Boolean,
                            Optional JsonReadOnly As Boolean = False,
                            Optional bUseCmdLineArgs As Boolean = True)

It can use three JSON sources: 
* temporary (per session) file
* local file (UWP: C:\Users\xxx\AppData\Local\Packages\xxx\LocalState, WPF: C:\Users\xxx\AppData\Local\xxx)
* roaming file (UWP: C:\Users\xxx\AppData\Local\Packages\xxx\RoamingState, WPF: C:\Users\xxx\AppData\Roaming\xxx)

For .Net 8.0 and above, you can use even simpler form:

    Public Sub InitSettings(bUseEnvVars As Boolean,
                            configSource As IConfigurationSource,
                            JsonUseTemp As Boolean, JsonUseLocal As Boolean, JsonUseRoam As Boolean,
                            Optional JsonReadOnly As Boolean = False,
                            Optional bUseCmdLineArgs As Boolean = True)

In this case, it tries to get IniContent string using reflection (in EntryAssembly or in "vblib*" referenced by it), and tries to determine if EntryAssembly is in Debug mode. But beware: trimming, AOT and similar, can remove unreferenced classes (as IniLikeDefaults). For UWP, you can add to rd.xml

    <Type Name="IniLikeDefaults" Dynamic="Required All" />

You can add attribute to force preserving (block trimming) of sIniContent variable. Variable should be Shared, not Const, as Const can be inlined and not visible to reflection.

    <DynamicDependency(GetType(IniLikeDefaults))>
    Public Shared ReadOnly sIniContent As String


## setting values

    Sub SetSettingsString(sName As String, value As String, Optional bRoam As Boolean = False)
    Sub SetSettingsInt(sName As String, value As Integer, Optional bRoam As Boolean = False)
    Sub SetSettingsBool(sName As String, value As Boolean, Optional bRoam As Boolean = False)
    Sub SetSettingsString(sName, value.ToString(System.Globalization.CultureInfo.InvariantCulture), bRoam)
    Sub SetSettingsDate(sName As String, value As DateTimeOffset, Optional bRoam As Boolean = False)
    Sub SetSettingsCurrentDate(sName As String, Optional bRoam As Boolean = False)

## getting values

    Function GetSettingsString(sName As String, Optional sDefault As String = "") As String
    Function GetSettingsInt(sName As String, Optional iDefault As Integer = 0) As Integer
    Function GetSettingsBool(sName As String, Optional bDefault As Boolean = False) As Boolean
    Function GetSettingsLong(sName As String, Optional iDefault As Long = 0) As Long
    Function GetSettingsDate(sName As String, Optional sDefault As String = "") As DateTimeOffset
    Function GetSettingsDate(sName As String, dDefault As DateTimeOffset) As DateTimeOffset


## settings helper functions    
    Function IsSettingsDateOlder(sName As String, howOld As TimeSpan) As Boolean // since x.0.5
    Function AppendSettingsString(sName As String, value As String, Optional bRoam As Boolean = False) // since x.0.10
    Function ToggleSettingsBool(sName As String, Optional bRoam As Boolean = False) // since x.0.10
    Function AddSettingsInt(sName As String, delta As Integer, Optional iDefault As Integer = 0, Optional bRoam As Boolean = False) // since x.0.10
    Function AddSettingsLong(sName As String, delta As Long, Optional iDefault As Long = 0, Optional bRoam As Boolean = False) // since x.0.10


## some other helpers
These helpers works only for desktop, but not works for .Net Standard 1.4 

    Function GetAppName() As String
    Function TryDetectAppIsDebug As boolean
    Function GetDesktopLocalSettingsDirname() As String
    Function GetDesktopRoamingSettingsDirname() As String
    Function IsConfigured // since 5.x, =True after initialization

# providers

## JsonRwConfiguration
Difference with Microsoft's implementation:
* Microsoft's implementation doesn't work in .Net Standard 1.4, so it cannot be used on phones
* Ms version is read-only
* limit of this implementation: no tree of values, only flat version
* we can have two files for values - local and roaming
* on reading, local values overrrides roaming values

        IConfigurationBuilder.AddJsonRwSettings(sPathnameLocal As String, sPathnameRoam As String, Optional bReadOnly As Boolean = False)

At least one pathname should be not null.

e.g.
    
        oBuilder.AddJsonRwSettings(Windows.Storage.ApplicationData.Current.LocalFolder.Path, Windows.Storage.ApplicationData.Current.RoamingFolder.Path);

For .Net Standard 2.0 and above, you can also use simpler form:

       oBuilder.AddJsonRwSettings(bUseTemp As Boolean, bUseLocal As Boolean, bUseRoam As Boolean, Optional bReadOnly As Boolean = False);


## IniDefaultsConfigurationProvider
Difference with Microsoft's implementation:
* ctor uses not file name, but file content - e.g. on Android we have no files extracted from installation package
* .Set is converted to .Remove, important escpecially when used in pack with my others ConfigurationProviders which react for [roam] prefix

        IConfigurationBuilder.AddIniReleaseDebugSettings(sIniContent As String, bUseDebug As Boolean)

e.g.

    #if DEBUG
    oBuilder = oBuilder.AddIniRelDebugSettings("...", true)
    #else
    oBuilder = oBuilder.AddIniRelDebugSettings("...", false)
    #endif


## EnvironmentVariablesROConfigurationProvider
Difference with Microsoft's implementation:
* Microsoft's implementation doesn't work in .Net Standard 1.4, so it cannot be used on phones
* .Set is converted to .Remove, important escpecially when used in pack with my others ConfigurationProviders which react for [roam] prefix

        IConfigurationBuilder.AddEnvironmentVariablesROConfigurationSource(sPrefix As String, oDict As System.Collections.IDictionary)

e.g.

    oBuilder.AddEnvironmentVariablesROConfigurationSource(Windows.ApplicationModel.Package.Current.DisplayName, Environment.GetEnvironmentVariables())

(Environment.GetEnvironmentVariables() is visible in UWP app, but not in .Net Standard 1.4)

## CommandLineROConfigurationProvider
Difference with Microsoft's implementation:
* no tree of values
* .Set is converted to .Remove, important escpecially when used in pack with my others ConfigurationProviders which react for [roam] prefix

        IConfigurationBuilder.AddCommandLineRO(aArgs As List(Of String))

e.g.

    oBuilder = oBuilder.AddCommandLineRO(Environment.GetCommandLineArgs.ToList)

(Environment.GetCommandLineArgs() is visible in UWP app, but not in .Net Standard 1.4)


For UWP, you can use Nuget pkar.UWP.config (which can use settings from UWP ApplicationData, and provides nice extensions for storing/retrieving UI data)
