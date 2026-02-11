#Region "NameSpaces "

Imports System
Imports System.IO
Imports MaxGeneric
Imports System.Text
Imports MaxMiddleware
Imports System.Reflection
Imports TMXEncryptDecrypt

#End Region

Public Class Inward

#Region "Global Declarations "

    'Create Instances - Start
    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()
    Private _Mandate As New Mandate()
    Private _Acknowledge As New Acknowledge()
    Private _DataBase As New MaxModule.DataBase()
    Private _ExternalValidation As New ExternalValidation
    Private _Decryption As New TMXEncryptDecrypt.EncryptDecrypt()
    'Create Instances - Stop

    'Global Variables - Start
    Private OrgCode As String = Nothing
    Private _DecryptionType As Short = 0
    Private _PaymentDate As String = Nothing
    Private _BodyTrailerEndPosition As Short = 0
    Private _CustomerFileName As String = Nothing
    Private _BodyTrailerStartPosition As Short = 0
    Private _BodyTrailerIdentifier As String = Nothing
    'Global Variables - Stop

    'Global Variables for Calculation - Start
    Private _HashTotal As Long = 0
    Private _HashTotal_LHDN As Long = 0
    Private _TotalAmount As Decimal = 0
    Private _TotalTrans_PCB As Long = 0
    Private _TotalTrans_CP38 As Long = 0
    Private _TotalAmount_PCB As Decimal = 0
    Private _TotalAmount_CP38 As Decimal = 0
    Private _TotalTransactions As Long = 0
    'Global Variables for Calculation - Stop

    'Global Variables for LHDN Content Check - Start
    Private TotalTrans_PCB As Long = 0
    Private TotalTrans_CP38 As Long = 0
    Private TotalAmount_PCB As Decimal = 0
    Private TotalAmount_CP38 As Decimal = 0
    Private EmployerNo_LHDN As String = Nothing
    Private PaymentDate_LHDN As String = Nothing
    'Global Variables for LHDN Content Check - Stop

#End Region

