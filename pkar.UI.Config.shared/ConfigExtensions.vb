

' z head multitarget nie robimy NETSTANDARD - czyli .Net Std nas wtedy nie interesuje
#If Not NETSTANDARD1_4_OR_GREATER Then

#Region "importy"

' wspólne - zawsze
Imports VBlib = pkar.Netconfigs
Imports System.Runtime.CompilerServices
Imports System.Windows
Imports System.IO
Imports System.Text
Imports System.Reflection

' importy zależne od platformy

#If NETFX_CORE Then
Imports Windows.Foundation.Metadata
#ElseIf PK_WPF Then
Imports System.Windows.Controls
Imports System.Windows.Controls.Primitives
' rename, tak by działały extension z UWP dla WPF
Imports CalendarDatePicker = System.Windows.Controls.Calendar
Imports System.Windows.Documents
Imports System.Windows.Media

#ElseIf ANDROID OrElse IOS Then
Imports Windows.UI.Xaml
Imports Windows.UI.Xaml.Controls
Imports Windows.UI.Xaml.Controls.Primitives

#Else
' WINUI + Uno Win (PK_WINUI), Uno/MAUI non Win (PK_PLAIN7)
Imports Microsoft.UI.Xaml
Imports Microsoft.UI.Xaml.Controls
Imports Microsoft.UI.Xaml.Controls.Primitives
#End If

#End Region


#If Not NETFX_CORE Then
    ' to jest pusta definicja, żeby mógł być <DefaultOverload> podany - nie można go #IF zrobić, bo to nie działa
    ' dla wszystkiego poza NETFX_CORE
    <AttributeUsage(AttributeTargets.Method)>
    Public Class DefaultOverloadAttribute
        Inherits Attribute
    End Class

#End If

#Region "pomocnicze dla XAML"


#If Not NETFX_CORE Then
    ' bo: Type 'pkar.UI.Configs.UI.Configs.SettingsBindableAttribute' is a custom attribute. Custom attributes cannot be exported.
    <AttributeUsage(AttributeTargets.Class Or AttributeTargets.Method, AllowMultiple:=False)>
    Public Class SettingsBindableAttribute
        Inherits Attribute

        Public ReadOnly Kind As SettingsKind

        Public Sub New(kind As SettingsKind)
            Me.Kind = kind
        End Sub

    End Class
#End If

#Region "SettingsKind"
Public Enum SettingsKind
        Auto       ' domyślnie: Text→String, Value→Double, IsChecked→Bool, Date→Date
        [String]
        [Double]
        [Int]
        [Bool]
        [Date]
        None       ' wyłącza obsługę
    End Enum

    ' Exporting inheritable types is not supported. Please mark type 'pkar.UI.Configs.UI.Configs.Settings' as NotInheritable. (dla UWP)
    Public NotInheritable Class Settings

#If NETFX_CORE Then
        Public Shared Function GetKind(obj As DependencyObject) As SettingsKind
            Return SettingsKind.Auto
        End Function
#Else

        Public Shared ReadOnly KindProperty As DependencyProperty =
        DependencyProperty.RegisterAttached(
            "Kind",
            GetType(SettingsKind),
            GetType(Settings),
            New PropertyMetadata(SettingsKind.Auto)
        )

        Public Shared Sub SetKind(obj As DependencyObject, value As SettingsKind)
            obj.SetValue(KindProperty, value)
        End Sub

        Public Shared Function GetKind(obj As DependencyObject) As SettingsKind
            Return CType(obj.GetValue(KindProperty), SettingsKind)
        End Function
#End If
    End Class

#End Region

#End Region
    Partial Public Module Extensions

#Region "pojedyczne kontrolki"

