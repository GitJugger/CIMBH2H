#Region "NameSpaces "

Imports System.IO
Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection
Imports System.Configuration

#End Region

Public Class Helper

#Region "Constants "

    Public Const Zero As String = "0"
    Public Const Body As String = "Body"
    Public Const OldIc As String = "OldIc"
    Public Const NewIc As String = "NewIc"
    Public Const Unlimited As String = "UN"
    Public Const Inward As String = "Inward"
    Public Const Header As String = "Header"
    Public Const Footer As String = "Footer"
    Public Const Numeric As String = "Numeric"
    Public Const Outward As String = "Outward"
    Public Const Business As String = "Business"
    Public Const PoliceArmy As String = "Police_Army"
    Public Const BodyTrailer As String = "Body_Trailer"

#End Region

#Region "Global Declarations "

    'Create Instance of Generic Class
    Private _Generic As New Generic

#End Region

#Region "File Table/Column Properties "

    Public ReadOnly Property ColFileTypeId() As String
        Get
            Return "FileType_Id"
        End Get
    End Property

    Public ReadOnly Property OutFileType() As String
        Get
            Return "Output_FileType_Id"
        End Get
    End Property
    Public ReadOnly Property InFileType() As String
        Get
            Return "Input_FileType_Id"
        End Get
    End Property

    Public ReadOnly Property ColFileTypeName() As String
        Get
            Return "FileType_Name"
        End Get
    End Property

    Public ReadOnly Property ColFileTypeProcess() As String
        Get
            Return "FileType_Process"
        End Get
    End Property
    Public ReadOnly Property FileNameFormat() As String
        Get
            Return "FileType_OutName"
        End Get
    End Property

    Public ReadOnly Property ColFileTypeFormat() As String
        Get
            Return "FileType_Format"
        End Get
    End Property

    Public ReadOnly Property ColFileTypeDelimiter() As String
        Get
            Return "FileType_Delimiter"
        End Get
    End Property

    Public ReadOnly Property ColFileTypeFolder() As String
        Get
            Return "FileType_Folder"
        End Get
    End Property
    Public ReadOnly Property ColFileTypeErrFolder() As String
        Get
            Return "Error_Folder"
        End Get
    End Property
    Public ReadOnly Property ColFileTypeArcFolder() As String
        Get
            Return "Archive_Folder"
        End Get
    End Property
    Public ReadOnly Property ColFileTypeStatus() As String
        Get
            Return "FileType_Status"
        End Get
    End Property

    Public ReadOnly Property ColFileTypeTable() As String
        Get
            Return "FileType_Table"
        End Get
    End Property

    Public ReadOnly Property ColContentCheck() As String
        Get
            Return "Content_Check"
        End Get
    End Property
    Public ReadOnly Property ColRecordLengthCheck() As String
        Get
            Return "FileType_LengthCheck"
        End Get
    End Property
    Public ReadOnly Property ColFileTypeInstruction() As String
        Get
            Return "FileType_Instruction"
        End Get
    End Property

    Public ReadOnly Property ColHeaderLines() As String
        Get
            Return "FileType_Header"
        End Get
    End Property

    Public ReadOnly Property ColFooterLines() As String
        Get
            Return "FileType_Footer"
        End Get
    End Property

    Public ReadOnly Property ColFileExtension() As String
        Get
            Return "FileType_Extn"
        End Get
    End Property
    Public ReadOnly Property TrailerDisplay() As String
        Get
            Return "FileType_Trailer_Display"
        End Get
    End Property

    Public ReadOnly Property OrganizationId() As String
        Get
            Return "Org_Id"
        End Get
    End Property
    Public ReadOnly Property ColOrgStartPos() As String
        Get
            Return "Org_Start"
        End Get
    End Property
    Public ReadOnly Property ColOrgEndPos() As String
        Get
            Return "Org_End"
        End Get
    End Property
    Public ReadOnly Property ColBodyTrailerStart() As String
        Get
            Return "Trailer_Start"
        End Get
    End Property
    Public ReadOnly Property ColBodyTrailerEnd() As String
        Get
            Return "Trailer_End"
        End Get
    End Property
    Public ReadOnly Property ColBodyTrailerIdentifier() As String
        Get
            Return "Trailer_Value"
        End Get
    End Property
    Public ReadOnly Property ColExternalValidatation() As String
        Get
            Return "External_Validation"
        End Get
    End Property
    Public ReadOnly Property ColEncryptionType() As String
        Get
            Return "Encryption_Type"
        End Get
    End Property
    Public ReadOnly Property ColFileTypeContains() As String
        Get
            Return "FileType_Contains"
        End Get
    End Property
    Public ReadOnly Property ColFileTypeBodyLines() As String
        Get
            Return "FileType_BodyLines"
        End Get
    End Property

    Public ReadOnly Property PaymentDate() As String
        Get
            Return "File_Payment_Date"
        End Get
    End Property

    Public ReadOnly Property CreateOnPaymentDate() As String
        Get
            Return "Check_PaymentDate"
        End Get
    End Property

    Public ReadOnly Property NewLineType() As String
        Get
            Return "LineEnd_Type"
        End Get
    End Property

    Public ReadOnly Property FileDetailsTable() As String
        Get
            Return "dbo.mFile_Details"
        End Get
    End Property
    Public ReadOnly Property AcknowledgeCode() As String
        Get
            Return "Acknowledge_Code"
        End Get
    End Property
    Public ReadOnly Property AcknowledgeSend() As String
        Get
            Return "Acknowledge_Send"
        End Get
    End Property
    Public ReadOnly Property AcknowledgeSuccess() As String
        Get
            Return "Acknowledge_Success"
        End Get
    End Property
    Public ReadOnly Property AcknowledgeId() As String
        Get
            Return "Acknowledge_Id"
        End Get
    End Property
    Public ReadOnly Property AcknowledgeDesc() As String
        Get
            Return "Acknowledge_Desc"
        End Get
    End Property

    Public ReadOnly Property ParentInputFileType() As String
        Get
            Return "Parent_FileType_Id"
        End Get
    End Property
    Public ReadOnly Property GetInputFileTypeTable(ByVal InputFileType As Short, _
        ByVal ContentType As Short) As String
        Get
            Return AddSquareBracket(InputFileType & "_" & _
                [Enum].GetName(GetType(PPS.ContentType), ContentType))
        End Get
    End Property

    'By Bhanu on 02-12-09 - Start
    Public ReadOnly Property ColFileAmount() As String
        Get
            Return "File_Payment_Date"
        End Get
    End Property
    Public ReadOnly Property ColFileRejectedTrans() As String
        Get
            Return "File_Reject_Trans"
        End Get
    End Property
    Public ReadOnly Property ColFileRejectedAmount() As String
        Get
            Return "File_Reject_Amount"
        End Get
    End Property

    Public ReadOnly Property ColFileSuccessfulTrans() As String
        Get
            Return "Success_Trans"
        End Get
    End Property

    Public ReadOnly Property ColFileSuccessfulAmt() As String
        Get
            Return "Success_Amt"
        End Get
    End Property
    'By Bhanu on 02-12-09 - Stop

