

' jeszcze operator < i > z DateTime (przed/po)


Public Class DateRange

    ''' <summary>
    ''' Lower bound of DateRange
    ''' </summary>
    Public Property Min As Date
    ''' <summary>
    ''' Upper bound of DateRange
    ''' </summary>
    Public Property Max As Date

#Region "casty"
    Public ReadOnly Property Duration As TimeSpan
        Get
            If IsEmpty() Then Return TimeSpan.Zero
            If Not HasTwoEnds() Then Return TimeSpan.Zero
            Return Max - Min
        End Get
    End Property

    Public Shared Widening Operator CType(rng As DateRange) As TimeSpan
        Return rng.Duration
    End Operator


#End Region


#Region "Valid date range"

    ''' <summary>
    ''' Bounds of valid DateRange; default is DefaultMin (1700.01.01)
    ''' </summary>
    Private Shared Property ValidRange As New DateRange(New Date(1700, 1, 1), Date.Now.AddMonths(1))

    Public Shared Sub SetValidRange(minValid As Date, maxValid As Date)
        ValidRange = New DateRange(minValid, maxValid)
    End Sub

    Public Shared Function GetValidRange()
        Return ValidRange
    End Function

#End Region

    Public Sub New(minval As Date, maxval As Date)
        Min = minval
        Max = maxval
    End Sub

    ''' <summary>
    ''' Same as New(minval, minval+duration)
    ''' </summary>
    Public Sub New(minval As Date, duration As TimeSpan)
        Min = minval
        Max = Min + duration
    End Sub

    ''' <summary>
    ''' Same as New(Date.MinValue, Date.MaxValue)
    ''' </summary>
    Public Sub New()
        Min = Date.MinValue
        Max = Date.MaxValue
    End Sub
    ''' <summary>
    ''' check if given testDate is inside Valid range
    ''' </summary>
    Public Function IsDateValid(testDate As Date) As Boolean
        If testDate < ValidRange.Min Then Return False
        If testDate > ValidRange.Max Then Return False
        Return True
    End Function

    ''' <summary>
    ''' check if DateRange is Empty (i.e. Max is less than Min)
    ''' </summary>
    ''' <returns></returns>
    Public Function IsEmpty() As Boolean
        Return Min > Max
    End Function

    ''' <summary>
    ''' return TRUE if min and max are same day (differs only in time)
    ''' </summary>
    Public Function IsSingleDay() As Boolean
        If Not HasTwoEnds() Then Return False
        If Min.Year <> Max.Year Then Return False
        If Min.Month <> Max.Month Then Return False
        Return Min.Day = Max.Day
    End Function

    ''' <summary>
    ''' return TRUE if Min is not valid (not specified)
    ''' </summary>
    Public Function IsOpenStart() As Boolean
        Return Not IsDateValid(Min)
    End Function

    ''' <summary>
    ''' return TRUE if Max is not valid (not specified)
    ''' </summary>
    Public Function IsOpenEnd() As Boolean
        Return Not IsDateValid(Max)
    End Function

    ''' <summary>
    ''' Return TRUE if both ends (min and max) are defined
    ''' </summary>
    Public Function HasTwoEnds() As Boolean
        If IsOpenEnd() Then Return False
        Return Not IsOpenStart()
    End Function

    ''' <summary>
    ''' if newmin is Valid, then adjust Min to min(Min, newmin)
    ''' </summary>
    Public Sub AdjustMin(newmin As Date)
        If Not IsDateValid(newmin) Then Return
        If newmin > Min Then Return
        Min = newmin
    End Sub

    ''' <summary>
    ''' if newmax is Valid, then adjust Max to max(Max, newmax)
    ''' </summary>
    Public Sub AdjustMax(newmax As Date)
        If Not IsDateValid(newmax) Then Return
        If newmax < Max Then Return
        Max = newmax
    End Sub

    ''' <summary>
    ''' if newmin is Valid, then adjust Min to min(Min, newmin);
    ''' if newmax is Valid, then adjust Max to max(Max, newmax);
    ''' same as AdjustMin(newmin); AdjustMax(newmax)
    ''' </summary>
    Public Sub AdjustMinMax(newmin As Date, newmax As Date)
        AdjustMax(newmax)
        AdjustMin(newmin)
    End Sub


    ''' <summary>
    ''' checks if testDate is inside DateRange
    ''' </summary>
    ''' <returns>True only if testDate is valid, and is between Min and Max</returns>
    Public Function Contains(testDate As Date) As Boolean
        If Not IsDateValid(testDate) Then Return False
        If IsDateValid(Min) AndAlso testDate < Min Then Return False
        If IsDateValid(Max) AndAlso testDate > Max Then Return False
        Return True
    End Function

    ''' <summary>
    ''' checks if current range is inside secondRange (secondRange overlaps current range)
    ''' </summary>
    Public Function IsInsideRange(testRange As DateRange) As Boolean
        If Not testRange.Contains(Min) Then Return False
        If Not testRange.Contains(Max) Then Return False
        Return True
    End Function

    ''' <summary>
    ''' return range that is intersection of current range and secondRange; using Valid range 
    ''' </summary>
    Public Function Intersection(secondRange As DateRange) As DateRange

        Dim newmin As Date
        If IsDateValid(Min) AndAlso IsDateValid(secondRange.Min) Then
            newmin = If(Min < secondRange.Min, secondRange.Min, Min)
        ElseIf IsDateValid(Min) Then
            newmin = Min
        ElseIf IsDateValid(secondRange.Min) Then
            newmin = secondRange.Min
        Else
            newmin = Date.MinValue
        End If

        Dim newmax As Date
        If IsDateValid(Max) AndAlso IsDateValid(secondRange.Max) Then
            newmax = If(Max < secondRange.Max, Max, secondRange.Max)
        ElseIf IsDateValid(Max) Then
            newmax = Max
        ElseIf IsDateValid(secondRange.Max) Then
            newmax = secondRange.Max
        Else
            newmax = Date.MaxValue
        End If

        If IsDateValid(newmin) AndAlso IsDateValid(newmax) Then
            If newmin > newmax Then Return New DateRange(Date.MaxValue, Date.MinValue)
        End If

        Return New DateRange(newmin, newmax)

    End Function

    ''' <summary>
    ''' calculate range that is intersection of both ranges
    ''' </summary>
    Public Shared Operator *(ByVal dr1 As DateRange, ByVal dr2 As DateRange) As DateRange
        Return dr1.Intersection(dr2)
    End Operator


    ''' <summary>
    ''' checks if current range and secondRange has intersection; all dates are treated as valid
    ''' </summary>
    Public Function HasIntersection(testRange As DateRange) As Boolean
        Dim rng As DateRange = Me * testRange
        If IsDateValid(rng.Min) AndAlso IsDateValid(rng.Max) Then
            Return rng.Min <= rng.Max
        End If
        If testRange.Max < Min Then Return False
        If testRange.Min > Max Then Return False
        Return True
    End Function


    ''' <summary>
    ''' return range that is union of current range and secondRange (and everything between these two ranges); using Valid range 
    ''' </summary>
    Public Function Union(secondRange As DateRange) As DateRange

        Dim newmin As Date
        If IsDateValid(Min) AndAlso IsDateValid(secondRange.Min) Then
            newmin = If(Min < secondRange.Min, Min, secondRange.Min)
        ElseIf IsDateValid(Min) Then
            newmin = Min
        ElseIf IsDateValid(secondRange.Min) Then
            newmin = secondRange.Min
        Else
            newmin = Date.MinValue
        End If

        Dim newmax As Date
        If IsDateValid(Max) AndAlso IsDateValid(secondRange.Max) Then
            newmax = If(Max < secondRange.Max, secondRange.Max, Max)
        ElseIf IsDateValid(Max) Then
            newmax = Max
        ElseIf IsDateValid(secondRange.Max) Then
            newmax = secondRange.Max
        Else
            newmax = Date.MaxValue
        End If

        Return New DateRange(newmin, newmax)

    End Function

    ''' <summary>
    ''' calculate range that is union of both ranges (and everything between these two ranges)
    ''' </summary>
    Public Shared Operator +(ByVal dr1 As DateRange, ByVal dr2 As DateRange) As DateRange
        Return dr1.Union(dr2)
    End Operator



    ''' <summary>
    ''' return date that is half-between Min and Max, assumes that Min and Max dates are valid
    ''' </summary>
    Public Function MidDate() As Date
        Dim oDateDiff As TimeSpan = Max - Min
        Return Min.AddMinutes(oDateDiff.TotalMinutes / 2)
    End Function

    ''' <summary>
    ''' return date in string as long as common characters from Min and Max
    ''' </summary>
    Public Function ToStringCommon(Optional format As String = "yyyy.MM.dd") As String
        Dim strMin As String = Min.ToString(format)
        Dim strMax As String = Max.ToString(format)

        Dim iLp As Integer
        For iLp = Math.Min(strMin.Length, strMax.Length) - 1 To 0 Step -1
            If strMin(iLp) = strMax(iLp) Then Exit For
        Next

        Return strMin.Substring(0, iLp)
    End Function

    ''' <summary>
    ''' return "Min - Max"
    ''' </summary>
    Public Function ToStringRange(Optional format As String = "yyyy.MM.dd", Optional separator As String = " - ") As String
        Dim strMin As String = Min.ToString(format)
        Dim strMax As String = Max.ToString(format)
        Return strMin & separator & strMax
    End Function

    ''' <summary>
    ''' Returns TRUE if this DateRange.Duration > drange.Duration
    ''' </summary>
    Public Function IsLongerThan(drange As DateRange) As Boolean
        Return Duration > drange.Duration
    End Function

    ''' <summary>
    ''' Returns TRUE if this DateRange.Duration is less than drange.Duration
    ''' </summary>
    Public Function IsShorterThan(drange As DateRange) As Boolean
        Return Duration < drange.Duration
    End Function
End Class