#Region "text block"

        ' WPF: Object » DispatcherObject » DependencyObject » Visual » UIElement » FrameworkElement » TextBlock
        ' UWP: Object » DependencyObject » UIElement » FrameworkElement » TextBlock

        ''' <summary>
        ''' Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As TextBlock)
            oItem.GetSettingsString("", "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use empty string as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As TextBlock, sName As String)
            oItem.GetSettingsString(sName, "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use given default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="sDefault">default value</param>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As TextBlock, sName As String, sDefault As String)
            If sName = "" Then sName = oItem.Name
            Dim sTxt As String = VBlib.GetSettingsString(sName, sDefault)
            oItem.Text = sTxt
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As TextBlock)
            oItem.SetSettingsString("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As TextBlock, sName As String)
            oItem.SetSettingsString(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As TextBlock, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsString(sName, oItem.Text, useRoam)
        End Sub
#End Region

#Region "TextBox"


#Region "as string"
        ''' <summary>
        ''' Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <DefaultOverload>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As TextBox)
            oItem.GetSettingsString("", "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use empty string as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsString(ByVal oItem As TextBox, sName As String)
            oItem.GetSettingsString(sName, "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use given default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="sDefault">default value</param>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsString(ByVal oItem As TextBox, sName As String, sDefault As String)
            If sName = "" Then sName = oItem.Name
            Dim sTxt As String = VBlib.GetSettingsString(sName, sDefault)
            oItem.Text = sTxt
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsString(ByVal oItem As TextBox)
            oItem.SetSettingsString("", False)
        End Sub


        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsString(ByVal oItem As TextBox, sName As String)
            oItem.SetSettingsString(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsString(ByVal oItem As TextBox, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsString(sName, oItem.Text, useRoam)
        End Sub

#End Region

#Region "as int"

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsInt(ByVal oItem As TextBox)
            oItem.SetSettingsInt("", False, 1)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsInt(ByVal oItem As TextBox, sName As String)
            oItem.SetSettingsInt(sName, False, 1)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsInt(ByVal oItem As TextBox, sName As String, useRoam As Boolean)
            oItem.SetSettingsInt(sName, useRoam, 1)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming; using scaling
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        ''' <param name="dScale">scale factor; for storing double from currency, use scale 100</param>
        <Extension()>
        Public Sub SetSettingsInt(ByVal oItem As TextBox, sName As String, useRoam As Boolean, dScale As Double)
            If sName = "" Then sName = oItem.Name
            Dim dTmp As Double
            If Not Double.TryParse(oItem.Text, dTmp) Then Return
            dTmp *= dScale
            VBlib.SetSettingsInt(sName, dTmp, useRoam)
        End Sub

        ''' <summary>
        ''' Read setting and place it in UI, use 0 as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsInt(ByVal oItem As TextBox)
            oItem.GetSettingsInt("", 1)
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use 0 as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsInt(ByVal oItem As TextBox, sName As String)
            oItem.GetSettingsInt(sName, 1)
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use 0 as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="dScale">scale factor; for storing double from currency, use scale 100</param>
        <Extension()>
        Public Sub GetSettingsInt(ByVal oItem As TextBox, sName As String, dScale As Double)
            If sName = "" Then sName = oItem.Name
            Dim dTmp As Integer = VBlib.GetSettingsInt(sName)
            dTmp /= dScale
            oItem.Text = dTmp
        End Sub

#End Region
#Region "as double"


        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsDouble(ByVal oItem As TextBox)
            oItem.SetSettingsDouble("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsDouble(ByVal oItem As TextBox, sName As String)
            oItem.SetSettingsDouble(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsDouble(ByVal oItem As TextBox, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            Dim dTmp As Double
            If Not Double.TryParse(oItem.Text, dTmp) Then Return
            VBlib.SetSettingsDouble(sName, dTmp, useRoam)
        End Sub

        ''' <summary>
        ''' Read setting and place it in UI, use 0 as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsDouble(ByVal oItem As TextBox)
            oItem.GetSettingsDouble("")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use 0 as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsDouble(ByVal oItem As TextBox, sName As String)
            If sName = "" Then sName = oItem.Name
            oItem.Text = VBlib.GetSettingsDouble(sName)
        End Sub


#End Region

#End Region

#Region "RichEdit"
#If PK_WPF OrElse NETFX_CORE OrElse PK_WINUI Then

#If PK_WPF Then


        ''' <summary>
        ''' Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name. Preserve formatting.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As RichTextBox)
            oItem.GetSettingsString("", "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use empty string as default. Preserve formatting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As RichTextBox, sName As String)
            oItem.GetSettingsString(sName, "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use given default. Preserve formatting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="sDefault">default value</param>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As RichTextBox, sName As String, sDefault As String)
            If sName = "" Then sName = oItem.Name
            Dim sTxt As String = VBlib.GetSettingsString(sName, sDefault)
            FlowDocumentFromString(oItem.Document, sTxt)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name. Preserve formatting.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As RichTextBox)
            oItem.SetSettingsString("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Preserve formatting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As RichTextBox, sName As String)
            oItem.SetSettingsString(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming. Preserve formatting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As RichTextBox, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsString(sName, FlowDocumentToString(oItem.Document), useRoam)
        End Sub

        Private Function FlowDocumentToString(doc As FlowDocument) As String
            Dim range As New TextRange(doc.ContentStart, doc.ContentEnd)
            Using ms As New MemoryStream()
                range.Save(ms, DataFormats.Xaml)
                Return Encoding.UTF8.GetString(ms.ToArray())
            End Using
        End Function

        Private Sub FlowDocumentFromString(doc As FlowDocument, xaml As String)

            ' bez tego by nie zadziałało - nie wyczyściło by się
            If String.IsNullOrWhiteSpace(xaml) Then
                doc.Blocks.Clear()
                Return
            End If

            Dim range As New TextRange(doc.ContentStart, doc.ContentEnd)
            Using ms As New MemoryStream(Encoding.UTF8.GetBytes(xaml))
                range.Load(ms, DataFormats.Xaml)
            End Using
        End Sub

#ElseIf NETFX_CORE OrElse PK_WINUI Then

        ''' <summary>
        ''' Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name. Preserve formatting.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As RichEditBox)
            oItem.GetSettingsString("", "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use empty string as default. Preserve formatting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As RichEditBox, sName As String)
            oItem.GetSettingsString(sName, "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use given default. Preserve formatting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="sDefault">default value</param>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As RichEditBox, sName As String, sDefault As String)
            If sName = "" Then sName = oItem.Name
            Dim sTxt As String = VBlib.GetSettingsString(sName, sDefault)
            RichEditBoxFromString(oItem, sTxt)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name. Preserve formatting.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As RichEditBox)
            oItem.SetSettingsString("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Preserve formatting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As RichEditBox, sName As String)
            oItem.SetSettingsString(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming. Preserve formatting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As RichEditBox, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsString(sName, RichEditBoxToString(oItem), useRoam)
        End Sub


        Public Function RichEditBoxToString(reb As RichEditBox) As String
            Dim s As String = ""
            ' 0 = Windows.UI.Text.TextGetOptions.None, usuwa formatowanie
            ' 8192 = Windows.UI.Text.TextGetOptions.FormatRtf, zachowuje formatowanie
            reb.TextDocument.GetText(8192, s)
            Return s
        End Function

        Public Sub RichEditBoxFromString(reb As RichEditBox, text As String)
            reb.TextDocument.SetText(8192, text)
        End Sub

#End If
#End If

#End Region

#If Not PK_WPF Then
#Region "ToggleSwitch"

        ' UWP: FrameworkElement » Control » ToggleSwitch ,  z niczego nie dziedziczy

        ''' <summary>
        ''' Read setting and place it in UI, use FALSE as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsBool(ByVal oItem As ToggleSwitch)
            oItem.GetSettingsBool("", False)
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use FALSE as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsBool(ByVal oItem As ToggleSwitch, sName As String)
            oItem.GetSettingsBool(sName, False)
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use given default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="bDefault">default value</param>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsBool(ByVal oItem As ToggleSwitch, sName As String, bDefault As Boolean)
            If sName = "" Then sName = oItem.Name
            Dim bBool As Boolean = VBlib.GetSettingsBool(sName, bDefault)
            oItem.IsOn = bBool
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsBool(ByVal oItem As ToggleSwitch)
            oItem.SetSettingsBool("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsBool(ByVal oItem As ToggleSwitch, sName As String)
            oItem.SetSettingsBool(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsBool(ByVal oItem As ToggleSwitch, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsBool(sName, oItem.IsOn, useRoam)
        End Sub

#End Region
#End If

#Region "ToggleButton"

        ' WPF: Object » DispatcherObject » DependencyObject » Visual » UIElement » FrameworkElement » Control » ContentControl » ButtonBase » ToggleButton
        ' UWP: Object » DependencyObject » UIElement » FrameworkElement » Control » ToggleSwitch

        ' WPF: ToggleButton, CheckBox, RadioButton

        ''' <summary>
        ''' Read setting and place it in UI, use FALSE as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsBool(ByVal oItem As ToggleButton)
            oItem.GetSettingsBool("", False)
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use FALSE as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsBool(ByVal oItem As ToggleButton, sName As String)
            oItem.GetSettingsBool(sName, False)
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use given default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="bDefault">default value</param>
        <Extension()>
        Public Sub GetSettingsBool(ByVal oItem As ToggleButton, sName As String, bDefault As Boolean)
            If sName = "" Then sName = oItem.Name
            Dim bBool As Boolean = VBlib.GetSettingsBool(sName, bDefault)
            oItem.IsChecked = bBool
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsBool(ByVal oItem As ToggleButton)
            oItem.SetSettingsBool("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsBool(ByVal oItem As ToggleButton, sName As String)
            oItem.SetSettingsBool(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsBool(ByVal oItem As ToggleButton, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsBool(sName, oItem.IsChecked, useRoam)
        End Sub
#End Region

#If Not NETFX_CORE Then

        ' PK_WPF Or PK_WINUI Or PK_UNO

#Region "PasswordBox"
        ''' <summary>
        ''' Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As PasswordBox)
            oItem.GetSettingsString("", "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use empty string as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As PasswordBox, sName As String)
            oItem.GetSettingsString(sName, "")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use given default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="sDefault">default value</param>
        <Extension()>
        Public Sub GetSettingsString(ByVal oItem As PasswordBox, sName As String, sDefault As String)
            If sName = "" Then sName = oItem.Name
            Dim sTxt As String = VBlib.GetSettingsString(sName, sDefault)
            oItem.Password = sTxt
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As PasswordBox)
            oItem.SetSettingsString("", False)
        End Sub


        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As PasswordBox, sName As String)
            oItem.SetSettingsString(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsString(ByVal oItem As PasswordBox, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsString(sName, oItem.Password, useRoam)
        End Sub

#End Region

#End If

#Region "RangeBase (Slider etc.)"

        ' WPF: FrameworkElement » Control » RangeBase » Slider
        ' UWP: FrameworkElement » Control » RangeBase » Slider
        ' zmienić na RangeBase (ScrollBar, ProgressBar, Slider)

#Region "as int"

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsInt(ByVal oItem As RangeBase)
            oItem.SetSettingsInt("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsInt(ByVal oItem As RangeBase, sName As String)
            oItem.SetSettingsInt(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsInt(ByVal oItem As RangeBase, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsInt(sName, oItem.Value, useRoam)
        End Sub

        ''' <summary>
        ''' Read setting and place it in UI, use 0 as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsInt(ByVal oItem As RangeBase)
            oItem.GetSettingsInt("")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use 0 as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsInt(ByVal oItem As RangeBase, sName As String)
            If sName = "" Then sName = oItem.Name
            oItem.Value = VBlib.GetSettingsInt(sName)
        End Sub

#End Region
#Region "as double"

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsDouble(ByVal oItem As RangeBase)
            oItem.SetSettingsDouble("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsDouble(ByVal oItem As RangeBase, sName As String)
            oItem.SetSettingsDouble(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        <DefaultOverload>
        Public Sub SetSettingsDouble(ByVal oItem As RangeBase, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsDouble(sName, oItem.Value, useRoam)
        End Sub

        ''' <summary>
        ''' Read setting and place it in UI, use 0 as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsDouble(ByVal oItem As RangeBase)
            oItem.GetSettingsDouble("")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use 0 as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        <DefaultOverload>
        Public Sub GetSettingsDouble(ByVal oItem As RangeBase, sName As String)
            If sName = "" Then sName = oItem.Name
            oItem.Value = VBlib.GetSettingsDouble(sName)
        End Sub



#End Region

#End Region

#Region "ComboBox"

        ''' <summary>
        ''' Save UI content (index of selected item) in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsInt(ByVal oItem As Selector)
            oItem.SetSettingsInt("", False)
        End Sub

        ''' <summary>
        ''' Save UI content (index selected of item) in sName local setting.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsInt(ByVal oItem As Selector, sName As String)
            oItem.SetSettingsInt(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content (index selected of item) in sName locally or roaming.
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsInt(ByVal oItem As Selector, sName As String, useRoam As Boolean)
            If sName = "" Then sName = oItem.Name
            VBlib.SetSettingsInt(sName, oItem.SelectedIndex, useRoam)
        End Sub

        ''' <summary>
        ''' Read setting (index selected of item) and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsInt(ByVal oItem As Selector)
            oItem.GetSettingsInt("")
        End Sub

        ''' <summary>
        ''' Read setting (index selected of item) sName and place it in UI, use empty string as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsInt(ByVal oItem As Selector, sName As String)
            If sName = "" Then sName = oItem.Name
            Dim temp As Integer = VBlib.GetSettingsInt(sName)
            If temp < oItem.Items.Count Then
                oItem.SelectedIndex = temp
            Else
                oItem.SelectedIndex = -1
            End If
        End Sub

#End Region

#Region "CalendarDatePicker"

        ''' <summary>
        ''' Save UI content in sName local setting. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsDate(ByVal oItem As CalendarDatePicker)
            oItem.SetSettingsDate("", False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName local setting
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub SetSettingsDate(ByVal oItem As CalendarDatePicker, sName As String)
            oItem.SetSettingsDate(sName, False)
        End Sub

        ''' <summary>
        ''' Save UI content in sName setting, locally or roaming
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        ''' <param name="useRoam">True if value should be placed also in roaming settings</param>
        <Extension()>
        Public Sub SetSettingsDate(ByVal oItem As CalendarDatePicker, sName As String, useRoam As Boolean)
#If PK_WPF Then
            If oItem.SelectedDate Is Nothing Then Return
#Else
            If oItem.Date Is Nothing Then Return
#End If
            If sName = "" Then sName = oItem.Name

#If PK_WPF Then
            VBlib.SetSettingsDate(sName, oItem.SelectedDate.Value, useRoam)
#Else
            VBlib.SetSettingsDate(sName, oItem.Date.Value, useRoam)
#End If
        End Sub

        ''' <summary>
        ''' Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsDate(ByVal oItem As CalendarDatePicker)
            oItem.GetSettingsDate("")
        End Sub

        ''' <summary>
        ''' Read setting sName and place it in UI, use empty string as default
        ''' </summary>
        ''' <param name="sName">setting name (key)</param>
        <Extension()>
        Public Sub GetSettingsDate(ByVal oItem As CalendarDatePicker, sName As String)
            If sName = "" Then sName = oItem.Name
            Dim dDTOff As DateTimeOffset = VBlib.GetSettingsDate(sName)
#If PK_WPF Then
            oItem.SelectedDate = New Date(dDTOff.Ticks)
#Else
            oItem.Date = dDTOff
#End If

        End Sub

#End Region

#End Region

#Region "GetSetAll"



#Region "All tryb Legacy"

#If NETFX_CORE Then
        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsAllLegacy(page As Page)
            page.SetSettingsAllLegacy(Nothing)
        End Sub

        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        <Extension()>
        Public Sub SetSettingsAllLegacy(page As Page, excluded As String)
            page.SetSettingsAllLegacy(excluded, Nothing)
        End Sub


        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        ''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (saved), e.g. |item1|item2|. If empty, then all items would be saved</param>
        <Extension()>
        Public Sub SetSettingsAllLegacy(page As Page, excluded As String, included As String)
#Else
                ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        ''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (saved), e.g. |item1|item2|. If empty, then all items would be saved</param>
        <Extension()>
        Public Sub SetSettingsAllLegacy(page As Page, Optional excluded As String = Nothing, Optional included As String = Nothing)
            '    SetSettingsAllLegacyPriv(page, excluded, included)
            '    End sub


            '                ''' <summary>
            '''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
            '''' </summary>
            '''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
            '''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (saved), e.g. |item1|item2|. If empty, then all items would be saved</param>
            '<Extension()>
            'Public Sub SetSettingsAllLegacy(page As Window, Optional excluded As String = Nothing, Optional included As String = Nothing)
            '    SetSettingsAllLegacyPriv(page, excluded, included)
            '    End Sub


            'Private Sub SetSettingsAllLegacyPriv(page As DependencyObject, Optional excluded As String = Nothing, Optional included As String = Nothing)
#End If


            For Each obj In EnumerateLogicalChildren(page)

                Dim fe = TryCast(obj, FrameworkElement)
                If fe Is Nothing OrElse String.IsNullOrEmpty(fe.Name) Then Continue For
                If excluded IsNot Nothing AndAlso excluded.Contains($"|{fe.Name}|") Then Continue For
                If included IsNot Nothing AndAlso included <> "*" AndAlso Not included.Contains($"|{fe.Name}|") Then Continue For

                ' TextBox
                If TypeOf fe Is TextBox Then
                    Debug.WriteLine($"TextBox({fe.Name}).SetSettingsString")
                    DirectCast(fe, TextBox).SetSettingsString
                    Continue For
                End If

                ' TextBlock
                If TypeOf fe Is TextBlock Then
                    Debug.WriteLine($"TextBlock({fe.Name}).SetSettingsString")
                    DirectCast(fe, TextBlock).SetSettingsString
                    Continue For
                End If

                ' ToggleButton
                If TypeOf fe Is ToggleButton Then
                    Debug.WriteLine($"ToggleButton({fe.Name}).SetSettingsBool")
                    DirectCast(fe, ToggleButton).SetSettingsBool '(tg.Name, tg.IsChecked.GetValueOrDefault())
                    Continue For
                End If

                ' Slider
                If TypeOf fe Is RangeBase Then
                    Debug.WriteLine($"RangeBase({fe.Name}).SetSettingsDouble")
                    DirectCast(fe, RangeBase).SetSettingsDouble '(sl.Name, sl.Value)
                    Continue For
                End If

                If TypeOf fe Is Selector Then
                    Debug.WriteLine($"Selector({fe.Name}).SetSettingsInt")
                    DirectCast(fe, Selector).SetSettingsInt
                    Continue For
                End If

                If TypeOf fe Is CalendarDatePicker Then
                    Debug.WriteLine($"CalendarDatePicker({fe.Name}).SetSettingsDate")
                    DirectCast(fe, CalendarDatePicker).SetSettingsDate
                    Continue For
                End If

#If Not PK_WPF Then

                If TypeOf fe Is ToggleSwitch Then
                    Debug.WriteLine($"ToggleSwitch({fe.Name}).SetSettingsBool")
                    DirectCast(fe, ToggleSwitch).SetSettingsBool
                    Continue For
                End If

#End If

#If Not NETFX_CORE Then
                If TypeOf fe Is PasswordBox Then
                    Debug.WriteLine($"PasswordBox({fe.Name}).SetSettingsString")
                    DirectCast(fe, PasswordBox).SetSettingsString
                    Continue For
                End If

#If PK_WPF Then
                If TypeOf fe Is RichTextBox Then
                    Debug.WriteLine($"RichEditBox({fe.Name}).SetSettingsString")
                    DirectCast(fe, RichTextBox).SetSettingsString
                    Continue For
                End If
#End If

#Else
                If TypeOf fe Is RichEditBox Then
                    Debug.WriteLine($"RichTextBox({fe.Name}).SetSettingsString")
                    DirectCast(fe, RichEditBox).SetSettingsString
                    Continue For
                End If

#End If



            Next


        End Sub


#If NETFX_CORE Then
        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsAllLegacy(page As Page)
            page.GetSettingsAllLegacy(Nothing)
        End Sub

        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        <Extension()>
        Public Sub GetSettingsAllLegacy(page As Page, excluded As String)
            page.GetSettingsAllLegacy(excluded, Nothing)
        End Sub


        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        ''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (saved), e.g. |item1|item2|. If empty, then all items would be saved</param>
        <Extension()>
        Public Sub GetSettingsAllLegacy(page As Page, excluded As String, included As String)
#Else
        ''' <summary>
        ''' Get UI content, for all known items types: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not retrieved), e.g. |item1|item2|</param>
        ''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (retrieved), e.g. |item1|item2|. If empty, then all items would be retrieved</param>
        <Extension()>
        Public Sub GetSettingsAllLegacy(page As DependencyObject, Optional excluded As String = Nothing, Optional included As String = "*")
#End If


#If PK_WPF OrElse NETFX_CORE Then
            Dim dzieci = EnumerateChildren(page)
#Else
            Dim dzieci = EnumerateLogicalChildren(page)
#End If

            For Each obj In dzieci

                Dim fe = TryCast(obj, FrameworkElement)
                If fe Is Nothing OrElse String.IsNullOrEmpty(fe.Name) Then Continue For
                If excluded IsNot Nothing AndAlso excluded.Contains($"|{fe.Name}|") Then Continue For
                If included IsNot Nothing AndAlso included <> "*" AndAlso Not included.Contains($"|{fe.Name}|") Then Continue For

                ' TextBox
                If TypeOf fe Is TextBox Then
                    Debug.WriteLine($"TextBox({fe.Name}).GetSettingsString")
                    DirectCast(fe, TextBox).GetSettingsString
                    Continue For
                End If

                ' TextBlock
                If TypeOf fe Is TextBlock Then
                    Debug.WriteLine($"TextBlock({fe.Name}).GetSettingsString")
                    DirectCast(fe, TextBlock).GetSettingsString
                    Continue For
                End If

                ' ToggleButton
                If TypeOf fe Is ToggleButton Then
                    Debug.WriteLine($"ToggleButton({fe.Name}).GetSettingsBool")
                    DirectCast(fe, ToggleButton).GetSettingsBool '(tg.Name, tg.IsChecked.GetValueOrDefault())
                    Continue For
                End If

                ' Slider
                If TypeOf fe Is RangeBase Then
                    Debug.WriteLine($"RangeBase({fe.Name}).GetSettingsDouble")
                    DirectCast(fe, RangeBase).GetSettingsDouble '(sl.Name, sl.Value)
                    Continue For
                End If

                If TypeOf fe Is Selector Then
                    Debug.WriteLine($"Selector({fe.Name}).GetSettingsInt")
                    DirectCast(fe, Selector).GetSettingsInt
                    Continue For
                End If

                If TypeOf fe Is CalendarDatePicker Then
                    Debug.WriteLine($"CalendarDatePicker({fe.Name}).GetSettingsDate")
                    DirectCast(fe, CalendarDatePicker).GetSettingsDate
                    Continue For
                End If

#If Not PK_WPF Then

                If TypeOf fe Is ToggleSwitch Then
                    Debug.WriteLine($"ToggleSwitch({fe.Name}).GetSettingsBool")
                    DirectCast(fe, ToggleSwitch).GetSettingsBool
                    Continue For
                End If

#End If

#If Not NETFX_CORE Then
                If TypeOf fe Is PasswordBox Then
                    Debug.WriteLine($"PasswordBox({fe.Name}).GetSettingsString")
                    DirectCast(fe, PasswordBox).GetSettingsString
                    Continue For
                End If

#If PK_WPF Then
                If TypeOf fe Is RichTextBox Then
                    Debug.WriteLine($"RichEditBox({fe.Name}).GetSettingsString")
                    DirectCast(fe, RichTextBox).GetSettingsString
                    Continue For
                End If
#End If

#Else
                If TypeOf fe Is RichEditBox Then
                    Debug.WriteLine($"RichTextBox({fe.Name}).GetSettingsString")
                    DirectCast(fe, RichEditBox).GetSettingsString
                    Continue For
                End If
#End If



            Next

        End Sub

#End Region

#Region "All tryb Auto"


#If NETFX_CORE Then
        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        <Extension()>
        Public Sub SetSettingsAll(page As Page)
            page.SetSettingsAll(Nothing)
        End Sub

        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        <Extension()>
        Public Sub SetSettingsAll(page As Page, excluded As String)
            page.SetSettingsAll(excluded, Nothing)
        End Sub


        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        ''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (saved), e.g. |item1|item2|. If empty, then all items would be saved</param>
        <Extension()>
        Public Sub SetSettingsAll(page As Page, excluded As String, included As String)

#Else
        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        ''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (saved), e.g. |item1|item2|. If empty, then all items would be saved</param>
        <Extension()>
        Public Sub SetSettingsAll(page As Page, Optional excluded As String = Nothing, Optional included As String = Nothing)
#End If

            For Each obj In EnumerateLogicalChildren(page)

                Dim fe = TryCast(obj, FrameworkElement)
                If fe Is Nothing OrElse String.IsNullOrEmpty(fe.Name) Then Continue For
                If excluded IsNot Nothing AndAlso excluded.Contains($"|{fe.Name}|") Then Continue For
                If included IsNot Nothing AndAlso included <> "*" AndAlso Not included.Contains($"|{fe.Name}|") Then Continue For

                Dim kind = Settings.GetKind(fe)
                If kind = SettingsKind.None Then Continue For
                If kind = SettingsKind.Auto Then kind = DetectKind(fe)

                CallByKind(fe, kind, True)

            Next

        End Sub



#If NETFX_CORE Then
        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        <Extension()>
        Public Sub GetSettingsAll(page As Page)
            page.GetSettingsAll(Nothing)
        End Sub

        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        <Extension()>
        Public Sub GetSettingsAll(page As Page, excluded As String)
            page.GetSettingsAll(excluded, Nothing)
        End Sub


        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        ''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (saved), e.g. |item1|item2|. If empty, then all items would be saved</param>
        <Extension()>
        Public Sub GetSettingsAll(page As Page, excluded As String, included As String)
#Else
        ''' <summary>
        ''' Save UI content, for all known items: TextBox, TextBlock, ToggleButton, RangeBase, Selector, CalendarDatePicker, PasswordBox, RichEdit/RichText. Use either excluded or included, not both
        ''' </summary>
        ''' <param name="excluded">Pipe-separated list of FrameWorkElement names which should be excluded (not saved), e.g. |item1|item2|</param>
        ''' <param name="included">Pipe-separated list of FrameWorkElement names which should be included (saved), e.g. |item1|item2|. If empty, then all items would be saved</param>
        <Extension()>
        Public Sub GetSettingsAll(page As DependencyObject, Optional excluded As String = Nothing, Optional included As String = Nothing)
#End If

#If PK_WPF OrElse NETFX_CORE Then
            Dim dzieci = EnumerateChildren(page)
#Else
            Dim dzieci = EnumerateLogicalChildren(page)
#End If


            For Each obj In dzieci

                Dim fe = TryCast(obj, FrameworkElement)
                If fe Is Nothing OrElse String.IsNullOrEmpty(fe.Name) Then Continue For
                If excluded IsNot Nothing AndAlso excluded.Contains($"|{fe.Name}|") Then Continue For
                If included IsNot Nothing AndAlso included <> "*" AndAlso Not included.Contains($"|{fe.Name}|") Then Continue For

                Dim kind = Settings.GetKind(fe)
                If kind = SettingsKind.None Then Continue For
                If kind = SettingsKind.Auto Then kind = DetectKind(fe)

                Debug.WriteLine($"Spróbuję wydobyć wartość dla {fe.Name} (typ {fe.GetType.Name}), kind={kind} ")

                CallByKind(fe, kind, False)

            Next

        End Sub


#If PK_WPF Then
        Private Function HasPropertyWpfUwp(t As Type, propName As String) As Boolean
            ' przyspieszona wersja kodu - ta dla UWP też by zadziałała, ale jest wolniejsza
            Return t.GetProperty(propName) IsNot Nothing
        End Function

        ''' <summary>
        ''' Znajduje przez Reflection metodę Get/Set, działa przynajmniej na WPF
        ''' </summary>
        ''' <param name="typKontrolki">dla jakiego typu</param>
        ''' <param name="methodName">jaka nazwa</param>
        ''' <param name="numOfParams">jaka liczba parametrów (poza typem!), więc normalnie będzie tu =0</param>
        ''' <returns></returns>
        Private Function GetMethodWpfUwp(typKontrolki As Type, methodName As String, numOfParams As Integer) As MethodInfo

            Debug.WriteLine($"Szukam metody {methodName} dla kontrolki {typKontrolki.Name}, z liczbą parametrów {numOfParams}")

            For Each asm In AppDomain.CurrentDomain.GetAssemblies()
#If PK_WPF Then
                Dim asmname As String = asm.GetName.ToString
                If asmname.StartsWith("System") Then Continue For
                If asmname.StartsWith("Microsoft") Then Continue For
                'Debug.WriteLine("  Szukam w assembly " & asmname)
#End If

                For Each t In asm.GetTypes()
                    If Not t.IsSealed Then Continue For
                    'If Not t.IsAbstract Then Continue For
                    ' static class / module

                    'Debug.WriteLine("    Szukam w typku " & t.Name)

                    For Each m In t.GetMethods(BindingFlags.Public Or BindingFlags.Static)
                        'Debug.WriteLine($"      Mam metode {m.Name}")
                        If m.Name <> methodName Then Continue For
                        If Not m.IsDefined(GetType(ExtensionAttribute), inherit:=False) Then Continue For

                        Dim parameters = m.GetParameters()
                        'Debug.WriteLine($"      ma ona {parameters.Length} parametrów")
                        If parameters.Length <> numOfParams + 1 Then Continue For

                        'Debug.WriteLine($"      i działa na {parameters(0).ParameterType.Name}")
                        If parameters(0).ParameterType.IsAssignableFrom(typKontrolki) Then
                            'Debug.WriteLine($"HURRA! Znalazłem!")
                            Return m
                        End If
                    Next
                Next
            Next

            Return Nothing

            ' to byłoby najprostsze, ale <extension> nie jest tak widoczne :(
            'Return t.GetMethod(methodName)
        End Function
#Else
        Private Function HasPropertyWpfUwp(t As Type, propName As String) As Boolean

            Dim ti = t.GetTypeInfo

            While ti IsNot Nothing
                If ti.GetDeclaredProperty(propName) IsNot Nothing Then Return True
                ti = ti.BaseType?.GetTypeInfo()
            End While

            Return False
        End Function

        Private Function GetMethodWpfUwp(t As Type, methodName As String,numParams as integer) As MethodInfo
        Dim ti = t.GetTypeInfo()
        Dim m As MethodInfo = Nothing

        While ti IsNot Nothing
            m = ti.GetDeclaredMethod(methodName)
            If m IsNot Nothing Then Return m
            ti = ti.BaseType?.GetTypeInfo()
        End While

        Return Nothing
    End Function

#End If



        Private Function DetectKind(fe As FrameworkElement) As SettingsKind

            Dim t = fe.GetType()

            ' WPF/UWP: Selector, czyli ComboBox, ListBox, ListView, etc.
            If HasPropertyWpfUwp(t, "SelectedIndex") Then Return SettingsKind.Int

            ' WPF: TextBox, ComboBox, TextBlock, DatePicker 
            ' UWP: +AutoSuggestBox, -DatePicker 
            If HasPropertyWpfUwp(t, "Text") Then Return SettingsKind.String
            ' WPF: PasswordBox
            If HasPropertyWpfUwp(t, "Password") Then Return SettingsKind.String
            ' WPF: RichTextBox 
            If HasPropertyWpfUwp(t, "Document") Then Return SettingsKind.String
            ' UWP: RichEditBox
            If HasPropertyWpfUwp(t, "TextDocument") Then Return SettingsKind.String
            ' WPF: Slider, RangeBase, ProgressBar, ScrollBar
            ' UWP: +RatingControl, +NumberBox 
            If HasPropertyWpfUwp(t, "Value") Then Return SettingsKind.Double

            ' WPF: CheckBox, RadioButton, ToggleButton
            ' UWP: +ToggleSwitch, +AppBarToggleButton
            If HasPropertyWpfUwp(t, "IsChecked") Then Return SettingsKind.Bool
            'WPF: DatePicker, Calendar 
            If HasPropertyWpfUwp(t, "SelectedDate") Then Return SettingsKind.Date
            ' UWP: CalendarDatePicker, DatePicker
            If HasPropertyWpfUwp(t, "Date") Then Return SettingsKind.Date

            Return SettingsKind.None
        End Function

        Private Sub CallByKind(fe As FrameworkElement, kind As SettingsKind, czySet As Boolean)
            If kind = SettingsKind.None Then Return

            Dim t = fe.GetType()
            Dim methodName As String = If(czySet, "SetSettings", "GetSettings") & kind.ToString()

            Dim m = GetMethodWpfUwp(t, methodName, 0)
            If m IsNot Nothing Then m.Invoke(fe, {fe})

        End Sub

#End Region

#Region "EnumerateChildren"

        Private Iterator Function EnumerateChildren(root As DependencyObject) As IEnumerable(Of DependencyObject)
            ' chatGPT

#If PK_WPF Then
            Dim count = VisualTreeHelper.GetChildrenCount(root)
            For i = 0 To count - 1
                Dim child = VisualTreeHelper.GetChild(root, i)
                Yield child
                For Each subChild In EnumerateChildren(child)
                    Yield subChild
                Next
            Next

#End If

        End Function

        Private Iterator Function EnumerateLogicalChildren(root As DependencyObject) As IEnumerable(Of DependencyObject)
            ' chatGPT

            If root Is Nothing Then Return

            ' Panel (StackPanel, Grid, Canvas, etc.)
            Dim pnl = TryCast(root, Panel)
            If pnl IsNot Nothing Then
                For Each child In pnl.Children
                    Yield child
                    For Each subChild In EnumerateLogicalChildren(child)
                        Yield subChild
                    Next
                Next
                Return
            End If

            ' ContentControl (Page, UserControl, Button, etc.)
            Dim cc = TryCast(root, ContentControl)
            If cc IsNot Nothing AndAlso cc.Content IsNot Nothing Then
                Dim child = TryCast(cc.Content, DependencyObject)
                If child IsNot Nothing Then
                    Yield child
                    For Each subChild In EnumerateLogicalChildren(child)
                        Yield subChild
                    Next
                End If
                Return
            End If

            ' Border
            Dim brd = TryCast(root, Border)
            If brd IsNot Nothing AndAlso brd.Child IsNot Nothing Then
                Yield brd.Child
                For Each subChild In EnumerateLogicalChildren(brd.Child)
                    Yield subChild
                Next
                Return
            End If

            ' ItemsControl (ListBox, ListView, ComboBox)
            Dim ic = TryCast(root, ItemsControl)
            If ic IsNot Nothing Then
                For Each item In ic.Items
                    Dim child = TryCast(item, DependencyObject)
                    If child IsNot Nothing Then
                        Yield child
                        For Each subChild In EnumerateLogicalChildren(child)
                            Yield subChild
                        Next
                    End If
                Next
                Return
            End If

        End Function

#End Region

#End Region

End Module



#End If
