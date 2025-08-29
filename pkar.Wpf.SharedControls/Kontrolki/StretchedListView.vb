Imports pkar.DotNetExtensions

#If Not NETFX_CORE And Not PK_WPF Then
' assume WinUI3
Imports Microsoft.UI.Xaml
#End If

#If PK_WPF Then
Imports WinControls = System.Windows.Controls
#End If

' zamiennik dla:
'<ListView ...  >
'<ListView.ItemContainerStyle>
'<Style TargetType = "ListViewItem" >
'                    <Setter Property="HorizontalContentAlignment" Value="Stretch"/>
'                </Style>
'            </ListView.ItemContainerStyle>

Imports pkar.UI.Extensions


''' <summary>
''' Daje Stretch, a jak BlueItems, to także ramki
''' </summary>
#If NETFX_CORE Then
Public NotInheritable Class StretchedListView
#Else
Partial Public Class StretchedListView
#End If

    Inherits WinControls.ListView

    ''' <summary>
    ''' set to FALSE if you don't want blue frame 
    ''' </summary>
    ''' <returns></returns>
    Public Property BlueItems As Boolean

    'Public Event CmdCopy As ExecutedRoutedEventHandler
    'Public Event CmdFind As ExecutedRoutedEventHandler


    Public Sub New()
        MyBase.New

        'InitializeComponent()

        ' WinUI3/UWP KeyboardAccelerator

        Dim copyBinding As New CommandBinding(ApplicationCommands.Copy)
        AddHandler copyBinding.CanExecute, AddressOf CmdCopy_CanExecute
        AddHandler copyBinding.Executed, AddressOf CmdCopy_Executed
        Me.CommandBindings.Add(copyBinding)

        Me.InputBindings.Add(New KeyBinding(ApplicationCommands.Copy, Key.C, ModifierKeys.Control))


        Dim findBinding As New CommandBinding(ApplicationCommands.Find)
        AddHandler findBinding.CanExecute, AddressOf CmdFind_CanExecute
        AddHandler findBinding.Executed, AddressOf CmdFind_Executed
        Me.CommandBindings.Add(findBinding)

        Me.InputBindings.Add(New KeyBinding(ApplicationCommands.Find, Key.F, ModifierKeys.Control))

    End Sub


#If PK_WPF Then
    Public Overrides Sub OnApplyTemplate()
#Else
    Protected Overrides Sub OnApplyTemplate()
#End If
        MyBase.OnApplyTemplate()

        Dim stylesetter As New Style(GetType(Controls.ListViewItem))
        stylesetter.Setters.Add(New Setter(HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch))

        If BlueItems Then
#If PK_WPF Then
            stylesetter.Setters.Add(New Setter(BorderBrushProperty, New Media.SolidColorBrush(Media.Colors.Blue)))
#Else
            stylesetter.Setters.Add(New Setter(BorderBrushProperty, New Media.SolidColorBrush(Windows.UI.Colors.Blue)))
#End If
            stylesetter.Setters.Add(New Setter(BorderThicknessProperty, New Thickness(1)))
            stylesetter.Setters.Add(New Setter(MarginProperty, New Thickness(0, 1, 0, 1)))
        End If

        Me.ItemContainerStyle = stylesetter

#If PK_WPF Then
        Me.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled)
#End If
    End Sub


    Private Async Sub CmdFind_Executed(sender As Object, e As ExecutedRoutedEventArgs)

        Dim mask As String = Await Me.InputBoxAsync("Find:")
        If String.IsNullOrWhiteSpace(mask) Then Return
        If mask.Length < 3 Then Return

        Dim firstItem As Boolean = True

        For Each dataItem In SelectedItems
            Dim container = TryCast(ItemContainerGenerator.ContainerFromItem(dataItem), ListViewItem)
            If container Is Nothing Then Continue For

            Dim line As String = ExtractTextFromVisualTree(container)
            If line.ContainsCI(mask) Then

                If SelectionMode = SelectionMode.Single Then
                    container.IsSelected = True
                    ScrollIntoView(container)
                    Exit For
                End If

                ' multiselect
                If firstItem Then SelectedItems.Clear()
                SelectedItems.Add(container)
                If firstItem Then ScrollIntoView(container)
                firstItem = False
            End If
        Next
    End Sub

    Private Sub CmdFind_CanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
        e.CanExecute = SelectedItems.Count > 0
    End Sub

    Private Sub CmdCopy_Executed(sender As Object, e As ExecutedRoutedEventArgs)
        Dim sb As New Text.StringBuilder()

        '' Nagłówki kolumn — dostosuj do własnych nazw
        'sb.AppendLine("Imię" & vbTab & "Wartość" & vbTab & "Data" & vbTab & "Opcja" & vbTab & "Poziom")

        For Each dataItem In SelectedItems
            Dim container = TryCast(ItemContainerGenerator.ContainerFromItem(dataItem), ListViewItem)
            If container Is Nothing Then Continue For

            Dim line As String = ExtractTextFromVisualTree(container)
            sb.AppendLine(line)
        Next

        Clipboard.SetText(sb.ToString())

    End Sub

    Private Sub CmdCopy_CanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
        e.CanExecute = SelectedItems.Count > 0
    End Sub


    Private Shared Function ExtractTextFromVisualTree(parent As DependencyObject) As String
        Dim sb As New Text.StringBuilder()

        Dim count As Integer = Windows.Media.VisualTreeHelper.GetChildrenCount(parent)
        For i As Integer = 0 To count - 1
            Dim child = Windows.Media.VisualTreeHelper.GetChild(parent, i)

            Select Case True
                Case TypeOf child Is TextBlock
                    Dim tb = CType(child, TextBlock)
                    sb.Append(tb.Text & vbTab)

                Case TypeOf child Is TextBox
                    Dim txt = CType(child, TextBox)
                    sb.Append(txt.Text & vbTab)

                Case TypeOf child Is ComboBox
                    Dim cb = CType(child, ComboBox)
                    sb.Append(cb.Text & vbTab)

                Case TypeOf child Is CheckBox
                    Dim chk = CType(child, CheckBox)
                    sb.Append(If(chk.IsChecked, "YES", "NO") & vbTab)

                Case TypeOf child Is DatePicker
                    Dim dp = CType(child, DatePicker)
                    sb.Append(If(dp.SelectedDate.HasValue, dp.SelectedDate.Value.ToString("yyyy-MM-dd"), "") & vbTab)

                'Case TypeOf child Is RadioButton
                '    Dim rb = CType(child, RadioButton)
                '    If rb.IsChecked Then sb.Append(rb.Content.ToString() & vbTab)

                Case TypeOf child Is Slider
                    Dim sl = CType(child, Slider)
                    sb.Append(sl.Value.ToString("0.##") & vbTab)

                    ' pierwszy będzie np. border, i trzeba wleźć głębiej
                Case Else
                    Dim nested = ExtractTextFromVisualTree(child)
                    If Not String.IsNullOrWhiteSpace(nested) Then
                        sb.Append(nested)
                    End If
            End Select
        Next

        Return sb.ToString().TrimEnd(vbTab.ToCharArray())
    End Function


End Class