#Region "Get Inward Files "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Read File Details
    'Created        : 18/03/2008
    Public Sub ReadFiles()

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim FileContents As DataSet = Nothing
        Dim InputFiles As DataTable = Nothing
        Dim FileErrors As DataTable = Nothing
        Dim RequiredData As DataTable = Nothing
        'Create Instances - Stop

        'Variable Declartions - Start
        Dim ContentCheck As Short = 0, InputFileId As Integer = 0
        Dim OrgIdEndPosition As Short = 0, FileTypeDelimiter As Short = 0, FileTypeFormat As Short = 0, BodyLinesPerHeader As Integer = 0
        Dim FileTypeFolder As String = Nothing, OrganizationId As Integer = 0, FileTypeProcess As Short = 0, FileBodyTable As String = Nothing
        Dim FileTypeErrorFolder As String = Nothing, FileTypeArcFolder As String = Nothing, FileTypeName As String = Nothing, Index As Short = 0
        Dim FileCreated As Boolean = False, DirectoryFiles As String() = Nothing, FileHasTable As Boolean = False, OrgIdStartPosition As Short = 0
        Dim InstructionType As Short = 0, ExternalValidation As Short = 0, RecLengthCheck As Boolean = False, FileNameContains As String = Nothing
        Dim HeaderLines As Short = 0, FooterLines As Integer = 0, CatchMessage As String = Nothing, FileTypeStatus As Short = 0, BodyLines As Integer = 0
        Dim SetFooterLines As Integer = 0, SetHeaderLines As Short = 0, FileExtension As String = Nothing, FileTypeId As Short = 0, Counter As Integer = 0
        'Variable Declartions - Stop

        Try

            'Get Input File Details
            InputFiles = _Common.GetData(_Helper.SqlGetInputFileType & "0")

            'loop thro the customer files - Start
            For Each _DataRow In InputFiles.Rows

                'Get Values - Start
                FileTypeId = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeId))
                FileHasTable = Convert.ToBoolean(_DataRow(_Helper.ColFileTypeTable))
                ContentCheck = clsGeneric.NullToShort(_DataRow(_Helper.ColContentCheck))
                SetHeaderLines = clsGeneric.NullToShort(_DataRow(_Helper.ColHeaderLines))
                SetFooterLines = clsGeneric.NullToShort(_DataRow(_Helper.ColFooterLines))
                FileTypeName = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeName))
                OrgIdEndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColOrgEndPos))
                RecLengthCheck = Convert.ToBoolean(_DataRow(_Helper.ColRecordLengthCheck))
                FileExtension = clsGeneric.NullToString(_DataRow(_Helper.ColFileExtension))
                FileTypeStatus = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeStatus))
                FileTypeFormat = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeFormat))
                _DecryptionType = clsGeneric.NullToShort(_DataRow(_Helper.ColEncryptionType))
                OrgIdStartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColOrgStartPos))
                FileTypeFolder = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeFolder))
                FileTypeProcess = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeProcess))
                FileNameContains = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeContains))
                FileTypeDelimiter = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeDelimiter))
                InstructionType = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeInstruction))
                FileTypeArcFolder = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeArcFolder))
                _BodyTrailerEndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColBodyTrailerEnd))
                FileTypeErrorFolder = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeErrFolder))
                FileTypeErrorFolder = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeErrFolder))
                BodyLinesPerHeader = clsGeneric.NullToInteger(_DataRow(_Helper.ColFileTypeBodyLines))
                ExternalValidation = clsGeneric.NullToShort(_DataRow(_Helper.ColExternalValidatation))
                _BodyTrailerStartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColBodyTrailerStart))
                _BodyTrailerIdentifier = clsGeneric.NullToString(_DataRow(_Helper.ColBodyTrailerIdentifier))
                'Get Values - Stop

                'if folder exists - Start
                If (Directory.Exists(FileTypeFolder)) And FileTypeStatus = EnumHelp.Status.Active Then

                    'Get Files in Folder - Start
                    DirectoryFiles = Directory.GetFiles(FileTypeFolder, clsGeneric.AddAsterix() &
                        FileNameContains & clsGeneric.AddAsterix() & FileExtension)
                    'Get Files in Folder - Stop

                    'loop thro the files in the directory - start
                    For Index = 0 To DirectoryFiles.GetLength(0) - 1

                        'Reset Values - Start                        
                        BodyLines = 0
                        InputFileId = 0
                        FileErrors = New DataTable
                        RequiredData = New DataTable
                        HeaderLines = SetHeaderLines
                        FooterLines = SetFooterLines
                        'Reset Values - Stop

                        'Reset Global Variables
                        Call ResetGlobalVariables()

                        'Get Customer File Name
                        _CustomerFileName = DirectoryFiles(Index)

                        'if file extension matches - Start
                        If _Helper.CheckFileExtension(_CustomerFileName, FileExtension) Then

                            'Get organization Id - Start
                            OrganizationId = _Helper.GetOrganizationId(_CustomerFileName, _
                                OrgIdStartPosition, OrgIdEndPosition)
                            'Get organization Id - Stop

                            'Add Columns to File Errors
                            Call _Helper.AddColumns(Helper._TableType.FileError, FileErrors)

                            'if organization id exists - start
                            If OrganizationId > 0 Then

                                'Check if Organization Id Exists for the requested service type - Start
                                If clsGeneric.NullToShort(_Common.GetCommonScalarValue( _
                                    Helper._GetCommon.Organization_Check.ToString(), _
                                        OrganizationId)) = 0 Then
                                    'Log Error
                                    Continue For
                                End If
                                'Check if Organization Id Exists for the requested service type - Stop

                                'Check if File Previously Uploaded - Start
                                If _Common.FileUploadedCheck(FileTypeId, _CustomerFileName, FileErrors,
                                    OrganizationId, FileTypeErrorFolder, OrgCode) Then
                                    Continue For
                                End If
                                'Check if File Previously Uploaded - Stop

                                'if Content Check Required and No External Validation - Start
                                If ContentCheck = EnumHelp.YesNo.Yes And Not InstructionType = PPS.InstructionFileType.LHDN And
                                    Not ExternalValidation = EnumHelp.YesNo.Yes Then

                                    'If Duplicate Content Available - Start
                                    If DuplicateContentCheck(FileTypeId, _CustomerFileName, FileErrors,
                                        OrganizationId, OrgCode, FileTypeErrorFolder) Then
                                        Continue For
                                    End If
                                    'If Duplicate Content Available - Stop

                                End If
                                'if Content Check Required and No External Validation - Stop

                                'Read File Given by customer - Start
                                FileContents = GetFileContents(InstructionType, FileTypeId, FileTypeProcess, OrganizationId,
                                    InputFileId, _CustomerFileName, HeaderLines, BodyLines, FooterLines, BodyLinesPerHeader,
                                    RequiredData, FileTypeFormat, FileTypeDelimiter, FileErrors, RecLengthCheck)
                                'Read File Given by customer - Stop

                                'if file reading successful - Start
                                If Not FileContents Is Nothing Then

                                    'if Content Check Required and No External Validation - Start
                                    If ContentCheck = EnumHelp.YesNo.Yes And InstructionType = PPS.InstructionFileType.LHDN Then

                                        'If Duplicate Content Available - Start
                                        If DuplicateContentCheck_LHDN(FileErrors, FileTypeId, OrganizationId, OrgCode, _CustomerFileName,
                                            FileTypeErrorFolder, PaymentDate_LHDN, EmployerNo_LHDN, TotalAmount_PCB, TotalTrans_PCB,
                                            TotalAmount_CP38, TotalTrans_CP38) Then
                                            Continue For
                                        End If
                                        'If Duplicate Content Available - Stop

                                    End If
                                    'if Content Check Required and No External Validation - Stop

                                    'Validate Predefined Options - Start
                                    Call ValidatePredefined(OrganizationId, _CustomerFileName, FileContents,
                                        RequiredData, FileErrors)
                                    'Validate Predefined Options - Stop

                                    'External Validation of Predefined Options - Start
                                    Call _ExternalValidation.Predefined(OrganizationId, _CustomerFileName,
                                        FileContents, RequiredData, FileErrors, _CustomerFileName,
                                        ExternalValidation, FileTypeId)
                                    'External Validation of Predefined Options - Stop

                                    'if file has no errors - start
                                    If FileErrors.Rows.Count = 0 Then

                                        'Get Input File Id
                                        InputFileId = GetInputFileId(OrganizationId, FileTypeId)

                                        'if file details successfully saved - start
                                        If InputFileId > 0 Then

                                            'Save Predefined Option Values
                                            Call _Common.GetPredefinedOptionValue(InputFileId, RequiredData)

                                            'Check File Type Process - Start
                                            If Not FileTypeProcessCheck(FileTypeProcess, FileErrors, FileTypeId,
                                                OrganizationId, FileContents, FileExtension, InputFileId, FileTypeErrorFolder) Then
                                                Continue For
                                            End If
                                            'Check File Type Process - Stop

                                            'if filetype has table - Start
                                            If FileHasTable Then

                                                'Save File Contents to Database - Start
                                                Call FileContentsToDatabase(OrganizationId, FileTypeId, FileContents,
                                                    InputFileId, CatchMessage)
                                                'Save File Contents to Database - Stop

                                                'if file contents successfully saved - Start
                                                If FormHelp.IsBlank(CatchMessage) Then

                                                    'Update File Name - Start
                                                    Call _Common.UpdateFileName(InputFileId, PPS.FileType.Inward, _
                                                       FileTypeId, _CustomerFileName)
                                                    'Update File Name - Stop

                                                    'Move File To Archive Folder With Date Time Stamp - Start
                                                    If File.Exists(_CustomerFileName) Then

                                                        'Move file to Archive folder - Start
                                                        Call _Helper.MoveFiles(_CustomerFileName, FileTypeArcFolder & _
                                                            Path.GetFileNameWithoutExtension(_CustomerFileName), True, _
                                                            Path.GetExtension(_CustomerFileName))
                                                        'Move file to Archive folder - Stop

                                                    End If
                                                    'Move File To Archive Folder With Date Time Stamp - Stop

                                                Else

                                                    'Move File To Error Folder With Date Time Stamp - Start
                                                    If File.Exists(_CustomerFileName) Then

                                                        'Move file to error folder - Start
                                                        Call _Helper.MoveFiles(_CustomerFileName, FileTypeErrorFolder & _
                                                            Path.GetFileNameWithoutExtension(_CustomerFileName), True, _
                                                            Path.GetExtension(_CustomerFileName))
                                                        'Move file to error folder - Stop

                                                    End If
                                                    'Move File To Error Folder With Date Time Stamp - Stop

                                                End If
                                                'if file contents successfully saved - Stop

                                            End If
                                            'if filetype has table - Stop

                                        End If
                                        'if file details successfully saved - Stop

                                    Else

                                        'Log File Errors - Start
                                        Call _Common.LogFileErrors(OrganizationId, _CustomerFileName, _
                                            FileErrors, FileTypeErrorFolder, FileTypeId, OrgCode)
                                        'Log File Errors - Stop

                                    End If
                                    'if file has no errors - Stop

                                Else

                                    'Log File Errors - Start
                                    Call _Common.LogFileErrors(OrganizationId, _CustomerFileName, _
                                        FileErrors, FileTypeErrorFolder, FileTypeId, OrgCode)
                                    'Log File Errors - Stop

                                End If
                                'if file reading successful - Stop

                            End If
                            'if organization id exists - Stop

                        End If
                        'if file extension matches - Stop

                    Next
                    'loop thro the files in the directory - stop

                End If
                'if folder exists - Start

            Next
            'loop thro the customer files - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            'If File Exists - Start
            If File.Exists(_CustomerFileName) Then

                'Move file to error folder - Start
                Call _Helper.MoveFiles(_CustomerFileName, FileTypeErrorFolder & 
                    Path.GetFileNameWithoutExtension(_CustomerFileName), True, _
                    Path.GetExtension(_CustomerFileName))
                'Move file to error folder - Stop

            End If
            'If File Exists - Stop

        Finally

            Call GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Read File Contents "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get File Contents to Data Set
    'Created        : 17/03/2008
    Private Function GetFileContents(ByVal InstructionType As Short, ByVal FileTypeId As Short,
        ByVal FileTypeProcess As Short, ByVal OrganizationId As Integer, ByVal InputFileId As Integer,
        ByVal CustomerInFile As String, ByRef HeaderLines As Short, ByRef BodyLines As Integer,
        ByRef FooterLines As Integer, ByVal BodyLinesPerHeader As Integer, ByRef RequiredData As DataTable,
        ByVal FileTypeFormat As Short, ByVal FileTypeDelimiter As Short, ByRef FileErrors As DataTable,
        ByVal RecLengthCheck As Boolean) As DataSet

        'Create Instances - Start
        Dim BodyFileDetails As New DataTable
        Dim FileContents As DataSet = Nothing
        Dim HeaderFileDetails As New DataTable
        Dim FooterFileDetails As New DataTable
        Dim FileSettings As DataTable = Nothing
        Dim BodyTrailerFileDetails As New DataTable
        'Create Instances - Stop

        'Variable Declarations
        Dim FooterLine As Integer = 0

        Try

            'Add Columns to Data Table
            Call _Helper.AddColumns(Helper._TableType.RequiredData, RequiredData)

            'Set Footer Lines 
            FooterLine = FooterLines

            'Get Header/Body/Footer Lines
            Call MaxMiddleware.Helper.GetFileLines(CustomerInFile, HeaderLines, BodyLines, FooterLine)

            'Get Body File Settings
            FileSettings = _Common.GetFileSettings(Helper.Inward, FileTypeId, PPS.ContentType.Body)

            'if Body Lines Available - Start
            If BodyLines > 0 And FileSettings.Rows.Count > 0 Then

                'Get Body Details - Start
                Call ReadBody(InstructionType, FileTypeProcess, OrganizationId, CustomerInFile,
                    FileSettings, HeaderLines, FooterLines, BodyFileDetails, FileErrors, RequiredData,
                    FileTypeFormat, FileTypeDelimiter, BodyLines, RecLengthCheck)
                'Get Body Details - Stop

            End If
            'if Body Lines Available - Stop

            'Get Body File Settings
            FileSettings = _Common.GetFileSettings(Helper.Inward, FileTypeId, PPS.ContentType.Body_Trailer)

            'Get Body Trailer Details - Start
            If BodyLines > 0 And FileSettings.Rows.Count > 0 And
                (_BodyTrailerStartPosition > 0 And _BodyTrailerEndPosition > 0) Then

                'Get Body Trailer Details - Start
                Call ReadBodyTrailer(FileTypeProcess, OrganizationId, CustomerInFile, FileSettings,
                    HeaderLines, FooterLines, BodyTrailerFileDetails, FileErrors, RequiredData,
                    FileTypeFormat, FileTypeDelimiter)
                'Get Body Trailer Details - Stop

            End If
            'Get Body Trailer Details - Stop

            'Get Header File Settings
            FileSettings = _Common.GetFileSettings(Helper.Inward, FileTypeId, PPS.ContentType.Header)

            'If Header Lines Available - Start
            If HeaderLines > 0 And FileSettings.Rows.Count > 0 Then

                'Get Header Details - Start
                Call ReadHeader(OrganizationId, CustomerInFile, FileSettings, HeaderLines, HeaderFileDetails,
                    FileErrors, RequiredData, FileTypeFormat, FileTypeDelimiter, RecLengthCheck)
                'Get Header Details - Stop

                'If Not Header Content is added to table - start
                If Not HeaderFileDetails.Rows.Count > 0 Then

                    'Update Error Log - Start
                    Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName,
                        Helper.Header, String.Empty, String.Empty, Helper._ErrorType.NoData.ToString(), 0)
                    'Update Error Log - Stop

                End If
                'If Not Header Content is added to table - stop

            End If
            'If Header Lines Available - Stop

            'Get Footer File Settings
            FileSettings = _Common.GetFileSettings(Helper.Inward, FileTypeId, PPS.ContentType.Footer)

            'If footer Lines Available - Start
            If FooterLines > 0 And FileSettings.Rows.Count > 0 Then

                'Get Footer Details - Start
                Call ReadFooter(OrganizationId, CustomerInFile, FileSettings, FooterLines,
                    FooterFileDetails, FileErrors, RequiredData, FileTypeFormat, FileTypeDelimiter)
                'Get Footer Details - Stop

                'If Not Footer content is added to table - Start
                If Not FooterFileDetails.Rows.Count > 0 Then

                    'Update Error Log - Start
                    Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName,
                        Helper.Footer, String.Empty, String.Empty, Helper._ErrorType.NoData.ToString(), 0)
                    'Update Error Log - Stop

                End If
                'If Not Footer content is added to table - Stop

            End If
            'If footer Lines Available - Stop

            'if file has errors - start
            If FileErrors.Rows.Count > 0 Then
                Return Nothing
            End If
            'if file has errors - stop

            'If Body Lines has Header - Start
            If BodyLinesPerHeader > 0 Then
                Call MultipleHeaderSettings(HeaderFileDetails, BodyFileDetails)
            End If
            'If Body Lines has Header - Stop

            'Add Tables to Data Set - Start
            FileContents = New DataSet
            FileContents.Tables.Add(HeaderFileDetails)
            FileContents.Tables.Add(BodyFileDetails)
            FileContents.Tables.Add(BodyTrailerFileDetails)
            FileContents.Tables.Add(FooterFileDetails)
            'Add Tables to Data Set - Stop

            'Set Table Names - Start
            FileContents.Tables(0).TableName = Helper.Header
            FileContents.Tables(1).TableName = Helper.Body
            FileContents.Tables(2).TableName = Helper.BodyTrailer
            FileContents.Tables(3).TableName = Helper.Footer
            'Set Table Names - Stop

            Return FileContents

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "Read Header "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Read File Header
    'Created        : 17/03/2008
    Private Sub ReadHeader(ByVal OrganizationId As Integer, ByVal CustomerInFile As String,
        ByVal HeaderFileSettings As DataTable, ByVal HeaderLines As Short,
        ByRef HeaderFileDetails As DataTable, ByRef FileErrors As DataTable,
        ByRef RequiredData As DataTable, ByVal FileTypeFormat As Short,
        ByVal FileTypeDelimiter As Short, ByVal CheckRecordLength As Boolean)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim HeaderIdentifier As DataRow = Nothing
        Dim RecordIdentifier As DataRow = Nothing
        Dim _StreamReader As StreamReader = Nothing
        'Create Instances - Stop

        'Declarations - Start
        Dim RecordIdentifierValue As String = Nothing, RecordIdentifierStartPos As Short = 0, FieldDesc As String = Nothing
        Dim FieldValue As String = Nothing, FieldMandatory As Boolean = False, FieldOperator As Short = 0, RecordLength As Integer = 0
        Dim PredefinedOptions As Short = 0, LineContent As String = Nothing, BodyField As Short = 0, RecordIdentifierEndPos As Short = 0
        Dim RecordIdentifierColumnPos As Short = 0, RecordIdentifierFileValue As String = Nothing, HeaderIdentifierStartPos As Short = 0
        Dim HeaderIdentifierColumnPos As Short = 0, HeaderIdentifierFileValue As String = Nothing, HeaderIdentifierValue As String = Nothing
        Dim EndPosition As Short = 0, StartPosition As Short = 0, DefaultValue As String = Nothing, DataType As Short = 0, LineCounter As Long = 1
        Dim SpecialField As String = Nothing, ColumnPosition As Short = 0, HeaderIdentifierEndPos As Short = 0, IsMultipleHeader As Boolean = False
        'Declarations - Stop

        Try

            'Add Columns to Data Table - Start
            HeaderFileDetails = DataHelp.DataTableValueToColumns( _
                HeaderFileSettings, _Helper.FieldDesc)
            'Add Columns to Data Table - Stop

            'Get Header Identifier Details - Start
            HeaderIdentifier = _Common.GetFieldRow(HeaderFileSettings, 0, _
                PPS.PredefinedOptions.Header_Identifier)
            'Get Header Identifier Details - Stop

            'if Header Identifier available- Start
            If Not HeaderIdentifier Is Nothing Then
                'Get Header Identifier Details - Start
                HeaderIdentifierValue = HeaderIdentifier(_Helper.ColDefaultValue)
                HeaderIdentifierEndPos = HeaderIdentifier(_Helper.ColEndPosition)
                HeaderIdentifierStartPos = HeaderIdentifier(_Helper.ColStartPosition)
                HeaderIdentifierColumnPos = HeaderIdentifier(_Helper.ColColumnPosition)
                'Get Header Identifier Details - Stop
            End If
            'if Header Identifier available- Stop

            'Add Serial No to Header Details
            Call DataHelp.ColumnToTable(HeaderFileDetails, _Helper.ColSerialNo)

            'Open File in Default Format
            _StreamReader = New StreamReader(CustomerInFile, Encoding.Default)

            'Get Record Max Length
            RecordLength = _Common.GetRecordLength(HeaderFileSettings, CheckRecordLength)

            'Get Record Identifier Settings - Start
            RecordIdentifier = _Common.GetFieldRow(HeaderFileSettings, 0, _
                PPS.PredefinedOptions.Record_Identifier)
            'Get Record Identifier Settings - Stop

            'If Record Identifier Available - Start
            If Not RecordIdentifier Is Nothing Then
                'Get Record Identifier Details - Start
                RecordIdentifierValue = RecordIdentifier(_Helper.ColDefaultValue)
                RecordIdentifierEndPos = RecordIdentifier(_Helper.ColEndPosition)
                RecordIdentifierStartPos = RecordIdentifier(_Helper.ColStartPosition)
                RecordIdentifierColumnPos = RecordIdentifier(_Helper.ColColumnPosition)
                'Get Record Identifier Details - Stop
            End If
            'If Record Identifier Available - Stop

            'loop thro the file contents - start
            While _StreamReader.Peek <> -1

                'get Line Contents
                LineContent = _StreamReader.ReadLine()

                'If Line Content Blank - Start
                If FormHelp.IsBlank(LineContent) Then
                    Continue While
                End If
                'If Line Content Blank - Stop

                'Decrypt Line Content
                LineContent = _Generic.DecryptText(LineContent, _DecryptionType)

                'Get the Header Identifier Value from the file - Start
                HeaderIdentifierFileValue = _Helper.GetPositionValue(LineContent, HeaderIdentifierStartPos,
                    HeaderIdentifierEndPos, HeaderIdentifierColumnPos, FileTypeDelimiter)
                'Get the Header Identifier Value from the file - Stop

                'Read Only header line start - Start
                If HeaderIdentifierFileValue = HeaderIdentifierValue Then

                    'Record length Check - Start
                    Call _Common.CheckRecordLength(OrganizationId, FileErrors, _CustomerFileName,
                        Helper.Header, LineContent, CheckRecordLength, RecordLength)
                    'Record length Check - Stop

                    'get the Record Identifier Value from the Line Content - Start
                    RecordIdentifierFileValue = _Helper.GetPositionValue(LineContent,
                        RecordIdentifierStartPos, RecordIdentifierEndPos, RecordIdentifierColumnPos,
                        FileTypeDelimiter)
                    'get the Record Identifier Value from the Line Content - Stop

                    'Check the Record Identifier - Start
                    If Not RecordIdentifierValue = RecordIdentifierFileValue Then

                        'Update Error Log - Start
                        Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, _
                            PPS.ContentType.Header, String.Empty, String.Empty, Helper._ErrorType.
                            Invalid_Record_Identifier.ToString(), LineCounter)
                        'Update Error Log - Stop

                    End If
                    'Check the Record Identifier - Stop

                    'if file has multiple header - Start
                    If IsMultipleHeader Then

                        'if the line is not a header line - Start
                        If Not HeaderIdentifierFileValue = HeaderIdentifierValue Then
                            'Ignore
                            Continue While
                        End If
                        'if the line is not a header line - Stop

                    End If
                    'if file has multiple header - Stop               

                    'Add New Data Row
                    _DataRow_1 = HeaderFileDetails.NewRow()

                    'Loop thro the file Settings - Start
                    For Each _DataRow In HeaderFileSettings.Rows

                        'Read File Settings - Start
                        DataType = clsGeneric.NullToShort(_DataRow(_Helper.DataType))
                        FieldDesc = clsGeneric.NullToString(_DataRow(_Helper.FieldDesc))
                        BodyField = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                        FieldMandatory = Convert.ToBoolean(_DataRow(_Helper.FieldMandatory))
                        EndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColEndPosition))
                        FieldOperator = clsGeneric.NullToShort(_DataRow(_Helper.FieldOperator))
                        PredefinedOptions = clsGeneric.NullToShort(_DataRow(_Helper.PreDefined))
                        DefaultValue = clsGeneric.NullToString(_DataRow(_Helper.ColDefaultValue))
                        StartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColStartPosition))
                        ColumnPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColColumnPosition))
                        'Read File Settings - Stop

                        'Get Field value - Start
                        If FormHelp.IsBlank(DefaultValue) Then

                            'Get Field Value based on Format Type - Start
                            If FileTypeFormat = EnumHelp.FileFormat.Text Then
                                'Get Position value from Line Content - Start
                                FieldValue = _Helper.GetPositionValue(LineContent, StartPosition, EndPosition, 0, 0)
                                'Get Position value from Line Content - Stop
                            ElseIf FileTypeFormat = EnumHelp.FileFormat.Delimited Then
                                'Get Delimited value from Line Content - Start
                                FieldValue = _Helper.GetPositionValue(LineContent, StartPosition, EndPosition,
                                    ColumnPosition, FileTypeDelimiter)
                                'Get Delimited value from Line Content - Stop
                            End If
                            'Get Field Value based on Format Type - Stop

                        Else
                            'Assign Default Value as Field Value
                            FieldValue = DefaultValue
                        End If
                        'Get Field value - Stop

                        'Predefined Options - Start
                        Select Case PredefinedOptions

                            Case PPS.PredefinedOptions.Detail_HashTotal
                                FieldValue = _Helper.LHDNTaxRefNo

                            Case PPS.PredefinedOptions.Bank_Org_Code
                                OrgCode = FieldValue

                        End Select
                        'Predefined Options - Stop

                        'if predefined options available - Start
                        If PredefinedOptions > 0 Then

                            'Check Predefined Options Value - Start
                            Call _Common.OptionTypeValidator(OrganizationId, CustomerInFile, Helper.Header,
                                DataType, FieldDesc, LineCounter, PredefinedOptions, FieldValue, FileErrors)
                            'Check Predefined Options Value - Stop

                            'Add Special Fields, if any - Start
                            SpecialField = _Common.AddSpecialFields(FieldDesc, Helper.Header, PredefinedOptions,
                                1, DataType, StartPosition, EndPosition, FieldValue)
                            If Not FormHelp.IsBlank(SpecialField) Then
                                FieldValue = SpecialField
                            End If
                            'Add Special Fields, if any - Stop

                            'Add Predefined Options as Required Data - Start
                            Call RequiredData.Rows.Add(_Common.AddRequiredData(RequiredData, PPS.ContentType.Header,
                                PredefinedOptions, FieldValue, FieldDesc, DataType))
                            'Add Predefined Options as Required Data - Stop

                        End If
                        'if predefined options available - Stop

                        'Check Data Type - Start
                        Call _Common.DataTypeValidator(OrganizationId, CustomerInFile, Helper.Header, DataType,
                            FieldDesc, LineCounter, FieldValue, FileErrors)
                        'Check Data Type - Stop

                        'Check Mandatory Field - Start
                        Call _Common.CheckMandatory(OrganizationId, CustomerInFile, Helper.Header, DataType,
                            FieldDesc, LineCounter, FieldValue, FieldMandatory, FileErrors)
                        'Check Mandatory Field - Stop

                        'Set Duplicate Content Check Fields
                        Call SetDuplicateContentCheckField(FieldValue, PredefinedOptions)

                        'Add Values to Data Row
                        _DataRow_1(FieldDesc) = FieldValue

                    Next
                    'Loop thro the file Settings - Stop

                    'If no File Errors - Start
                    If FileErrors.Rows.Count = 0 Then

                        'Add Serial No to Data Row
                        _DataRow_1(_Helper.ColSerialNo) = LineCounter

                        'Add Data Row to Header Table
                        Call HeaderFileDetails.Rows.Add(_DataRow_1)

                    End If
                    'If no File Errors - Stop

                Else

                    Exit While

                End If
                'Read Only header line start - Stop

                'Increment Counter
                LineCounter = LineCounter + 1

            End While
            'loop thro the file contents - stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'Destroy Stream Reader
            Call _Helper.DestroyStreamReader(_StreamReader)

        End Try

    End Sub

