#Region "NameSpaces "

Imports System.IO
Imports System.Data
Imports System.Text
Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection

#End Region

Public Class Returned

#Region "Global Declarations "

    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()

#End Region

#Region "Create File "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Create Return File
    'Created        : 24/10/2008
    Public Sub CreateFiles()

        'Create Instances - Start
        Dim FileErrors As New DataTable
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim FileDetails As DataTable = Nothing
        Dim FileSettings As DataTable = Nothing
        Dim FilesToReturn As DataTable = Nothing
        Dim ReturnFileTypes As DataTable = Nothing
        Dim InputFileContents As DataSet = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim InputFileId As Integer = 0, InputFileType As Short = 0, FileTypeFolder As String = Nothing
        Dim BodyContent As String = Nothing, FooterContent As String = Nothing, FileTypeFormat As Short = 0
        Dim ReturnFileType As Short = 0, FileTypeName As String = Nothing, HeaderContent As String = Nothing
        Dim FileTypeDelimiter As Short = 0, FileContents As String = Nothing, SqlStatement As String = Nothing
        Dim FileExtension As String = Nothing, OrganizationId As Integer = 0, ReturnFileName As String = Nothing
        'Variable Declarations - Stop

        Try

            'Add Columns to File Errors
            Call _Helper.AddColumns(Helper._TableType.FileError, FileErrors)

            'Get files to be created - Start
            SqlStatement = _Helper.GetFileDetailsSql & Helper.Zero
            SqlStatement &= clsGeneric.AddComma() & PPS.FileType.Response
            FilesToReturn = _Common.GetData(SqlStatement)
            'Get files to be created - Stop

            'Loop thro the files to be returned - Start
            For Each _DataRow In FilesToReturn.Rows

                'Get Values - Start
                InputFileId = _DataRow(_Helper.ColFileId)
                InputFileType = _DataRow(_Helper.InFileType)
                OrganizationId = _DataRow(_Helper.OrganizationId)
                'Get Values - Stop

                'get Input File Contents - Start
                InputFileContents = _Common.GetFileContents(InputFileType, InputFileId)
                'get Input File Contents - Stop

                'get File Details/Contents - Start
                FileDetails = _Common.GetFileDetails(InputFileId)
                'get File Details/Contents - Stop

                'Get Return File Type for given input file type - Start
                SqlStatement = _Helper.ReturnFileTypeSql & Helper.Zero
                SqlStatement &= clsGeneric.AddComma() & InputFileType
                ReturnFileTypes = _Common.GetData(SqlStatement)
                'Get Return File Type for given input file type - Stop

                'Loop thro the return file type - Start
                For Each _DataRow_1 In ReturnFileTypes.Rows

                    'Get Values - Start
                    ReturnFileType = clsGeneric.NullToShort(_DataRow_1(_Helper.ColFileTypeId))
                    FileTypeName = clsGeneric.NullToString(_DataRow_1(_Helper.ColFileTypeName))
                    FileExtension = clsGeneric.NullToString(_DataRow_1(_Helper.ColFileExtension))
                    FileTypeFormat = clsGeneric.NullToShort(_DataRow_1(_Helper.ColFileTypeFormat))
                    FileTypeFolder = clsGeneric.NullToString(_DataRow_1(_Helper.ColFileTypeFolder))
                    FileTypeDelimiter = clsGeneric.NullToShort(_DataRow_1(_Helper.ColFileTypeDelimiter))
                    'Get Values - Stop

                    'if folder exists  - Start
                    If (Directory.Exists(FileTypeFolder)) Then

                        'Get Header Settings - Start
                        FileSettings = _Common.GetFileSettings( _
                            PPS.FileType.Returned.ToString(), ReturnFileType, _
                                PPS.ContentType.Header)
                        'Get Header Settings - Stop

                        'Get Header Contents - Start
                        HeaderContent = GetFileContents(OrganizationId, _
                            InputFileType, ReturnFileType, InputFileId, FileSettings, _
                                InputFileContents, PPS.ContentType.Header, FileTypeName, _
                                    FileTypeDelimiter, FileTypeFormat, FileErrors, FileDetails).ToString()
                        'Get Header Contents - Stop

                        'Get Body Settings - Start
                        FileSettings = _Common.GetFileSettings( _
                            PPS.FileType.Returned.ToString(), ReturnFileType, _
                                PPS.ContentType.Body)
                        'Get Body Settings - Stop

                        'Get Body Contents - Start
                        BodyContent = GetFileContents(OrganizationId, _
                            InputFileType, ReturnFileType, InputFileId, FileSettings, _
                                InputFileContents, PPS.ContentType.Body, FileTypeName, _
                                    FileTypeFormat, FileTypeDelimiter, FileErrors, FileDetails).ToString()
                        'Get body Contents - Stop

                        'Get Footer Settings - Start
                        FileSettings = _Common.GetFileSettings( _
                            PPS.FileType.Returned.ToString(), ReturnFileType, _
                                PPS.ContentType.Footer)
                        'Get Footer Settings - Stop

                        'Get Footer Contents - Start
                        FooterContent = GetFileContents(OrganizationId, _
                            InputFileType, ReturnFileType, InputFileId, FileSettings, _
                                InputFileContents, PPS.ContentType.Footer, FileTypeName, _
                                    FileTypeFormat, FileTypeDelimiter, FileErrors, FileDetails).ToString()
                        'Get Footer Contents - Stop

                        'Get Return File Name - Start
                        ReturnFileName = _Common.GetCommonScalarValue( _
                            Helper._GetCommon.FileTypeId_FileId_FileName.ToString(), _
                                InputFileType, InputFileId, PPS.FileType.Inward)
                        'Get Return File Name - Stop

                        'Append Extension
                        ReturnFileName &= FileExtension

                        'if header/body/footer contents not blank - Start
                        If Not FormHelp.IsBlank(HeaderContent) And Not FormHelp.IsBlank(BodyContent) And Not FormHelp.IsBlank(FooterContent) Then

                            'Build File Contents - Start
                            FileContents = HeaderContent
                            FileContents &= BodyContent
                            FileContents &= FooterContent
                            'Build File Contents - Stop

                            'if file successfully created - Start
                            If _Common.CreateFile(FileTypeFolder & ReturnFileName, FileContents) Then

                                'if file exists - Start
                                If File.Exists(FileTypeFolder & ReturnFileName) Then

                                    'Update File Name - Start
                                    Call _Common.UpdateFileName(InputFileId, PPS.FileType.Returned, _
                                        ReturnFileType, ReturnFileName)
                                    'Update File Name - Stop

                                    'Update File Status - Start
                                    Call _Common.UpdateFileStatus(InputFileId, PPS.FileType.Returned)
                                    'Update File Status - Stop

                                End If
                                'if file exists - Stop

                            End If
                            'if file successfully created - Stop

                        End If
                        'if header/body/footer contents not blank - Stop

                    End If
                    'if folder exists  - Stop

                Next
                'Loop thro the return file type - Stop

            Next
            'Loop thro the files to be returned - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Get File Contents "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Create File
    'Created        : 18/03/2008
    Private Function GetFileContents(ByVal OrganizationId As Integer, _
        ByVal InputFileType As Short, ByVal ReturnFileType As Short, _
        ByVal InputFileId As Integer, ByVal FileSettings As DataTable, _
        ByVal InputFileContents As DataSet, ByVal ContentType As Short, _
        ByVal FileTypeName As String, ByVal FileTypeFormat As Short, _
        ByVal FileTypeDelimiter As Short, ByRef FileErrors As DataTable, _
        ByVal FileDetails As DataTable) As StringBuilder

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim _StringBuilder As New StringBuilder
        Dim InputBodyTrans As DataTable = Nothing
        Dim InputFileSettings As DataTable = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim FillerChar As Short = 0, RowIndex As Integer = 1, TotalRows As Integer = 0
        Dim LineNumber As Integer = 1, FieldId As Short = 0, FieldDesc As String = Nothing
        Dim StartPosition As Short = 0, EndPosition As Short = 0, FieldValue As String = Nothing
        Dim DataType As String = Nothing, LineContent As String = Nothing, FillerType As Short = 0
        Dim Index As Short = 0, DefaultValue As String = Nothing, MatchFieldName As String = Nothing
        Dim PredefinedOptions As String = Nothing, MatchField As Short = 0, FieldOperator As Short = 0
        'Variable Declarations - Stop

        Try

            'Get Input File Settings - Start
            InputFileSettings = _Common.GetFileSettings( _
                PPS.FileType.Inward.ToString(), InputFileType, 0)
            'Get Input File Settings - Stop

            'Get Total File Contents Row - Start
            TotalRows = clsGeneric.NullToInteger(InputFileContents.Tables( _
                _Helper.GetContentType(ContentType)).Rows.Count)
            'Get Total File Contents Row - Stop

            'Get Status Code/Desc - Start
            If ContentType = PPS.ContentType.Body Then

                'Get Transactions for given Content Type
                InputBodyTrans = InputFileContents.Tables(_Helper.GetContentType(ContentType))

                'get Status Code Description
                Call GetStatusCodeDesc(InputFileType, InputFileSettings, InputBodyTrans)

                'if Transactions available - Start
                If InputBodyTrans.Rows.Count > 0 Then

                    'Remove the transactions for given Content Type
                    Call InputFileContents.Tables.Remove((_Helper.GetContentType(ContentType)))

                    'Add Tha matching Transactions for given ContentType
                    Call InputFileContents.Tables.Add(InputBodyTrans)

                End If
                'if Transactions available - Stop

            End If
            'Get Status Code/Desc - Stop

            'loop thro the number of file contents rows - start
            For RowIndex = 0 To TotalRows - 1

                'loop thro the file settings table - Start
                For Each _DataRow In FileSettings.Rows

                    'Get Values - Start
                    FieldId = clsGeneric.NullToShort(_DataRow(_Helper.FieldId))
                    DataType = clsGeneric.NullToShort(_DataRow(_Helper.DataType))
                    FieldDesc = clsGeneric.NullToString(_DataRow(_Helper.FieldDesc))
                    MatchField = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                    FillerChar = clsGeneric.NullToShort(_DataRow(_Helper.FillerChar))
                    FillerType = clsGeneric.NullToShort(_DataRow(_Helper.FillerType))
                    EndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColEndPosition))
                    FieldOperator = clsGeneric.NullToShort(_DataRow(_Helper.FieldOperator))
                    PredefinedOptions = clsGeneric.NullToShort(_DataRow(_Helper.PreDefined))
                    DefaultValue = clsGeneric.NullToString(_DataRow(_Helper.ColDefaultValue))
                    StartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColStartPosition))
                    'Get Values - Stop

                    'if default value available - Start
                    If Not FormHelp.IsBlank(DefaultValue) Then

                        'get Field Value
                        FieldValue = DefaultValue

                    ElseIf MatchField > 0 And FieldOperator = EnumHelp.FieldOperator.Default Then

                        'Get Field Value - Start
                        Call _Common.GetInputFileDetails(0, InputFileSettings, InputFileContents, RowIndex,
                            MatchField, MatchFieldName, FieldValue)
                        'if Input Field match - stop
                        'Get Field Value - Stop

                    End If
                    'if default value available - Stop

                    'Get Predefined option values - Start
                    FieldValue = GetPredefinedValues(FieldValue, PredefinedOptions, StartPosition,
                        EndPosition, RowIndex, FileDetails)
                    'Get Predefined option values - Stop

                    'Check Predefined Options Value - Start
                    Call _Common.OptionTypeValidator(OrganizationId, FileTypeName, Helper.Body, DataType,
                        FieldDesc, RowIndex, PredefinedOptions, FieldValue, FileErrors)
                    'Check Predefined Options Value - Stop

                    'if field value not blank - Start
                    If Not FormHelp.IsBlank(FieldValue) Then

                        'if field value length greater, than trim value based on filler type - Start
                        If FieldValue.Length > _Helper.GetTextLength(StartPosition, EndPosition) Then

                            'Check Filler Type - Start
                            If FillerType = EnumHelp.FillerType.Prefix Then
                                FieldValue = Right(FieldValue, _Helper.GetTextLength( _
                                    StartPosition, EndPosition))
                            ElseIf FillerType = EnumHelp.FillerType.Suffix Then
                                FieldValue = Left(FieldValue, _Helper.GetTextLength( _
                                     StartPosition, EndPosition))
                            End If
                            'Check Filler Type - Stop

                        End If
                        'if field value length greater, than trim value based on filler type - Stop
                    Else
                        FieldValue = String.Empty
                    End If
                    'if field value not blank - Stop

                    'Fill Remaining to meet required length - Start
                    FieldValue = _Common.StringFiller(FieldValue, FillerType, _
                        FillerChar, StartPosition, EndPosition)
                    'Fill Remaining to meet required length - Stop

                    'If Delimited File, Add Delimiter - Start
                    If FileTypeFormat = EnumHelp.FileFormat.Delimited Then
                        If Not FormHelp.IsBlank(LineContent) Then
                            FieldValue = Chr(FileTypeDelimiter).ToString() & FieldValue
                        End If
                    End If
                    'If Delimited File, Add Delimiter - Stop

                    'Append Field Value
                    LineContent = LineContent & FieldValue

                    'Clear Values
                    FieldValue = String.Empty

                Next
                'loop thro the file settings table - Stop

                'if line content not blank - Start
                If Not FormHelp.IsBlank(LineContent) Then

                    'Append String Builder
                    Call _StringBuilder.Append(LineContent & Environment.NewLine)

                    'Clear Values
                    LineContent = String.Empty

                End If
                'if line content not blank - Stop

            Next
            'loop thro the file Contents table - Stop

            Return _StringBuilder

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "Get Status Code / Desc "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Status Code/Desc
    'Created        : 01/12/2008
    Private Sub GetStatusCodeDesc(ByVal InputFileType As Short, _
        ByVal InputFileSettings As DataTable, ByRef InputFileContents As DataTable)

        'Create instance of data row/table
        Dim _DataRow As DataRow = Nothing
        Dim TransactionCodes As DataTable = Nothing

        'Variable Declarations
        Dim StatusId As Short = 0, StatusIdCol As String = Nothing
        Dim StatusFlag As Short = 0, StatusFlagCol As String = Nothing
        Dim StatusCode As String = Nothing, StatusDesc As String = Nothing
        Dim StatusCodeCol As String = Nothing, StatusDescCol As String = Nothing

        Try

            'Get Transaction Codes - Start
            TransactionCodes = PPS.GetData(_Helper.GetTransCodesSQL & InputFileType & ",0", _
                    _Generic.SQLConnection, Nothing)
            'Get Transaction Codes - Stop

            'Get Column Names - Start
            Call _Common.GetFieldDescription(InputFileSettings, 0, PPS.PredefinedOptions. _
               Status_Id, StatusIdCol)
            Call _Common.GetFieldDescription(InputFileSettings, 0, PPS.PredefinedOptions. _
               Status_Code, StatusCodeCol)
            Call _Common.GetFieldDescription(InputFileSettings, 0, PPS.PredefinedOptions. _
               Status_Desc, StatusDescCol)
            Call _Common.GetFieldDescription(InputFileSettings, 0, PPS.PredefinedOptions. _
               Status_Flag, StatusFlagCol)
            'Get Column Names - Stop

            'Get Status Code/Desc - Start
            For Each _DataRow In InputFileContents.Rows

                'Get Status Id
                StatusId = clsGeneric.NullToShort(_DataRow(StatusIdCol))

                'Check If StatusId is grater than Zero - Start
                If StatusId > 0 Then

                    'Get Status Code/Desc for given Status Id - Start
                    Call _Common.GetMappingTransCodeDesc(TransactionCodes, StatusCode, _
                        StatusDesc, StatusId, StatusFlag)
                    'Get Status Code/Desc for given Status Id - Stop

                    'Set Values - Start
                    _DataRow(StatusCodeCol) = StatusCode
                    _DataRow(StatusDescCol) = StatusDesc
                    If Not FormHelp.IsBlank(StatusFlagCol) Then
                        _DataRow(StatusFlagCol) = StatusFlag
                    End If
                    'Set Values - Stop

                End If
                'Check If StatusId is grater than Zero - Stop

            Next
            'Get Status Code/Desc - Stop

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Get Predefined Options Values "

    Private Function GetPredefinedValues(ByVal FieldValue As String, _
        ByVal PredefinedOption As Short, ByVal StartPosition As Short, _
        ByVal EndPosition As Short, ByVal RowIndex As Integer, _
        ByVal FileDetails As DataTable) As String

        Select Case PredefinedOption

            Case PPS.PredefinedOptions.Unique_Reference
                'Generate Unique Reference Number
                FieldValue = _Common.GetUniqueReferenceNo(StartPosition, _
                    EndPosition, RowIndex)

            Case PPS.PredefinedOptions.Total_Success_Amount
                'Get Successful Amount
                FieldValue = clsGeneric.RemoveCurrencyFormat( _
                    clsGeneric.NullToDecimal(FileDetails.Rows(0)( _
                    _Helper.ColFileSuccessfulAmt)))

            Case PPS.PredefinedOptions.Total_Success_Trans
                'Get Successful Transactions
                FieldValue = clsGeneric.RemoveCurrencyFormat( _
                    clsGeneric.NullToInteger(FileDetails.Rows(0)( _
                    _Helper.ColFileSuccessfulTrans)))

            Case PPS.PredefinedOptions.Total_Reject_Amount
                'Get Rejected Amount
                FieldValue = clsGeneric.RemoveCurrencyFormat( _
                    clsGeneric.NullToDecimal(FileDetails.Rows(0)( _
                    _Helper.ColFileRejectedAmount)))

            Case PPS.PredefinedOptions.Total_Reject_Trans
                'Get Rejected Transactions
                FieldValue = clsGeneric.RemoveCurrencyFormat( _
                    clsGeneric.NullToInteger(FileDetails.Rows(0)( _
                    _Helper.ColFileRejectedTrans)))

            Case PPS.PredefinedOptions.Total_Amount_TM
                'Get Total Amount
                FieldValue = clsGeneric.RemoveCurrencyFormat( _
                    clsGeneric.NullToDecimal(FileDetails.Rows(0)( _
                    _Helper.ColFileAmount)))

            Case PPS.PredefinedOptions.Record_Count_RC
                'Get Total Transactions
                FieldValue = clsGeneric.RemoveCurrencyFormat( _
                    clsGeneric.NullToInteger(FileDetails.Rows(0)( _
                    _Helper.ColFileAmount)))

        End Select

        Return FieldValue

    End Function
#End Region

End Class
