


''' <summary>
''' simple "database class", using JSON file
''' </summary>
''' <typeparam name="TYP">Type of elements</typeparam>
Public Class BaseList(Of TYP)
    Inherits ObservableList(Of TYP)
    Implements IDisposable

    Private ReadOnly _filename As String
    Private _copyFilename As String
    Private _fileDateOnRead As Date

    ''' <summary>
    ''' If TRUE, .Save makes .bak file with previous state
    ''' </summary>
    Public UseBak As Boolean = False

    Private _loadMemSizeKB As Integer

    ''' <summary>
    ''' create new list, and use given file in given folder as data backing
    ''' </summary>
    ''' <param name="folder">If NULL, then list would be not file backed</param>
    Public Sub New(folder As String, Optional fileName As String = "items.json")
        MyBase.New

        If String.IsNullOrWhiteSpace(folder) Then
            _filename = ""
            _copyFilename = ""
        Else
            If String.IsNullOrWhiteSpace(fileName) Then
                Throw New ArgumentException("if you provided folder, filename cannot be null")
            End If
            _filename = IO.Path.Combine(folder, fileName)
        End If

    End Sub

    ''' <summary>
    ''' Create copy of data file in given folder. Since this call, saving would save file to both folders.
    ''' </summary>
    ''' <param name="folderForCopy">Folder for copy of data file, or String.Empty or NULL if no copy should be maintained</param>
    Public Sub MaintainCopy(folderForCopy As String)
        If _filename = "" Then
            Throw New ArgumentException("List is not file backed - cannot maintan copy")
        End If

        If String.IsNullOrEmpty(folderForCopy) Then
            _copyFilename = ""
            Return
        End If

        '_copyFilename = _filename.Replace(IO.Path.GetDirectoryName(_filename), folderForCopy)
        ' zmiana z powy¿szego (mojego) na Chat, bo replace zmieni oba wyst¹pienia przy np. "C:\data\sub\data.json"
        _copyFilename = IO.Path.Combine(folderForCopy, IO.Path.GetFileName(_filename))
        IO.File.Copy(_filename, _copyFilename, True)

        TryMakeCopy()
    End Sub

    Private Sub TryMakeCopy()
        If _filename = "" Then Return

        If String.IsNullOrEmpty(_copyFilename) Then Return
        IO.File.Copy(_filename, _copyFilename, True)
    End Sub

    ''' <summary>
    ''' This method is called when Load ends with empty list - override it to fill default entries
    ''' </summary>
    Protected Overridable Sub InsertDefaultContent()

    End Sub