#End Region

#Region "Mandate Column Properties "

    Public ReadOnly Property MandateReferenceNo() As String
        Get
            Return "Reference_No"
        End Get
    End Property

    Public ReadOnly Property MandateAccountNo() As String
        Get
            Return "Account_No"
        End Get
    End Property
    Public ReadOnly Property ColMandateLimitAmount() As String
        Get
            Return "Limit_Amount"
        End Get
    End Property

    Public ReadOnly Property ColMandateFrequency() As String
        Get
            Return "Frequency"
        End Get
    End Property
    Public ReadOnly Property MandateFrequencyLimit() As String
        Get
            Return "Frequency_Limit"
        End Get
    End Property
    Public ReadOnly Property MandateCustomerName() As String
        Get
            Return "Customer_Name"
        End Get
    End Property

    Public ReadOnly Property MandateBankOrgCode() As String
        Get
            Return "Bank_OrgCode"
        End Get
    End Property
    Public ReadOnly Property MandateStatus() As String
        Get
            Return "Active"
        End Get
    End Property

#End Region

#Region "Report Column Properties "

    Public ReadOnly Property ReportId() As String
        Get
            Return "Report_Id"
        End Get
    End Property
    Public ReadOnly Property ReportFolder() As String
        Get
            Return "Report_Folder"
        End Get
    End Property
    Public ReadOnly Property ReportExtension() As String
        Get
            Return "Report_Extn"
        End Get
    End Property
    Public ReadOnly Property ReportType() As String
        Get
            Return "Report_Type"
        End Get
    End Property
    Public ReadOnly Property ReportAlign() As String
        Get
            Return "Report_Align"
        End Get
    End Property

    Public ReadOnly Property ReportFontType() As String
        Get
            Return "Report_FontType"
        End Get
    End Property

    Public ReadOnly Property ReportFontSize() As String
        Get
            Return "Report_FontSize"
        End Get
    End Property

    Public ReadOnly Property ReportFontBold() As String
        Get
            Return "Report_FontBold"
        End Get
    End Property

    Public ReadOnly Property ReportFontColor() As String
        Get
            Return "Report_FontColor"
        End Get
    End Property
    Public ReadOnly Property ReportLabel() As String
        Get
            Return "Field_Label"
        End Get
    End Property
    Public ReadOnly Property TableId() As String
        Get
            Return "Table_Id"
        End Get
    End Property
    Public ReadOnly Property TableOption() As String
        Get
            Return "Table_Option"
        End Get
    End Property
    Public ReadOnly Property TableContentType() As String
        Get
            Return "Table_ContentType"
        End Get
    End Property
    Public ReadOnly Property TableWidth() As String
        Get
            Return "Table_Width"
        End Get
    End Property
    Public ReadOnly Property TableBorderWidth() As String
        Get
            Return "Table_BorderWidth"
        End Get
    End Property
    Public ReadOnly Property TableCellpadding() As String
        Get
            Return "Table_Cellpadding"
        End Get
    End Property
    Public ReadOnly Property ColumnHeading() As String
        Get
            Return "Column_Heading"
        End Get
    End Property
    Public ReadOnly Property ColumnAlignment() As String
        Get
            Return "Column_Alignment"
        End Get
    End Property
    Public ReadOnly Property ColumnWidthTop() As String
        Get
            Return "Column_WidthTop"
        End Get
    End Property
    Public ReadOnly Property ColumnWidthBottom() As String
        Get
            Return "Column_WidthBottom"
        End Get
    End Property
    Public ReadOnly Property ColumnWidthLeft() As String
        Get
            Return "Column_WidthLeft"
        End Get
    End Property
    Public ReadOnly Property ColumnWidthRight() As String
        Get
            Return "Column_WidthRight"
        End Get
    End Property

#End Region

