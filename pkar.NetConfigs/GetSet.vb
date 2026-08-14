
' Inits, previously here, moved to Inity.vb

Partial Public Module GetSet


        ''' <summary>
        ''' set variable sName to value, Roam or local
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="value">new value</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Sub SetSettingsString(sName As String, value As String, Optional bRoam As Boolean = False)
            SettingsCheckInit()

            If bRoam Then value = "[ROAM]" & value

            _settingsGlobal(sName) = value

        End Sub

        ''' <summary>
        ''' appemd text to variable sName, Roam or local. No additional CrLf or similar characters are appended by method.
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="value">string to be appended</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Function AppendSettingsString(sName As String, value As String, Optional bRoam As Boolean = False) As String
            Dim newValue As String = GetSettingsString(sName, "") & value
            SetSettingsString(sName, newValue)
            Return newValue
        End Function


        ''' <summary>
        ''' set variable sName to value, Roam or local
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="value">new value</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Sub SetSettingsInt(sName As String, value As Integer, Optional bRoam As Boolean = False)
            SetSettingsString(sName, value.ToString(System.Globalization.CultureInfo.InvariantCulture), bRoam)
        End Sub


        ''' <summary>
        ''' set variable sName to its current value + delta, Roam or local; returns new value.
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="delta">how big change in variable value should be</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Function AddSettingsInt(sName As String, delta As Integer, Optional iDefault As Integer = 0, Optional bRoam As Boolean = False) As Integer
            Dim newValue As Integer = GetSettingsInt(sName, iDefault) + delta
            SetSettingsInt(sName, newValue, bRoam)

            Return newValue
        End Function


        ''' <summary>
        ''' set variable sName to value, Roam or local
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="value">new value</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Sub SetSettingsBool(sName As String, value As Boolean, Optional bRoam As Boolean = False)
            SetSettingsString(sName, If(value, "True", "False"), bRoam)
        End Sub

        ''' <summary>
        ''' toggles variable sName, Roam or local; returning NEW value
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="value">new value</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Function ToggleSettingsBool(sName As String, value As Boolean, Optional bRoam As Boolean = False) As Boolean
            Dim newValue As Boolean = Not GetSettingsString(sName)
            SetSettingsString(sName, newValue, bRoam)
            Return newValue
        End Function


        ''' <summary>
        ''' set variable sName to value, Roam or local
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="value">new value</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Sub SetSettingsLong(sName As String, value As Long, Optional bRoam As Boolean = False)
            SetSettingsString(sName, value.ToString(System.Globalization.CultureInfo.InvariantCulture), bRoam)
        End Sub

        ''' <summary>
        ''' set variable sName to its current value + delta, Roam or local; returns new value.
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="delta">how big change in variable value should be</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Function AddSettingsLong(sName As String, delta As Long, Optional iDefault As Long = 0, Optional bRoam As Boolean = False) As Long
            Dim newValue As Long = GetSettingsInt(sName, iDefault) + delta
            SetSettingsLong(sName, newValue, bRoam)

            Return newValue
        End Function



        ''' <summary>
        ''' set variable sName to value, Roam or local
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="value">new value</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Sub SetSettingsDate(sName As String, value As DateTimeOffset, Optional bRoam As Boolean = False)
            SetSettingsString(sName, value.ToString("yyyy.MM.dd HH:mm:ss"), bRoam)
        End Sub

        ''' <summary>
        ''' set variable sName to current date, Roam or local
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Sub SetSettingsCurrentDate(sName As String, Optional bRoam As Boolean = False)
            SetSettingsDate(sName, DateTimeOffset.Now, bRoam)
        End Sub


        ''' <summary>
        ''' set variable sName to value, Roam or local
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="value">new value</param>
        ''' <param name="bRoam">True if roaming, False if local</param>
        Public Sub SetSettingsDouble(sName As String, value As Double, Optional bRoam As Boolean = False)
            SetSettingsString(sName, value.ToString(System.Globalization.CultureInfo.InvariantCulture), bRoam)
        End Sub


        Private Function GetSettingsNet(sName As String, sDefault As String)
            SettingsCheckInit()
            Dim sRetVal As String = _settingsGlobal(sName)
            If sRetVal IsNot Nothing Then Return sRetVal

            Return sDefault
            ' https://github.com/dotnet/runtime/blob/main/src/libraries/Microsoft.Extensions.Configuration/src/ConfigurationRoot.cs
            ' widać że zwraca NULL gdy nie trafi na zmienną nigdzie
        End Function

        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="sDefault">default value</param>
        ''' <returns></returns>
        Public Function GetSettingsString(sName As String, Optional sDefault As String = "") As String
            Return GetSettingsNet(sName, sDefault)
        End Function

        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="iDefault">default value</param>
        ''' <returns></returns>
        Public Function GetSettingsInt(sName As String, Optional iDefault As Integer = 0) As Integer
            Dim sRetVal As String = GetSettingsNet(sName, iDefault.ToString(System.Globalization.CultureInfo.InvariantCulture))
            Dim iRetVal As Integer = 0
            If Integer.TryParse(sRetVal, Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, iRetVal) Then
                Return iRetVal
            End If
            Return iDefault
        End Function

        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration), adding 1 to it and storing new value (value returned is from settings + 1)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="iDefault">default value</param>
        ''' <returns></returns>
        Public Function GetSettingsIntPreInc(sName As String, Optional iDefault As Integer = 0) As Integer
            Dim value As Integer = GetSettingsInt(sName, iDefault) + 1
            GetSettingsInt(sName, value)
            Return value
        End Function

        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration), adding 1 to it and storing new value (value returned is from settings without+ 1)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="iDefault">default value</param>
        ''' <returns></returns>
        Public Function GetSettingsIntPostInc(sName As String, Optional iDefault As Integer = 0) As Integer
            Dim value As Integer = GetSettingsInt(sName, iDefault)
            GetSettingsInt(sName, value + 1)
            Return value
        End Function



        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="bDefault">default value</param>
        ''' <returns></returns>
        Public Function GetSettingsBool(sName As String, Optional bDefault As Boolean = False) As Boolean
            Dim sRetVal As String = GetSettingsNet(sName, If(bDefault, "True", "False"))
            If sRetVal.ToLower = "true" Then Return True
            Return False
        End Function

        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="iDefault">default value</param>
        ''' <returns></returns>
        Public Function GetSettingsLong(sName As String, Optional iDefault As Long = 0) As Long
            Dim sRetVal As String = GetSettingsNet(sName, iDefault.ToString(System.Globalization.CultureInfo.InvariantCulture))
            Dim iRetVal As Long = 0
            If Long.TryParse(sRetVal, Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, iRetVal) Then
                Return iRetVal
            End If
            Return iDefault
        End Function

        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="sDefault">default value (as string yyyy.MM.dd HH:mm:ss), "" means current date</param>
        ''' <returns></returns>
        Public Function GetSettingsDate(sName As String, Optional sDefault As String = "") As DateTimeOffset
            If sDefault = "" Then sDefault = DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss")
            Dim sRetVal As String = GetSettingsNet(sName, sDefault)
            Dim dRetVal As DateTimeOffset
            If DateTimeOffset.TryParseExact(sRetVal, {"yyyy.MM.dd HH:mm:ss"},
                             Globalization.CultureInfo.InvariantCulture.DateTimeFormat,
                             Globalization.DateTimeStyles.AllowWhiteSpaces, dRetVal) Then
                Return dRetVal
            End If

            If DateTimeOffset.TryParseExact(sRetVal, {"yyyy.MM.dd"},
                             Globalization.CultureInfo.InvariantCulture.DateTimeFormat,
                             Globalization.DateTimeStyles.AllowWhiteSpaces, dRetVal) Then
                Return dRetVal
            End If

            Return DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss")
        End Function


        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="dDefault">default value</param>
        ''' <returns></returns>
        Public Function GetSettingsDate(sName As String, dDefault As DateTimeOffset) As DateTimeOffset
            Dim sRetVal As String = GetSettingsNet(sName, "")
            If String.IsNullOrWhiteSpace(sRetVal) Then Return dDefault

            Dim dRetVal As DateTimeOffset
            If DateTimeOffset.TryParseExact(sRetVal, {"yyyy.MM.dd HH:mm:ss"},
                             Globalization.CultureInfo.InvariantCulture.DateTimeFormat,
                             Globalization.DateTimeStyles.AllowWhiteSpaces, dRetVal) Then
                Return dRetVal
            End If

            Return DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss")
        End Function

        ''' <summary>
        ''' check if date from settings is older than howOld
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="howOld">max difference between settingsdate and Now</param>
        ''' <returns>TRUE if settings is not defined, or if date from settings + howOld is older than Date.Now</returns>
        Public Function IsSettingsDateOlder(sName As String, howOld As TimeSpan) As Boolean
            Dim dTestVal As DateTimeOffset = GetSettingsDate(sName, DateTimeOffset.MinValue)
            Return dTestVal.Add(howOld) < DateTimeOffset.Now
        End Function


        ''' <summary>
        ''' get variable value (from first source with such variable, counting from last source added to Configuration)
        ''' </summary>
        ''' <param name="sName">name of variable</param>
        ''' <param name="iDefault">default value</param>
        ''' <returns></returns>
        Public Function GetSettingsDouble(sName As String, Optional iDefault As Double = 0) As Double
            Dim sRetVal As String = GetSettingsNet(sName, iDefault.ToString(System.Globalization.CultureInfo.InvariantCulture))
            Dim iRetVal As Double = 0
            If Double.TryParse(sRetVal, Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, iRetVal) Then
                Return iRetVal
            End If
            Return iDefault
        End Function




    End Module

