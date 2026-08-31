Imports System.ComponentModel
Imports System.Reflection

''' <summary>
''' inherit from this to add Clone() and dumping properties' values
''' </summary>
Public MustInherit Class BaseStruct
    Implements INotifyPropertyChanged, INotifyPropertyChanging


    ''' <summary>
    '''  to be used in debugging, dump all properties inside class as string
    ''' </summary>
    Public Function DumpAsText() As String
        Dim oTypek As Type = Me.GetType
        Dim sTxt As String = Me.ToString & ":" & vbCrLf

        For Each oProp As PropertyInfo In oTypek.GetRuntimeProperties
            sTxt = sTxt & vbCrLf & oProp.Name & ":" & vbTab
            If oProp.GetValue(Me) Is Nothing Then
                sTxt &= " (null)"
            Else
                sTxt &= oProp.GetValue(Me).ToString
            End If
        Next

        Return sTxt.Trim
    End Function

    ''' <summary>
    '''  to be used in debugging, dump tree of all properties inside class (as JSON)
    ''' </summary>
    ''' <param name="bSkipDefaults"></param>
    ''' <returns></returns>
    Public Function DumpAsJSON(Optional bSkipDefaults As Boolean = False) As String
        Dim oSerSet As New Newtonsoft.Json.JsonSerializerSettings

        If bSkipDefaults Then
            oSerSet.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore
            oSerSet.DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Ignore
        End If
        Return Newtonsoft.Json.JsonConvert.SerializeObject(Me, Newtonsoft.Json.Formatting.Indented, oSerSet)
    End Function


    ''' <summary>
    '''  deep clone of object
    ''' </summary>
    ''' <returns></returns>
    Public Function Clone() As Object
        Dim sTxt As String = DumpAsJSON()
        Return Newtonsoft.Json.JsonConvert.DeserializeObject(sTxt, Me.GetType)
    End Function

    ''' <summary>
    ''' copy all properties and fields from current object into given object, if such properties/fields exists
    ''' </summary>
    ''' <param name="anyObject">destination object</param>
    Public Sub CopyTo(anyObject As Object)
        If anyObject Is Nothing Then Return

        For Each oPropFrom As PropertyInfo In Me.GetType.GetRuntimeProperties

            For Each oPropTo As PropertyInfo In anyObject.GetType.GetRuntimeProperties
                If oPropFrom.Name = oPropTo.Name AndAlso oPropTo.CanWrite Then
                    oPropTo.SetValue(anyObject, oPropFrom.GetValue(Me))
                    Exit For
                End If
            Next

            For Each oFldTo As FieldInfo In anyObject.GetType.GetRuntimeFields
                If oPropFrom.Name = oFldTo.Name Then
                    oFldTo.SetValue(anyObject, oPropFrom.GetValue(Me))
                    Exit For
                End If
            Next
        Next

        For Each oFieldFrom As FieldInfo In Me.GetType.GetRuntimeFields

            For Each oPropTo As PropertyInfo In anyObject.GetType.GetRuntimeProperties
                If oFieldFrom.Name = oPropTo.Name AndAlso oPropTo.CanWrite Then
                    oPropTo.SetValue(anyObject, oFieldFrom.GetValue(Me))
                    Exit For
                End If
            Next

            For Each oFldTo As FieldInfo In anyObject.GetType.GetRuntimeFields
                If oFieldFrom.Name = oFldTo.Name Then
                    oFldTo.SetValue(anyObject, oFieldFrom.GetValue(Me))
                    Exit For
                End If
            Next
        Next


    End Sub

    ''' <summary>
    ''' copy all properties and fields from given object into current object, if such properties/fields exists
    ''' </summary>
    ''' <param name="anyObject">destination object</param>
    Public Sub CopyFrom(anyObject As Object)
        If anyObject Is Nothing Then Return

        For Each oPropTo As PropertyInfo In Me.GetType.GetRuntimeProperties

            For Each oPropFrom As PropertyInfo In anyObject.GetType.GetRuntimeProperties
                If oPropTo.Name = oPropFrom.Name AndAlso oPropTo.CanWrite Then
                    oPropTo.SetValue(Me, oPropFrom.GetValue(anyObject))
                    Exit For
                End If
            Next

            For Each oFldFrom As FieldInfo In anyObject.GetType.GetRuntimeFields
                If oPropTo.Name = oFldFrom.Name AndAlso oPropTo.CanWrite Then
                    oPropTo.SetValue(Me, oFldFrom.GetValue(anyObject))
                    Exit For
                End If
            Next
        Next

        For Each oFieldTo As FieldInfo In Me.GetType.GetRuntimeFields

            For Each oPropFrom As PropertyInfo In anyObject.GetType.GetRuntimeProperties
                If oFieldTo.Name = oPropFrom.Name Then
                    oFieldTo.SetValue(Me, oPropFrom.GetValue(anyObject))
                    Exit For
                End If
            Next

            For Each oFldFrom As FieldInfo In anyObject.GetType.GetRuntimeFields
                If oFieldTo.Name = oFldFrom.Name Then
                    oFieldTo.SetValue(Me, oFldFrom.GetValue(anyObject))
                    Exit For
                End If
            Next
        Next

    End Sub

#Region "notify property changed"
    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

    ''' <summary>
    ''' Helper to raise PropertyChanged event, for given property
    ''' </summary>
    ''' <param name="propertyName"></param>
    Public Sub NotifyPropChange(propertyName As String)
        Dim evChProp As New PropertyChangedEventArgs(propertyName)
        RaiseEvent PropertyChanged(Me, evChProp)
    End Sub

    Public Event PropertyChanging As PropertyChangingEventHandler Implements INotifyPropertyChanging.PropertyChanging

    ''' <summary>
    ''' Helper to raise PropertyChanging event, for given property (so you can get old value of property before change occurs)
    ''' </summary>
    ''' <param name="propertyName"></param>
    Public Sub NotifyPropChanging(propertyName As String)
        Dim evChProp As New PropertyChangingEventArgs(propertyName)
        RaiseEvent PropertyChanging(Me, evChProp)
    End Sub

    'Public Sub AddNotifiers()
    '    Dim oTypek As Type = Me.GetType
    '    For Each oProp As PropertyInfo In oTypek.GetRuntimeProperties
    '        If Not oProp.CanWrite Then Continue For

    '        oProp.SetMethod.CreateDelegate(GetType(Action(Of Object)), Me)


    '        Dim oAttr As PropertyChangedAttribute = oProp.GetCustomAttribute(Of PropertyChangedAttribute)()
    '        If oAttr IsNot Nothing Then
    '            Dim sName As String = oAttr.Name
    '            If sName Is Nothing Then sName = oProp.Name
    '            AddHandler oProp.SetMethod.CreateDelegate(GetType(Action(Of Object)), Me), AddressOf NotifyPropChange(sName)
    '        End If
    '    Next
    'End Sub

#End Region



End Class