#Region "File Type Settings Properties "

    Public ReadOnly Property FieldId() As String
        Get
            Return "Field_Id"
        End Get
    End Property

    Public ReadOnly Property FieldDesc() As String
        Get
            Return "Field_Description"
        End Get
    End Property

    Public ReadOnly Property DataType() As String
        Get
            Return "Field_DataType"
        End Get
    End Property

    Public ReadOnly Property ContentType() As String
        Get
            Return "Field_ContentType"
        End Get
    End Property

    Public ReadOnly Property ColDefaultValue() As String
        Get
            Return "Field_DefaultValue"
        End Get
    End Property

    Public ReadOnly Property PreDefined() As String
        Get
            Return "Field_Options"
        End Get
    End Property

    Public ReadOnly Property ColStartPosition() As String
        Get
            Return "Field_Start"
        End Get
    End Property

    Public ReadOnly Property ColEndPosition() As String
        Get
            Return "Field_End"
        End Get
    End Property

    Public ReadOnly Property ColColumnPosition() As String
        Get
            Return "Field_Column"
        End Get
    End Property
    Public ReadOnly Property FieldFormat() As String
        Get
            Return "Field_Format"
        End Get
    End Property

    Public ReadOnly Property FieldMandatory() As String
        Get
            Return "Field_Mandatory"
        End Get
    End Property

    Public ReadOnly Property FieldOperator() As String
        Get
            Return "Field_Operator"
        End Get
    End Property

    Public ReadOnly Property BodyField() As String
        Get
            Return "Field_Body"
        End Get
    End Property
    Public ReadOnly Property MatchField() As String
        Get
            Return "Field_Match"
        End Get
    End Property
    Public ReadOnly Property FillerType() As String
        Get
            Return "Filler_Type"
        End Get
    End Property
    Public ReadOnly Property FillerChar() As String
        Get
            Return "Filler_Char"
        End Get
    End Property
    Public ReadOnly Property ColFileId() As String
        Get
            Return "File_Id"
        End Get
    End Property
    Public ReadOnly Property ColSerialNo() As String
        Get
            Return "Serial_No"
        End Get
    End Property
    Public ReadOnly Property FilePaymentDate() As String
        Get
            Return "File_Payment_Date"
        End Get
    End Property
    Public ReadOnly Property TransId() As String
        Get
            Return "Tran_Id"
        End Get
    End Property
    Public ReadOnly Property TransStatusCode() As String
        Get
            Return "Tran_Code"
        End Get
    End Property

    Public ReadOnly Property TransStatusDesc() As String
        Get
            Return "Tran_Desc"
        End Get
    End Property

    Public ReadOnly Property TransStatusSuccess() As String
        Get
            Return "Tran_Successful"
        End Get
    End Property
    Public ReadOnly Property RejectedTrans() As String
        Get
            Return "Reject_Trans"
        End Get
    End Property
    Public ReadOnly Property RejectedAmount() As String
        Get
            Return "Reject_Amount"
        End Get
    End Property

    Public ReadOnly Property PendingTrans() As String
        Get
            Return "Pending_Trans"
        End Get
    End Property
    Public ReadOnly Property TotalTrans() As String
        Get
            Return "File_Transactions"
        End Get
    End Property
    Public ReadOnly Property MaxResponseDays() As String
        Get
            Return "Response_Days"
        End Get
    End Property

    Public ReadOnly Property ColUseDefault() As String
        Get
            Return "Field_UseDefault"
        End Get
    End Property
    Public ReadOnly Property ColUseIfBlank() As String
        Get
            Return "Field_Use_If_Blank"
        End Get
    End Property


#End Region

#Region "Error Properties "

    Public ReadOnly Property ErrorOrgId() As String
        Get
            Return "Error_Org_Id"
        End Get
    End Property

    Public ReadOnly Property ErrorFileName() As String
        Get
            Return "Error_File_Name"
        End Get
    End Property

    Public ReadOnly Property ErrorContentType() As String
        Get
            Return "Error_Content_Type"
        End Get
    End Property

    Public ReadOnly Property ErrorDataType() As String
        Get
            Return "Error_Data_Type"
        End Get
    End Property

    Public ReadOnly Property ErrorFieldDesc() As String
        Get
            Return "Error_Field_Desc"
        End Get
    End Property

    Public ReadOnly Property ErrorDesc() As String
        Get
            Return "Error_Desc"
        End Get
    End Property

    Public ReadOnly Property ErrorLine() As String
        Get
            Return "Error_Line"
        End Get
    End Property

#End Region

#Region "File Extensions Properties "

    Public ReadOnly Property LogFileExtn() As String
        Get
            Return ".Log"
        End Get
    End Property

    Public ReadOnly Property ReadFileExtn() As String
        Get
            Return ".Get"
        End Get
    End Property

    Public ReadOnly Property ErrorFileExtn() As String
        Get
            Return ".Err"
        End Get
    End Property

#End Region

#Region "Properties "

    
    Public ReadOnly Property OrgCodeOptionValue() As String
        Get

            Return ConfigurationManager.AppSettings("Org_Code")
        End Get
    End Property
    Public ReadOnly Property RecordCountOptionValue() As String
        Get

            Return ConfigurationManager.AppSettings("Record_Count")
        End Get
    End Property
    Public ReadOnly Property PaymentDateOptionValue() As String
        Get

            Return ConfigurationManager.AppSettings("PaymentDate")
        End Get
    End Property
    Public ReadOnly Property TotalAmountOptionValue() As String
        Get

            Return ConfigurationManager.AppSettings("Total_Amount")
        End Get
    End Property

    Private ReadOnly Property ApplicationLogPath() As String
        Get

            Return ConfigurationManager.AppSettings("APPLICATION_LOG_PATH")
        End Get
    End Property
    Private ReadOnly Property ValidationLogPath() As String
        Get
            Return ConfigurationManager.AppSettings("VALIDATION_LOG_PATH")
        End Get
    End Property
    Public ReadOnly Property DelimiterChar() As String
        Get
            Return "#"
        End Get
    End Property
    Public ReadOnly Property AddComma() As String
        Get
            Return ","
        End Get
    End Property
    Public ReadOnly Property AddDot() As String
        Get
            Return "."
        End Get
    End Property
    Public ReadOnly Property AddUnderscore() As String
        Get
            Return "_"
        End Get
    End Property
    Public ReadOnly Property CurrencyLength() As String
        Get
            Return ConfigurationManager.AppSettings("Currency_Length")
        End Get
    End Property
    Public ReadOnly Property CurrencyRound() As String
        Get
            Return ConfigurationManager.AppSettings("Currency_Round")
        End Get
    End Property

    Public ReadOnly Property MatchIdColumn() As String
        Get
            Return ConfigurationManager.AppSettings("MatchId_Column")
        End Get
    End Property

    Public ReadOnly Property GetICIndicator(ByVal ICIndicator As String) As String
        Get
            Return ConfigurationManager.AppSettings("IC_" & ICIndicator)
        End Get
    End Property

    Public ReadOnly Property SubStringChar() As String
        Get
            Return "X"
        End Get
    End Property

    ''Added By: Bhanu teja - Start
    Public ReadOnly Property CheckPaymentDate() As String
        Get
            Return ConfigurationManager.AppSettings("CheckPaymentDate")
        End Get
    End Property

    Public ReadOnly Property ExternalValidation() As Short
        Get
            Return clsGeneric.NullToShort(ConfigurationManager.AppSettings("ExternalValidation"))
        End Get
    End Property
    Public ReadOnly Property InvalidWord() As String
        Get
            Return "Invalid "
        End Get
    End Property
    Public Shared ReadOnly Property InsertLimit() As Short
        Get
            Return clsGeneric.NullToShort(ConfigurationManager.AppSettings("LineLimit"))
        End Get
    End Property

    Public ReadOnly Property YearStart() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("YearStart"))
        End Get
    End Property

