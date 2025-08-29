Imports System.Runtime.CompilerServices

Partial Module LogExtensions

    ''' <summary>
    ''' Append a BaseStruct to the log as a JSON string.
    ''' </summary>
    <Extension>
    Public Sub Append(ByVal obj As Object, strukt As BaseStruct)
        Log.Append(strukt)
    End Sub

    ''' <summary>
    ''' Append Exception to the log.
    ''' This will include the exception message and optionally the stack trace.
    ''' </summary>
    ''' <param name="sTxt">Text to append before the exception message.</param>
    ''' <param name="ex">Exception to log.</param>
    ''' <param name="bWithStack">If true, includes the stack trace in the log x.</param>
    <Extension>
    Public Sub Append(ByVal obj As Object, sTxt As String, ex As Exception, Optional bWithStack As Boolean = False)
        Log.Append(sTxt, ex, bWithStack)
    End Sub


    ''' <summary>
    ''' Append text to the log.
    ''' </summary>
    ''' <param name="sText">Text to append.</param>
    <Extension>
    Public Sub Append(ByVal obj As Object, sText As String)
        Log.Append(sText)
    End Sub


    ''' <summary>
    ''' Append a message to the log with a specified log level.
    ''' The log level determines whether the message will be included in the log based on the current LogLevel setting.
    ''' If the message exceeds the maximum character length, older entries are removed until within limits.
    ''' It will also raise events to notify subscribers about the new log x.
    ''' If it is DEBUG version, message will be sent do Debug.WriteLine as well.
    ''' </summary>
    <Extension>
    Public Sub Append(ByVal obj As Object, logLevel As Integer, sMsg As String)
        Log.Append(logLevel, sMsg)
    End Sub

    ''' <summary>
    ''' Add persistent crash message to the settings variable 'appFailData'.
    ''' This will append a timestamped message to the log, which can be used for debugging or error reporting.
    ''' If settings are not initialized, nothing will happen.
    <Extension>
    Public Sub CrashMessageAdd(ByVal obj As Object, sMsg As String, Optional sMsg1 As String = "")
        Log.CrashMessageAdd(sMsg, sMsg1)
    End Sub


    ''' <summary>
    ''' Add persisten crash message to the settings variable 'appFailData'.
    ''' This will append a timestamped message to the log, which can be used for debugging or error reporting.
    ''' If settings are not initialized, nothing will happen.
    ''' </summary>
    <Extension>
    Public Sub CrashMessageAdd(ByVal obj As Object, sTxt As String, ex As Exception, Optional bWithStack As Boolean = False)
        Log.CrashMessageAdd(sTxt, ex, bWithStack)
    End Sub


End Module