#End Region

#Region "Read Body "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Read File Body
    'Created        : 17/03/2008
    Private Sub ReadBody(ByVal InstructionType As Short, ByVal FileTypeProcess As Short,
        ByVal OrganizationId As Integer, ByVal CustomerInFile As String, ByVal BodyFileSettings As DataTable,
        ByVal HeaderLines As Short, ByVal FooterLines As Integer, ByRef BodyFileDetails As DataTable,
        ByRef FileErrors As DataTable, ByRef RequiredData As DataTable, ByVal FileTypeFormat As Short,
        ByVal FileTypeDelimiter As Short, ByVal BodyLinePerHeader As Integer, ByVal CheckRecordLength As Boolean)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim BodyIdentifier As DataRow = Nothing
        Dim RecordIdentifier As DataRow = Nothing
        Dim _StreamReader As StreamReader = Nothing
        'Create Instances - Stop

        'Declarations - Start
        Dim BodyIdentifierValue As String = Nothing, BodyIdentifierFileValue As String = Nothing, BodyIdentifierStartPos As Short = 0
        Dim FieldMatch As Short = 0, FieldMatchValue As String = Nothing, UseDefault As Short = 0, FieldMatchDefault As String = Nothing
        Dim RecordIdentifierColumnPos As Short = 0, RecordIdentifierFileValue As String = Nothing, RecordIdentifierStartPos As Short = 0
        Dim NewIC As String = Nothing, PassportNo As String = Nothing, CountryCode As String = Nothing, SpecialField As String = Nothing
        Dim PredefinedOptions As Short = 0, LineContent As String = Nothing, BodyField As Short = 0, BodyTrailerValue As String = Nothing
        Dim ColumnPosition As Short = 0, IsMultipleHeader As Boolean = False, BodyIdentifierEndPos As Short = 0, OldIC As String = Nothing
        Dim FieldValue As String = Nothing, FieldMandatory As Boolean = False, FieldOperator As Short = 0, RecordIdentifierEndPos As Short = 0
        Dim BodyIdentifierArray As String() = Nothing, MultilpleBodyIdentifiers As Boolean = False, RowCount As Long = 1, RecordLength As Integer = 0
        Dim EndPosition As Short = 0, StartPosition As Short = 0, DefaultValue As String = Nothing, RowContent As String = Nothing, BodyLineCount As Integer = 0
        Dim FieldDesc As String = Nothing, DataType As Short = 0, LineCounter As Long = 1, BodyIdentifierColumnPos As Short = 0, RecordIdentifierValue As String = Nothing
        Dim FieldUseIfBlank As Short = 0
        'Declarations - Stop

        Try

            'Add Columns to Data Table - Start
            BodyFileDetails = DataHelp.DataTableValueToColumns( _
                BodyFileSettings, _Helper.FieldDesc)
            'Add Columns to Data Table - Stop

            'Get Body Identifier Details - Start
            BodyIdentifier = _Common.GetFieldRow(BodyFileSettings, 0, _
                PPS.PredefinedOptions.Body_Identifier)
            'Get Body Identifier Details - Stop

            'If Body Identifier Available - Start
            If Not BodyIdentifier Is Nothing Then

                'Get Body Identifier Details - Start
                BodyIdentifierValue = BodyIdentifier(_Helper.ColDefaultValue)
                BodyIdentifierEndPos = BodyIdentifier(_Helper.ColEndPosition)
                BodyIdentifierStartPos = BodyIdentifier(_Helper.ColStartPosition)
                BodyIdentifierColumnPos = BodyIdentifier(_Helper.ColColumnPosition)
                'Get Body Identifier Details - Stop

                'If Body Identifier Value Available - Start
                If Not FormHelp.IsBlank(BodyIdentifierValue) Then

                    'Check if File has Multiple body Identifiers-sart
                    If BodyIdentifierValue.Contains(clsGeneric.AddComma()) Then
                        BodyIdentifierArray = BodyIdentifierValue.Split(clsGeneric.AddComma())
                        MultilpleBodyIdentifiers = True
                    End If
                    'Check if File has Multiple body Identifiers-stop

                End If
                'If Body Identifier Value Available - Stop

            End If
            'If Body Identifier Available - Stop

            'Add File Id/Serial No Columns
            Call DataHelp.ColumnToTable(BodyFileDetails, _Helper.ColSerialNo)

            'Open File in Default Format
            _StreamReader = New StreamReader(CustomerInFile, Encoding.Default)

            'Get Record Max Length
            RecordLength = _Common.GetRecordLength(BodyFileSettings, CheckRecordLength)

            'Get Record Identifier Details - Start
            RecordIdentifier = _Common.GetFieldRow(BodyFileSettings, 0, _
                PPS.PredefinedOptions.Record_Identifier)
            'Get Record Identifier Details - Stop

            'If record Identifier has value - Start
            If Not RecordIdentifier Is Nothing Then

                'get Record Identifier Details - Start
                RecordIdentifierValue = RecordIdentifier(_Helper.ColDefaultValue)
                RecordIdentifierEndPos = RecordIdentifier(_Helper.ColEndPosition)
                RecordIdentifierStartPos = RecordIdentifier(_Helper.ColStartPosition)
                RecordIdentifierColumnPos = RecordIdentifier(_Helper.ColColumnPosition)
                'get Record Identifier Details - Stop

            End If
            'If record Identifier has value - Start

            'loop thro the file contents - start
            While _StreamReader.Peek <> -1

                'get Line Contents
                LineContent = _StreamReader.ReadLine()

                'If linecontent is empty skip the line - Start
                If FormHelp.IsBlank(LineContent) Then
                    Continue While
                End If
                'If linecontent is empty skip the line - Stop

                'Decrypt Line Content
                LineContent = _Generic.DecryptText(LineContent, _DecryptionType)

                'Get the Body Identifier Value from the file - Start
                BodyIdentifierFileValue = _Helper.GetPositionValue(LineContent, BodyIdentifierStartPos,
                    BodyIdentifierEndPos, BodyIdentifierColumnPos, FileTypeDelimiter)
                'Get the Body Identifier Value from the file - Stop

                'Read only body lines - Start
                If BodyIdentifierValue = BodyIdentifierFileValue Or _Common. _
                    CheckMultipleIdentifiers(BodyIdentifierFileValue, BodyIdentifierArray) Then

                    'Record length Check - Start
                    Call _Common.CheckRecordLength(OrganizationId, FileErrors, _CustomerFileName,
                        Helper.Body, LineContent, CheckRecordLength, RecordLength, LineCounter)
                    'Record length Check - Stop

                    'get the Record Identifier Value from the file - Start
                    RecordIdentifierFileValue = _Helper.GetPositionValue(LineContent, RecordIdentifierStartPos,
                        RecordIdentifierEndPos, RecordIdentifierColumnPos, FileTypeDelimiter)
                    'get the Record Identifier Value from the file - Stop

                    'Check the Record Identifier - Start
                    If Not RecordIdentifierValue = RecordIdentifierFileValue Then

                        'Update Error Log - Start
                        Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName,
                            PPS.ContentType.Body, String.Empty, String.Empty, Helper._ErrorType.
                            Invalid_Record_Identifier.ToString(), LineCounter)
                        'Update Error Log - Stop

                    End If
                    'Check the Record Identifier - Stop

                    'if file has multiple header - Start
                    If IsMultipleHeader Then

                        'If the line is not a header line - Start
                        If Not BodyIdentifierFileValue = BodyIdentifierValue Then

                            'Increment Counter
                            LineCounter = LineCounter + 1

                            'Ignore
                            Continue While

                        ElseIf BodyLinePerHeader > 0 And BodyIdentifierFileValue = BodyIdentifierValue Then

                            'if body Line Count Less Than Body Line Per Header - Start
                            If BodyLineCount < BodyLinePerHeader Then

                                'If Row Content Not Blank - Start
                                If FormHelp.IsBlank(RowContent) Then
                                    RowContent = LineContent
                                Else
                                    RowContent &= Chr(FileTypeDelimiter).ToString() & LineContent
                                End If
                                'If Row Content Not Blank - Stop

                                'Increment Counter
                                BodyLineCount = BodyLineCount + 1

                                'if body Line Count equal to Body Line Per Header - Start
                                If BodyLineCount = BodyLinePerHeader Then
                                    BodyLineCount = 0
                                    LineContent = RowContent
                                    RowContent = String.Empty
                                Else
                                    Continue While
                                End If
                                'if body Line Count equal to Body Line Per Header - Stop

                            End If
                            'if body Line Count Less Than Body Line Per Header - Stop

                        End If
                        'if the line is not a header line - Stop

                    End If
                    'if file has multiple header - Stop

                    'Get for Body Trailer Value - Start
                    BodyTrailerValue = _Helper.GetPositionValue(LineContent, _BodyTrailerStartPosition,
                        _BodyTrailerEndPosition, 0, 0)
                    'Get for Body Trailer Value - Stop               

                    'Check if Line is Not Body Trailer - Start
                    If (_BodyTrailerStartPosition = 0 And _BodyTrailerEndPosition = 0) OrElse _
                       (BodyTrailerValue <> _BodyTrailerIdentifier) Then

                        'add new row 
                        _DataRow_1 = BodyFileDetails.NewRow()

                        'Loop thro the file Settings - Start
                        For Each _DataRow In BodyFileSettings.Rows

                            'Read File Settings - Start
                            DataType = clsGeneric.NullToShort(_DataRow(_Helper.DataType))
                            FieldDesc = clsGeneric.NullToString(_DataRow(_Helper.FieldDesc))
                            BodyField = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                            FieldMatch = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                            UseDefault = clsGeneric.NullToShort(_DataRow(_Helper.ColUseDefault))
                            FieldMandatory = Convert.ToBoolean(_DataRow(_Helper.FieldMandatory))
                            EndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColEndPosition))
                            FieldOperator = clsGeneric.NullToShort(_DataRow(_Helper.FieldOperator))
                            PredefinedOptions = clsGeneric.NullToShort(_DataRow(_Helper.PreDefined))
                            DefaultValue = clsGeneric.NullToString(_DataRow(_Helper.ColDefaultValue))
                            FieldUseIfBlank = clsGeneric.NullToShort(_DataRow(_Helper.ColUseIfBlank))
                            StartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColStartPosition))
                            ColumnPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColColumnPosition))
                            'Read File Settings - Stop

                            'Get Field value - Start
                            If UseDefault = EnumHelp.YesNo.Yes Then

                                'Assign Default Value as Field Value
                                FieldValue = DefaultValue

                            Else

                                'Get Field Value based on Format Type - Start
                                If FileTypeFormat = EnumHelp.FileFormat.Text Then
                                    'Get Position value from Line Content - Start
                                    FieldValue = _Helper.GetPositionValue(LineContent, StartPosition, EndPosition, 0, 0)
                                    'Get Position value from Line Content - Stop
                                ElseIf FileTypeFormat = EnumHelp.FileFormat.Delimited Then
                                    'Get Delimited value from Line Content - Start
                                    FieldValue = _Helper.GetPositionValue(LineContent, StartPosition, EndPosition,
                                        ColumnPosition, FileTypeDelimiter)
                                    'Get Delimited value from Line Content - Stop
                                End If
                                'Get Field Value based on Format Type - Stop

                            End If
                            'Get Field value - Stop

                            'Remove Empty Spaces
                            FieldValue = clsGeneric.NullToString(FieldValue)

                            'Set Predfined Options - Start
                            Select Case PredefinedOptions

                                Case PPS.PredefinedOptions.ICType_New_IC_NI
                                    NewIC = FieldValue
                                Case PPS.PredefinedOptions.ICType_Old_IC_OI
                                    OldIC = FieldValue
                                Case PPS.PredefinedOptions.ICType_Passport_PP
                                    PassportNo = FieldValue
                                Case PPS.PredefinedOptions.Country_Code_CC
                                    CountryCode = FieldValue
                                Case PPS.PredefinedOptions.Employee_LHDN_No_LE
                                    _HashTotal_LHDN = _HashTotal_LHDN + clsGeneric.NullToLong(FieldValue)
                                    _Helper.LHDNTaxRefNo = _HashTotal_LHDN

                            End Select
                            'Set Predfined Options - Stop

                            'if predefined options available - Start
                            If PredefinedOptions > 0 Then

                                'Check Predefined Options Value - Start
                                Call _Common.OptionTypeValidator(OrganizationId, CustomerInFile, Helper.Body, DataType,
                                    FieldDesc, LineCounter, PredefinedOptions, FieldValue, FileErrors)
                                'Check Predefined Options Value - Stop

                                'Add Special Fields, if any - Start
                                SpecialField = _Common.AddSpecialFields(FieldDesc, Helper.Body, PredefinedOptions, LineCounter,
                                    DataType, StartPosition, EndPosition, FieldValue)
                                If Not FormHelp.IsBlank(SpecialField) Then
                                    FieldValue = SpecialField
                                End If
                                'Add Special Fields, if any - Stop

                                'Add Predefined Options as Required Data - Start
                                Call RequiredData.Rows.Add(_Common.AddRequiredData(RequiredData, PPS.ContentType.Body,
                                    PredefinedOptions, FieldValue, FieldDesc, DataType))
                                'Add Predefined Options as Required Data - Stop

                            End If
                            'if predefined options available - Stop

                            'Check Field Match - Start
                            If FieldMatch > 0 Then
                                FieldMatchDefault = DefaultValue
                                FieldMatchValue = _Common.GetMatchField(OrganizationId, FieldMatch, FieldMatchDefault, FieldValue, FieldUseIfBlank)
                                FieldValue = FieldMatchValue
                            End If
                            'Check Field Match - Stop   

                            'Check Data Type - Start
                            Call _Common.DataTypeValidator(OrganizationId, CustomerInFile, Helper.Body, DataType,
                                FieldDesc, LineCounter, FieldValue, FileErrors)
                            'Check Data Type - Stop

                            'Check Mandatory Field - Start
                            Call _Common.CheckMandatory(OrganizationId, CustomerInFile, Helper.Body, DataType,
                                FieldDesc, LineCounter, FieldValue, FieldMandatory, FileErrors)
                            'Check Mandatory Field - Stop

                            'Add Values to Data Row
                            _DataRow_1(FieldDesc) = FieldValue

                        Next
                        'Loop thro the file Settings - Stop

                        'If no File Errors - Start
                        If FileErrors.Rows.Count = 0 Then

                            'Add Serial No to Data Row
                            _DataRow_1(_Helper.ColSerialNo) = LineCounter

                            'Add Data Row to Header Table
                            Call BodyFileDetails.Rows.Add(_DataRow_1)

                        End If
                        'If no File Errors - Stop

                    End If
                    'Check if Line is Not Body Trailer - Stop

                    'Ic Checking - Start
                    Call _Common.IdentityCheck(FileErrors, InstructionType, OrganizationId,
                        CustomerInFile, DataType, LineCounter, NewIC, OldIC, PassportNo, CountryCode)
                    'Ic Checking - Stop

                    'Increment Body Counter
                    RowCount += 1

                End If
                'Read only body lines - Stop

                'Increment Counter
                LineCounter = LineCounter + 1

            End While
            'loop thro the file contents - stop

            'Check Body table has data - Start
            If BodyLinePerHeader > 0 And BodyFileDetails.Rows.Count = 0 And FileErrors.Rows.Count = 0 Then

                'Update Error Log - Start
                Call _Common.UpdateErrorTable(FileErrors, OrganizationId, CustomerInFile,
                    Helper.Body, DataType, String.Empty, Helper._ErrorType.NoData.ToString(), 0)
                'Update Error Log - Stop

            End If
            'Check Body table has data - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'Destroy the stream reader 
            Call _Helper.DestroyStreamReader(_StreamReader)

        End Try

    End Sub