#End Region

#Region "SQL Properties "

    Public Shared ReadOnly Property SqlGetMatchField() As String
        Get

            Return "MPG_Get_Match_Field "
        End Get
    End Property

    Public ReadOnly Property LHDNContentValidate() As String
        Get

            Return "MPG_Get_LHDN_RecordCount "
        End Get
    End Property

    Public Shared ReadOnly Property SqlContentValidate() As String
        Get
            Return "MPG_Get_Field_Positions "
        End Get
    End Property

    Public ReadOnly Property GetFileOptionsSql() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetFileOptions")
        End Get
    End Property

    Public ReadOnly Property SqlGetFileSettings() As String
        Get
            Return "CIMBGW_Get_File_Settings "
        End Get
    End Property
    Public ReadOnly Property SqlGetInputFileType() As String
        Get
            Return "CIMBGW_Get_Input_FileType "
        End Get
    End Property
    Public ReadOnly Property OutputFileTypeSql() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetOutputFileType")
        End Get
    End Property
    Public ReadOnly Property ResponseFileTypeSql() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetResponseFileType")
        End Get
    End Property
    Public ReadOnly Property ReturnFileTypeSql() As String
        Get
            Return "EXEC CIMBGW_Get_Return_FileType "
        End Get
    End Property
    Public ReadOnly Property SqlFileDetails() As String
        Get
            Return "CIMBGW_File_Details "
        End Get
    End Property
    Public ReadOnly Property SqlGetCommon() As String
        Get
            Return "EXEC CIMBGW_Get_Common "
        End Get
    End Property
    Public ReadOnly Property SqlPredefinedDetails() As String
        Get
            Return "CIMBGW_Update_Predefined "
        End Get
    End Property
    Public ReadOnly Property FileNamesSql() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_FileNames")
        End Get
    End Property
    Public ReadOnly Property GetFileDetailsSql() As String
        Get
            Return "EXEC CIMBGW_Get_File_Details "
        End Get
    End Property
    Public ReadOnly Property GetReqFileDetailsSql() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetReqFileDetails")
        End Get
    End Property
    Public ReadOnly Property GetFileContentsSql() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetFileContents")
        End Get
    End Property
    Public ReadOnly Property FileStatusSql() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_FileStatus")
        End Get
    End Property
    Public ReadOnly Property MandateDetailsSQL() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetMandateDetails") & " "
        End Get
    End Property
    Public ReadOnly Property GetAcknowledgeDetailsSQL() As String
        Get
            Return "CIMBGW_Get_Acknowledge_Details "
        End Get
    End Property
    Public ReadOnly Property SqlAcknowledgeDetails() As String
        Get
            Return "CIMBGW_Acknowledge_File_Details "
        End Get
    End Property
    Public ReadOnly Property GetTransCodesSQL() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetTransactionCodes") & " "
        End Get
    End Property
    Public ReadOnly Property GetReportSettingsSQL() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetReportSettings") & " "
        End Get
    End Property
    Public ReadOnly Property GetReportDetailsSQL() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetReportDetails") & " "
        End Get
    End Property
    Public ReadOnly Property GetReportGenerateSQL() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetReportGenerate") & " "
        End Get
    End Property
    Public ReadOnly Property GetReportTableSQL() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetTableDetails") & " "
        End Get
    End Property
    Public ReadOnly Property GetReportTableSettingsSQL() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetTableSettings") & " "
        End Get
    End Property

    Public ReadOnly Property GetOrgDefaultValues() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetOrgDefault") & " "
        End Get
    End Property

    ''Added By: Bhanu teja - Start
    ''Added On  : 28/05/2009 

    Public ReadOnly Property GetOrgMails() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetOrgMails") & " "
        End Get
    End Property
    Public ReadOnly Property GetSummaryDetails() As String
        Get
            Return "EXEC " & ConfigurationManager.AppSettings("SQL_GetMailDetails") & " "
        End Get
    End Property


    Public ReadOnly Property SQLCheckOrgCode() As String
        Get
            Return "CIMBGW_Check_OrgCode "

        End Get
    End Property
    Public ReadOnly Property SQLGetMailSubjects() As String
        Get
            Return "CIMBGW_Get_MailSubjects "

        End Get
    End Property

    Public ReadOnly Property SQLGetFileIdFromFileTypeId() As String
        Get
            Return "EXEC " & clsGeneric.NullToString(ConfigurationManager.AppSettings("SQL_GetFileIdFromFileTypeId")) & " "

        End Get
    End Property

    Public ReadOnly Property SQLGetConsolidate() As String
        Get
            Return "EXEC " & clsGeneric.NullToString(ConfigurationManager.AppSettings("SQL_GetConsolidate")) & " "
        End Get
    End Property
    Public ReadOnly Property SQLGetConsolidateFileTypes() As String
        Get
            Return "EXEC " & clsGeneric.NullToString(ConfigurationManager.AppSettings("SQL_GetConsolidateFileTypes")) & " "
        End Get
    End Property
    Public ReadOnly Property SqlGetFieldOptions() As String
        Get
            Return "EXEC MPG_Get_FieldPositions"
        End Get
    End Property
    Public ReadOnly Property SqlDuplicateFileCheck() As String
        Get
            Return "MPG_Duplicate_File_Check "
        End Get
    End Property

    Public ReadOnly Property SqlGetMandateDetails() As String
        Get
            Return "MPG_Get_Mandate_Details "
        End Get
    End Property

    Public ReadOnly Property SqlCheckMandateFrequency() As String
        Get
            Return "MPG_Check_Mandate_Frequency "
        End Get
    End Property

    Public ReadOnly Property SqlGetOrgName() As String
        Get
            Return "MPG_Get_Org_Name "
        End Get
    End Property

#End Region