#Region "operations on data file"

    ''' <summary>
    ''' load list from file
    ''' </summary>
    ''' <param name="doClear">if True, then clear list before loading new data</param>
    ''' <remarks>if file doesn't exist or is empty, it will be filled with default content (see InsertDefaultContent)</remarks>
    ''' <returns>False: no or empty file, True: something was read</returns>
    Public Overridable Function Load(Optional doClear As Boolean = False) As Boolean
        If _filename = "" Then
            Throw New ArgumentException("List is not file backed - cannot load it")
        End If

        Dim sTxt As String = ""
        If IO.File.Exists(_filename) Then
            sTxt = IO.File.ReadAllText(_filename)
        End If

        If String.IsNullOrWhiteSpace(sTxt) Then
            If doClear Then
                Clear()
                InsertDefaultContent()
            End If
            Return False
        End If

            _fileDateOnRead = GetFileDate()

        If Import(sTxt, doClear) Then Return True
        ' if we simply Append to file, it can have last "]" missing, so we try adding it
        Return Import(sTxt & "]", doClear)

    End Function

    ''' <summary>
    ''' return difference in managed memory before and after loading data from file (using GC.GetTotalMemory)
    ''' </summary>
    ''' <returns>KiB of consumed memory, or -1 if something goes bad</returns>
    Public Function GetOnLoadMemSizeKB() As Integer
        Return Math.Max(-1, _loadMemSizeKB)
    End Function

    Private Shared Function GetKibibytes() As Long
        Return GC.GetTotalMemory(False) / 1024
        'Return Process.GetCurrentProcess.WorkingSet64 / 1024
        ' Windows.System.MemoryManager.AppMemoryUsage
    End Function

    ''' <summary>
    ''' load list from string
    ''' </summary>
    ''' <param name="doClear">if True, then clear list before loading new data</param>
    ''' <param name="jsonContent">JSON string to be deserialized</param>
    ''' <returns>False if string cannot be deserialized</returns>
    Public Overridable Function Import(jsonContent As String, Optional doClear As Boolean = False) As Boolean

        Dim initMem As Long = GetKibibytes()

        Try
            Dim lista As ObservableList(Of TYP) = Newtonsoft.Json.JsonConvert.DeserializeObject(Of ObservableList(Of TYP))(jsonContent)
            If lista Is Nothing Then Return False
            If doClear Then Clear()

            MyBase.AddRange(lista)
            _loadMemSizeKB = GetKibibytes() - initMem
            Return True
        Catch ex As Exception
        End Try

        Return False
    End Function
    ''' <summary>
    ''' you can use it as a constructor of list item from JSON string
    ''' </summary>
    ''' <param name="sJSON"></param>
    ''' <returns></returns>
    Public Function LoadItem(sJSON As String) As TYP
        Try
            Return Newtonsoft.Json.JsonConvert.DeserializeObject(Of TYP)(sJSON)
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' Export data to string
    ''' </summary>
    ''' <param name="bIgnoreNulls">if NullValueHandling.Ignore and DefaultValueHandling.Ignore should be true (shorten file)</param>
    ''' <returns>Empty if no items, else formatted JSON with data dump</returns>
    Public Function Export(Optional bIgnoreNulls As Boolean = False) As String
        If MyBase.Count < 1 Then Return ""

        If bIgnoreNulls Then
            Dim oSerSet As New Newtonsoft.Json.JsonSerializerSettings With {.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore, .DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Ignore}
            Return Newtonsoft.Json.JsonConvert.SerializeObject(MyBase.AsEnumerable, Newtonsoft.Json.Formatting.Indented, oSerSet)
        Else
            Return Newtonsoft.Json.JsonConvert.SerializeObject(MyBase.AsEnumerable, Newtonsoft.Json.Formatting.Indented)
        End If

    End Function


    ''' <summary>
    '''  save data to file
    ''' </summary>
    ''' <param name="bIgnoreNulls">if NullValueHandling.Ignore and DefaultValueHandling.Ignore should be true (shorten file)</param>
    ''' <returns></returns>
    Public Overridable Function Save(Optional bIgnoreNulls As Boolean = False) As Boolean
        If _filename = "" Then
            Throw New ArgumentException("List is not file backed - cannot save it")
        End If

        'If MyBase.Count < 1 Then Return False

        Dim sTxt As String = Export(bIgnoreNulls)

        If Not IO.Directory.Exists(IO.Path.GetDirectoryName(_filename)) Then
            IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(_filename))
        End If

        If UseBak AndAlso IO.File.Exists(_filename) Then
            IO.File.Delete(_filename & ".bak")
            IO.File.Move(_filename, _filename & ".bak")
        End If

        IO.File.WriteAllText(_filename, sTxt)
        TryMakeCopy()
        _fileDateOnRead = Date.Now


        Return True
    End Function

    ''' <summary>
    '''  save data to file with filename suffixed with '.tmp'
    ''' </summary>
    ''' <param name="bIgnoreNulls">if NullValueHandling.Ignore and DefaultValueHandling.Ignore should be true (shorten file)</param>
    ''' <returns></returns>
    Public Overridable Function SaveTemp(Optional bIgnoreNulls As Boolean = False) As Boolean
        If _filename = "" Then
            Throw New ArgumentException("List is not file backed - cannot save it")
        End If

        If MyBase.Count < 1 Then Return False

        Dim sTxt As String = Export(bIgnoreNulls)

        Dim dir = IO.Path.GetDirectoryName(_filename)
        If Not IO.Directory.Exists(dir) Then IO.Directory.CreateDirectory(dir)

        IO.File.WriteAllText(_filename & ".tmp", sTxt)

        Return True
    End Function


    ''' <summary>
    ''' GetLastWriteTime of data file, or 1 I 1970 if file doesn't exist (so it would seem as very old) 
    ''' </summary>
    Public Function GetFileDate() As Date
        If _filename = "" Then
            Throw New ArgumentException("List is not file backed - cannot check file date")
        End If

        If IO.File.Exists(_filename) Then
            Return IO.File.GetLastWriteTime(_filename)
        Else
            Return New Date(1970, 1, 1)
        End If
    End Function

    ''' <summary>
    ''' check if file was changed since last Load/Save
    ''' </summary>
    ''' <returns>TRUE if file was changed, FALSE if not, or list is not file backed
    ''' </returns>
    Public Function IsFileChangedSinceLoad() As Boolean
        If _filename = "" Then Return False

        If _fileDateOnRead = Date.MinValue Then Return False ' we didn't load it yet
        Return GetFileDate() > _fileDateOnRead
    End Function

    ''' <summary>
    ''' Check if file is older than given number of days; if list is not file backed returns false
    ''' </summary>
    Public Function IsFileOlderThanDays(days As Integer) As Boolean
        If _filename = "" Then Return False
        Return GetFileDate().AddDays(days) < Date.Now
    End Function

    ''' <summary>
    ''' Check if file is read-only (not as file attribute, but if cannot be opened for write - so read-only network places are also handled)
    ''' </summary>
    ''' <returns></returns>
    Public Function IsFileReadOnly() As Boolean
        If _filename = "" Then Return False
        Try
            Using fs As IO.FileStream = IO.File.Open(_filename, IO.FileMode.Open, IO.FileAccess.ReadWrite)
            End Using
            Return False
        Catch ex As Exception
            Return True
        End Try
    End Function


    ''' <summary>
    ''' check if file last write was more than days  ago; if list is not file backed returns false
    ''' </summary>
    Public Function IsObsolete(days As Integer)
        If _filename = "" Then Return False

        If GetFileDate.AddDays(days) < Date.Now Then Return True
        Return False
    End Function

    ''' <summary>
    ''' Returns file size (in bytes) - size of file as it is, before Save
    ''' </summary>
    ''' <returns></returns>
    Public Function GetFileSize() As Integer
        If _filename = "" Then Return 0
        If Not IO.File.Exists(_filename) Then Return 0

        Return New IO.FileInfo(_filename).Length

    End Function

