Imports System.IO
Imports System.Data.SqlClient
Imports System.Reflection.MethodBase
Imports System.Configuration.ConfigurationManager
Imports MaxMiddleware
Imports MaxGeneric
Imports MaxGateway

Public Class Helper

#Region "  Global declarations "

    Private GatewayHelper As New MaxGateway.Helper()
    Private GatewayCommon As New MaxGateway.Common()
#End Region

#Region "Constants "

    Public Const gc_BR As String = "<BR />"
#End Region

#Region "Enumerators "

    Public Enum _ErrorType
        Invalid_Data
        Application
        Validation
        EmailSending
        EmailStatus
    End Enum

    Public Enum FileNames
        Mandate
        DirectDebit
        AutopaySNA
    End Enum

    Public Enum MailType

        FileExist = 1
        FileNotExist = 2

    End Enum

    Public Enum EmailMailType

        Outward = 1
        Response = 2
        ReportExist = 3
        ReportNotExist = 4

    End Enum



#End Region

#Region "SQL Connection String "

    Private ReadOnly Property ConnectionString()
        Get
            Return "SERVER=" & MaxGeneric.clsGeneric.Cryption(AppSettings("SERVER")) & ";DATABASE=" & _
                    MaxGeneric.clsGeneric.Cryption(AppSettings("DATABASE")) & ";UID=" & _
                       MaxGeneric.clsGeneric.Cryption(AppSettings("USERNAME")) & ";PWD=" & _
                            MaxGeneric.clsGeneric.Cryption(AppSettings("PASSWORD"))
        End Get
    End Property

#End Region

#Region "Sql properties "

    Public ReadOnly Property SqlGetFileDetails() As String
        Get
            Return " EXEC MPG_Get_EmailTrigger_Files "
        End Get
    End Property

    Public ReadOnly Property SqlGetFileTypeReportFolder() As String
        Get
            Return " EXEC MPG_Get_FileTypeReportFolder "
        End Get
    End Property

    Public ReadOnly Property SqlGetReportFiles() As String
        Get
            Return " EXEC MPG_GetReport_DownLoad_Files "
        End Get
    End Property


    Public ReadOnly Property SqlGetFileTypeDetails() As String
        Get
            Return " EXEC MPG_GetFileTypeFolder "
        End Get
    End Property

    Public ReadOnly Property SqlGetOrgMails() As String
        Get
            Return " EXEC CIMBGW_Get_OrgMails "
        End Get
    End Property

    Public ReadOnly Property SqlGetCommon() As String
        Get
            Return " EXEC CIMBGW_Get_Common "
        End Get
    End Property
    Public ReadOnly Property GetSummaryDetails() As String
        Get
            Return " EXEC MPG_Get_MailDetails "
        End Get
    End Property

    Public ReadOnly Property GetFileContentsSql() As String
        Get
            Return "EXEC CIMBGW_Get_File_Contents "
        End Get
    End Property

    Public ReadOnly Property GetFileSettingsSql() As String
        Get
            Return "EXEC CIMBGW_Get_File_Settings "
        End Get
    End Property

    Public ReadOnly Property GetEmailStatusSql() As String
        Get
            Return "EXEC MPG_EmailTriggerStatus "
        End Get
    End Property

#End Region

#Region "Organization Table Cols "

    Public ReadOnly Property OrgEmailCol() As String
        Get
            Return "Email"
        End Get
    End Property

    Public ReadOnly Property OrgNameCol() As String
        Get
            Return "Org_Name"
        End Get
    End Property

    Public ReadOnly Property BankUserEmailCol() As String
        Get
            Return "Back_User_Email"
        End Get
    End Property
#End Region

