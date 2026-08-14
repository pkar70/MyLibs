
' w odró¿nieniu od datalog, które jest wysy³ane do pliku na wieczne pamiêtanie, ten jest ograniczony do instacyjnego

Imports System.Reflection

Public Class Log

    Private Shared _logData As New BaseList(Of LogEntry)(Nothing)

    ''' <summary>
    ''' How deep log should be - if Append(logLevel > this LogLevel), then x is not appended to log
    ''' </summary>
    Public Shared Property _LogLevel As Integer = 0

    ''' <summary>
    ''' Maximum number of characters in the log.
    ''' When exceeded, oldest entries are removed until the length is within the limit.
    ''' Default is 10 MiB (10 * 1024 * 1024 characters).
    ''' (only messages are counted, not the whole x)    
    ''' </summary>
    Public Shared Property MaxLogCharLen As Integer = 10 * 1024 * 1024

    Private Shared CurrLogCharLen As Integer = 0

    Public Delegate Sub LogAppendedTextEventHandler(linia As String)

    ''' <summary>
    ''' Called when a new x is appended to the log.
    ''' This can be used to update UI elements or other components that need to react to log changes.
    ''' </summary>
    Public Shared Event LogAppendedText As LogAppendedTextEventHandler

    Public Delegate Sub LogAppendedEntryEventHandler(linia As LogEntry)

    ''' <summary>
    ''' Called when a new x is appended to the log.
    ''' This can be used to update UI elements or other components that need to react to log changes.
    ''' </summary>
    Public Shared Event LogAppendedStruct As LogAppendedEntryEventHandler

    ''' <summary>
    ''' Clear the log data.
    ''' This will remove all entries from the log.
    ''' </summary>
    Public Shared Sub ClearLog()
        _logData.Clear()
    End Sub

    ''' <summary>
    ''' Get all log entries, optionally filtered by a string and maximum log level.
    ''' </summary>
    ''' <param name="filter">Optional filter string to match against log messages.</param>
    ''' <param name="maxLevel">Optional maximum log level to include in the results.</param>
    ''' <returns>List of log entries matching the filter and level criteria.
    ''' </summary>
    Public Shared Function GetLogEntries(Optional filter As String = "", Optional maxLevel As Integer = 1023) As BaseList(Of LogEntry)

        If String.IsNullOrWhiteSpace(filter) AndAlso maxLevel > 1000 Then
            ' No filter, return all entries
            Return _logData
        End If

        Dim retval As New BaseList(Of LogEntry)(Nothing)

        For Each entry In _logData.Where(
            Function(x)
                Return (String.IsNullOrWhiteSpace(filter) OrElse x.Message.ContainsCI(filter)) AndAlso
                    x.Level <= maxLevel
            End Function
                )

            retval.Add(entry)
        Next

        Return retval
    End Function

    ''' <summary>
    ''' Returns all log entries as a single string.
    ''' </summary>
    Public Shared Function GetLogAsString(Optional maxLines As Integer = 0) As String
        Dim sb As New Text.StringBuilder()

        Dim toSkip As Integer = 0
        If maxLines > 0 Then toSkip = Math.Max(_logData.Count - maxLines, 0)

        For Each entry In _logData.Skip(toSkip)
            sb.AppendLine(entry.ToString())
        Next
        Return sb.ToString
    End Function

    ''' <summary>
    ''' Force recalculation the total character length of all log entries.
    ''' </summary>
    ''' <returns>Total character length of log entries.</returns>
    Public Shared Function CalculateLogCharLen() As Integer
        CurrLogCharLen = _logData.Sum(Function(entry) entry.Message.Length)
        Return CurrLogCharLen
    End Function

    ''' <summary>
    ''' Get the current character length of the log.
    ''' This is the total length of all log messages, not including timestamps or levels.
    ''' It can be used to monitor the size of the log and manage its growth.
    ''' </summary>
    Public Shared Function GetLogCharLen() As Integer
        Return CurrLogCharLen
    End Function

    ''' <summary>
    ''' Enable logging by setting the log level to a given value (default 0 means only errors)
    ''' </summary>
    Public Shared Sub EnableLogging(Optional iLogLevel As Integer = 0)
        ' 
        _LogLevel = iLogLevel
    End Sub

    ''' <summary>
    ''' Disable logging (same as setting the log level to -1)
    ''' </summary>
    Public Shared Sub DisableLogging()
        _LogLevel = -1
    End Sub

    ''' <summary>
    ''' Append a BaseStruct to the log as a JSON string.
    ''' </summary>
    Public Shared Sub Append(strukt As BaseStruct)
        Append(strukt.DumpAsJSON)
    End Sub

    ''' <summary>
    ''' Append a BaseStruct to the log as a JSON string.
    ''' </summary>
    Public Shared Sub Append(sTxt As String, strukt As BaseStruct)
        Append(sTxt & vbCrLf & strukt.DumpAsJSON)
    End Sub


    ''' <summary>
    ''' Append Exception to the log.
    ''' This will include the exception message and optionally the stack trace.
    ''' </summary>
    ''' <param name="sTxt">Text to append before the exception message.</param>
    ''' <param name="ex">Exception to log.</param>
    ''' <param name="bWithStack">If true, includes the stack trace in the log x.</param>
    Public Shared Sub Append(sTxt As String, ex As Exception, Optional bWithStack As Boolean = False)
        If ex Is Nothing Then Return
        Append(sTxt & ": " & CrashMessageGetStackMessage(ex, bWithStack))
    End Sub

    ''' <summary>
    ''' Zamieñ ex na tekst do dumpowania, w zale¿nosci od bWithStack
    ''' </summary>
    ''' <param name="ex">Exception do odnotowania, jak NULL - funkcja zwróci Empty</param>
    ''' <param name="bWithStack">gdy TRUE, to dodaje stacktrace</param>
    ''' <returns></returns>
    Private Shared Function CrashMessageGetStackMessage(ex As Exception, Optional bWithStack As Boolean = False) As String
        If ex Is Nothing Then Return ""
        Dim exMsg As String = ""
        exMsg = ex.ToString() & ":" & ex.Message
        Try
            If bWithStack AndAlso Not String.IsNullOrWhiteSpace(ex.StackTrace) Then exMsg = exMsg & vbCrLf & ex.StackTrace
        Catch
            ' bo czasem zdaje siê to nie dzia³a
        End Try
        Return exMsg
    End Function


    ''' <summary>
    ''' Append text to the log.
    ''' </summary>
    ''' <param name="sText">Text to append.</param>
    Public Shared Sub Append(sText As String)
        Append(1, sText)
    End Sub


    ''' <summary>
    ''' Append a message to the log with a specified log level.
    ''' The log level determines whether the message will be included in the log based on the current LogLevel setting.
    ''' If the message exceeds the maximum character length, older entries are removed until within limits.
    ''' It will also raise events to notify subscribers about the new log x.
    ''' If it is DEBUG version, message will be sent do Debug.WriteLine as well.
    ''' </summary>
    Public Shared Sub Append(logLevel As Integer, sMsg As String)
        ' AI dopisa³o "This method is thread-safe and can be called from any thread", ale nie wiem czemu tylko tu

        Debug.WriteLine("--PKAR---:    " & sMsg)

        RaiseEvent LogAppendedText(sMsg)

        If logLevel > _LogLevel Then Return

        Dim oNew As New LogEntry(DateTime.Now, logLevel, sMsg)
        RaiseEvent LogAppendedStruct(oNew)
        _logData.Add(oNew)

        CurrLogCharLen += sMsg.Length

        If CurrLogCharLen > MaxLogCharLen Then
            ' Przekroczono maksymaln¹ d³ugoœæ logu, usuwamy najstarsze wpisy
            While CurrLogCharLen > MaxLogCharLen AndAlso _logData.Count > 0
                CurrLogCharLen -= _logData(0).Message.Length
                _logData.RemoveAt(0)
            End While
        End If

    End Sub


    ''' <summary>
    ''' Sends the current log to a file.
    ''' If no file path is provided, it defaults to a log-lib.txt file in the GetTempPath (on UWP, it will be TempState directory).
    ''' If the file does not exist, it creates it with a header containing the current date and time.
    ''' </summary>
    Public Sub SendToFile(Optional sFilePathname As String = "")
        ' ISSUE: reference to a compiler-generated method

        If sFilePathname = "" Then
            sFilePathname = IO.Path.GetTempPath
            sFilePathname = sFilePathname.Replace("AC\Temp", "TempState")
            sFilePathname = IO.Path.Combine(sFilePathname, "log-lib.txt")
        End If

        If Not IO.File.Exists(sFilePathname) Then
            IO.File.AppendAllLines(sFilePathname,
                             {vbCrLf & "===========================================",
                             "Start @" & Date.Now.ToString("yyyy.MM.dd HH:mm:ss") & vbCrLf})
        End If

        IO.File.AppendAllText(sFilePathname, GetLogAsString)
    End Sub


    ''' <summary>
    ''' Log current method name, with appropriate indent, and given message.
    ''' This is useful for debugging purposes to see the current execution context.
    ''' The method name is derived from the stack trace, and the indent level is based on the call stack depth.
    ''' </summary>
    ''' <param name="sMsg">Optional message to include in the log x.</param>
    Public Shared Sub DumpCurrMethod(Optional sMsg As String = "")
        ' zmiana nazwy metody wymaga zmiany w DumpMethodOrMsg - który ucina odpowiednio Stack
        DumpMethodOrMsg(True, sMsg, 0)
    End Sub

    ''' <summary>
    ''' Log message, with appropriate indent (from stack depth and iLovel).
    ''' </summary>
    Public Shared Sub DumpMessage(sMsg As String, Optional iLevel As Integer = 1)
        ' zmiana nazwy metody wymaga zmiany w DumpMethodOrMsg - który ucina odpowiednio Stack
        DumpMethodOrMsg(False, sMsg, iLevel)
    End Sub


    Private Shared Sub DumpMethodOrMsg(bAddMethod As Boolean, sMsg As String, iLevel As Integer)
        ' wy³¹czenie do SUB poni¿szych, ¿eby by³ wspólny kod do liczenia g³êbokoœci

        If _LogLevel = -1 Then Return

        Dim sPrefix As String = ""
        Dim iDepth As Integer = 0
        Dim sCurrMethod As String = ""

        Dim sTrace As String = ""

        ' Policz g³êbokoœæ wywo³añ, czyli ile jest metod w Stack, oraz wylicz nazwê metody

        Try
            ' w .Net Std 2.0 i póŸniejszych, lepiej by³oby StackTrace u¿ywaæ

            sTrace = Environment.StackTrace
        Catch ex As Exception
            ' Could not load file or assembly 'System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'. The located assembly's manifest definition does not match the assembly reference. (Exception from HRESULT: 0x80131040)
        End Try

        If String.IsNullOrWhiteSpace(sTrace) Then
            sCurrMethod = "<stack is empty>"
        Else
            Dim subs As String() = sTrace.Split(vbCr, options:=StringSplitOptions.RemoveEmptyEntries)
            Dim iCurrMethod As Integer = -1

            For iLoop As Integer = 0 To subs.Length - 2
                If subs(iLoop).Contains(".DumpMethodOrMsg(") Then
                    If subs(iLoop + 1).Contains(".DumpCurrMethod(") OrElse
                                subs(iLoop + 1).Contains(".DumpMessage(") Then

                        iCurrMethod = iLoop + 2 ' bo ma pomin¹æ: DumpMethodOrMsg oraz DumpCurrMethod, 
                    Else
                        iCurrMethod = iLoop + 1 ' bo ma pomin¹æ: DumpMethodOrMsg (w Release nie ma DumpCurrMethod, kod jest optymalizowany?)
                    End If

                    Exit For
                End If
            Next


            If iCurrMethod < 1 Then
                sCurrMethod = "<bad stack?>"
            Else
                'Debug.WriteLine("subs(iCurrMethod)=" & subs(iCurrMethod).Trim)
                If bAddMethod Then sCurrMethod = subs(iCurrMethod).Trim.Substring(3)    ' z pominiêciem "at "
                'Debug.WriteLine("iLoop from " & iCurrMethod + 1 & " to " & subs.Length - 1)
                For iLoop As Integer = iCurrMethod + 1 To subs.Length - 1
                    If subs(iLoop).Contains("System.Runtime.CompilerServices.") Then Continue For
                    If subs(iLoop).Contains("System.Threading.Tasks.") Then Continue For
                    If subs(iLoop).Contains("System.Windows.") Then Continue For
                    If subs(iLoop).Contains("at MS.Internal.") Then Continue For
                    If subs(iLoop).Contains("at MS.Win32.") Then Continue For

                    sPrefix &= "  "
                    iDepth += 1
                Next

            End If

            'Debug.WriteLine("iDepth=" & iDepth)

            '' skrócenie bardzo d³ugiego typu:
            '' BtWatchDump.MainPage.VB$StateMachine_13_BTwatch_Received.MoveNext() 
            sCurrMethod = sCurrMethod.Replace(".VB$StateMachine_", ".VB$")

            If sCurrMethod.EndsWithOrdinal(".MoveNext()") Then sCurrMethod = sCurrMethod.Substring(0, sCurrMethod.Length - 11)
        End If

        Append(iDepth + iLevel, sPrefix & sCurrMethod & " " & sMsg)

    End Sub


