
#Region "NameSpaces "

Imports System
Imports System.IO
Imports MaxGeneric
Imports System.Text
Imports MaxMiddleware
Imports System.Reflection.MethodBase
#End Region

Public Class CheckFiles

#Region " Global Declarations "

    Private _Helper As New Helper()
    Private _Mailer As New Mail()
    Private GatewayHelper As New MaxGateway.Helper()
    Private GatewayCommon As New MaxGateway.Common()

#End Region

 Public Sub GetGeneratedFiles(ByVal _FileType As Short)

        'Create instances -start
        Dim FileDetails As DataTable = Nothing, _DataRow As DataRow = Nothing
        Dim DetailsDataRow As DataRow = Nothing, FileTypeDetails As DataTable = Nothing
        Dim OrgDetails As DataSet = Nothing
        'Create instances -stop

        'Variables declarations-start
        Dim FileTypeSQL As String = Nothing, FileType As Short = 0
        Dim FileTypeId As Short = 0, EmailType As Short = 0, OrgId As Integer = 0
        Dim FileDetailsSQl As String = Nothing, FileId As Integer = 0
        Dim FileName As String = Nothing, FileTypeFolder As String = Nothing
        Dim UploadDate As String = Nothing, FileTypeName As String = Nothing
        Dim MailSubject As String = Nothing, MailMessage As String = Nothing
        Dim InputFileType_Id As Short = 0, OrgEmails As String = Nothing
        Dim BankUserEmail As String = Nothing, OrgName As String = Nothing
        'Variables declarations-stop

        Try

            'Build Sql statement-start
            FileTypeSQL = _Helper.SqlGetFileDetails & _FileType
            'Build Sql statement-stop

            'Get the files to Trigger an Email-start
            FileDetails = PPS.GetData(FileTypeSQL, _Helper.SQLConnection, _Helper.SQLTransaction)
            'Get the files to Trigger an Email-stop

            'Loop thro the File Details - Start
            For Each _DataRow In FileDetails.Rows

                'Get Values - Start
                FileType = MaxGeneric.clsGeneric.NullToShort(_DataRow(_Helper.ColFileType))
                FileTypeId = MaxGeneric.clsGeneric.NullToShort(_DataRow(_Helper.ColFileType_Id))
                EmailType = MaxGeneric.clsGeneric.NullToShort(_DataRow(_Helper.ColEmailType))
                FileTypeName = MaxGeneric.clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeName))
                'Get Values - Stop

                'Build FileDetails SQL-start
                FileDetailsSQl = _Helper.SqlGetFileTypeDetails & FileType & "," & FileTypeId & "," & EmailType
                'Build FileDetails SQL-stop

                'Get the FileType Details-start
                FileTypeDetails = PPS.GetData(FileDetailsSQl, _Helper.SQLConnection, _Helper.SQLTransaction)
                'Get the FileType Details-stop


                'Loop thro the FileType Details - Start
                For Each DetailsDataRow In FileTypeDetails.Rows

                    'Get Values - Start
                    FileId = MaxGeneric.clsGeneric.NullToInteger(DetailsDataRow(_Helper.ColFileId))
                    InputFileType_Id = MaxGeneric.clsGeneric.NullToShort(DetailsDataRow(_Helper.ColInput_FileType_Id))
                    OrgId = MaxGeneric.clsGeneric.NullToInteger(DetailsDataRow(_Helper.ColOrgId))
                    FileName = MaxGeneric.clsGeneric.NullToString(DetailsDataRow(_Helper.ColFileName))
                    FileTypeFolder = MaxGeneric.clsGeneric.NullToString(DetailsDataRow(_Helper.ColFileTypeFolder))
                    UploadDate = MaxGeneric.clsGeneric.NullToString(DetailsDataRow(_Helper.ColUploadDate))
                    'Get Values - Stop

                    'Build Mail Subject-start
                    MailSubject = _Helper.GetMailSubject(FileType, FileTypeName)
                    'Build Mail Subject-stop

                    'Get the Organization details based on OrgId-start
                    _Helper.GetOrgEmailIds(OrgId, OrgEmails, BankUserEmail, OrgName)
                    'Get the Organization details based on OrgId-stop

                    'Build Mail Body-start
                    MailMessage = _Helper.GetMailMessage(OrgId, FileId, FileType, _
                                         FileTypeName, InputFileType_Id, OrgName)
                    'Build Mail Body-stop

                    'Check if File Exists in FileTypeFolder-start
                    If File.Exists(FileTypeFolder & FileName) And FileType = PPS.FileType.Outward Then

                        'Send Email
                        If _Mailer.SendEmail(OrgId, _Helper.MailTo, MailSubject, MailMessage) Then

                            'Tracd details -start
                            PPS.ExecuteSQL(_Helper.SQLConnection, _Helper.SQLTransaction, String.Empty, _Helper.GetEmailStatusSql & FileId & ",'" _
                              & FileName & "'," & EnumHelp.YesNo.Yes & ",'" & _Helper.MailTo & "'," & Helper.EmailMailType.Outward)
                            'Tracd details -stop

                        End If

                    End If
                    'Check if File Exists in FileTypeFolder-stop

                    'Check if File Exists in FileTypeFolder-start
                    If Not File.Exists(FileTypeFolder & FileName) And FileType = PPS.FileType.Response Then

                        'Send Email
                        _Mailer.SendEmail(OrgId, _Helper.MailTo, MailSubject, MailMessage)

                        'Tracd details -start
                        PPS.ExecuteSQL(_Helper.SQLConnection, _Helper.SQLTransaction, String.Empty, _Helper.GetEmailStatusSql & FileId & ",'" _
                          & FileName & "'," & EnumHelp.YesNo.Yes & ",'" & _Helper.MailTo & "'," & Helper.EmailMailType.Response)
                        'Tracd details -stop

                    End If
                    'Check if File Exists in FileTypeFolder-stop
                Next
                'Loop thro the FileType Details - Stop

            Next
            'Loop thro the File Details - Stop

        Catch ex As Exception

            _Helper.ErrorLog(OrgId, GetCurrentMethod().ToString(), ex.Message, _
                 Helper._ErrorType.Application)

        Finally

            'Force Garbage Collecter
            GC.Collect(0)

        End Try

    End Sub

End Class