#Region "Column Properties "

    Public ReadOnly Property ColFileType() As String
        Get
            Return "FileType"
        End Get
    End Property

    Public ReadOnly Property ColFileType_Id() As String
        Get
            Return "FileType_Id"
        End Get
    End Property

    Public ReadOnly Property ColEmailType() As String
        Get
            Return "Triggering_Days"
        End Get
    End Property
    Public ReadOnly Property ColFileTypeName() As String
        Get
            Return "FileType Name"
        End Get
    End Property

    Public ReadOnly Property ColFileId() As String
        Get
            Return "FileId"
        End Get
    End Property

    Public ReadOnly Property ColInput_FileType_Id() As String
        Get
            Return "InputFileType_Id"
        End Get
    End Property
    Public ReadOnly Property ColOrgId() As String
        Get
            Return "Org_Id"
        End Get
    End Property

    Public ReadOnly Property ColFileName() As String
        Get
            Return "FileName"
        End Get
    End Property

    Public ReadOnly Property ColFileTypeFolder() As String
        Get
            Return "FileTypeFolder"
        End Get
    End Property

    Public ReadOnly Property ColUploadDate() As String
        Get
            Return "UploadDate"
        End Get
    End Property

    Public ReadOnly Property ColReportDownloadFolder() As String
        Get
            Return "ReportDownLoadFolder"
        End Get
    End Property


    Public ReadOnly Property ColFileTypeReportFolder() As String
        Get
            Return "FileTypeReportFolder"
        End Get
    End Property

    Public ReadOnly Property ColOrgStart() As String
        Get
            Return "OrgStart"
        End Get
    End Property

    Public ReadOnly Property ColOrgEnd() As String
        Get
            Return "OrgEnd"
        End Get
    End Property

    Public ReadOnly Property ColFileExtn() As String
        Get
            Return "FileExt"
        End Get
    End Property

    Public ReadOnly Property ColFileMovingMail() As String
        Get
            Return "File_moving_mail"
        End Get
    End Property
    Public ReadOnly Property ColFileNotFound() As String
        Get
            Return "File_NotFoundEmail"
        End Get
    End Property

    Public ReadOnly Property ColMailTriggerDays() As String
        Get
            Return "Email_Triggerdays"
        End Get
    End Property

#End Region

#Region "SQL Connection "

    Public Function SQLConnection() As SqlConnection

        Try

            Dim _SqlConnection = New SqlConnection(ConnectionString)
            Return _SqlConnection

        Catch ex As Exception

            'log error

            Return Nothing

        End Try

    End Function

#End Region

#Region "SQL Transaction "

    Public Function SQLTransaction() As SqlTransaction

        Try

            Dim _SqlTransaction As SqlTransaction = Nothing
            Return _SqlTransaction

        Catch ex As Exception

            'log error

            Return Nothing

        End Try

    End Function

#End Region

#Region "Folder Settings "

    Public ReadOnly Property GetAppLogPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("AppLog_Path"))
        End Get
    End Property

    Public ReadOnly Property GetErrorLogPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("ErrorLog_Path"))
        End Get
    End Property

    Public ReadOnly Property GetEmailLogPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("EmailLog_Path"))
        End Get
    End Property

    Public ReadOnly Property GetStatusUpdateLogPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("Status_UpdateLog_Path"))
        End Get
    End Property

    Public ReadOnly Property LogExtension() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("Log_Extn"))
        End Get
    End Property


#End Region

#Region "Email Properties "

    Public ReadOnly Property MailServer() As String
        Get
            Return MaxGeneric.clsGeneric.Cryption(AppSettings("MAIL_SERVER"))
        End Get
    End Property

    Public ReadOnly Property MailTo() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("MAIL_TO"))
        End Get
    End Property

    Public ReadOnly Property MailFrom() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("MAIL_FROM"))
        End Get
    End Property
    Public ReadOnly Property MailCC() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("MAIL_CC"))
        End Get
    End Property

    Public ReadOnly Property MailBCC() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("MAIL_BCC"))
        End Get
    End Property

    Public ReadOnly Property MailPassword() As String
        Get
            Return MaxGeneric.clsGeneric.Cryption(AppSettings("MAIL_PASSWORD"))
        End Get
    End Property

    Public ReadOnly Property MailFormat() As Short
        Get
            Return MaxGeneric.clsGeneric.NullToShort(AppSettings("MAIL_FORMAT"))
        End Get
    End Property

    Public ReadOnly Property MailPriority() As Short
        Get
            Return MaxGeneric.clsGeneric.NullToShort(AppSettings("MAIL_PRIORITY"))
        End Get
    End Property

    Public ReadOnly Property TotalMailFields() As Short
        Get
            Return MaxGeneric.clsGeneric.NullToShort(AppSettings("NoOfMailFields"))
        End Get
    End Property

    Public ReadOnly Property TotalMandateMailFields() As Short
        Get
            Return MaxGeneric.clsGeneric.NullToShort(AppSettings("NoOfMandateMailFields"))
        End Get
    End Property

#End Region

#Region "Build Mail Subject "

    Public Function GetMailSubject(ByVal FileType As Short, ByVal FileName As String) As String

        Return FileName & clsGeneric.NullToString((AppSettings("ErrorSub"))) & Date.Now()

    End Function

#End Region