#End Region

#Region "Read Body Trailer "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Read File Body
    'Created        : 17/03/2008
    Private Sub ReadBodyTrailer(ByVal FileTypeProcess As Short, ByVal OrganizationId As Integer,
        ByVal CustomerInFile As String, ByVal BodyTrailerFileSettings As DataTable, ByVal HeaderLines As Short,
        ByVal FooterLines As Short, ByRef BodyTrailerFileDetails As DataTable, ByRef FileErrors As DataTable,
        ByRef RequiredData As DataTable, ByVal FileTypeFormat As Short, ByVal FileTypeDelimiter As Short)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim _StreamReader As StreamReader = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim SpecialField As String = Nothing, BodyTrailerValue As String = Nothing, ColumnPosition As Short = 0
        Dim FieldDesc As String = Nothing, DataType As Short = 0, LineCounter As Short = 1, EndPosition As Short = 0
        Dim StartPosition As Short = 0, DefaultValue As String = Nothing, PredefinedOptions As Short = 0, FieldOperator As Short = 0
        Dim LineContent As String = Nothing, BodyField As Short = 0, FieldValue As String = Nothing, FieldMandatory As Boolean = False
        'Variable Declarations - Stop

        Try

            'Add Columns to Data Table - Start
            BodyTrailerFileDetails = DataHelp.DataTableValueToColumns( _
                BodyTrailerFileSettings, _Helper.FieldDesc)
            'Add Columns to Data Table - Stop

            'Open File in Default Format
            _StreamReader = New StreamReader(CustomerInFile, Encoding.Default)

            'loop thro the file contents - start
            While _StreamReader.Peek <> -1

                'get Line Contents
                LineContent = _StreamReader.ReadLine()

                'If linecontent is empty skip the line - Start
                If FormHelp.IsBlank(LineContent) Then
                    Continue While
                End If
                'If linecontent is empty skip the line - Stop

                'Decrypt Line Content
                LineContent = _Generic.DecryptText(LineContent, _DecryptionType)

                'Get for Body Trailer Value - Start
                BodyTrailerValue = _Helper.GetPositionValue(LineContent, _BodyTrailerStartPosition,
                    _BodyTrailerEndPosition, 0, 0)
                'Get for Body Trailer Value - Stop

                'Check if Line is Body Trailer - Start
                If _BodyTrailerIdentifier = BodyTrailerValue Then

                    'add new row 
                    _DataRow_1 = BodyTrailerFileDetails.NewRow()

                    'Loop thro the file Settings - Start
                    For Each _DataRow In BodyTrailerFileSettings.Rows

                        'Read File Settings - Start
                        DataType = clsGeneric.NullToShort(_DataRow(_Helper.DataType))
                        FieldDesc = clsGeneric.NullToString(_DataRow(_Helper.FieldDesc))
                        BodyField = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                        FieldMandatory = Convert.ToBoolean(_DataRow(_Helper.FieldMandatory))
                        EndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColEndPosition))
                        FieldOperator = clsGeneric.NullToShort(_DataRow(_Helper.FieldOperator))
                        PredefinedOptions = clsGeneric.NullToShort(_DataRow(_Helper.PreDefined))
                        DefaultValue = clsGeneric.NullToString(_DataRow(_Helper.ColDefaultValue))
                        StartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColStartPosition))
                        ColumnPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColColumnPosition))
                        'Read File Settings - Stop

                        'Get Field value - Start
                        If FormHelp.IsBlank(DefaultValue) Then

                            'Get Field Value based on Format Type - Start
                            If FileTypeFormat = EnumHelp.FileFormat.Text Then
                                'Get Position value from Line Content - Start
                                FieldValue = _Helper.GetPositionValue(LineContent, StartPosition, EndPosition, 0, 0)
                                'Get Position value from Line Content - Stop
                            ElseIf FileTypeFormat = EnumHelp.FileFormat.Delimited Then
                                'Get Delimited value from Line Content - Start
                                FieldValue = _Helper.GetPositionValue(LineContent, StartPosition, EndPosition,
                                    ColumnPosition, FileTypeDelimiter)
                                'Get Delimited value from Line Content - Stop
                            End If
                            'Get Field Value based on Format Type - Stop

                        Else
                            'Assign Default Value as Field Value
                            FieldValue = DefaultValue
                        End If
                        'Get Field value - Stop

                        'Remove Empty Spaces
                        FieldValue = clsGeneric.NullToString(FieldValue)

                        'if predefined options available - Start
                        If PredefinedOptions > 0 Then

                            'Check Predefined Options Value - Start
                            Call _Common.OptionTypeValidator(OrganizationId, CustomerInFile, Helper.BodyTrailer, DataType,
                                FieldDesc, LineCounter, PredefinedOptions, FieldValue, FileErrors)
                            'Check Predefined Options Value - Stop

                            'Add Special Fields, if any - Start
                            SpecialField = _Common.AddSpecialFields(FieldDesc, Helper.BodyTrailer, PredefinedOptions, LineCounter,
                                DataType, StartPosition, EndPosition, FieldValue)
                            If Not FormHelp.IsBlank(SpecialField) Then
                                FieldValue = SpecialField
                            End If
                            'Add Special Fields, if any - Stop

                            'Add Predefined Options as Required Data - Start
                            Call RequiredData.Rows.Add(_Common.AddRequiredData(RequiredData, PPS.ContentType.Body_Trailer,
                                PredefinedOptions, FieldValue, FieldDesc, DataType))
                            'Add Predefined Options as Required Data - Stop

                        End If
                        'if predefined options available - Stop

                        'Check Data Type - Start
                        Call _Common.DataTypeValidator(OrganizationId, CustomerInFile, Helper.BodyTrailer, DataType,
                            FieldDesc, LineCounter, FieldValue, FileErrors)
                        'Check Data Type - Stop

                        'Check Mandatory Field - Start
                        Call _Common.CheckMandatory(OrganizationId, CustomerInFile, Helper.BodyTrailer, DataType,
                            FieldDesc, LineCounter, FieldValue, FieldMandatory, FileErrors)
                        'Check Mandatory Field - Stop

                        'Add Values to Data Row
                        _DataRow_1(FieldDesc) = FieldValue

                    Next
                    'Loop thro the file Settings - Stop

                    'If no File Errors - Start
                    If FileErrors.Rows.Count = 0 Then

                        'Add Data Row to Header Table
                        Call BodyTrailerFileDetails.Rows.Add(_DataRow_1)

                    End If
                    'If no File Errors - Stop

                End If
                'Check if Line is Body Trailer - Stop

                ' End If
                'if body lines - Stop

                'Increment Counter
                LineCounter = LineCounter + 1

            End While
            'loop thro the file contents - stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'Destroy Stream Reader
            Call _Helper.DestroyStreamReader(_StreamReader)

        End Try

    End Sub

