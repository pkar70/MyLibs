
Imports System.Runtime.CompilerServices
Imports Microsoft
Imports pkar.DotNetExtensions
Imports pkar.UI.Extensions

Partial Public Module LogExtensions


#Region "SettingsString 'appFailData' handling"

    <Extension()>
    Public Async Function CrashMessageShowAsync(ByVal oWindow As Window) As Task

        Dim sTxt As String = pkar.Log.CrashMessageReset
        If sTxt = "" Then Return

        If Await oWindow.DialogBoxYNAsync("FAIL messages:" & vbCrLf & sTxt) Then
            sTxt.SendToClipboard
        End If

    End Function

#End Region

#Region "eventlog or similar persistence"

    <Extension()>
    Private Async Function CheckEventLogAsyncInt(ByVal oUIitem As FrameworkElement) As Task
        'za duże opóźnienie by zawsze testować, to musi być "on demand"

#If NETFX_CORE Then
        return ' nie ma takiej mozliwosci
#ElseIf PK_WPF Then


        Dim lastExit As DateTimeOffset = NetConfigs.GetSettingsDate("lastAppExit", "1700.01.01 10:10:10")
        Dim lastStart As DateTimeOffset = NetConfigs.GetSettingsDate("lastAppStart", "1700.01.01 10:10:10")

        NetConfigs.SetSettingsDate("lastAppStart", Date.Now)

        If lastExit > lastStart Then Return

        Dim appname As String = GetAppName() & ".exe"

        Using log As New EventLog("Application", ".", ".NET Runtime")

            Dim listka = From c As EventLogEntry In log.Entries
                         Where c.EntryType = EventLogEntryType.Error AndAlso
                                (c.InstanceId And &HFFFF) = 1026 AndAlso
                                c.TimeGenerated > lastExit

            For Each wpis As EventLogEntry In From c In listka Order By c.TimeGenerated Descending

                Dim tekst As String = wpis.Message

                If Not tekst.ContainsCI(appname) Then Continue For
                tekst.SendToClipboard
                Await oUIitem.MsgBoxAsync("Fail message (also in Clip): " & vbCrLf & tekst)
                Exit For
            Next

        End Using
#End If
    End Function

    <Extension()>
    Private Async Function CheckEventLogAsync(ByVal oWindow As Window) As Task
        Await oWindow.CheckEventLogAsyncInt
    End Function

    <Extension()>
    Public Async Function CheckEventLogAsync(ByVal oPage As Page) As Task
        Await oPage.CheckEventLogAsyncInt
    End Function


#If PK_WPF Then

    Private Function GetAppName() As String
        Dim sAssemblyFullName = System.Reflection.Assembly.GetEntryAssembly().FullName
        Dim oAss As New System.Reflection.AssemblyName(sAssemblyFullName)
        Return oAss.Name
    End Function

#End If

#End Region

#Region "okienko logu"

    <Extension()>
    Public Sub AttachLogTextBox(ByVal oTextBox As TextBox, Optional ByVal maxlines As Integer = 5000)
        oTextBox.Text = pkar.Log.GetLogAsString(maxlines)

        AddHandler pkar.Log.LogAppendedStruct,
            Sub(x)
                Try
                    oTextBox.Text &= x.ToString & vbCrLf
                Catch ex As Exception
                    ' jakby nie było okienka, to nie ma co robić
                End Try
            End Sub
    End Sub

    'Private NewLogEntryHandler = Sub(sender As Object, args As EventArgs)
    '                                 Console.WriteLine("Hello")
    '                             End Sub

    '<Extension()>
    'Public Sub DetachLogTextBox(ByVal oTextBox As TextBox)

    '    RemoveHandler pkar.Log.LogAppendedStruct,
    '        Sub(x)
    '            Try
    '                oTextBox.Text.Append(x.ToString & vbCrLf)
    '            Catch ex As Exception
    '                ' jakby nie było okienka, to nie ma co robić
    '            End Try
    '        End Sub
    'End Sub



    <Extension()>
    Public Sub ShowLogWindow(ByVal parentWindow As Window)

        Dim oClearButton As New Button With {
            .Content = "❌",
            .ToolTip = "Clear Log",
            .Margin = New Thickness(5)
        }

        Dim oCopyButton As New Button With {
            .Content = "🗎",
            .ToolTip = "Copy to Clipboard",
            .Margin = New Thickness(5)
        }

        Dim oStackPanel As New StackPanel With {
            .Orientation = Orientation.Horizontal,
            .HorizontalAlignment = HorizontalAlignment.Right
        }

        oStackPanel.Children.Add(oClearButton)
        oStackPanel.Children.Add(oCopyButton)

        Dim oTextBox As New TextBox With {
            .Margin = New Thickness(10),
            .HorizontalAlignment = HorizontalAlignment.Stretch,
            .VerticalAlignment = VerticalAlignment.Stretch,
            .AcceptsReturn = True,
            .IsReadOnly = True,
            .TextWrapping = TextWrapping.Wrap
        }

        Dim oGrid As New Grid With {
            .Margin = New Thickness(10),
            .HorizontalAlignment = HorizontalAlignment.Stretch,
            .VerticalAlignment = VerticalAlignment.Stretch
        }
        Grid.SetRow(oStackPanel, 0)
        Grid.SetRow(oTextBox, 1)
        oGrid.Children.Add(oStackPanel)
        oGrid.Children.Add(oTextBox)

        Dim oWindow As New Window With {
            .Title = "Log Viewer",
            .Width = 800,
            .Height = 600,
            .Content = oGrid,
            .WindowStyle = WindowStyle.SingleBorderWindow,
            .Owner = parentWindow
        }

        oWindow.Show()

        oTextBox.AttachLogTextBox
    End Sub

    '        ' obsługa okienka z bieżącym logiem, z możliwością przeszukiwania, czyszczenia, kopiowania do schowka

    '.ShowLogWnd(Window parent) - textbox z logiem, search, clear
    'mogloby wykorzystywac .Net logging, ale i tak trzeba byloby robic Do tego okna wlasne

    '.ShowSettings -UI, list(module name z reflection, poziom), zapisywane lokalnie przy Init (bez storage)

#End Region



End Module