#Region "Build Report Mail Subject "

    Public Function GetReportMailSubject(ByVal FileName As String, ByVal EMailType As Short) As String

        Try

            If EMailType = MailType.FileExist Then
                Return "Gateway " & FileName & AppSettings("RptDownLoadSub") & Date.Now()
            End If

            If EMailType = MailType.FileNotExist Then
                Return "Gateway " & FileName & AppSettings("RptNotExistSub") & Date.Now()
            End If


        Catch ex As Exception

        End Try

        Return String.Empty

    End Function

#End Region

#Region "Build Mail Message "

    Public Function GetMailMessage(ByVal OrgId As Integer, ByVal FileId As Integer, _
                 ByVal FileType As Short, ByVal FileTypeName As String,
                    ByVal InputFileTypeId As Short, ByVal OrgName As String) As String

        'Variable declaration-start
        Dim sMailBody As String = Nothing, SummaryDetails As DataTable = Nothing
        Dim BodyString As String = Nothing, InstructionFileType As Short = 0
        'Variable declaration-stop
        Try

            'Get the Instruction FileType - Start
            InstructionFileType = PPS.SQLScalarValue(SQLConnection, SQLTransaction, String.Empty, _
                           SqlGetCommon & MaxGateway.Helper._GetCommon.InstructionFileType.ToString() _
                                & "," & InputFileTypeId)
            'Get the Instruction FileType - Stop

            'Get Email body Details -start
            SummaryDetails = GatewayCommon.GetData(GetSummaryDetails & FileId & "," & InstructionFileType)
            'Get Email body Details -stop

            BodyString = BuildMailBody(SummaryDetails, OrgName, FileId, InputFileTypeId, InstructionFileType)

            If FileType = PPS.FileType.Outward Then
                sMailBody &= FileTypeName & clsGeneric.NullToString((AppSettings("OutMailBody"))) _
                        & Environment.NewLine & Environment.NewLine
            End If

            If FileType = PPS.FileType.Response Then
                sMailBody &= "No " & FileTypeName & clsGeneric.NullToString((AppSettings("ResponseMailBody"))) _
                                        & Environment.NewLine & Environment.NewLine
            End If

            sMailBody &= AppSettings("OrgIdLabel") & " " & OrgId & Environment.NewLine
            sMailBody &= BodyString & Environment.NewLine


        Catch ex As Exception

        End Try

        Return sMailBody


    End Function

#End Region

#Region "Build Report Mail Message "

    Public Function GetReportMailMessage(ByVal InputFileTypeName As String, ByVal EmailType As Short) As String

        'Variable declaration -start
        Dim sMailBody As String = Nothing
        'Variable declaration -stop

        Try

            If EmailType = MailType.FileExist Then
                sMailBody = InputFileTypeName & AppSettings("RptDownLoadBody") & Environment.NewLine & Environment.NewLine
            End If

            If EmailType = MailType.FileNotExist Then
                sMailBody = InputFileTypeName & AppSettings("RptNotExistBody") & Environment.NewLine & Environment.NewLine
            End If

        Catch ex As Exception

        End Try

        Return sMailBody

    End Function

#End Region

#Region "Error Log "

    Public Sub ErrorLog(ByVal OrganizationId As Integer, ByVal CatchSource As String, _
        ByVal CatchMessage As String, ByVal ErrorType As Short)

        Dim _Helper As New Helper, LogFolderPath As String = Nothing

        Try

            'Build Error Message - Start
            Dim ErrorMessage As String = "Source: " & CatchSource
            ErrorMessage &= " Desc: " & CatchMessage
            ErrorMessage &= " Organization: " & OrganizationId
            ErrorMessage &= " Reference: "
            ErrorMessage &= " Logged: " & DateTime.Now()
            'Build Error Message - Stop

            'Build the Folder based on Error Type - Start
            If ErrorType = _ErrorType.Application Then
                LogFolderPath = GetAppLogPath()
            Else
                LogFolderPath = GetErrorLogPath()
            End If
            'Build the Folder based on Error Type - Stop

            Call _Helper.CreateLog(OrganizationId, True, ErrorMessage, ErrorType, LogFolderPath)

        Catch Ex As Exception
            ErrorLog(0, GetCurrentMethod().ToString(), Ex.Message, _ErrorType.Application)
        Finally
            'Force Garbage Collector
            GC.Collect(0)
        End Try

    End Sub

#End Region

