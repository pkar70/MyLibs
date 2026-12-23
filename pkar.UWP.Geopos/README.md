
This Nuget is a UWP wrapper for plain .Net nuget, pkar.BasicGeopos.
It provides conversion between UWP geolocation structures and BasicGeopos.

In these functions, BasicGeopos is from pkar.BasicGeopos nuget, all other types are from UWP geolocation structures are from Windows.Devices.Geolocation namespace (hereafter shortened to Win)

    Public Function ToMyGeopos(ByVal oPos As Win.BasicGeoposition) As BasicGeopos
    Public Function ToWinGeopos(ByVal oPos As BasicGeopos) As Win.BasicGeoposition
    Public Function ToWinGeopoint(ByVal oPos As BasicGeopos) As Win.Geopoint
    Public Function DistanceTo(ByVal oGeocoord0 As Win.Geocoordinate, oGeocoord1 As Win.Geocoordinate) As Double
    Public Function DistanceTo(ByVal oGeopos0 As Win.Geoposition, oGeopos1 As Win.Geoposition) As Double
    Public Function DistanceTo(ByVal oGeopos0 As Win.BasicGeoposition, oGeopos1 As Win.BasicGeoposition) As Integer

