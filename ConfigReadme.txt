

pkar.Netconfigs (since 3.x)
 wspólne: Newtonsoft.Json 13.0.4
 a) target .NetStandard 1.4: Microsoft.Extensions.Configuration.Binder 1.1.2	[NETSTANDARD1_4]
 b) target .NetStandard 2.0: Microsoft.Extensions.Configuration 7.0.0			[NETSTANDARD2_0]
 c) target .Net 7.0-windows: Microsoft.Extensions.Configuration 7.0.0, with UI extensions (for WPF)
 d) target .Net 7.0-windows10.0.19041.0: same as (c), but with UI extensions (for WinUI3, Uno Windows, MAUI Windows)
 e) target .Net 9.0-android: dla Uno/MAUI Android, dla Uno nie mo¿e byæ mniej ni¿ 9.0
 f) target .Net 9.0-ios: dla Uno/MAUI iOS, dla Uno nie mo¿e byæ mniej ni¿ 9.0
 g) target net9.0-browserwasm7.0: dla Uno/MAUI Blazor WebAssembly, dla Uno nie mo¿e byæ mniej ni¿ 9.0, no i 7.0 to nr SKD czy jakoœ tak

 Wersje
 * 1.x: dla .Net Standard 1.4
 * 2.x: dla .Net Standard 2.0
 * 3.x: po³¹czenie wersji 1.x i 2.x w multitarget
 * 5.x: po³¹czenie 3.x z mo¿liwymi UI, czyli WPF, WinUI3, Uno Windows

pkar.UI.Config.shared
* configExtensions, z #if, to co jest wspólne dla wszystkich UI
* ConfigsDesktop, dla !UWP, ale zadzia³a tylko na Windows (WPF, WinUI, Uno, MAUI)

pkar.Wpf.Config
* nuget: pkar.NetConfig
* shared: pkar.UI.Config.shared

pkar.Uwp.Configs
* nuget: pkar.NetConfig
* shared: pkar.UI.Config.shared
* local: configUWP	

pkar.Uno6.Configs
* nuget: pkar.NetConfig
* shared: pkar.UI.Config.shared

MAUI?

wpf_test_config jest do sprawdzania autoinit
autoinit nie dzia³a w ramach NTest!

Próba Uno6 w wersji VB:
1>H:\Home\PIOTR\VStudio\_Vs2017\MyLibs\pkar.Uno6.vbConfigs\obj\Debug\net9.0-android\__Microsoft.Android.Resource.Designer.cs(1,1): error BC30035: Syntax error.