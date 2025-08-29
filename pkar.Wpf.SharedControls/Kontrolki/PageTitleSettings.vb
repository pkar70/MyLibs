Imports System.Windows.Input
Imports pkar.UI.Extensions
Imports pkar.DotNetExtensions

'Namespace Global.pkar.UI.SharedControls

#If NETFX_CORE Then
Public NotInheritable Class PageTitleSettings
#Else
Public Class PageTitleSettings
#End If
    Inherits StackPanel

    ''' <summary>
    ''' Przełączenie trybu DEBUG (false: tylko numer wersji, true: także data).
    ''' </summary>
    Public Property Debug As Boolean
        Set(value As Boolean)
            _AsDebug = value
#If PK_WPF Then
            _version.AsAppVers(_AsDebug)
#Else
            AsAppVers(_version, _AsDebug)
#End If
        End Set
        Get
            Return _AsDebug
        End Get
    End Property

    ''' <summary>
    ''' Zmiana tytułu strony. Default: "Settings".
    ''' </summary>
    Public Property Text As String
        Get
            Return _title.Text
        End Get
        Set(value As String)
            _title.Text = value
        End Set
    End Property

    ''' <summary>
    ''' Ukrywa wersję aplikacji (default: false).
    ''' </summary>
    Public Property HideVersion As Boolean
        Get
            Return _version.Visibility = Visibility.Collapsed
        End Get
        Set(value As Boolean)
            _version.Visibility = If(value, Visibility.Collapsed, Visibility.Visible)
        End Set
    End Property

    ''' <summary>
    ''' Włącza/wyłącza możliwość otwarcia menu po 3 kliknięciach w tytuł.
    ''' </summary>
    Public Property DisableMenu As Boolean


    ''' <summary>
    ''' Lista ukrytych komend, które będą dostępne w menu po 3 kliknięciach.
    ''' </summary>
    ''' <remarks>Komendy oddzielone są znakiem "|".</remarks>
    Public Property HiddenCommands As String

    Private _title As New TextBlockPageTitle With {.Text = "Settings"}
    Private _version As New TextBox
    Private _lastClick As DateTime = DateTime.MinValue
    Private _clickCount As Integer = 0
    Private _AsDebug As Boolean = False

#If PK_WPF Then
    Public Overrides Sub OnApplyTemplate()
        MyBase.OnApplyTemplate()

        Me.Children.Clear()
        Me.Children.Add(_title)
        Me.Children.Add(_version)

        _version.AsAppVers(_AsDebug)

#If PK_WPF Then
        AddHandler _title.MouseDown, AddressOf Title_MouseDown
        AddHandler _title.MouseRightButtonDown, AddressOf Title_RightMouse
#Else
        AddHandler _title.Tapped, AddressOf Title_MouseDown
        AddHandler _title.RightTapped, AddressOf Title_RightMouse
#End If
        Try
            _menuForcePolish.IsChecked = Global.pkar.NetConfigs.GetSettingsBool("HiddenForcePolish")
        Catch ex As Exception
            ' jakby nie było zainicjalizowane
        End Try
        AddHandler _menuForcePolish.Click, AddressOf MenuForcePolish_Click
    End Sub
#End If

    ' bez New jest puste jak się wykorzystuje potem
    Public Sub New()
        MyBase.New()

        System.Diagnostics.Debug.WriteLine("PageTitleSettings:New")

        Me.Children.Clear()
        Me.Children.Add(_title)
        Me.Children.Add(_version)

        System.Diagnostics.Debug.WriteLine("PageTitleSettings:New, setting TextBox as appvers")
#If PK_WPF Then
        _version.AsAppVers(_AsDebug)
#Else
        AsAppVers(_version, _AsDebug)
#End If

        System.Diagnostics.Debug.WriteLine("PageTitleSettings:New, adding handlers")
#If PK_WPF Then
        AddHandler _title.MouseDown, AddressOf Title_MouseDown
        AddHandler _title.MouseRightButtonDown, AddressOf Title_RightMouse
#Else
        AddHandler _title.Tapped, AddressOf Title_MouseDown
        AddHandler _title.RightTapped, AddressOf Title_RightMouse
#End If

        System.Diagnostics.Debug.WriteLine("PageTitleSettings:New, setting initial checked")
        Try
            _menuForcePolish.IsChecked = Global.pkar.NetConfigs.GetSettingsBool("HiddenForcePolish")
            ' nie ma Settings, więc nie włączamy reagowania na kliknięcia
            AddHandler _menuForcePolish.Click, AddressOf MenuForcePolish_Click
        Catch ex As Exception
            ' nie ma configu, więc nie ustawiamy nic
        End Try

    End Sub

#If PK_WPF Then
    Private _menuForcePolish As New MenuFlyoutItem With {.Header = "force polish", .IsCheckable = True}
#Else
    Private _menuForcePolish As New ToggleMenuFlyoutItem With {.Text = "force polish"}

