#Region "NameSpaces "

Imports System.IO
Imports System.Data
Imports System.Text
Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection

#End Region

Public Class Response

#Region "Global Declarations "

    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()

#End Region

#Region "Get Response Files "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Response Files
    'Created        : 22/10/2008
    Public Sub UpdateResponse()

        'Create Instance of Data Row/Table/Set
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim ResponseFiles As DataTable = Nothing
        Dim ResponseFileTypes As DataTable = Nothing
        Dim InputFileSettings As DataTable = Nothing
        Dim ResponseFileSettings As DataTable = Nothing
        Dim RequestedFileDetails As DataTable = Nothing

        'Variable Declaration - Start
        Dim ResponseFileType As Short = 0, FileTypeFolder As String = Nothing
        Dim FileExtension As String = Nothing, DirectoryFiles As String() = Nothing
        Dim FileTypeName As String = Nothing, Index As Short = 0, FooterLines As Integer = 0
        Dim HeaderLines As Short = 0, CatchMessage As String = Nothing, FileTypeStatus As Short = 0
        Dim InputFileId As Integer = 0, RespFileName As String = Nothing, InputFileType As Short = 0
        Dim OutputFileType As Short = 0, FileTypeFormat As Short = 0, FileTypeDelimiter As Short = 0
        Dim DaysToValidate As Short = 0, PendingTrans As Integer = 0, _CatchMessage As String = Nothing
        'Variable Declaration - Stop

        Try

            'Get Response files type - Start
            ResponseFileTypes = _Common.GetData(_Helper.ResponseFileTypeSql & " 0,0")
            'Get Response files type - Stop

            'loop thro the Response File Type - Start
            For Each _DataRow In ResponseFileTypes.Rows

                'Get Values - Start
                ResponseFileType = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeId))
                FileTypeName = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeName))
                OutputFileType = clsGeneric.NullToShort(_DataRow(_Helper.OutFileType))
                FileExtension = clsGeneric.NullToString(_DataRow(_Helper.ColFileExtension))
                FileTypeStatus = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeStatus))
                FileTypeFormat = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeFormat))
                FileTypeFolder = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeFolder))
                FileTypeDelimiter = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeDelimiter))
                InputFileType = clsGeneric.NullToShort(_DataRow(_Helper.InFileType))
                'Get Values - Stop

                'Get Response File Settings - Start
                ResponseFileSettings = _Common.GetFileSettings( _
                    PPS.FileType.Response.ToString(), _
                        ResponseFileType, PPS.ContentType.Body)
                'Get Response File Settings - Stop

                'Get Input File Settings - Start
                InputFileSettings = _Common.GetFileSettings( _
                    PPS.FileType.Inward.ToString(), _
                        InputFileType, PPS.ContentType.Body)
                'Get Input File Settings - Stop

                'if folder exists - Start
                If (Directory.Exists(FileTypeFolder)) And _
                    FileTypeStatus = Convert.ToInt16(EnumHelp.Status.Active) Then

                    'Get Files in Folder - Start
                    DirectoryFiles = Directory.GetFiles(FileTypeFolder, _
                        "*" & FileExtension)
                    'Get Files in Folder - Stop

                    'loop thro the files in the directory - Start
                    For Index = 0 To DirectoryFiles.GetLength(0) - 1

                        'Get Respons File Name
                        RespFileName = clsGeneric.NullToString(DirectoryFiles(Index))

                        'if file extension matches - Start
                        If File.Exists(RespFileName) And _Helper.CheckFileExtension( _
                            RespFileName, FileExtension) Then

                            'Get Requested File Details - Start
                            RequestedFileDetails = _Common.GetData(_Helper.GetReqFileDetailsSql _
                                & " " & PPS.FileType.Outward & "," & OutputFileType & ",'" _
                                    & _Helper.RemoveFileExtn(RespFileName, True) & "'")
                            'Get Requested File Details - Stop

                            'loop thro the requested file details - start
                            For Each _DataRow_1 In RequestedFileDetails.Rows

                                'Get Values - Start
                                InputFileId = clsGeneric.NullToInteger(_DataRow_1(_Helper.ColFileId))
                                HeaderLines = clsGeneric.NullToShort(_DataRow(_Helper.ColHeaderLines))
                                FooterLines = clsGeneric.NullToShort(_DataRow(_Helper.ColFooterLines))
                                'Get Values - Stop

                                'Assign and Clear the Catch Message - Start
                                If Not FormHelp.IsBlank(CatchMessage) Then
                                    _CatchMessage &= CatchMessage & Environment.NewLine
                                End If
                                'Assign and Clear the Catch Message - Stop

                                'Clear the Catch Message
                                CatchMessage = Nothing

                                'if response successfully updated - start
                                If ReadResponse(InputFileId, InputFileType, InputFileSettings, _
                                    OutputFileType, ResponseFileType, ResponseFileSettings, HeaderLines, _
                                        FooterLines, RespFileName, FileTypeFormat, FileTypeDelimiter, _
                                            CatchMessage) Then

                                    'Update Rejected Transaction/Amount - Start
                                    UpdateRejectAmountTrans(InputFileId, InputFileType, _
                                        PendingTrans, InputFileSettings, CatchMessage)
                                    'Update Rejected Transaction/Amount - Stop

                                    'Update File Name - Start
                                    _Common.UpdateFileName(InputFileId, Convert.ToInt16( _
                                        PPS.FileType.Response), ResponseFileType, RespFileName)
                                    'Update File Name - Stop

                                    'If No Pending Transaction - Start
                                    If PendingTrans = 0 Then
                                        'Update File Status - Start
                                        _Common.UpdateFileStatus(InputFileId, PPS.FileType.Response)
                                        'Update File Status - Stop
                                    End If
                                    'If No Pending Transaction - Stop

                                    'rename file - Start
                                    If File.Exists(RespFileName) Then
                                        File.Move(RespFileName, RespFileName & _Helper.ReadFileExtn)
                                    End If
                                    'rename file - Stop
                                End If
                                'if resonse successfully updated - Stop

                            Next
                            'loop thro the requested file details - stop

                        End If
                        'if file extension matches - Stop

                    Next
                    'loop thro the files in the directory - Stop

                End If
                'if folder exists - Stop

                'If No Error Message - Start
                If FormHelp.IsBlank(_CatchMessage & CatchMessage) Then
                    'Check for the Maximum Response days for Updating the Status - Start
                    UpdatePendingTrans(InputFileType, OutputFileType, CatchMessage, InputFileSettings)
                    'Check for the Maximum Response days for Updating the Status - Stop
                Else
                    Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), _
                        _CatchMessage & CatchMessage)
                End If
                'If No Error Message - Stop

            Next
            'loop thro the Response File Type - Stop

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Read Response Files "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Read Response Files
    'Created        : 22/10/2008
    Private Function ReadResponse(ByVal InputFileId As Integer, _
        ByVal InputFileType As Short, ByVal InputFileSettings As DataTable, _
        ByVal OutputFileType As Short, ByVal ResponseFileType As Short, _
        ByVal ResponseFileSettings As DataTable, ByRef HeaderLines As Short, _
        ByRef FooterLines As Integer, ByVal ResponseFileName As String, _
        ByVal FileTypeFormat As Short, ByVal FileTypeDelimiter As Short, _
        ByRef CatchMessage As String) As Boolean

        'Create Instance of Data Set/table/Row
        Dim _DataRow As DataRow = Nothing
        Dim TransactionCodes As DataTable = Nothing

        'Create Instance of Stream Reader
        Dim _StreamReader As StreamReader = Nothing

        'Variable Declarations - Start
        Dim StatusCodeCol As String = Nothing
        Dim ColumnPosition As Short = 0, SQLStatementArr() As String = Nothing
        Dim UpdateStatement As String = Nothing, UpdateColumn As String = Nothing
        Dim UpdateValue As String = Nothing, RowLineLimit As Long = 0, AssignCount As Short = 0
        Dim BodyLines As Integer = 0, EndPosition As Short = 0, SQLStatement As String = Nothing
        Dim FieldValue As String = Nothing, BodyField As Short = 0, StatusCode As String = Nothing
        Dim StatusDesc As String = Nothing, StatusIdCol As String = Nothing, StatusId As Short = 0
        Dim DataType As Short = 0, FieldDesc As String = Nothing, UpdateCondition As String = Nothing
        Dim PredefinedOptions As Short = 0, LineIndex As Integer = 1, LineContent As String = Nothing
        Dim MatchField As String = Nothing, WhereCondition As String = Nothing, StartPosition As Short = 0
        'Variable Declarations - Stop

        Try

            'Get Header/Body/Footer Lines - Start
            MaxMiddleware.Helper.GetFileLines(ResponseFileName, _
                HeaderLines, BodyLines, FooterLines)
            'Get Header/Body/Footer Lines - Stop

            'Get Transaction Codes - Start
            TransactionCodes = _Common.GetTranCode(OutputFileType)
            'Get Transaction Codes - Stop

            'Open File in Default Format
            _StreamReader = New StreamReader(ResponseFileName, Encoding.Default)

            'Assign the Size of the string array
            ReDim Preserve SQLStatementArr(_Common.GetArrayCount(BodyLines))

            'loop thro the file contents - Start
            While _StreamReader.Peek <> -1

                'get Line Contents
                LineContent = _StreamReader.ReadLine()

                'If Header or Footer, ignore - Start
                If LineIndex > HeaderLines And LineIndex <= BodyLines Then

                    'Loop thro the file Settings - Start
                    For Each _DataRow In ResponseFileSettings.Rows

                        'Read File Settings - Start
                        DataType = clsGeneric.NullToShort(_DataRow(_Helper.DataType))
                        FieldDesc = clsGeneric.NullToString(_DataRow(_Helper.FieldDesc))
                        BodyField = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                        EndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColEndPosition))
                        StartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColStartPosition))
                        PredefinedOptions = clsGeneric.NullToShort(_DataRow(_Helper.PreDefined))
                        ColumnPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColColumnPosition))
                        'Read File Settings - Stop

                        'Get Field value - Start
                        If FileTypeFormat = EnumHelp.FileFormat.Text Then
                            FieldValue = _Helper.GetPositionValue(LineContent, _
                                StartPosition, EndPosition, 0, 0)
                        ElseIf FileTypeFormat = EnumHelp.FileFormat.Delimited Then
                            FieldValue = _Helper.GetPositionValue(LineContent, _
                                StartPosition, EndPosition, ColumnPosition, _
                                    FileTypeDelimiter)
                        End If
                        'Get Field value - Stop

                        'Get Match Field - Start
                        If BodyField > 0 Then
                            Call _Common.GetFieldDescription(InputFileSettings, _
                                BodyField, 0, MatchField)
                        End If
                        'Get Match Field - Stop

                        'Get Update & Where Condition - Start
                        If PredefinedOptions = MaxMiddleware.PPS.PredefinedOptions.Primary_Key Then
                            If MaxMiddleware.Helper.IsBlank(WhereCondition) Then
                                WhereCondition = " WHERE [" & MatchField & "] = '" & FieldValue & "'"
                            Else
                                WhereCondition &= " AND [" & MatchField & "] = '" & FieldValue & "'"
                            End If
                        ElseIf PredefinedOptions = MaxMiddleware.PPS.PredefinedOptions.Status_Id Then
                            StatusIdCol = MatchField
                        ElseIf PredefinedOptions = MaxMiddleware.PPS.PredefinedOptions.Status_Code Then
                            StatusCode = FieldValue
                            StatusCodeCol = MatchField
                        ElseIf PredefinedOptions = MaxMiddleware.PPS.PredefinedOptions.Status_Desc Then
                            StatusDesc = FieldValue
                        End If
                        'Get Update & Where Condition - Stop

                        'If Update Column - Start
                        If PredefinedOptions = PPS.PredefinedOptions.Update_Column_UC Then
                            'Get Column Name
                            UpdateColumn = MatchField
                            'Assign Value to Update Value
                            UpdateValue = FieldValue

                            'Build Update Statement - Start
                            If Not FormHelp.IsBlank(UpdateColumn) Then

                                If Not FormHelp.IsBlank(UpdateStatement) Then
                                    UpdateStatement &= ",[" & UpdateColumn & "] = "
                                    UpdateStatement &= clsGeneric.AddQuotes(UpdateValue)
                                Else
                                    UpdateStatement = " [" & UpdateColumn & "] = "
                                    UpdateStatement &= clsGeneric.AddQuotes(UpdateValue)
                                End If

                            End If
                            'Build Update Statement - Stop

                        End If
                        'If Update Column - Stop

                        'check if status code and desc available, Update the mapping trans code - Start
                        If Not MaxMiddleware.Helper.IsBlank(StatusIdCol) Then

                            'If Not StatusCode = Nothing And Not StatusDesc = Nothing And _
                            '    Not MaxMiddleware.Helper.IsBlank(StatusIdCol) Then

                            'get Mapping Transaction Desc - Start
                            Call _Common.GetMappingTransCodeDesc(TransactionCodes, _
                                StatusCode, StatusDesc, StatusId, 0)
                            'get Mapping Transaction Desc - Stop

                            'Build Update Statement - Start
                            If StatusId > 0 Then
                                UpdateCondition = "[" & StatusIdCol & "] = " & StatusId
                                UpdateCondition &= ",[" & StatusCodeCol & "] = " & clsGeneric.AddQuotes(StatusCode)

                                If Not FormHelp.IsBlank(UpdateStatement) Then
                                    UpdateCondition &= clsGeneric.AddComma & UpdateStatement
                                End If
                            End If
                            'Build Update Statement - Stop

                        End If
                        'check if status code and desc available, Update the mapping trans code - Stop

                    Next
                    'Loop thro the file Settings - Stop

                    'Append SQL Statement - Start
                    If StatusId > 0 Then
                        SQLStatement &= "UPDATE [" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "] "
                        SQLStatement &= " SET " & UpdateCondition & " "
                        SQLStatement &= WhereCondition & " AND [File_Id] = "
                        SQLStatement &= InputFileId & ";"

                        'If Status Id is Zero and Have Update Statements - Start
                    ElseIf Not FormHelp.IsBlank(UpdateStatement) Then
                        SQLStatement &= "UPDATE [" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "] "
                        SQLStatement &= " SET " & UpdateStatement & " "
                        SQLStatement &= WhereCondition & " AND [File_Id] = "
                        SQLStatement &= InputFileId & ";"
                        'If Status Id is Zero and Have Update Statements - Stop

                    End If
                    'Append SQL Statement - Stop

                    'Clear Values - Start
                    StatusId = 0
                    StatusCode = String.Empty
                    StatusDesc = String.Empty
                    StatusIdCol = String.Empty
                    WhereCondition = String.Empty
                    UpdateCondition = String.Empty
                    'Clear Values - Stop

                    'Incriment Row Counter
                    RowLineLimit = RowLineLimit + 1

                End If
                'If Header or Footer, ignore - Stop

                'increment counter
                LineIndex = LineIndex + 1

                'If the Rows are Grater or Equal to Number Of max Per Batch - Start
                If RowLineLimit >= _Helper.InsertLimit Then

                    If Not MaxMiddleware.Helper.IsBlank(SQLStatement) Then

                        'Assign the string to String Array - Start
                        SQLStatementArr(AssignCount) = SQLStatement
                        AssignCount += 1
                        'Assign the string to String Array - Stop

                        'Clear Values - Start
                        SQLStatement = String.Empty
                        RowLineLimit = 0
                        'Clear Values - Stop

                    End If

                End If
                'If the Rows are Grater or Equal to Number Of max Per Batch - Stop

            End While
            'loop thro the file contents - Stop

            'If SQL statement Is not Blank For Last Round Of loops - Start
            If Not MaxMiddleware.Helper.IsBlank(SQLStatement) Then

                'Assign the string to String Array - Start
                SQLStatementArr(AssignCount) = SQLStatement
                'Assign the string to String Array - Stop

                'Clear Values
                SQLStatement = String.Empty
                RowLineLimit = 1

            End If
            'If SQL statement Is not Blank For Last Round Of loops - Stop

            'Execute the update statement - Start
            If Not FormHelp.IsBlank(SQLStatementArr) Then
                PPS.ExecuteSQL(_Generic.SQLConnection, _Generic.SQLTransaction, _
                               CatchMessage, SQLStatementArr)
            End If
            'Execute the update statement - Stop

            'if no errors during updation
            If MaxMiddleware.Helper.IsBlank(CatchMessage) Then
                Return True
            End If

            Return False

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return False

        Finally

            'destroy stream reader
            _Helper.DestroyStreamReader(_StreamReader)

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Update Rejected Amount/Trans "

    'Author         : Bhanu Teja - T-Melmax Sdn Bhd
    'Purpose        : Update Rejected Amount/Transactions
    'Created        : 13/11/2008
    Private Sub UpdateRejectAmountTrans(ByVal InputFileId As Long, _
        ByVal InputFileType As Short, ByRef PendingTrans As Integer, _
        ByVal InputFileSettings As DataTable, ByRef CatchMessage As String)

        'Create Instance of Data Table
        Dim RejectedDetails As DataSet = Nothing

        'Variables
        Dim StatusIdCol As String = Nothing
        Dim RejectedTrans As Integer = 0, RejectedAmount As Decimal = 0
        Dim SQLStatement As String = Nothing, AmountColumn As String = Nothing

        Try

            'Get Amount Column Name - Start
            Call _Common.GetFieldDescription(InputFileSettings, 0, PPS.PredefinedOptions. _
                Debit_Amount, AmountColumn)
            If MaxMiddleware.Helper.IsBlank(AmountColumn) Then
                Call _Common.GetFieldDescription(InputFileSettings, 0, PPS.PredefinedOptions. _
                     Pay_Amount_AM, AmountColumn)
            End If
            'Get Amount Column Name - Stop

            'get Status code Column - Start
            Call _Common.GetFieldDescription(InputFileSettings, 0, PPS.PredefinedOptions. _
                 Status_Id, StatusIdCol)
            'get Status code Column - Stop

            'Build sql statement - Start
            SQLStatement = "SELECT COUNT(*) AS " & _Helper.RejectedTrans & ",SUM(CONVERT(MONEY,"
            SQLStatement &= "dbo.[" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "].["
            SQLStatement &= AmountColumn & "])/100) AS " & _Helper.RejectedAmount
            SQLStatement &= " FROM dbo.mBank_TranCode INNER JOIN "
            SQLStatement &= "dbo.[" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "]"
            SQLStatement &= "ON dbo.mBank_TranCode.Tran_Id = dbo.["
            SQLStatement &= InputFileType & "_" & PPS.ContentType.Body.ToString() & "].["
            SQLStatement &= StatusIdCol & "] WHERE dbo.mBank_TranCode.Tran_Successful = " & EnumHelp.YesNo.No
            SQLStatement &= " AND [" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "].["
            SQLStatement &= "File_Id] = " & InputFileId & ";"
            'Build sql statement - Stop

            'Build sql statement for pending trans - Start
            SQLStatement &= "SELECT COUNT(*) AS " & _Helper.PendingTrans
            SQLStatement &= " FROM dbo.[" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "]"
            SQLStatement &= "WHERE dbo.[" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "]"
            SQLStatement &= ".[" & StatusIdCol & "] = " & EnumHelp.YesNo.None
            SQLStatement &= " AND [" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "].["
            SQLStatement &= "File_Id] = " & InputFileId & ";"
            'Build sql statement for pending trans - Stop

            'Get Rejected Details - Start
            RejectedDetails = PPS.GetDataSet(SQLStatement, _Generic.SQLConnection, Nothing)
            RejectedTrans = clsGeneric.NullToInteger(RejectedDetails.Tables(0).Rows(0)(_Helper.RejectedTrans))
            RejectedAmount = clsGeneric.NullToDecimal(RejectedDetails.Tables(0).Rows(0)(_Helper.RejectedAmount))
            'Get Rejected Details - Stop

            'Get Pending Transaction
            PendingTrans = clsGeneric.NullToInteger(RejectedDetails.Tables(1).Rows(0)(_Helper.PendingTrans))

            'Build SQL Statement - Start
            SQLStatement = "UPDATE mFile_Details SET File_Reject_Trans = " & RejectedTrans
            SQLStatement &= ",File_Reject_Amount = '" & RejectedAmount & "'"
            SQLStatement &= " WHERE [File_Id] = " & InputFileId
            'Build SQL Statement - Stop



            'Update Rejected Amount/Transaction
            Call PPS.ExecuteSQL(_Generic.SQLConnection, _Generic.SQLTransaction, _
                CatchMessage, SQLStatement)

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Check the Number of transactions "

    Private Function UpdatePendingTrans(ByVal InputFileType As Short, _
        ByVal OutputFileType As Short, ByRef CatchMessage As String, _
        ByVal InputFileSettings As DataTable) As Boolean

        'Declare Instances
        Dim _DataRow As DataRow = Nothing
        Dim FileDetails As DataTable = Nothing
        Dim TransactionCodes As DataTable = Nothing

        'Variable Declaration
        Dim InputFileId As Long = 0, MaxResponseDays As Integer = 0
        Dim SQLStatement As String = Nothing, StatusIdCol As String = Nothing
        Dim PaymentDate As String = Nothing, UpdateCondition As String = Nothing
        Dim StatusCode As String = "", StatusDesc As String = Nothing, StatusId As Short = 0

        Try

            ''get Status code Column - Start
            Call _Common.GetFieldDescription(InputFileSettings, 0, PPS.PredefinedOptions. _
                 Status_Id, StatusIdCol)
            ''get Status code Column - Stop

            'Get the File Details
            FileDetails = PPS.GetData(_Helper.SQLGetFileIdFromFileTypeId & InputFileType & "," _
                & PPS.FileType.Outward, _Generic.SQLConnection, Nothing)

            If FileDetails.Rows.Count > 0 Then

                For Each _DataRow In FileDetails.Rows

                    InputFileId = clsGeneric.NullToLong(_DataRow(_Helper.ColFileId))
                    PaymentDate = clsGeneric.NullToString(_DataRow(_Helper.PaymentDate))
                    MaxResponseDays = clsGeneric.NullToInteger(_DataRow(_Helper.MaxResponseDays))

                    If DateDiff("d", Convert.ToDateTime(PaymentDate), DateTime.Today) >= MaxResponseDays _
                    And MaxResponseDays <> 0 Then

                        'Get Transaction Codes - Start
                        TransactionCodes = _Common.GetTranCode(OutputFileType)
                        'Get Transaction Codes - Stop

                        'get Mapping Transaction Desc - Start
                        Call _Common.GetMappingTransCodeDesc(TransactionCodes, _
                            StatusCode, StatusDesc, StatusId, 0)
                        'get Mapping Transaction Desc - Stop

                        'Build Update Statement - Start
                        If StatusId > 0 Then
                            UpdateCondition = "[" & StatusIdCol & "] = " & StatusId
                        End If
                        'Build Update Statement - Stop


                        'Append SQL Statement - Start
                        SQLStatement = "UPDATE [" & InputFileType & "_" & PPS.ContentType.Body.ToString() & "] "
                        SQLStatement &= " SET " & UpdateCondition & " "
                        SQLStatement &= "WHERE [" & StatusIdCol & "] = 0 AND [File_Id] = "
                        SQLStatement &= InputFileId & ";"
                        'Append SQL Statement - Stop

                        'Execute the update statement - Start
                        PPS.ExecuteSQL(_Generic.SQLConnection, _Generic.SQLTransaction, _
                            CatchMessage, SQLStatement)
                        'Execute the update statement - Stop

                        'if no errors during updation
                        If MaxMiddleware.Helper.IsBlank(CatchMessage) Then

                            'Update File Status - Start
                            _Common.UpdateFileStatus(InputFileId, PPS.FileType.Response)
                            'Update File Status - Stop

                        End If

                    End If

                Next


            End If

        Catch ex As Exception


        End Try

    End Function

#End Region

End Class
