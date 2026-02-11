#Region "Namespaces "

Imports System
Imports System.IO
Imports MaxGeneric
Imports System.Text
Imports System.Reflection.MethodBase

#End Region

Public Class Response

#Region "Global Declarations "

    'Create Instances - Start
    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _DataBase As New MaxModule.DataBase()
    'Create Instances - Stop

#End Region

#Region "Get Processed Files "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Processed Files
    'Created        : 11/08/2012
    Public Sub GetProcessedFiles()

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim ProcessedFiledetails As DataTable = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim FileType As String = Nothing, FileTypeId As Short = 0, TableName As String = Nothing
        Dim ProcessedFile As String = Nothing, ReportContent As String = Nothing, ReportFile As String
        Dim ProcessedFolder As String = Nothing, FilesInFolder As String() = Nothing, Index As Short = 0
        Dim InputFileId As Integer = 0, OrganizationId As Integer = 0, ProcessedFileName As String = Nothing
        'Variable Declarations - Stop

        Try

            'Get Processed File Details
            ProcessedFiledetails = _Common.GetProcessedFiles()

            'Loop thro the Processed files - Start
            For Each _DataRow In ProcessedFiledetails.Rows

                'Get Values - Start
                FileType = clsGeneric.NullToString(_DataRow(Helper.ColFileType))
                TableName = clsGeneric.NullToString(_DataRow(Helper.ColTableName))
                InputFileId = clsGeneric.NullToInteger(_DataRow(Helper.ColFileId))
                FileTypeId = clsGeneric.NullToShort(_DataRow(Helper.ColFileTypeId))
                OrganizationId = clsGeneric.NullToInteger(_DataRow(Helper.ColOrgId))
                ProcessedFileName = clsGeneric.NullToString(_DataRow(Helper.ColFileName))
                'Get Values - Stop

                'if processed folder exists - Start
                If Directory.Exists(Helper.ProcessedFolder(FileType)) Then

                    'Get Files in Folder - Start
                    FilesInFolder = Directory.GetFiles(Helper.ProcessedFolder(FileType),
                        Path.GetFileNameWithoutExtension(ProcessedFileName) &
                        Helper.ProcessedExtension(FileType))
                    'Get Files in Folder - Stop

                    'If Files exist in folder - Start
                    If Not FilesInFolder Is Nothing Then

                        'Loop thro the Files in Folder - Start
                        For Index = 0 To FilesInFolder.GetUpperBound(0)

                            'Get processed File
                            ProcessedFile = clsGeneric.NullToString(FilesInFolder(Index))

                            'if file read successful - Start
                            If ReadProcessedFile(FileType, FileTypeId, InputFileId, TableName, ProcessedFile, ReportContent) Then

                                'if Update Transaction Summary Successful - Start
                                If UpdateTransactionSummary(FileTypeId, InputFileId) Then

                                    'Rename File To updated - Start
                                    Call _Common.RenameFile(ProcessedFile, ProcessedFile &
                                        Helper.UpdatedExtension, False)
                                    'Rename File to Updated - Stop

                                    'if generate Report - Start
                                    If Helper.GenerateReport(FileType) = EnumHelp.YesNo.Yes Then

                                        'if report directory exists - Start
                                        If Directory.Exists(Helper.ReportFolder(FileType)) Then

                                            'Report File Path\Name
                                            ReportFile = Helper.ReportFolder(FileType) & Path.GetFileName(ProcessedFile)

                                            'Create Report
                                            Call clsGeneric.CreateFile(ReportFile, False, ReportContent)

                                        End If
                                        'if report directory exists - Stop

                                    End If
                                    'if generate Report - Stop

                                Else

                                    'Rename File To updated - Start
                                    Call _Common.RenameFile(ProcessedFile, ProcessedFile &
                                        Helper.ErrorExtension, False)
                                    'Rename File to Updated - Stop

                                End If
                                'if Update Transaction Summary Successful - Stop

                            Else

                                'Rename File To updated - Start
                                Call _Common.RenameFile(ProcessedFile, ProcessedFile &
                                    Helper.ErrorExtension, False)
                                'Rename File to Updated - Stop

                            End If
                            'if file read successful - Stop

                        Next
                        'Loop thro the Files in Folder - Stop

                    End If
                    'If Files exist in folder - Stop

                End If
                'if processed folder exists - Stop

            Next
            'Loop thro the Processed files - Stop

        Catch ex As Exception

            'Log Error
            Call _Common.ErrorLog(GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "Read Processed File "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Read Processed File
    'Created        : 12/08/2012
    Private Function ReadProcessedFile(ByVal FileType As String,
        ByVal FileTypeId As Short, ByVal InputFileId As Integer,
        ByVal TableName As String, ByVal ProcessedFile As String,
        ByRef ReportContent As String) As Boolean

        'Create Instances - Start
        Dim _StringBuilder As New StringBuilder
        Dim _StreamReader As StreamReader = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim FooterLines As Integer = 0, HeaderLines As Short = 0
        Dim UpdateStatus As Boolean = False, BodyLines As Integer = 0, ArrayIndex As Short = 0
        Dim SqlStatement As String = Nothing, StatusType As String = Nothing, LineLimitCounter As Integer = 0
        Dim SQLStatementArr() As String = Nothing, LineContent As String = Nothing, LineCounter As Integer = 1
        'Variable Declarations - Stop

        Try

            'if processed File exists - Start
            If File.Exists(ProcessedFile) Then

                'Get Values - Start
                HeaderLines = Helper.HeaderLines(FileType)
                FooterLines = Helper.FooterLines(FileType)
                'Get Values - Stop

                'Get Header/Body/Footer Lines - Start
                Call MaxMiddleware.Helper.GetFileLines(ProcessedFile, _
                    HeaderLines, BodyLines, FooterLines)
                'Get Header/Body/Footer Lines - Stop

                'Assign the Size of the string array
                ReDim SQLStatementArr(_Common.SetArrayLength(BodyLines))

                'Open File in Default Format
                _StreamReader = New StreamReader(ProcessedFile, Encoding.Default)

                'loop thro the file contents - Start
                While _StreamReader.Peek <> -1

                    'get Line Contents
                    LineContent = _StreamReader.ReadLine()

                    'if only body lines - Start
                    If LineCounter > HeaderLines And LineCounter < FooterLines Then

                        'Get Status Type
                        StatusType = Right(LineContent, 1)

                        'Build SQL Statement - Start
                        SqlStatement &= GetSQLStatment(InputFileId, FileType, _
                            TableName, LineContent, StatusType)
                        'Build SQL Statement - Stop

                    End If
                    'if only body lines - Stop

                    'increment Line Limit/Counter - Start
                    LineCounter = LineCounter + 1
                    LineLimitCounter = LineLimitCounter + 1
                    'increment Line Limit/Counter - Stop

                    'If the Rows are Grater or Equal to Number Of max Per Batch - Start
                    If LineLimitCounter >= Helper.LineLimit Then

                        If Not FormHelp.IsBlank(SqlStatement) Then

                            'Assign the string to String Array - Start
                            SQLStatementArr(ArrayIndex) = SqlStatement
                            ArrayIndex = ArrayIndex + 1
                            'Assign the string to String Array - Stop

                            'Clear Values - Start
                            SqlStatement = String.Empty
                            LineLimitCounter = 0
                            'Clear Values - Stop

                        End If

                    End If
                    'If the Rows are Grater or Equal to Number Of max Per Batch - Stop

                    'If Genearate Report - Start
                    If Helper.GenerateReport(FileType) = EnumHelp.YesNo.Yes Then
                        If Not LineCounter > FooterLines Then
                            'Build Report Content
                            Call _StringBuilder.AppendLine(Left(LineContent, Helper.ReportLineLength(FileType)))
                        Else
                            'Build Report Content
                            Call _StringBuilder.Append(Left(LineContent, Helper.ReportLineLength(FileType)))
                        End If
                       
                    End If
                    'If Genearate Report - Stop

                End While
                'loop thro the file contents - Stop

                'If SQL statement Is not Blank For Last Round Of loops - Start
                If Not FormHelp.IsBlank(SqlStatement) Then

                    'Assign the string to String Array - Start
                    SQLStatementArr(ArrayIndex) = SqlStatement
                    'Assign the string to String Array - Stop

                    'Clear Values - Start
                    SqlStatement = String.Empty
                    LineLimitCounter = 0
                    'Clear Values - Stop

                End If
                'If SQL statement Is not Blank For Last Round Of loops - Stop

                'Update Transaction Status
                UpdateStatus = _DataBase.ExecuteSQL(SQLStatementArr)

            End If
            'if processed File exists - Stop

            'If Genearate Report - Start
            If Helper.GenerateReport(FileType) = EnumHelp.YesNo.Yes Then
                'Set Report Content
                ReportContent = _StringBuilder.ToString()
            End If
            'If Genearate Report - Stop

            Return UpdateStatus

        Catch ex As Exception

            'Log Error
            Call _Common.ErrorLog(GetCurrentMethod.ToString(), ex.Message)

            Return False

        Finally

            'Destroy Stream Reader
            Call _Common.DestroyStreamReader(_StreamReader)

        End Try

    End Function

#End Region

#Region "Build SQL Statement "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Build Where Condition and Value
    'Created        : 13/11/2008
    Private Function GetSQLStatment(ByVal InputFileId As Long, _
        ByVal FileType As String, ByVal TableName As String, _
        ByVal LineContent As String, ByVal StatusType As String) As String

        'Variables Declarations - Start
        Dim StatusDescColumn As String = Nothing
        Dim WhereColumn As String = Nothing, WhereValue As String = Nothing, ColumnCounter As Short = 0
        Dim WhereSQL As String = Nothing, StatusCodeValue As String = Nothing
        Dim SqlStatementArr() As String = Nothing, StatusDescValue As String = Nothing, StatusColumn As String = Nothing
        'Variables Declarations - Stop

        Try

            'loop thro the total where cols - Start
            For ColumnCounter = 1 To Helper.TotalWhereCols(FileType)

                'Get Where Column
                WhereColumn = clsGeneric.NullToString(Helper.WhereColumn(FileType, ColumnCounter))

                'Get Where Value - Start
                WhereValue = _Common.GetPositionValue(LineContent, Helper.WhereValueStart( _
                    FileType, ColumnCounter), Helper.WhereValueEnd(FileType, ColumnCounter), 0, 0)
                'Get Where Value - Stop

                'Build Where Condition - Start
                If FormHelp.IsBlank(WhereSQL) Then
                    WhereSQL = WhereColumn & clsGeneric.AddEqual() & clsGeneric.AddQuotes(WhereValue)
                Else
                    WhereSQL &= " AND " & WhereColumn & clsGeneric.AddEqual() & clsGeneric.AddQuotes(WhereValue)
                End If
                'Build Where Condition - Stop

            Next
            'loop thro the total where cols - Stop

            'Get Status Code Column
            StatusColumn = Helper.StatusCodeCol(FileType)

            'Get Status Desc Column
            StatusDescColumn = Helper.StatusDescCol(FileType)

            'Get Status Code value - Start
            StatusCodeValue = _Common.GetPositionValue(LineContent,
                Helper.StatusCodeStart(FileType), Helper.StatusCodeEnd(FileType), 0, 0)
            'Get Status Code value - Stop,

            'Get Error Description - Start
            StatusDescValue = _Common.GetPositionValue(LineContent,
                Helper.StatusDescStart(FileType), Helper.StatusDescEnd(FileType), 0, 0)
            'Get Status Code - Stop

            ReDim SqlStatementArr(5)

            'Build SQLStatement - Start
            SqlStatementArr(0) = " UPDATE " & clsGeneric.AddSquareBracket(TableName) & " SET "
            SqlStatementArr(1) = StatusColumn & clsGeneric.AddEqual() & clsGeneric.AddQuotes(StatusCodeValue)
            SqlStatementArr(2) = clsGeneric.AddComma() & StatusDescColumn & clsGeneric.AddEqual() & clsGeneric.AddQuotes(StatusDescValue)
            SqlStatementArr(3) = clsGeneric.AddComma() & Helper.StatusFlagCol(FileType) & clsGeneric.AddEqual() & clsGeneric.AddQuotes(StatusType)
            SqlStatementArr(4) = " WHERE " & WhereSQL
            SqlStatementArr(5) = " AND " & Helper.FileIdCol(FileType) & clsGeneric.AddEqual & InputFileId & clsGeneric.AddSemiColon()
            'Build SQLStatement - Stop

            Return String.Join(String.Empty, SqlStatementArr)

        Catch ex As Exception

            'log error
            Call _Common.ErrorLog(GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        End Try

    End Function

#End Region

#Region "Update Transaction Summary "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Update Transaction Summary
    'Created        : 13/11/2008
    Private Function UpdateTransactionSummary(ByVal FileTypeId As Short,
        ByVal InputFileId As Integer) As Boolean

        Return _DataBase.ExecuteSQL(Helper.SQLUpdateTransactionSummary &
            FileTypeId & clsGeneric.AddComma() & InputFileId)

    End Function

#End Region

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Public Sub New()

    End Sub
End Class