#Region "SettingsString 'appFailData' handling"

    ''' <summary>
    ''' Reset variable, returning its value before reset. If settings are not initialized, returns Empty
    ''' </summary>
    Public Shared Function CrashMessageReset() As String
        Try
            Dim ret As String = NetConfigs.GetSettingsString("appFailData")
            NetConfigs.SetSettingsString("appFailData", "")
            Return ret
        Catch ex As Exception
            Return ""
        End Try
    End Function

    ''' <summary>
    ''' Add persistent crash message to the settings variable 'appFailData'.
    ''' This will append a timestamped message to the log, which can be used for debugging or error reporting.
    ''' If settings are not initialized, nothing will happen.
    Public Shared Sub CrashMessageAdd(sMsg As String, Optional sMsg1 As String = "")
        Dim message As String = Date.Now.ToString("yyyy.MM.dd HH:mm:ss") & " " & sMsg & " " & sMsg1 & vbCrLf & sMsg & vbCrLf
        Append(0, sMsg)
        '#If DEBUG Then
        '        MakeToast(sMsg)
        '#End If
        Try
            NetConfigs.AppendSettingsString("appFailData", message)
        Catch ex As Exception

        End Try
    End Sub


    ''' <summary>
    ''' Add persisten crash message to the settings variable 'appFailData'.
    ''' This will append a timestamped message to the log, which can be used for debugging or error reporting.
    ''' If settings are not initialized, nothing will happen.
    ''' </summary>
    Public Shared Sub CrashMessageAdd(sTxt As String, ex As Exception, Optional bWithStack As Boolean = False)
        Dim exMsg As String = ""
        If ex IsNot Nothing Then
            exMsg = ex.ToString() & ":" & ex.Message
            If bWithStack AndAlso Not Equals(ex.StackTrace, Nothing) Then exMsg = exMsg & vbCrLf & ex.StackTrace
        End If
        CrashMessageAdd(sTxt, CrashMessageGetStackMessage(ex, bWithStack))
    End Sub