#Region "Create Log File "

    Public Sub CreateLog(ByVal OrganizationId As String, ByVal AppendFile As Boolean, _
                ByVal LogDetails As String, ByVal ErrorType As Short, ByVal LogFolderPath As String)

        'Variables declaration 
        Dim LogFilePath As String = Nothing, LogFileName As String = Nothing

        Try

            'Build Log File Name - Start
            LogFileName = [Enum].GetName(GetType(_ErrorType), ErrorType) & _
                            MaxGeneric.clsGeneric.AddUnderScore _
                                & Today.Day & Today.Month & Today.Year & LogExtension
            'Build Log File Name - Stop

            'If the Log Folder not Exists - Start
            If Not Directory.Exists(LogFolderPath) Then
                Directory.CreateDirectory(LogFolderPath)
            End If
            'If the Log Folder not Exists - Stop

            'Build the Log File Path
            LogFilePath = LogFolderPath & LogFileName

            'If have Log details - Start
            If Not MaxMiddleware.Helper.IsBlank(LogDetails) Then
                'create log file
                Call MaxGeneric.clsGeneric.CreateFile(LogFilePath, AppendFile, LogDetails)
            End If
            'If have Log details - Stop

        Catch Ex As Exception
            ErrorLog(0, GetCurrentMethod().ToString(), Ex.Message, _ErrorType.Application)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region " Report Folder Paths "

    Public ReadOnly Property HostMNDReportPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("HostMNDReport"))
        End Get
    End Property
    Public ReadOnly Property HostDDReportPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("HostDDReport"))
        End Get
    End Property
    Public ReadOnly Property HostAPSReportPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("HostAPSReport"))
        End Get
    End Property
    Public ReadOnly Property CustMNDReportPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("CustMNDReport"))
        End Get
    End Property
    Public ReadOnly Property CustDDReportPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("CustDDReport"))
        End Get
    End Property
    Public ReadOnly Property CustAPSReportPath() As String
        Get
            Return MaxGeneric.clsGeneric.NullToString(AppSettings("CustAPSReport"))
        End Get
    End Property

#End Region

