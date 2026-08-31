
This Nuget contains data type: DateRange, to easy calculation of date ranges.

# properties

    Public Property Min As Date
    Public Property Max As Date

# casts

    Public ReadOnly Property Duration As TimeSpan
    Public Shared Widening Operator CType(rng As DateRange) As TimeSpan

# Valid date range

    Private Shared Property ValidRange As New DateRange(New Date(1700, 1, 1), Date.Now.AddMonths(1))
    Public Shared Sub SetValidRange(minValid As Date, maxValid As Date)
    Public Shared Function GetValidRange()

# constructors
    Public Sub New(minval As Date, maxval As Date)
    Public Sub New(minval As Date, duration As TimeSpan)
    Public Sub New()

# checks

    Public Function IsDateValid(testDate As Date) As Boolean
    Public Function IsEmpty() As Boolean
    Public Function IsSingleDay() As Boolean
    Public Function IsOpenStart() As Boolean
    Public Function IsOpenEnd() As Boolean
    Public Function HasTwoEnds() As Boolean

# clamps

    Public Sub AdjustMin(newmin As Date)
    Public Sub AdjustMax(newmax As Date)
    Public Sub AdjustMinMax(newmin As Date, newmax As Date)

# other

    Public Function MidDate() As Date

# two-DateRange functions

    Public Function Contains(testDate As Date) As Boolean
    Public Function IsInsideRange(testRange As DateRange) As Boolean
    Public Function HasIntersection(testRange As DateRange) As Boolean
    Public Function IsLongerThan(drange As DateRange) As Boolean
    Public Function IsShorterThan(drange As DateRange) As Boolean

    Public Function Intersection(secondRange As DateRange) As DateRange
    Public Shared Operator *(ByVal dr1 As DateRange, ByVal dr2 As DateRange) As DateRange

    Public Function Union(secondRange As DateRange) As DateRange
    Public Shared Operator +(ByVal dr1 As DateRange, ByVal dr2 As DateRange) As DateRange

# serialization

    Public Function ToStringCommon(Optional format As String = "yyyy.MM.dd") As String
    Public Function ToStringRange(Optional format As String = "yyyy.MM.dd", Optional separator As String = " - ") As String