#End Region

#Region "Read Footer "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Read File Footer
    'Created        : 17/03/2008
    Private Sub ReadFooter(ByVal OrganizationId As Integer, ByVal CustomerInFile As String,
        ByVal FooterFileSettings As DataTable, ByVal _FooterLines As Short,
        ByRef FooterFileDetails As DataTable, ByRef FileErrors As DataTable,
        ByRef RequiredData As DataTable, ByVal FileTypeFormat As Short,
        ByVal FileTypeDelimiter As Short)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim FooterIdentifier As DataRow = Nothing
        Dim _StreamReader As StreamReader = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim DataType As Short = 0, LineCounter As Integer = 1, BodyField As Short = 0, PredefinedOptions As Short = 0
        Dim FooterIdentifierValue As String = Nothing, FooterIdetifierEndPos As Short = 0, FooterIdentifierColumnPos As Short = 0
        Dim LineContent As String = Nothing, EndPosition As Short = 0, StartPosition As Short = 0, DefaultValue As String = Nothing
        Dim FieldValue As String = Nothing, FieldMandatory As Boolean = False, FieldOperator As Short = 0, FooterIdentifierStartPos As Short = 0
        Dim SpecialField As String = Nothing, ColumnPosition As Short = 0, FieldDesc As String = Nothing, FooterIdentifierFileValue As String = Nothing
        'Variable Declarations - Stop

        Try

            'Add Columns to Data Table - Start
            FooterFileDetails = DataHelp.DataTableValueToColumns( _
                FooterFileSettings, _Helper.FieldDesc)
            'Add Columns to Data Table - Stop

            'Get Footer Identifier Details - Start
            FooterIdentifier = _Common.GetFieldRow(FooterFileSettings, 0, _
                PPS.PredefinedOptions.Footer_Identifier)
            'Get Footer Identifier Details - Stop

            'if Footer Identifier available- Start
            If Not FooterIdentifier Is Nothing Then
                'Get Footer Identifier Details - Start
                FooterIdetifierEndPos = FooterIdentifier(_Helper.ColEndPosition)
                FooterIdentifierValue = FooterIdentifier(_Helper.ColDefaultValue)
                FooterIdentifierStartPos = FooterIdentifier(_Helper.ColStartPosition)
                FooterIdentifierColumnPos = FooterIdentifier(_Helper.ColColumnPosition)
                'Get Footer Identifier Details - Start
            End If
            'if Footer Identifier available- Stop

            'Open File in Default Format
            _StreamReader = New StreamReader(CustomerInFile, Encoding.Default)

            'loop thro the file contents - start
            While _StreamReader.Peek <> -1

                'get Line Contents
                LineContent = _StreamReader.ReadLine()

                'If Line Content Blank - Start
                If FormHelp.IsBlank(LineContent) Then
                    Continue While
                End If
                'If Line Content Blank - Stop

                'Decrypt Line Content
                LineContent = _Generic.DecryptText(LineContent, _DecryptionType)

                'get the Footer Identifier Value from the file - Start
                FooterIdentifierFileValue = _Helper.GetPositionValue(LineContent, FooterIdentifierStartPos,
                    FooterIdetifierEndPos, FooterIdentifierColumnPos, FileTypeDelimiter)
                'get the Footer Identifier Value from the file - Stop

                'Read Only Footer line start - Start
                If FooterIdentifierFileValue = FooterIdentifierValue Then

                    'Add New Data Row
                    _DataRow_1 = FooterFileDetails.NewRow()

                    'Loop thro the file Settings - Start
                    For Each _DataRow In FooterFileSettings.Rows

                        'Read File Settings - Start
                        DataType = clsGeneric.NullToShort(_DataRow(_Helper.DataType))
                        FieldDesc = clsGeneric.NullToString(_DataRow(_Helper.FieldDesc))
                        BodyField = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                        FieldMandatory = Convert.ToBoolean(_DataRow(_Helper.FieldMandatory))
                        EndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColEndPosition))
                        FieldOperator = clsGeneric.NullToShort(_DataRow(_Helper.FieldOperator))
                        PredefinedOptions = clsGeneric.NullToShort(_DataRow(_Helper.PreDefined))
                        DefaultValue = clsGeneric.NullToString(_DataRow(_Helper.ColDefaultValue))
                        StartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColStartPosition))
                        ColumnPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColColumnPosition))
                        'Read File Settings - Stop

                        'Get Field value - Start
                        If FormHelp.IsBlank(DefaultValue) Then

                            'Get Field Value based on Format Type - Start
                            If FileTypeFormat = EnumHelp.FileFormat.Text Then
                                'Get Position value from Line Content - Start
                                FieldValue = _Helper.GetPositionValue(LineContent, StartPosition, EndPosition, 0, 0)
                                'Get Position value from Line Content - Stop
                            ElseIf FileTypeFormat = EnumHelp.FileFormat.Delimited Then
                                'Get Delimited value from Line Content - Start
                                FieldValue = _Helper.GetPositionValue(LineContent, StartPosition, EndPosition,
                                    ColumnPosition, FileTypeDelimiter)
                                'Get Delimited value from Line Content - Stop
                            End If
                            'Get Field Value based on Format Type - Stop

                        Else
                            'Assign Default Value as Field Value
                            FieldValue = DefaultValue
                        End If
                        'Get Field value - Stop

                        'if predefined options available - Start
                        If PredefinedOptions > 0 Then

                            'Check Predefined Options Value - Start
                            Call _Common.OptionTypeValidator(OrganizationId, CustomerInFile, Helper.Footer,
                                DataType, FieldDesc, LineCounter, PredefinedOptions, FieldValue, FileErrors)
                            'Check Predefined Options Value - Stop

                            'Add Special Fields, if any - Start
                            SpecialField = _Common.AddSpecialFields(FieldDesc, Helper.Footer, PredefinedOptions,
                                1, DataType, StartPosition, EndPosition, FieldValue)
                            If Not FormHelp.IsBlank(SpecialField) Then
                                FieldValue = SpecialField
                            End If
                            'Add Special Fields, if any - Stop

                            'Add Predefined Options as Required Data - Start
                            Call RequiredData.Rows.Add(_Common.AddRequiredData(RequiredData, PPS.ContentType.Footer,
                                PredefinedOptions, FieldValue, FieldDesc, DataType))
                            'Add Predefined Options as Required Data - Stop

                        End If
                        'if predefined options available - Stop

                        'Check Data Type - Start
                        Call _Common.DataTypeValidator(OrganizationId, CustomerInFile, Helper.Footer, DataType,
                            FieldDesc, LineCounter, FieldValue, FileErrors)
                        'Check Data Type - Stop

                        'Check Mandatory Field - Start
                        Call _Common.CheckMandatory(OrganizationId, CustomerInFile, Helper.Footer, DataType,
                            FieldDesc, LineCounter, FieldValue, FieldMandatory, FileErrors)
                        'Check Mandatory Field - Stop

                        'Add Values to Data Row
                        _DataRow_1(FieldDesc) = FieldValue

                    Next
                    'Loop thro the file Settings - Stop

                    'If no File Errors - Start
                    If FileErrors.Rows.Count = 0 Then

                        'Add Data Row to Footer Table
                        Call FooterFileDetails.Rows.Add(_DataRow_1)

                    End If
                    'If no File Errors - Stop

                End If
                'Read Only Footer line start - Stop

                'Increment Counter
                LineCounter = LineCounter + 1

            End While
            'loop thro the file contents - stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'Destroy Stream Reader
            Call _Helper.DestroyStreamReader(_StreamReader)

        End Try

    End Sub