#Region "Get Emails for Organization "

    Public Sub GetOrgEmailIds(ByVal Organization As Integer, _
        ByRef OrgMailIds As String, ByRef BackUserMailIds As String, _
        ByRef OrgName As String)

        'Declrae Instances
        Dim OrgMails As New DataSet
        Dim _DataRow As Data.DataRow = Nothing

        Try

            'Get the Mails in to Dataset
            OrgMails = PPS.GetDataSet(SqlGetOrgMails & Organization, _
                    SQLConnection, SQLTransaction)

            'Check If any Organization mailIds are there
            If OrgMails.Tables(0).Rows.Count > 0 Then

                'get organization Name
                OrgName = clsGeneric.NullToString(OrgMails.Tables(0).Rows(0)(OrgNameCol))

                'Loop throu the Organization Emails table -Start
                For Each _DataRow In OrgMails.Tables(0).Rows
                    If OrgMailIds = Nothing Then
                        OrgMailIds = _DataRow(OrgEmailCol)
                    Else
                        OrgMailIds &= "," & _DataRow(OrgEmailCol)
                    End If
                Next
                'Loop throu the Organization Emails table -Stop

                'Check If any BackUser mailIds are there
                If OrgMails.Tables(1).Rows.Count > 0 Then

                    'Loop throu the BackUser Emails table -Start
                    For Each _DataRow In OrgMails.Tables(1).Rows
                        If BackUserMailIds = Nothing Then
                            BackUserMailIds = _DataRow(BankUserEmailCol)
                        Else
                            BackUserMailIds &= "," & _DataRow(BankUserEmailCol)
                        End If
                    Next
                    'Loop throu the BackUser Emails table -Stop
                End If


            End If

        Catch ex As Exception

            'log error
            ErrorLog(0, GetCurrentMethod.ToString(), ex.Message, _ErrorType.Application)

        Finally

            'Force Garbage Collecter
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region " Build Mail Body "

    Public Function BuildMailBody(ByVal SummaryDetails As DataTable, ByVal Organization As String, _
                                        ByVal FileId As Integer, ByVal InputFileTypeId As Short, _
                                            ByVal InstructionFileType As Short) As String

        'variable declaration-start
        Dim BodyString As String = Nothing, RowIndex As Integer = 0
        Dim _DataColumn As DataColumn = Nothing, ColName As String = Nothing
        Dim OptionValue As Integer = 0, PredefinedValue As String = Nothing
        Dim FieldCount As Short = 1, SummaryLabel As String = Nothing
        Dim SummaryValue As String = Nothing, FieldName As String = Nothing
        Dim SummaryContent As String = Nothing, Count As Short = 0
        Dim NoOfMailFields As Short = 0, OrganizationCode As String = Nothing
        'variable declaration-stop

        'Instances declaration-start
        Dim InputFileContents As DataSet = Nothing, InputFileSettings As DataTable = Nothing
        'Instances declaration-stop

        Try

            'get Input File Contents - Start
            InputFileContents = PPS.GetDataSet(GetFileContentsSql & InputFileTypeId & "," & FileId, _
                                            SQLConnection, SQLTransaction)
            'get Input File Contents - Stop

            Call AddTableNames(InputFileContents)

            'Get Input File Settings - Start
            InputFileSettings = PPS.GetData(GetFileSettingsSql & PPS.FileType.Inward.ToString() & "," _
                & InputFileTypeId & "," & 0, SQLConnection, SQLTransaction)
            'Get Input File Settings - Stop


            'Get the Content of the Field
            Call GatewayCommon.GetFieldContent(InputFileSettings, InputFileTypeId, PPS.PredefinedOptions.Bank_Org_Code, _
                    InputFileContents, OrganizationCode)

            If FormHelp.IsBlank(OrganizationCode) Then
                'Get the Content of the Field
                Call GatewayCommon.GetFieldContent(InputFileSettings, InputFileTypeId, PPS.PredefinedOptions.Validate_BankOrgCode_VB, _
                        InputFileContents, OrganizationCode)
            End If

            'Loop thro Each row in Summary table - Start
            For RowIndex = 0 To SummaryDetails.Rows.Count - 1

                'Loop thro Each Column in Summary table rows - Start
                For Each _DataColumn In SummaryDetails.Columns

                    'Get Column Name
                    ColName = _DataColumn.ColumnName
                    'Get Option Value for the column
                    OptionValue = GatewayHelper.GetPredefinedField(ColName)

                    'Get the values of specific Options - Start
                    If OptionValue > 0 Then

                        Call GatewayCommon.GetFieldContent(InputFileSettings, InputFileTypeId, OptionValue, _
                                InputFileContents, PredefinedValue)

                        'Modify the Values according to Option value - Start
                        Select Case OptionValue

                            Case PPS.PredefinedOptions.Organization_Name
                                PredefinedValue = clsGeneric.NullToString(Organization)

                            Case PPS.PredefinedOptions.Validate_BankOrgCode_VB
                                PredefinedValue = clsGeneric.NullToString(OrganizationCode)

                        End Select
                        'Modify the Values according to Option value - Stop

                        'Assign Value to the Specific column
                        SummaryDetails.Rows(RowIndex)(ColName) = PredefinedValue
                    End If
                    'Get the values of specific Options - Stop

                Next
                'Loop thro Each Column in Summary table rows - Stop
            Next
            'Loop thro Each row in Summary table - Stop

            Select Case InstructionFileType

                Case PPS.InstructionFileType.Payment, PPS.InstructionFileType.Collection
                    'Set the Count
                    Count = 1
                    'Set the No of Fields
                    NoOfMailFields = TotalMailFields

                Case PPS.InstructionFileType.Mandate

                    'Set the Count
                    Count = 8
                    'Set the No of Fields
                    NoOfMailFields = TotalMandateMailFields

            End Select
            'If InstructionFileType=pps.InstructionFileType.

            'Set File details Summary Values - Start
            For FieldCount = Count To NoOfMailFields
                SummaryLabel = GatewayHelper.GetBodyField(FieldCount, FieldName)
                If SummaryDetails.Rows.Count > 0 Then
                    SummaryValue = clsGeneric.NullToString(SummaryDetails.Rows(0)(FieldName))
                End If

                If Not SummaryValue = "" Then
                    SummaryContent &= String.Format(SummaryLabel, SummaryValue, " ") & Environment.NewLine
                End If

            Next
            'Set File details Summary Values - Stop

        Catch ex As Exception

        End Try

        Return SummaryContent

    End Function

#End Region

#Region " Add Names to Dataset tables "

    Public Sub AddTableNames(ByVal FileContents As DataSet)

        'Add Table Names - Start
        If FileContents.Tables.Count = 4 Then
            FileContents.Tables(0).TableName = PPS.ContentType.Header.ToString()
            FileContents.Tables(1).TableName = PPS.ContentType.Body.ToString()
            FileContents.Tables(2).TableName = PPS.ContentType.Body_Trailer.ToString()
            FileContents.Tables(3).TableName = PPS.ContentType.Footer.ToString()
        Else
            FileContents.Tables(0).TableName = PPS.ContentType.Header.ToString()
            FileContents.Tables(1).TableName = PPS.ContentType.Body.ToString()
            FileContents.Tables(2).TableName = PPS.ContentType.Footer.ToString()
        End If
        'Add Table Names - Stop
    End Sub

#End Region

End Class
