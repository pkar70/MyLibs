Imports pkar.UI.Configs
Imports pkar.DotNetExtensions
Imports pkar

Public Class SliderWithHdr

    Public Property Minimum As Integer
    Public Property Maximum As Integer
    Public Property Header As String
    Public Property Sufix As String
    Public Property Value As Integer
        Get
            Return uiSlajder.Value
        End Get
        Set(value As Integer)
            uiSlajder.Value = value
            uiSlajder_ValueChanged(Nothing, Nothing)
        End Set
    End Property


    Public Event ValueChanged As RoutedPropertyChangedEventHandler(Of Double)

    Public Sub SetSettingsInt()
        NetConfigs.SetSettingsInt(Name, Value)
        'Value = uiSlajder.Value
    End Sub

    Public Sub GetSettingsInt()
        Value = NetConfigs.GetSettingsInt(Name).Between(Minimum, Maximum)
        'uiSlajder.Value = Value
        'uiSlajder_ValueChanged(Nothing, Nothing)
    End Sub


    Private Sub Grid_Loaded(sender As Object, e As RoutedEventArgs)
        uiHeader.Text = Header
        uiSlajder.Minimum = Minimum
        uiSlajder.Maximum = Maximum
        uiSlajder.Value = Value.Between(Minimum, Maximum)
    End Sub

    Private Sub uiSlajder_ValueChanged(sender As Object, e As RoutedPropertyChangedEventArgs(Of Double))
        'Value = uiSlajder.Value
        uiTxtValue.Text = Value & " " & Sufix
        RaiseEvent ValueChanged(Me, e)
    End Sub
End Class