#End Region

#Region "Validate Predefined Options "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Validate Predefined Options
    'Created        : 29/03/2008
    Private Sub ValidatePredefined(ByVal OrganizationId As Integer, ByVal FileName As String,
        ByVal FileContents As DataSet, ByVal RequiredData As DataTable, ByRef FileErrors As DataTable)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim AccountNo As Long = 0, PayAmount As Long = 0, FieldDesc As String = Nothing
        Dim FieldValue As String = Nothing, FileHashTotal As Long = 0, FieldYear As Integer = 0, CurrentYear As Integer = 0
        Dim FileTransactions As Integer = 0, FileTotalAmount As Decimal = 0, Amount_CP38 As Long = 6, Amount_PCB As Long = 6
        Dim Predefined As Short = 0, ContentType As Short = 0, DataType As Short = 0, FieldMonth As Short = 0, CurrentMonth As Short = 0
        'Variable Declarations - Stop

        Try

            'Get the Total Number of Transaction from the Body Data Table
            _TotalTransactions = FileContents.Tables(Helper.Body).Rows.Count

            'loop thro the required Data table - Start
            For Each _DataRow In RequiredData.Rows

                'Get Values - Start
                DataType = _DataRow(_Helper.ReqDataType)
                FieldDesc = _DataRow(_Helper.ReqFieldDesc)
                Predefined = _DataRow(_Helper.ReqPredefined)
                ContentType = _DataRow(_Helper.ReqContentType)
                FieldValue = clsGeneric.NullToString(_DataRow(_Helper.ReqFileValue))
                'Get Values - Stop

                'Check Predefined Options - Start
                Select Case Predefined

                    Case PPS.PredefinedOptions.Debit_Date_DDMMYYYY,
                        PPS.PredefinedOptions.Payment_Date_DDMMYYYY_ND,
                        PPS.PredefinedOptions.Validate_PaymentDate_DDMMYYYY_VP

                        'If Payment Date is Blank - Start
                        If FormHelp.IsBlank(_PaymentDate) Then

                            'Build Payment Date
                            _PaymentDate = Left(FieldValue, 2) & "/" & Mid(FieldValue, 3, 2) & "/" & Right(FieldValue, 4)

                            'check if Payment Date is not a past date - Start
                            If Convert.ToDateTime(_PaymentDate) < DateTime.Today Then

                                'Update Error Log - Start
                                Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType,
                                    DataType, FieldDesc, Helper._ErrorType.Payment_Date.ToString(), 0)
                                'Update Error Log - Stop

                            End If
                            'check if Payment Date is not a past date - Stop

                        End If
                        'If Payment Date is Blank - Stop

                    Case PPS.PredefinedOptions.Payment_Date_DDMMYY,
                        PPS.PredefinedOptions.Debit_Date_DDMMYY

                        'If Payment Date is Blank - Start
                        If FormHelp.IsBlank(_PaymentDate) Then

                            'Build Payment Date
                            _PaymentDate = Left(FieldValue, 2) & "/" & Mid(FieldValue, 3, 2) & "/20" & Right(FieldValue, 2)

                            'check if Payment Date is not a past date - Start
                            If Convert.ToDateTime(_PaymentDate) < DateTime.Today Then

                                'Update Error Log - Start
                                Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType,
                                    DataType, FieldDesc, Helper._ErrorType.Payment_Date.ToString(), 0)
                                'Update Error Log - Stop

                            End If
                            'check if Payment Date is not a past date - Stop

                        End If
                        'If Payment Date is Blank - Stop

                    Case PPS.PredefinedOptions.Pay_Amount_AM,
                        PPS.PredefinedOptions.Debit_Amount

                        'Check Amount Valid - Start
                        If IsNumeric(FieldValue) And clsGeneric.GetRepeatCount(FieldValue, ".") = 0 Then

                            'Add Total Amount
                            _TotalAmount = _TotalAmount + _Helper.StringToDecimal(FieldValue)

                            'Build Hash Total
                            _HashTotal = _HashTotal + clsGeneric.NullToLong(FieldValue)

                        Else

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType,
                                DataType, FieldDesc, Helper._ErrorType.Invalid_Amount.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check Amount Valid - Stop

                    Case PPS.PredefinedOptions.Record_Count_RC

                        'Get Total Transactions
                        FileTransactions = FieldValue

                        'Check If Total Trans in file does not match total trans in footer record - Start
                        If Not FileTransactions = _TotalTransactions Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType,
                                DataType, FieldDesc, Helper._ErrorType.Invalid_Transactions.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check If Total Trans in file does not match total trans in footer record - Stop

                    Case PPS.PredefinedOptions.Total_Amount_TM

                        'Get File Total Amount
                        FileTotalAmount = _Helper.StringToDecimal(FieldValue)

                        'Check If Total Amount in file does not match total Amount in footer record - Start
                        If Not FileTotalAmount = _TotalAmount Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType,
                                DataType, FieldDesc, Helper._ErrorType.Invalid_TotalAmount.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check If Total Amount in file does not match total Amount in footer record - Stop

                    Case PPS.PredefinedOptions.Null_Field

                        'if field not blank - Start
                        If Not FormHelp.IsBlank(FieldValue) Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType,
                                DataType, FieldDesc, Helper._ErrorType.Invalid_Data.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'if field not blank - Stop

                    Case PPS.PredefinedOptions.PCB_Amount_PC

                        'Check PCB Amount Valid - Start
                        If IsNumeric(FieldValue) And IsNumeric(Right(FieldValue, 1)) Then

                            'Add PCB Amount
                            _TotalAmount_PCB = _TotalAmount_PCB + _Helper.StringToDecimal(FieldValue)

                            'Assign to Local Variable to check whether Both PCB and CP38 amounts are grater than zero or not
                            Amount_PCB = clsGeneric.NullToLong(FieldValue)

                            'If the Value is Grater than Zero - Start
                            If clsGeneric.NullToDecimal(FieldValue) > 0 Then
                                _TotalTrans_PCB = _TotalTrans_PCB + 1
                            End If
                            'If the Value is Grater than Zero - Stop

                        Else

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, String.Empty, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_Amount.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check PCB Amount Valid - Stop

                        'If the Option is CP38 Amount - Start
                    Case PPS.PredefinedOptions.CP38_Amount_CP

                        'Check CP38 Amount - Start
                        If IsNumeric(FieldValue) And IsNumeric(Right(FieldValue, 1)) Then

                            'Add CP38 Amount
                            _TotalAmount_CP38 = _TotalAmount_CP38 + _Helper.StringToDecimal(FieldValue)

                            'Assign to Local Variable to check whether Both PCB and CP38 amounts are grater than zero or not
                            Amount_CP38 = clsGeneric.NullToLong(FieldValue)

                            'If the Value is Grater than Zero - Start
                            If clsGeneric.NullToDecimal(FieldValue) > 0 Then
                                _TotalTrans_CP38 = _TotalTrans_CP38 + 1
                            End If
                            'If the Value is Grater than Zero - Stop

                        Else

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, String.Empty, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_Amount.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check CP38 Amount - Stop

                        'If Both PCB and CP38 values are greater than zero - Start
                        If Not (Amount_CP38 > 0 Or Amount_PCB > 0) Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, String.Empty, DataType,
                                "Both PCB and CP38 values are Zero", Helper._ErrorType.Invalid_Amount.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'If Both PCB and CP38 values are greater than zero - Stop

                    Case PPS.PredefinedOptions.PCB_Total_Amount_PT

                        'Check If PCB Amount in file does not match PCBTotal Amount in Header record - Start
                        If Not _TotalAmount_PCB = _Helper.StringToDecimal(FieldValue) Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_TotalAmount_PCB.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check If PCB Amount in file does not match PCBTotal Amount in Header record - Stop

                    Case PPS.PredefinedOptions.CP38_Total_Amount_CT

                        'Check If CP3 Amount in file does not match CP38Total Amount in Header record - Start
                        If Not _TotalAmount_CP38 = _Helper.StringToDecimal(FieldValue) Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_TotalAmount_CP38.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check If CP38 Amount in file does not match CP38Total Amount in Header record - Stop

                    Case PPS.PredefinedOptions.PCB_Total_Count_PR

                        'Check If PCB Count in file does not match PCBTotal Count in Header record - Start
                        If Not _TotalTrans_PCB = clsGeneric.NullToLong(FieldValue) Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_TotalRecords_PCB.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check If PCB Count in file does not match PCBTotalCount in Header record - Stop

                    Case PPS.PredefinedOptions.CP38_Total_Count_CO

                        'Check If CP3 Amount in file does not match CP38Total Count in Header record - Start
                        If Not _TotalTrans_CP38 = clsGeneric.NullToLong(FieldValue) Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_TotalRecords_CP38.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check If CP38 Count in file does not match CP38TotalCount in Header record - Stop

                    Case PPS.PredefinedOptions.Contribution_Month_MMYYYY,
                        PPS.PredefinedOptions.Contribution_Month_YYYYMM,
                        PPS.PredefinedOptions.Contribution_Month_MMYY

                        'Get Values - Start
                        CurrentYear = DateTime.Today.Year
                        CurrentMonth = DateTime.Today.Month
                        FieldMonth = clsGeneric.NullToShort(Left(FieldValue, 2))
                        FieldYear = clsGeneric.NullToShort(Right(FieldValue, 4))
                        'Get Values  - Stop

                        'if month not a valid month - Start
                        If Not (FieldMonth >= 1 And FieldMonth <= 12) Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_ContributionMonth.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'if month not a valid month - Stop

                    Case PPS.PredefinedOptions.Employee_LHDN_No_LE

                        'Check Employer No - Start
                        If IsNumeric(FieldValue) Then

                            'Build Hash Total
                            _HashTotal_LHDN = _HashTotal_LHDN + clsGeneric.NullToLong(FieldValue)

                        Else

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, String.Empty, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_Data.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check Employer No - Stop

                    Case PPS.PredefinedOptions.Debit_Account_Number_DA

                        If IsNumeric(FieldValue) Then

                            'Assign For calculating Normal Hash Total
                            _HashTotal = _HashTotal + clsGeneric.NullToLong(FieldValue)

                        Else

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_Data.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'If the Option is Debit AccNo - Stop

                    Case PPS.PredefinedOptions.Hash_Total_HT

                        'Get File HashTotal
                        FileHashTotal = clsGeneric.NullToLong(FieldValue)

                        'Check If calculated HashTotal (AccNo + Debit Amount) in file does not match HashTotal in footer record - Start
                        If Not FileHashTotal = Right(_HashTotal, 15) Then

                            'Update Error Log - Start
                            Call _Common.UpdateErrorTable(FileErrors, OrganizationId, _CustomerFileName, ContentType, DataType,
                                FieldDesc, Helper._ErrorType.Invalid_HashTotal.ToString(), 0)
                            'Update Error Log - Stop

                        End If
                        'Check If calculated HashTotal (AccNo + Debit Amount) in file does not match HashTotal in footer record - Stop

                End Select
                'Check Predefined Options - Stop

            Next
            'loop thro the required Data table - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "Get File Id "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Input File Id
    'Created        : 29/03/2008
    Private Function GetInputFileId(ByVal OrganizationId As Integer, _
        ByVal FileTypeId As Short) As Integer

        'Variable Declarations
        Dim InputFileId As Integer = 0, SQLStatement As String = Nothing

        Try

            'Build SQL Statements - Start
            SQLStatement = _Helper.SqlFileDetails & FileTypeId
            SQLStatement &= clsGeneric.AddComma() & OrganizationId
            SQLStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(_PaymentDate)
            SQLStatement &= clsGeneric.AddComma() & _TotalTransactions
            SQLStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(_TotalAmount)
            'Build SQL Statements - Stop

            'Get Input File id
            InputFileId = clsGeneric.NullToInteger(_DataBase.GetValue(SQLStatement))

            Return InputFileId

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return 0

        End Try

    End Function