#Region "Mail Properties "

    Public ReadOnly Property GetMailServer() As String
        Get
            Return clsGeneric.Cryption(ConfigurationManager.AppSettings("Mail_Server"))
        End Get
    End Property

    Public ReadOnly Property GetMailPassword() As String
        Get
            'get Mail Password - Start
            Dim MailPassword As String = clsGeneric.NullToString( _
                ConfigurationManager.AppSettings("Mail_Password"))
            'get Mail Password - Stop

            'if Password available - Start
            If Not FormHelp.IsBlank(MailPassword) Then
                'Decrypt Mail Password
                Return clsGeneric.Cryption(MailPassword)
            End If
            'if Password available - Stop

            Return MailPassword

        End Get

    End Property

    Public ReadOnly Property GetMailPriority() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Priority")
        End Get
    End Property

    Public ReadOnly Property GetMailFormat() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Format")
        End Get
    End Property
    Public ReadOnly Property GetMailFrom() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_From")
        End Get
    End Property
    Public ReadOnly Property GetMailCc() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Cc")
        End Get
    End Property

    Public ReadOnly Property GetMailBcc() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Bcc")
        End Get
    End Property
    Public ReadOnly Property GetMailSalutation() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Salutation")
        End Get
    End Property
    Public ReadOnly Property GetMailSignature() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Signature")
        End Get
    End Property
    Public ReadOnly Property GetMailSignatureFrom() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Signature_From")
        End Get
    End Property
    Public ReadOnly Property GetMailSuccess() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Success")
        End Get
    End Property
    Public ReadOnly Property GetMailFailed() As String
        Get
            Return ConfigurationManager.AppSettings("Mail_Failed")
        End Get
    End Property

    ''Added By: Bhanu teja - Start

    Public ReadOnly Property EMailCol() As String
        Get
            Return "Email"
        End Get
    End Property

    Public ReadOnly Property OrgNameCol() As String
        Get
            Return "Org_Name"
        End Get
    End Property
    Public ReadOnly Property BackUserEmailCol() As String
        Get
            Return "Back_User_Email"
        End Get
    End Property

    Public Function GetBodyField(ByVal Count As Integer, ByRef FieldName As String) As String
        FieldName = "Field_" & clsGeneric.StringFiller(Count, 2, EnumHelp.FillerType.Prefix, "0")
        Return clsGeneric.NullToString(ConfigurationManager.AppSettings(FieldName))
    End Function

    Public Function GetPredefinedField(ByVal PredefinedFieldName As String) As Integer
        PredefinedFieldName = "Option_" & PredefinedFieldName
        Return clsGeneric.NullToInteger(ConfigurationManager.AppSettings(PredefinedFieldName))

    End Function

    Public ReadOnly Property NoOfMailFields() As Integer
        Get
            Return clsGeneric.NullToShort(ConfigurationManager.AppSettings("NoOfMailFields"))

        End Get
    End Property
    Public ReadOnly Property GetBodySalutation() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Body_Salutation"))

        End Get
    End Property
    Public ReadOnly Property GetMailHeaderLine() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_Header_Line"))

        End Get
    End Property
    Public ReadOnly Property GetMailFooterLine() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_Footer_Line"))

        End Get
    End Property
    Public ReadOnly Property GetMailFooterFinal() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_Footer_Final"))

        End Get
    End Property
    Public ReadOnly Property GetMailProcessed() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_Processed"))

        End Get
    End Property
    Public ReadOnly Property GetMailRejected() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_Rejected"))

        End Get
    End Property
    Public ReadOnly Property GetMailSubject() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_Subject"))

        End Get
    End Property
    Public ReadOnly Property GetMailFromCompany() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_From_Company"))

        End Get
    End Property
    Public ReadOnly Property GetMailReference() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_Reference"))

        End Get
    End Property
    Public ReadOnly Property GetLHDNMailSubject() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("LHDN_Mail_Subject"))

        End Get
    End Property
    Public ReadOnly Property NoOfLHDNMailFields() As Integer
        Get
            Return clsGeneric.NullToShort(ConfigurationManager.AppSettings("NoOfLHDNMailFields"))

        End Get
    End Property
    Public ReadOnly Property NoOfMandateMailFields() As Integer
        Get
            Return clsGeneric.NullToShort(ConfigurationManager.AppSettings("NoOfMandateMailFields"))

        End Get
    End Property

    Public ReadOnly Property MailErrorSubject() As String
        Get
            Return clsGeneric.NullToString(ConfigurationManager.AppSettings("Mail_Error_Subject"))
        End Get
    End Property

    ''Added By: Bhanu teja - Stop

#End Region

#Region "Enumerators "

    Public Enum _LineEndType
        CarriageReturn = 1
        LineFeed = 2
        NewLine = 3
    End Enum

    Public Enum _TableType
        FileError
        FileDetails
        FileSettings
        RequiredData
    End Enum

    Public Enum _ErrorType
        Invalid_Data
        Invalid_Amount
        Application
        Validation
        HashTotal
        Invalid_TotalAmount
        Invalid_TotalAmount_PCB
        Invalid_TotalAmount_CP38
        Invalid_Transactions
        Mandatory_Field
        Payment_Date
        Invalid_Mandate
        Mandate_Limt_Exceeded
        Invalid_Length
        Invalid_TotalRecords
        Invalid_TotalRecords_CP38
        Invalid_TotalRecords_PCB
        Duplicate_File
        Invalid_Record_Length
        Invalid_Record_Identifier
        Invalid_IC_Fields
        Invalid_ContributionMonth
        Invalid_HashTotal
        Duplicate_Content
        NoData
    End Enum

    Public Enum _StampType
        DateStamp = 0
        TimeStamp = 1
        DateTimeStamp = 2
        TimeDateStamp = 3
    End Enum

    Public Enum _TranStatus
        DefaultStatus = 99
    End Enum

    Public Enum _EncryptionType
        None = 0
        PTPTNEncryption = 1
        CashManagement = 2
    End Enum

    Public Enum _DecryptionType
        None = 0
        PTPTNEncryption = 1
        CashManagementToolKit = 2
    End Enum

    Public Enum _GetCommon
        Organization_Check = 1
        Duplicate_File_Check = 2
        FileType_FileName_FileTypeId = 3
        FileTypeId_FileName_FileId = 4
        FileTypeId_FileId_FileName = 5
        OrgCode_OrgId = 6
        FileTypeId_FileType_InputFileType = 7
        OrgId_Email = 8
        FileName_FileId = 9
        File_Counter = 10
        InstructionFileType = 11
        Inward_FileName = 12
        Content_Validate_Check = 13
    End Enum

    Public Enum FieldMatch
        None = 0
        OrgName = 1
        OtherPaymentDetials = 2

    End Enum