#End If
    Private Sub MenuForcePolish_Click(sender As Object, e As RoutedEventArgs)
        _menuForcePolish.IsChecked = Not _menuForcePolish.IsChecked
        Global.pkar.NetConfigs.SetSettingsBool("HiddenForcePolish", _menuForcePolish.IsChecked)
    End Sub

#If PK_WPF Then
    Private Sub Title_RightMouse(sender As Object, e As MouseButtonEventArgs)
#Else
    Private Sub Title_RightMouse(sender As Object, e As RightTappedRoutedEventArgs)
#End If
        System.Diagnostics.Debug.WriteLine("PageTitleSettings:Right mouse")

        If _clickCount < 3 Then
            System.Diagnostics.Debug.WriteLine("PageTitleSettings:Right mouse, <3 clicks")
            Return
        End If

        If DisableMenu Then
            System.Diagnostics.Debug.WriteLine("PageTitleSettings:Right mouse, menu disabled")
            Return
        End If

        ' od 3 można otworzyć menu
        Dim menu As New MenuFlyout
        menu.Items.Add(New MenuFlyoutItem() With {.Text = "Tajemnice:"})
#If PK_WPF Then
        menu.Items.Add(New Separator())
#Else
        menu.Items.Add(New MenuFlyoutSeparator())
#End If

        menu.Items.Add(_menuForcePolish)


        If _clickCount > 3 AndAlso Not String.IsNullOrWhiteSpace(HiddenCommands) Then
            System.Diagnostics.Debug.WriteLine("PageTitleSettings:Right mouse, creating menu")
            Dim cmds As String() = HiddenCommands.Split("|")
            For Each cmd As String In cmds
#If PK_WPF Then
                Dim item As New MenuFlyoutItem With {.Header = cmd, .IsCheckable = True}
#Else
                Dim item As New ToggleMenuFlyoutItem With {.Text = cmd}
#End If
                Dim settname As String = "Hidden" & cmd.Replace(" ", "")
                item.IsChecked = Global.pkar.NetConfigs.GetSettingsBool(settname)
                AddHandler item.Click, Sub(s, args)
                                           Global.pkar.NetConfigs.SetSettingsBool(settname, Not Global.pkar.NetConfigs.GetSettingsBool(settname, False))
                                           RaiseEvent OptionChanged(item, args)
                                       End Sub
                menu.Items.Add(item)
            Next
        End If

#If PK_WPF Then
        menu.PlacementTarget = _title
        menu.IsOpen = True
#Else
System.Diagnostics.Debug.WriteLine("PageTitleSettings:Right mouse, opening menu")
menu.ShowAt(_title)
#End If
    End Sub

#If PK_WPF Then
    Private Sub Title_MouseDown(sender As Object, e As MouseButtonEventArgs)
#Else
    Private Sub Title_MouseDown(sender As Object, e As TappedRoutedEventArgs)
#End If


        If DisableMenu Then
            System.Diagnostics.Debug.WriteLine("PageTitleSettings:Left mouse, but DisableMenu")
            Return
        End If

        If _clickCount = 0 Then
            _clickCount = 1
            _lastClick = DateTime.Now
            System.Diagnostics.Debug.WriteLine("PageTitleSettings:Left mouse, first click, setting _lastclick to  " & _lastClick.ToExifString)
            Return
        End If


        If _lastClick.AddSeconds(1) < DateTime.Now Then
            System.Diagnostics.Debug.WriteLine("PageTitleSettings:Left mouse, za długa przerwa, resetting click counter")
            _clickCount = 0
            Return
        End If

        _clickCount += 1
        _lastClick = DateTime.Now

        System.Diagnostics.Debug.WriteLine("PageTitleSettings:Left mouse, current clickcount=" & _clickCount)

    End Sub

#If NETFX_CORE Then
    Private Sub AsAppVers(oItem As TextBox, bDebug As Boolean)
        ' w tej formie, bo jakoś nie chce działać via Extension - więc przepisuję tutaj kod stamtąd

        'Public Sub AsAppVers(ByVal oItem As TextBox, bDebug As Boolean)
        oItem.FontSize = 10
        oItem.HorizontalAlignment = HorizontalAlignment.Center
        oItem.Margin = New Thickness(0, 5, 0, 10)
        oItem.BorderThickness = New Thickness(0)
        oItem.IsReadOnly = True

        '    Public Sub ShowAppVers(ByVal oItem As TextBox, bDebug As Boolean)
        Dim sTxt As String = GetAppVers()
        If bDebug Then sTxt &= " (debug " & GetBuildTimestamp(True) & ")"
        oItem.Text = sTxt
    End Sub
#End If

    ''' <summary>
    ''' Event raised in case of check/uncheck any option from menu. Sender is ToggleMenuFlyoutItem (UWP) / MenuFlyoutItem (WPF)
    ''' </summary>
    Public Event OptionChanged As RoutedEventHandler

End Class

'End Namespace

'#end if