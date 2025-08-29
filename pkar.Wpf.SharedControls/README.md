
Moje kontrolki uwspólniające UI

AppBarButtOpenWeb.vb	AppBarButton, z ikonką Controls.Symbol.Globe, i otwierająca stronę *Uri* w domyślnej przeglądarce
BrowseFileFolder.vb		Grid z TextBox z Path (Width=*) oraz buttonem (Width=Auto). *BoxReadOnly*, *DefaultStartDir*, *UseFileOpen*, *UseFileSave*, *UseFolder*, *FileTypesList*, *FileTypesString*, *ValueChanged*, *SetSettingsString*, *GetSettingsString*
ButtonAddEntry.vb		Button z ikoną Controls.Symbol.Add, tooltipem "Add entry"
ButtonLeftContext.vb
ButtonOkSave.vb			Button z OK i tooltipem
ButtonPopupmenu.vb
GridedTextBox.vb
IconUnicode.vb
MenuItemIcon.vb
MenuVertical.vb
PageTitleSettings.vb	Debug, Text, HideVersion, DisableMenu, HiddenCommands. Nie zadziała w MainPage, bo wtedy podczas NEW jeszcze nie ma Settings.
SliderWithHdr.xaml.vb	Minimum, Maximum, Header, *Sufix* (w TextBox po wartości dopisywany), Value, SetSettingsInt, GetSettingsInt
StretchedGrid.vb		Cols, Rows, AutoRows
StretchedGridBlue.vb
StretchedListView.vb	BlueItems // since 1.0.10, ^F and ^C
TabledTBox.vb
TextBlockAppVersion.vb
TextBlockPageTitle.vb
TimeEntry.xaml
TimeEntry.xaml.vb
UserDateRange.xaml.vb
UserPropSelector.vb - nie umie Dumpować obiektów/list, bo to wymaga BaseStruct, a wolałem tego nie dodawać

Oraz

				UWP	WinUI3	MAUI	WPF
AppBarButton	+	+				(symulacja)
CommandBar		+	+				(symulacja)
MenuFlyout		+	+				(alias)
MenuFlyoutItem	+	+				(alias)
Button			+	+				(symulacja)
ProgressRing	+	+				(symulacja)
StorageFolder	+	?				(symulacja)
SymbolIcon		+	?				(symulacja)

Pozostaje TextBox z Headerem

Uwaga: pkar.Wpf.SharedControls itp. jako package name, ale pkar.UI.SharedControls jako assembly name, żeby taki sam był w XAML:
xmlns:pksc="clr-namespace:pkar.UI.SharedControls;assembly=pkar.UI.SharedControls"