#End Region

#Region "proxies for internal list"
    ''' <summary>
    ''' get internal list of items
    ''' </summary>
    <Obsolete("you can use internal list directly, please remove '.GetList' from call (e.g. foreach(x in list) instead of foreach(x in list.GetList)")>
    Public Function GetList() As ObservableList(Of TYP)
        Return MyBase.AsEnumerable
    End Function

    ''' <summary>
    ''' get internal list of items
    ''' </summary>
    <Obsolete("you can use internal list directly, please change '_list' to 'me' (C#: this) in calls")>
    Protected ReadOnly Property _list As ObservableList(Of TYP)
        Get
            Return MyBase.AsEnumerable
        End Get
    End Property



#End Region


#Region "delayed save"


    Private _SaveMetaDataAfterCount As UInt16 = 1
    Private _SaveMetaDataAfterTime As New TimeSpan(0, 0, 60)

    Private _CurrSaveMetaDataCounter As UInt16 = 1
    Private _SaveMetaDataTimer As System.Threading.Timer

    Private _isDirty As Boolean


    ''' <summary>
    ''' Configure DelayedSave (and saves list if it is dirty now). 
    ''' </summary>
    ''' <param name="count">Save after defined number of DelayedSave call</param>
    ''' <param name="time">Save after defined TimeSpan after last DelayedSave call</param>
    Public Sub SetDelay(count As UInt16, time As TimeSpan)
        _SaveMetaDataTimer?.Dispose()
        _SaveMetaDataTimer = Nothing

        If _isDirty Then Save() ' teoretycznie mo¿na by³oby sprawdzaæ czy siê zapisa³o, ale teraz zawsze jest ret=true
        _isDirty = False

        _SaveMetaDataAfterTime = time
        _SaveMetaDataAfterCount = Math.Max(count, 1)
        _CurrSaveMetaDataCounter = _SaveMetaDataAfterCount
    End Sub

    ''' <summary>
    ''' Configure DelayedSave (and saves dictionary if it is dirty now). 
    ''' </summary>
    ''' <param name="count">Save after defined number of DelayedSave call</param>
    ''' <param name="seconds">Save after seconds after last DelayedSave call</param>
    Public Sub SetDelay(count As UInt16, seconds As Integer)
        SetDelay(count, TimeSpan.FromSeconds(seconds))
    End Sub

    ''' <summary>
    ''' mark list as dirty for DelayedSave
    ''' </summary>
    ''' <param name="force">TRUE if it should be saved without delay</param>
    Public Sub DelayedSave(Optional force As Boolean = False)
        _isDirty = True

        _SaveMetaDataTimer?.Dispose()
        _SaveMetaDataTimer = Nothing

        _CurrSaveMetaDataCounter -= 1
        If force Then _CurrSaveMetaDataCounter = 0

        If _CurrSaveMetaDataCounter > 0 Then
            _SaveMetaDataTimer = New System.Threading.Timer(Sub() DelayedSave(True), Nothing, _SaveMetaDataAfterTime, Threading.Timeout.InfiniteTimeSpan)
            Return
        End If

        Save()
        _isDirty = False
        _CurrSaveMetaDataCounter = _SaveMetaDataAfterCount
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        _SaveMetaDataTimer?.Dispose()
        _SaveMetaDataTimer = Nothing
    End Sub

#End Region


#If False Then
    ' error BC37234: Late binding is not supported in current project type.
    ' wymaga³oby: Imports System.Reflection

    ''' <summary>
    ''' shortcut for Find(delegate), vb: Find(function(x) x.fieldName = fieldValue), c#: Find(x => x.fieldName = fieldValue)
    ''' </summary>
    ''' <param name="fieldName">Name of property (case sensitive)</param>
    ''' <returns>The first element that matches the condition, if found; otherwise, the default value for type T</returns>
    Public Function FindItem(fieldName As String, fieldValue As String) As TYP
        Return MyBase.Find(Function(x) x.GetType.GetRuntimeProperty(fieldName)?.GetValue(x) = fieldValue)
    End Function
#End If

End Class