#End Region

#Region "dump asembly i metody"

#If NETSTANDARD2_0_OR_GREATER Then

    ''' <summary>
    ''' Force load of all assemblies (works only in WPF/MAUI/WinUI3/Uno desktop)
    ''' </summary>
    Public Sub ForceLoadAssemblies()

        Dim asm = Reflection.Assembly.GetEntryAssembly()

        If asm Is Nothing Then
            asm = Reflection.Assembly.GetExecutingAssembly()
        End If

        For Each ref In asm.GetReferencedAssemblies()
            Assembly.Load(ref)
        Next

        'For Each file In IO.Directory.GetFiles(AppContext.BaseDirectory, "*.dll")
        '    Try
        '        Assembly.LoadFrom(file)
        '    Catch
        '        ' pomiñ b³êdy
        '    End Try
        'Next
    End Sub


    ''' <summary>
    ''' Dump all assemblies and methods within all non-system libraries. Can be long. But beware - .Net is lazy in loading assemblies, so call too early doesn't return really all assemblies.
    ''' <paramref name="full"/>if FALSE, only assemblies and types within it, if TRUE, also fields/interfaces/methods inside type
    ''' </summary>
    Public Function DumpModules(DumpInsideType As Boolean) As String

        Dim ret As String = "Dump modu³ów: "

        For Each asmbl In AppDomain.CurrentDomain.GetAssemblies()
            ret &= "  assembly: " & asmbl.GetName.ToString & vbCrLf
            If DumpModulesTylkoName(asmbl) Then Continue For

            For Each t In asmbl.GetExportedTypes() ' uwaga: .Net Std 1.5 dopiero!
                'If Not t.IsSealed Then Continue For ' bez mo¿liwoœci dziedziczenia, ale dlaczego to mia³oby byc wa¿ne to nie wiem
                'If Not t.IsAbstract Then Continue For ' ponoæ static s¹ Abstract, ale to coœ nie pasuje...
                ' static class / module

                ret &= "    typek: " & t.FullName & vbCrLf

                If Not DumpInsideType Then Continue For

                'For Each enm As String In t.GetEnumNames
                '    ret &= "      enum: " & enm & vbCrLf
                'Next

                For Each fld As FieldInfo In t.GetFields
                    ret &= "      fld: " & fld.Name & vbCrLf
                Next

                For Each intf As Type In t.GetInterfaces
                    ret &= "      intf: " & intf.Name & vbCrLf
                Next

                For Each mtd In t.GetMethods() ' BindingFlags.Public
                    ret &= "      mtd: " & mtd.ToString & vbCrLf
                Next
            Next
        Next

        Return ret

    End Function

    Private Function DumpModulesTylkoName(asmbl As Assembly) As Boolean
        ' asmname: PresentationFramework.Aero2, Version = 8.0.0.0, Culture = neutral, PublicKeyToken = 31bf3856ad364e35
        Dim asmname As String = asmbl.GetName.ToString
        If asmname.StartsWith("System") Then Return True
        If asmname.StartsWith("Microsoft") Then Return True
        If asmname.StartsWith("PresentationFramework") Then Return True

        Dim iInd As Integer = asmname.IndexOf(",")
        If iInd > 0 Then asmname = asmname.Substring(0, iInd)

        Dim filtr As String = "|WindowsBase|netstandard|PresentationCore|DirectWriteForwarder|UIAutomationTypes|UIAutomationProvider|"
        Return filtr.Contains("|" & asmname & "|")

    End Function
#End If



#End Region


    '    .AttachLogTextBox(TextBox, INT maxlines) - tu bedzie pokazywalo - Object, propname, maxlines z obsolete ¿e mo¿e nie dzia³aæ bo wykorzystuje reflection

    '.CrashMessageAdd - to co teraz
    '.CrashMessageShow
    '    .CrashMessageGet
    '    .CrashMessageReset
    '    .CrashMessageEventLogShow



    Public Class LogEntry
        Inherits BaseStruct

        Public Property Timestamp As DateTime
        Public Property Level As Integer
        Public Property Message As String

        Public Sub New(timestamp As DateTime, level As Integer, message As String)
            Me.Timestamp = timestamp
            Me.Message = message
            Me.Level = level
        End Sub

        Public Overrides Function ToString() As String
            Return $"{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}"
        End Function

    End Class


End Class