#End Region

#Region "Get Position Value "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : get Position value from text file
    'Created        : 17/03/2008
    Public Function GetPositionValue(ByVal LineContent As String, _
        ByVal StartPosition As Short, ByVal EndPosition As Short, _
        ByVal ColumnPosition As Short, ByVal Delimiter As Short) As String

        'Variable Declarations - Start
        Dim TotalLength As Integer = (EndPosition - StartPosition) + 1
        Dim LineContentLength As Integer = Len(LineContent), LineColumns As String() = Nothing
        'Variable Declarations - Stop    

        Try
            'If Line Lenght Greater Than Required Length - Start
            If LineContentLength > TotalLength And (StartPosition > 0 And EndPosition > 0) Then

                'Get The Field Value from Line Content
                Return Mid(LineContent, StartPosition, TotalLength)

            ElseIf (StartPosition = 0 And EndPosition = 0) And ColumnPosition > 0 Then

                'Get Columns as Array - Start
                LineColumns = clsGeneric.SplitString(LineContent, _
                    Chr(Delimiter).ToString())
                'Get Columns as Array - Stop

                'if Total Columns less than or equal - Start
                If ColumnPosition <= LineColumns.Length Then
                    'Return Column Value from Line Content
                    Return clsGeneric.NullToString(LineColumns(ColumnPosition - 1))
                End If
                'if Total Columns less than or equal - Stop

            End If
            'If Line Lenght Greater Than Required Length - Stop

            Return String.Empty

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        End Try

    End Function

#End Region

#Region "Required Data Properties "

    Public ReadOnly Property ReqContentType() As String
        Get
            Return "ReqData_ContentType"
        End Get
    End Property

    Public ReadOnly Property ReqPredefined() As String
        Get
            Return "ReqData_Predefined"
        End Get
    End Property

    Public ReadOnly Property ReqFileValue() As String
        Get
            Return "ReqData_FileValue"
        End Get
    End Property

    Public ReadOnly Property ReqFieldDesc() As String
        Get
            Return "ReqData_FieldDesc"
        End Get
    End Property

    Public ReadOnly Property ReqDataType() As String
        Get
            Return "ReqData_DataType"
        End Get
    End Property

#End Region

#Region "Add Columns to Data Table "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Add Columns to File Details Table
    'Created        : 18/03/2008
    Public Sub AddColumns(ByVal TableType As Short, _
        ByRef _DataTable As DataTable)

        'Remove Columns
        _DataTable.Columns.Clear()

        If TableType = _TableType.FileError Then

            _DataTable.Columns.Add(ErrorOrgId)
            _DataTable.Columns.Add(ErrorFileName)
            _DataTable.Columns.Add(ErrorContentType)
            _DataTable.Columns.Add(ErrorDataType)
            _DataTable.Columns.Add(ErrorFieldDesc)
            _DataTable.Columns.Add(ErrorDesc)
            _DataTable.Columns.Add(ErrorLine)

        ElseIf TableType = _TableType.RequiredData Then

            _DataTable.Columns.Add(ReqContentType)
            _DataTable.Columns.Add(ReqPredefined)
            _DataTable.Columns.Add(ReqFileValue)
            _DataTable.Columns.Add(ReqFieldDesc)
            _DataTable.Columns.Add(ReqDataType)

        End If

    End Sub

#End Region

#Region "Create Log File "

    Public Sub CreateLog(ByVal FileName As String, ByVal AppendFile As Boolean, _
                ByVal LogDetails As String, ByVal ErrorType As Short, _
                ByVal InputFileType_Id As Short, _
                Optional ByVal OrgId As String = Nothing, _
                Optional ByVal Orgcode As String = Nothing)

        'variables
        Dim OrgName As String = Nothing
        Dim LogFilePath As String = Nothing, LogFileName As String = Nothing
        Dim MailSubject As String = Nothing, CatchMessage As String = Nothing
        Dim OrgMailIds As String = Nothing, BackUserMailIds As String = Nothing

        Try

            'Check Error/Validation Type - Start
            If ErrorType = _ErrorType.Application Then
                LogFileName = GetStamp(_StampType.DateStamp, False)
                LogFilePath = ApplicationLogPath & FileName & "_" & LogFileName & ErrorFileExtn
            ElseIf ErrorType = _ErrorType.Validation Then
                LogFileName = GetStamp(_StampType.DateStamp, False)
                LogFilePath = ValidationLogPath & FileName & "_" & LogFileName & LogFileExtn
            End If
            'Check Error/Validation Type - Stop

            If Not MaxMiddleware.Helper.IsBlank(LogDetails) Then

                'create log file
                clsGeneric.CreateFile(LogFilePath, AppendFile, LogDetails)

                'Send Log as Email
                Dim _Common As New Common

                'Get the Email Ids 
                Call _Common.GetOrgEmailIds(clsGeneric.NullToInteger(OrgId), OrgMailIds, BackUserMailIds, OrgName)

                'If there are no mail Ids for that organization - Start
                If FormHelp.IsBlank(OrgMailIds) Then
                    OrgMailIds = GetMailCc
                End If
                'If there are no mail Ids for that organization - Stop

                'Get mail Subjetcs Based On OrgId,FileType and MailType - Start
                MailSubject = PPS.SQLScalarValue(_Generic.SQLConnection, _
                           _Generic.SQLTransaction, CatchMessage, SQLGetMailSubjects & _
                           OrgId & clsGeneric.AddComma & clsGeneric.AddQuotes(Orgcode) & clsGeneric.AddComma _
                           & EnumHelp.YesNo.No & clsGeneric.AddComma & InputFileType_Id)
                'Get mail Subjetcs Based On OrgId,FileType and MailType  - Stop

                'Default MailSubject - start
                If FormHelp.IsBlank(MailSubject) Or Not FormHelp.IsBlank(CatchMessage) Then
                    MailSubject = MailErrorSubject
                Else
                    MailSubject = MailSubject & MailErrorSubject
                End If
                'Default MailSubject - stop

                If _Common.SendMail(OrgMailIds, MailSubject & DateTime.Now().ToString(), _
                    "Attention!! Please Refer Attachement", LogFilePath) Then
                End If

            End If

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Date/Time Stamp "

    Public Function GetStamp(ByVal StampType As [Enum], ByVal MilliSecond As Boolean) As String

        Dim StampValue As String = Nothing, strStamp As String = Nothing

        Try

            If StampType.ToString() = _StampType.DateStamp.ToString() Then

                'Build Date Stamp - Start
                strStamp = DateTime.Today.Day.ToString()
                StampValue = IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Month.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                StampValue &= DateTime.Today.Year
                'Build Date Stamp - Stop

            ElseIf StampType.ToString() = _StampType.TimeStamp.ToString() Then

                'Build Time Stamp - Start
                strStamp = DateTime.Today.Hour.ToString()
                StampValue = IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Minute.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Second.ToString()
                StampValue = IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                If MilliSecond Then
                    strStamp = DateTime.Today.Millisecond.ToString()
                    StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()
                End If
                'Build Time Stamp - Stop

            ElseIf StampType.ToString() = _StampType.DateTimeStamp.ToString() Then

                'Build Date/Time Stamp - Start
                strStamp = DateTime.Today.Day.ToString()
                StampValue = IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Month.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                StampValue &= DateTime.Today.Year

                strStamp = DateTime.Today.Hour.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Minute.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Second.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                If MilliSecond Then
                    strStamp = DateTime.Today.Millisecond.ToString()
                    StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()
                End If
                'Build Date/Time Stamp - Stop

            ElseIf StampType.ToString() = _StampType.TimeDateStamp.ToString() Then

                strStamp = DateTime.Today.Hour.ToString()
                StampValue = IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Minute.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Second.ToString()
                StampValue = IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                If MilliSecond Then
                    strStamp = DateTime.Today.Millisecond.ToString()
                    StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()
                End If

                strStamp = DateTime.Today.Day.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                strStamp = DateTime.Today.Month.ToString()
                StampValue &= IIf(Len(strStamp) = 1, "0" & strStamp, strStamp).ToString()

                StampValue &= DateTime.Today.Year

            End If

            Return StampValue

        Finally

        End Try

    End Function