#End Region

#Region "Inward File Contents to Data Base "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Save Data Set Values to Data Base
    'Created        : 17/10/2008
    Private Sub FileContentsToDatabase(ByVal OrganizationId As Integer, ByVal InputFileType As Short,
        ByVal FileContents As DataSet, ByVal InputFileId As Integer, ByRef CatchMessage As String)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim _DataTable As DataTable = Nothing
        Dim _DataColumn As DataColumn = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim ColumnValue As String = Nothing, SQLValues As String = Nothing, RowLineLimit As Long = 0, AssignCount As Short = 0
        Dim ColumnName As String = Nothing, SQLColumns As String = Nothing, InsertArrayLength As Short = 0, RowIndex As Long = 0
        Dim SQLStatement As String = Nothing, TableName As String = Nothing, SQLStatementArr() As String = Nothing, DeleteStatement As String = Nothing
        'Variable Declarations - Stop

        Try

            'Get Insert Array Length
            InsertArrayLength = _Generic.GetInsertRecordsArrayLength(FileContents, CatchMessage)

            'if catch message available - Start
            If Not FormHelp.IsBlank(CatchMessage) Then
                Exit Try
            End If
            'if catch message available - Stop

            'Assign the Size of the string array
            ReDim Preserve SQLStatementArr(InsertArrayLength)

            'loop thro the Data Set - Start
            For Each _DataTable In FileContents.Tables

                'Get Table Name - Start
                TableName = clsGeneric.AddSquareBracket(InputFileType & _
                    clsGeneric.AddUnderScore() & _DataTable.TableName)
                'Get Table Name - Stop

                'Build Delete SQL Statement @ if Any Errors - Start
                DeleteStatement &= " DELETE FROM " & TableName & " WHERE "
                DeleteStatement &= clsGeneric.AddSquareBracket(_Helper.ColFileId)
                DeleteStatement &= clsGeneric.AddEqual() & InputFileId
                'Build Delete SQL Statement @ if Any Errors - Stop

                'loop thro the Data Table - Start
                For Each _DataRow In _DataTable.Rows

                    'Loop thro the data columns - Start
                    For Each _DataColumn In _DataTable.Columns

                        'Get Column Name
                        ColumnName = _DataColumn.ColumnName

                        'Get Column Value - Start
                        ColumnValue = clsGeneric.NullToString(_DataRow(ColumnName))
                        ColumnValue = clsGeneric.ReplaceInvalidSQLChars(ColumnValue)
                        ColumnValue = clsGeneric.AddQuotes(ColumnValue)
                        'Get Column Value - Stop

                        'Build Column Names & Values - Start
                        If FormHelp.IsBlank(SQLColumns) Then
                            SQLValues = ColumnValue
                            SQLColumns = clsGeneric.AddSquareBracket(ColumnName)
                        Else
                            SQLValues &= clsGeneric.AddComma() & ColumnValue
                            SQLColumns &= clsGeneric.AddComma() & clsGeneric.AddSquareBracket(ColumnName)
                        End If
                        'Build Column Names & Values - Stop

                        'Clear Column Name & Value - Start
                        ColumnName = String.Empty
                        ColumnValue = String.Empty
                        'Clear Column Name & Value - Stop

                    Next
                    'Loop thro the data columns - Stop

                    'Build Insert SQL Statement - Start
                    SQLStatement &= "INSERT INTO " & TableName & "(" & clsGeneric.AddSquareBracket(_Helper.ColFileId)
                    SQLStatement &= clsGeneric.AddComma() & SQLColumns & ") VALUES (" & InputFileId
                    SQLStatement &= clsGeneric.AddComma() & SQLValues & ");"
                    'Build Insert SQL Statement - Stop

                    'Clear Sql Columns & Sql Values - Start
                    SQLValues = String.Empty
                    SQLColumns = String.Empty
                    'Clear Sql Columns & Sql Values - Stop

                    'Increment Counter - Start
                    RowIndex += 1
                    RowLineLimit += 1
                    'Increment Counter - Stop

                    'If Row Counter greater than or equal to Insert Limit - Start
                    If RowLineLimit >= Helper.InsertLimit Then

                        'if Sql Statement not blank - Start
                        If Not FormHelp.IsBlank(SQLStatement) Then

                            'Assign the string to Sql Statement Array
                            SQLStatementArr(AssignCount) = SQLStatement

                            'Reset Values - Start
                            RowLineLimit = 0
                            AssignCount += 1
                            SQLStatement = String.Empty
                            'Reset Values - Stop

                        End If
                        'if Sql Statement not blank - Stop

                    End If
                    'If Row Counter greater than or equal to Insert Limit - Stop

                Next
                'loop thro the Data Table - Stop

            Next
            'loop thro the Data Set - Stop

            'if Row Counter less than Line Limit - Start
            If Not FormHelp.IsBlank(SQLStatement) Then

                'Assign the string to Sql Statement Array
                SQLStatementArr(AssignCount) = SQLStatement

                'Reset Values - Start
                RowLineLimit = 1
                SQLStatement = String.Empty
                'Reset Values - Stop

            End If
            'if Row Counter less than Line Limit - Stop

            'If Sql Statement Array Not blank - Start
            If Not FormHelp.IsBlank(SQLStatementArr) Then

                'if Insert Statement Array Successful - Start
                If _DataBase.ExecuteSQL(SQLStatementArr) Then

                    'Reset Values - Start
                    RowIndex = 0
                    ReDim SQLStatementArr(0)
                    'Reset Values - Stop

                Else

                    'Delete Successful Insert Statements
                    Call _DataBase.ExecuteSQL(DeleteStatement)

                    'Block File
                    Call _Common.UpdateFileStatus(InputFileId, PPS.FileType.Blocked)

                End If
                'if Insert Statement Array Successful - Stop

            End If
            'If Sql Statement Array Not blank - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            'Return Exception as CatchMessage
            CatchMessage = ex.Message

        End Try

    End Sub

