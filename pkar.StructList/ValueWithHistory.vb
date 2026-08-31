

Public Class StringWithHistory
    Inherits ValueWithHistory(Of String)

    'Public Sub New(value As String)
    '    MyBase.New(value)
    'End Sub

    ''' <summary>
    ''' Check if the current value or any of the historical values match the query. Using LINQ Any, should be fast enough for reasonable history sizes.
    ''' </summary>
    ''' <param name="query">The string to search for.</param>
    ''' <param name="useHist">If true, also search in historical values.</param>
    ''' <param name="regexp">If true, treat the query as a regular expression, if false, use ToLowerInvariant.Contains.</param>
    ''' <returns>True if a match is found; otherwise, false.</returns>
    Public Function IsMatch(query As String, Optional useHist As Boolean = False, Optional regexp As Boolean = False) As Boolean

        query = query.ToLowerInvariant()

        If regexp Then
            Dim rx As New Text.RegularExpressions.Regex(query, Text.RegularExpressions.RegexOptions.IgnoreCase)
            If rx.IsMatch(currValue) Then Return True

            If Not useHist Then Return False

            Return history.Any(Function(h) rx.IsMatch(h.value))
        Else
            If currValue.ToLowerInvariant.Contains(query) Then Return True

            If Not useHist Then Return False

            Return history.Any(Function(h) h.value.ToLowerInvariant.Contains(query))
        End If
    End Function

    Public Overloads Shared Function CreateFrom(value As String, Optional comment As String = Nothing, Optional atDate As DateTime = Nothing) As StringWithHistory
        Dim vwh As New StringWithHistory
        vwh.Change(value, comment, atDate)
        Return vwh
    End Function

End Class


Public Class ValueWithHistory(Of TYP)
    Inherits BaseStruct

    <Newtonsoft.Json.JsonIgnore>
    Public ReadOnly Property currValue As TYP
        Get
            If history.Count = 0 Then
                Return Nothing
            Else
                Return history(0).value
            End If
        End Get
    End Property

    Public Property history As New BaseList(Of ValueHistoryItem(Of TYP))(Nothing)

    <Newtonsoft.Json.JsonIgnore>
    Public ReadOnly Property hasHistory As Boolean
        Get
            Return history.Count > 1
        End Get
    End Property


    'Public Sub New(value As TYP)
    '    currValue = value
    '    Change(value, "Initial value", DateTime.Now)
    'End Sub

    ''' <summary>
    ''' Get the value at the specified date. If no history exists or the date is before any history, returns the current value.
    ''' </summary>
    Public Function StateFor(atDate As DateTime) As TYP
        If history.Count = 0 Then Return currValue
        Dim last As ValueHistoryItem(Of TYP) = history.FirstOrDefault(Function(h) h.since <= atDate)

        If last IsNot Nothing Then Return last.value
        Return currValue
    End Function

    ''' <summary>
    ''' Set a new value, adding previous one to the history (only if new value is different from the current value).
    ''' </summary>
    ''' <param name="atDate">Date of change (default: Now)</param>
    Public Overridable Sub Change(newValue As TYP, Optional comment As String = Nothing, Optional atDate As DateTime = Nothing)
        ' sam zaproponowął, ale jednak nie, bo nie ma zdefiniowanego '=' dla TYP
        If currValue IsNot Nothing Then
            ' moje było prostsze, ale Chat mówi .ToString może dać różne wyniki zależnie od kultury (przy 1.0 i 1)
            'If EqualityComparer(Of TYP).Default.Equals(newValue, currValue) Then Return
            If newValue.ToString = currValue.ToString Then Return
        End If


        If atDate = Nothing Then atDate = DateTime.Now
        Dim hist As New ValueHistoryItem(Of TYP) With {
            .value = newValue,
            .since = atDate,
            .comment = comment
        }
        history.Insert(0, hist)
        ' currValue = newValue

        ' jako NameOf, bo jak zmieniłbym nazwę, to mi tu wyskoczy błąd (albo się samo zaktualizuje)
        NotifyPropChange(NameOf(currValue))
        NotifyPropChange(NameOf(hasHistory))
        NotifyPropChange(NameOf(history))
    End Sub

    Public Shared Function CreateFrom(value As TYP, Optional comment As String = Nothing, Optional atDate As DateTime = Nothing) As ValueWithHistory(Of TYP)
        Dim vwh As New ValueWithHistory(Of TYP)
        vwh.Change(value, comment, atDate)
        Return vwh
    End Function

End Class

Public Class ValueHistoryItem(Of TYP)
    Inherits BaseStruct

    Public Property value As TYP

    Public Property comment As String

    Public Property since As DateTime

End Class