#End Region

#Region "Get Organization Id "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To get the organization id from file name
    'Created        : 18/03/2008
    Public Function GetOrganizationId(ByVal FileName As String, _
        ByVal StartPosition As Short, ByVal EndPosition As Short) As Integer

        Dim OrganizationId As Integer = 0

        Try

            'if Start And End Position Available - Start
            If StartPosition > 0 And EndPosition > 0 Then
                'Get organization Id - Start
                OrganizationId = clsGeneric.NullToInteger(GetPositionValue(
                    Path.GetFileName(FileName), StartPosition, EndPosition, 0, 0))
                'Get organization Id - Stop
            End If
            'if Start And End Position Available - Stop

            Return OrganizationId

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return 0

        End Try

    End Function

#End Region

#Region "Get Text Length "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Add Columns to File Details Table
    'Created        : 18/03/2008
    Public Function GetTextLength(ByVal StartPosition As Short, _
        ByVal EndPosition As Short) As Short

        Return clsGeneric.NullToShort((EndPosition - StartPosition) + 1)

    End Function

#End Region

#Region "Get Content Type "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Add Columns to File Details Table
    'Created        : 18/03/2008
    Public Function GetContentType(ByVal ContentType As Short) As String

        Return [Enum].GetName(GetType(PPS.ContentType), ContentType)

    End Function

#End Region

#Region "Replace Invalid SQL Chars "

    Public Function ReplaceInvalidSQLChars(ByVal SingleQuoteText As String) As String

        If clsGeneric.GetRepeatCount(SingleQuoteText, "'") > 0 Then
            Return Replace(SingleQuoteText, "'", "''")
        End If
        Return SingleQuoteText

    End Function

#End Region

#Region "Remove file extension "

    Public Function RemoveFileExtn(ByVal FileToRemoveExtn As String, _
        ByVal RemovePath As Boolean) As String

        If RemovePath Then
            Return Path.GetFileName(Replace(FileToRemoveExtn, _
                Path.GetExtension(FileToRemoveExtn), ""))
        Else
            Return Replace(FileToRemoveExtn, Path.GetExtension(FileToRemoveExtn), "")
        End If

        Return String.Empty

    End Function

#End Region

#Region "Add Square Bracket "

    Public Function AddSquareBracket(ByVal TextToAdd As String) As String

        Return "[" & TextToAdd & "]"

    End Function

#End Region

#Region "Add Bracket "

    Public Function AddBracket(ByVal TextToAdd As String) As String

        Return "(" & TextToAdd & ")"

    End Function

#End Region

#Region "Add SQL Insertor "

    Public Function AddQuotes(ByVal TextToAdd As String) As String

        Return "'" & TextToAdd & "'"

    End Function

#End Region

#Region "Stream Reader Destruct "

    Public Sub DestroyStreamReader(ByVal _StreamReader As StreamReader)

        If Not _StreamReader Is Nothing Then

            _StreamReader.Close()
            _StreamReader = Nothing

        End If

    End Sub

#End Region

#Region "File Extension Check "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Check File Extension
    'Created        : 18/03/2008
    Public Function CheckFileExtension(ByVal FileToCheck As String, _
        ByVal ValidExtension As String) As Boolean

        If Path.GetExtension(FileToCheck).ToUpper = ValidExtension.ToUpper() Then
            Return True
        Else
            Return False
        End If

        Return False

    End Function

#End Region

#Region "String To Decimal "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        :Convert String to Decimal
    'Created        : 18/03/2008
    Public Function StringToDecimal(ByVal TextToConvert As String) As Decimal

        'if given text is numeric - Start
        If IsNumeric(TextToConvert) Then

            'Check for decimal point - Start
            If clsGeneric.GetRepeatCount(TextToConvert, ".") = 0 Then

                'Divide the given value by 100
                Return clsGeneric.NullToDecimal( _
                    clsGeneric.NullToLong(TextToConvert) / 100)

            Else

                'Convert to decimal and return
                Return clsGeneric.NullToDecimal(TextToConvert)

            End If
            'Check for decimal point - Stop

        End If
        'if given text is numeric - Stop

    End Function

#End Region

#Region "Get Enumerator Name "

    Public Function GetEnumName(ByVal _Enumerator As System.Type, _
        ByVal EnumValue As Short) As String

        Return clsGeneric.NullToString([Enum].GetName(_Enumerator, EnumValue))

    End Function