#End Region

#Region "Multiple Header Settings "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Multiple Header Settings
    'Created        : 17/03/2008
    Private Sub MultipleHeaderSettings(ByRef HeaderFileDetails As DataTable, _
        ByRef BodyFileDetails As DataTable)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim RowCounter As Integer = 0
        'Variable Declarations - Stop

        Try

            'loop thro the Header Details - Start
            For Each _DataRow In HeaderFileDetails.Rows

                'Add Counter as Match Id
                _DataRow(_Helper.MatchIdColumn) = RowCounter + 1

                'Add Counter as Match Id
                BodyFileDetails.Rows(RowCounter)(_Helper.MatchIdColumn) = RowCounter + 1

                'Increment Counter
                RowCounter = RowCounter + 1

            Next
            'loop thro the Header Details - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "Duplicate Content Checking "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Duplicate Content Checking
    'Created        : 14/04/2010
    Private Function DuplicateContentCheck(ByVal FileTypeId As Short, ByVal InputFileName As String,
        ByRef FileErrors As DataTable, ByVal OrganizationId As Integer,
        ByVal OrganizationCode As String, ByVal FileTypeErrorFolder As String) As Boolean

        'Variable Declaration - start
        Dim Index As Short = 1
        Dim HeaderLine As String = Nothing, FooterLineNo As Integer = 0, Count As Short = 0
        Dim FooterLine As String = Nothing, SqlStatement As String = Nothing, FileContents As String() = Nothing
        'variable declaration -stop
        Try

            'Get File Contents
            FileContents = File.ReadAllLines(InputFileName)

            'Get the Footer Line No
            FooterLineNo = FileContents.Length - 1

            'Get Header Line
            HeaderLine = FileContents(0)

            'Get Footer Contents - Start
            For Index = 1 To 10

                'Get the Footer Line No
                FooterLineNo = FileContents.Length - Index

                'Get Footer Contents
                FooterLine = FileContents(FooterLineNo)

                'if footer line available - Start
                If Not FormHelp.IsBlank(FooterLine) Then
                    Exit For
                End If
                'if footer line available - Stop

            Next
            'Get Footer Contents - Stop

            'Build SqlStatement - Start
            SqlStatement = Helper.SqlContentValidate & clsGeneric.AddQuotes(HeaderLine)
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(FooterLine)
            SqlStatement &= clsGeneric.AddComma() & FileTypeId
            'Build SqlStatement - Stop

            'if Duplicate Content Available - Start
            If clsGeneric.NullToShort(_DataBase.GetValue(SqlStatement)) > 0 Then

                'Update Error Log - Start
                Call _Common.UpdateErrorTable(FileErrors, OrganizationId, InputFileName,
                    String.Empty, String.Empty, String.Empty, Helper._ErrorType.Duplicate_Content.ToString(), 0)
                'Update Error Log - Stop

                'Log File Errors - Start
                Call _Common.LogFileErrors(OrganizationId, _CustomerFileName, FileErrors,
                    FileTypeErrorFolder, FileTypeId, OrganizationCode)
                'Log File Errors - Stop

                Return True

            End If
            'if Duplicate Content Available - Stop

            Return False

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return False

        End Try

    End Function

#End Region

#Region "Duplicate Content Checking - LHDN "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Duplicate Content checking - LHDN
    'Created        : 18/05/2010
    Private Function DuplicateContentCheck_LHDN(ByRef FileErrors As DataTable, ByVal FileTypeId As Short,
        ByVal OrganizationId As Integer, ByVal OrganizationCode As String, ByVal InputFileName As String,
        ByVal FileTypeErrorFolder As String, ByVal PaymentDate As String, ByVal EmployerNo As String,
        ByVal TotalAmount_PCB As Decimal, ByVal TotalTrans_PCB As Long, ByVal TotalAmount_CP38 As Decimal,
        ByVal TotalTrans_CP38 As Long) As Boolean

        'variable declaration
        Dim SqlStatement As String = Nothing

        Try

            'Build SqlStatement - Start
            SqlStatement = _Helper.LHDNContentValidate & clsGeneric.AddQuotes(PaymentDate)
            SqlStatement &= clsGeneric.AddComma() & FileTypeId
            SqlStatement &= clsGeneric.AddComma() & TotalAmount_PCB
            SqlStatement &= clsGeneric.AddComma() & TotalTrans_PCB
            SqlStatement &= clsGeneric.AddComma() & TotalAmount_CP38
            SqlStatement &= clsGeneric.AddComma() & TotalTrans_CP38
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(EmployerNo)
            'Build SqlStatement - Stop

            'if Duplicate Content Available - Start
            If clsGeneric.NullToShort(_DataBase.GetValue(SqlStatement)) > 0 Then

                'Update Error Log - Start
                Call _Common.UpdateErrorTable(FileErrors, OrganizationId, InputFileName,
                    String.Empty, String.Empty, String.Empty, Helper._ErrorType.Duplicate_Content.ToString(), 0)
                'Update Error Log - Stop

                'Log File Errors - Start
                Call _Common.LogFileErrors(OrganizationId, _CustomerFileName, FileErrors,
                    FileTypeErrorFolder, FileTypeId, OrganizationCode)
                'Log File Errors - Stop

                Return True

            End If
            'if Duplicate Content Available - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return True

        End Try

    End Function

#End Region

#Region "Reset Global Variables "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Reset Global Variables
    'Created        : 14/04/2010
    Private Sub ResetGlobalVariables()

        'Reset Values - Start                        
        _HashTotal_LHDN = 0
        _TotalTrans_PCB = 0
        _TotalTrans_CP38 = 0
        _HashTotal = 0
        _TotalAmount = 0
        OrgCode = Nothing
        _TotalAmount_PCB = 0
        _TotalAmount_CP38 = 0
        _PaymentDate = Nothing
        _TotalTransactions = 0
        'Reset Values - Stop

    End Sub

#End Region

#Region "Set Duplicate Content Check Fields - LHDN "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Set Duplicate Content Check Fields
    'Created        : 14/04/2010
    Private Sub SetDuplicateContentCheckField(ByVal FieldValue As String, ByVal PredefinedOptions As Short)

        Select Case PredefinedOptions

            Case PPS.PredefinedOptions.Employer_LHDN_No_LR
                EmployerNo_LHDN = FieldValue
            Case PPS.PredefinedOptions.Contribution_Month_YYYYMM
                PaymentDate_LHDN = FieldValue
            Case PPS.PredefinedOptions.CP38_Total_Amount_CT
                TotalAmount_CP38 = FieldValue
            Case PPS.PredefinedOptions.CP38_Total_Count_CO
                TotalTrans_CP38 = FieldValue
            Case PPS.PredefinedOptions.PCB_Total_Amount_PT
                TotalAmount_PCB = FieldValue
            Case PPS.PredefinedOptions.PCB_Total_Count_PR
                TotalTrans_PCB = FieldValue

        End Select

    End Sub

#End Region

#Region "FileType Process Check "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Set Duplicate Content Check Fields
    'Created        : 14/04/2010
    Private Function FileTypeProcessCheck(ByVal FileTypeProcess As PPS.FileTypeProcess,
        ByRef FileErrors As DataTable, ByVal FileTypeId As Short, ByVal OrganizationId As Integer,
        ByVal FileContents As DataSet, ByVal FileExtension As String, ByVal InputFileId As Integer,
        ByVal FileTypeErrorFolder As String) As Boolean

        Try

            'Check FileType Process Type - Start
            Select Case FileTypeProcess

                Case PPS.FileTypeProcess.Instruction_DD

                    'Mandate Validations - Start
                    Call _Mandate.CheckMandateDetails(FileTypeId, OrganizationId,
                        _CustomerFileName, _PaymentDate, FileContents, InputFileId, FileErrors)
                    'Mandate Validations - Stop

                    'if file has errors - Start
                    If FileErrors.Rows.Count > 0 Then

                        'Log File Errors - Start
                        Call _Common.LogFileErrors(OrganizationId, _CustomerFileName, _
                            FileErrors, FileTypeErrorFolder, FileTypeId, OrgCode)
                        'Log File Errors - Stop

                        Return False

                    End If
                    'if file has errors - Stop

                    Return True

                Case PPS.FileTypeProcess.Exception,
                    PPS.FileTypeProcess.Acknowledgement

                    'if file extension matches - Start
                    If Path.GetExtension(_CustomerFileName).ToUpper() = FileExtension.ToUpper() Then

                        'Acknowledgement Notification - Start
                        Call _Acknowledge.Notification(FileTypeId, _CustomerFileName, _
                          FileContents.Tables(Helper.Header), OrganizationId)
                        'Acknowledgement Notification - Stop

                        'if file exists - Start
                        If File.Exists(_CustomerFileName) Then

                            'Rename File With Date Stamp - Start
                            Call _Helper.MoveFiles(_CustomerFileName, _CustomerFileName, _
                                True, _Helper.ReadFileExtn)
                            'Rename File With Date Stamp - Stop

                        End If
                        'if file exists - Stop

                    End If
                    'if file extension matches - Stop

                    Return True

            End Select
            'Check FileType Process Type - Stop

            Return True

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return False

        End Try

    End Function

#End Region

End Class