#End Region

#Region "Length Check "

    Public Function IsLengthValid(ByVal FieldValue As String, _
        ByVal StartPosition As Short, ByVal EndPosition As Short) As Boolean

        If clsGeneric.NullToString(FieldValue).Length > ((EndPosition - StartPosition) + 1) Then
            Return False
        End If

        Return True

    End Function

#End Region

#Region "Date Time Builder "

    Public Function DateTimeBuilder(ByVal PredefinedOptions As Short, _
        Optional ByVal DateString As String = Nothing) As String

        'Variable Declarations - Start
        Dim CurrDay As String = Nothing, CurrMonth As String = Nothing
        Dim CurrYear As String = Nothing, CurrHour As String = Nothing
        Dim TranMonth As String = Nothing, TranYear As String = Nothing
        Dim DateTimeText As String = Nothing, TranDay As String = Nothing
        Dim CurrMinute As String = Nothing, CurrSeconds As String = Nothing
        'Variable Declarations - Start

        'Build Values - Start
        If FormHelp.IsBlank(DateString) Then
            CurrDay = Format(DateTime.Today.Day, "00")
            CurrYear = DateTime.Today.Year.ToString()
            CurrHour = Format(DateTime.Now.Hour, "00")
            CurrMonth = Format(DateTime.Today.Month, "00")
            CurrMinute = Format(DateTime.Now.Minute, "00")
            CurrSeconds = Format(DateTime.Now.Second, "00")
        Else

            If PredefinedOptions = PPS.PredefinedOptions.Contribution_Month_MMYYYY Then

                If Len(DateString) < 5 Then
                    TranYear = YearStart & Right(DateString, 2)
                Else
                    TranYear = Right(DateString, 4)
                End If
                TranMonth = Left(DateString, 2)
                DateTimeText = TranMonth & TranYear

                Return DateTimeText

            ElseIf PredefinedOptions = PPS.PredefinedOptions.Contribution_Month_YYYYMM Then

                TranYear = Left(DateString, 4)
                TranMonth = Right(DateString, 2)
                DateTimeText = TranMonth & TranYear
                Return DateTimeText

            Else
                TranDay = Left(DateString, 2)
                TranYear = Right(DateString, 4)
                TranMonth = Mid(DateString, 3, 2)
            End If

        End If

        'Build Values - Stop

        Select Case PredefinedOptions

            Case PPS.PredefinedOptions.Creation_Date_DDMMYYYY, _
                PPS.PredefinedOptions.Creation_Date_DDMMYYYY_CD

                DateTimeText = CurrDay & CurrMonth & CurrYear

            Case PPS.PredefinedOptions.Creation_Date_DDMMYY

                DateTimeText = CurrDay & CurrMonth & Right(CurrYear, 2)

            Case PPS.PredefinedOptions.Creation_Time_HHMMSS

                DateTimeText = CurrHour & CurrMinute & CurrSeconds

            Case PPS.PredefinedOptions.Payment_Date_DDMMYY

                DateTimeText = TranDay & TranMonth & Right(TranYear, 2)

        End Select

        Return DateTimeText

    End Function

#End Region

#Region "Add Double Quotes "

    Public Function AddDoubleQuotes(ByVal TextToAdd As String) As String

        Return "" + Chr(34) + "" & TextToAdd & "" + Chr(34)

    End Function

#End Region

#Region "Trim The Date "

    Public Function GetDateYY(ByVal Fieldvalue As String) As String
        'Return "" + " & TextToAdd & " & ""

        Dim yy As String = Nothing
        Dim ddmm As String = Nothing
        ddmm = Left(Fieldvalue, 4)
        yy = Right(Fieldvalue, 2)

        Return ddmm & yy

    End Function

#End Region

#Region "LHDN Properties "

    'Declare Variables - Start
    Private _LHDNTaxRefNo As String = Nothing
    Private _LHDNDetailHash As String = Nothing
    Public Shared _LHDNHashTotal As String = Nothing
    'Declare Variables - Stop

    Public Property LHDNTaxRefNo() As String
        Get
            Return _LHDNTaxRefNo
        End Get
        Set(ByVal value As String)
            _LHDNTaxRefNo = value
        End Set
    End Property
    Public Property LHDNDetailHash() As String
        Get
            Return _LHDNDetailHash
        End Get
        Set(ByVal value As String)
            _LHDNDetailHash = value
        End Set
    End Property
    Public Shared Property LHDNHashTotal() As String
        Get
            Return _LHDNHashTotal
        End Get
        Set(ByVal value As String)
            _LHDNHashTotal = value
        End Set
    End Property

    Public ReadOnly Property LhdnHeaderType() As String
        Get
            Return "F"
        End Get
    End Property
    Public ReadOnly Property LhdnFooterType() As String
        Get
            Return "T"
        End Get
    End Property

#End Region

#Region "Move File "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Move Files
    'Created        : 04/11/2008
    Public Function MoveFiles(ByVal SourceFileName As String, ByVal DestinationFileName As String,
        ByVal IsDateTimeStamp As Boolean, ByVal FileExtension As String) As Boolean

        'Variable Declarations
        Dim DateTimeStamp As String = Nothing

        Try

            'if Date Time Stamp - Start
            If IsDateTimeStamp Then

                'Build Date Stamp - Start
                DateTimeStamp = DateTimeBuilder(PPS.PredefinedOptions.Creation_Date_DDMMYYYY)
                DateTimeStamp &= DateTimeBuilder(PPS.PredefinedOptions.Creation_Time_HHMMSS)
                'Build Date Stamp - Stop

                'if file exists - Start
                If File.Exists(SourceFileName) Then

                    'Move File - Start
                    Call File.Move(SourceFileName, DestinationFileName &
                        clsGeneric.AddUnderScore() & DateTimeStamp & FileExtension)
                    'Move Files - Stop

                    Return True
                End If
                'if file exists - Stop

            Else

                'if file exists - Start
                If File.Exists(SourceFileName) Then

                    'Move Files
                    Call File.Move(SourceFileName, DestinationFileName & FileExtension)

                    Return True

                End If
                'if file exists - Stop

            End If
            'if Date Time Stamp - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

        Return False

    End Function

#End Region

End Class


