#Region "NameSpaces "

Imports System
Imports System.IO
Imports MaxGeneric
Imports System.Text
Imports MaxMiddleware
Imports System.Reflection.MethodBase
Imports System.Configuration.ConfigurationManager
#End Region

Public Class Report

#Region " Global Declarations "

    Private _Helper As New Helper()
    Private _Mailer As New Mail()

#End Region

#Region " Report function "


    Public Sub HostReport()

        'Variable declaration-start
        Dim FileNotFoundEmail As Short = 0
        Dim ReportFolderpath As String = Nothing, Counter As Integer = 0
        Dim FileName As String = Nothing, OrgId As Integer = 0, IsMailSent As Boolean = False
        Dim FileTypeId As Short = Nothing, OrgStart As Short = 0
        Dim OrgEnd As Short = 0, FileExtn As String = Nothing
        Dim FileDetailsSQl As String = Nothing, FileId As Integer = 0
        Dim FileType As Short = 0, OrgName As String = Nothing
        Dim MailSubject As String = Nothing, MailMessage As String = Nothing
        Dim SourceFile As String = Nothing, FileTypeSQL As String = Nothing
        Dim FileTypeName As String = Nothing, InputFileType_Id As Short = 0
        Dim UploadDate As String = 0, OrgEmails As String = Nothing
        Dim BankUserEmail As String = Nothing, ReportMailBody As String = Nothing
        Dim InputFileTypeName As String = Nothing, SqlStatement As String = Nothing
        Dim ReportDownLoadPath As String = Nothing, FileMovingMail As Short = 0
        Dim MailTriggerdays As Short = 0, CatchMessage As String = Nothing
        'Variable declaration-stop

        'Instances declaration-start
        Dim FileDetails As DataTable = Nothing, _DataRow As DataRow = Nothing
        Dim FileTypeDetails As DataTable = Nothing, DetailsDataRow As DataRow = Nothing
        'Instances declaration-stop

        Try

            'Build Sql statement-start
            FileTypeSQL = _Helper.SqlGetReportFiles
            'Build Sql statement-stop

            'Get the files to Trigger an Email-start
            FileDetails = PPS.GetData(FileTypeSQL, _Helper.SQLConnection, _Helper.SQLTransaction)
            'Get the files to Trigger an Email-stop

            'Loop thro the File Details - Start
            For Each _DataRow In FileDetails.Rows

                FileTypeId = clsGeneric.NullToShort(_DataRow(_Helper.ColFileType_Id))
                FileTypeName = clsGeneric.NullToString(_DataRow(_Helper.ColFileName))
                ReportFolderpath = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeReportFolder))
                ReportDownLoadPath = clsGeneric.NullToString(_DataRow(_Helper.ColReportDownloadFolder))
                OrgStart = clsGeneric.NullToShort(_DataRow(_Helper.ColOrgStart))
                OrgEnd = clsGeneric.NullToShort(_DataRow(_Helper.ColOrgEnd))
                MailTriggerdays = clsGeneric.NullToShort(_DataRow(_Helper.ColMailTriggerDays))
                FileExtn = clsGeneric.NullToString(_DataRow(_Helper.ColFileExtn))
                FileMovingMail = clsGeneric.NullToShort(_DataRow(_Helper.ColFileMovingMail))
                FileNotFoundEmail = clsGeneric.NullToShort(_DataRow(_Helper.ColFileNotFound))

                'Build FileDetails SQL-start
                FileDetailsSQl = _Helper.SqlGetFileTypeReportFolder & FileTypeId & "," & MailTriggerdays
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
                    UploadDate = MaxGeneric.clsGeneric.NullToString(DetailsDataRow(_Helper.ColUploadDate))
                    'Get Values - Stop               

                    'Reset values
                    OrgEmails = ""
                    OrgName = ""
                    CatchMessage = ""

                    'Build sql statement
                    SqlStatement = _Helper.SqlGetCommon & "FileType_Name_FileTypeId " & ", " & InputFileType_Id

                    InputFileTypeName = PPS.SQLScalarValue(_Helper.SQLConnection, _Helper.SQLTransaction, String.Empty, SqlStatement)

                    'If directory exists-start
                    If Directory.Exists(ReportFolderpath) Then

                        SourceFile = ReportFolderpath & FileName & FileExtn

                        'If file exist -start
                        If File.Exists(SourceFile) Then

                            ''if Need to send mail when moving file - Stop
                            IsMailSent = SendEmail(OrgId, OrgEmails, FileId, FileType, FileTypeName, InputFileType_Id, FileMovingMail, _
                                                                        Helper.MailType.FileExist, InputFileTypeName)

                            'Send Mail-start
                            If IsMailSent Then

                                'Move file to Download folder-start
                                If File.Exists(SourceFile) Then
                                    File.Move(SourceFile, ReportDownLoadPath & FileName & FileExtn)
                                End If
                                'Move file to Download folder-stop

                                'Track the status
                                PPS.ExecuteSQL(_Helper.SQLConnection, _Helper.SQLTransaction, CatchMessage, _Helper.GetEmailStatusSql & FileId & ",'" _
                                & FileName & "'," & EnumHelp.YesNo.Yes & ",'" & OrgEmails & "'," & Helper.EmailMailType.ReportExist)

                            End If
                            'Send Mail-start  

                        Else

                            ' If mail need to send if no file - Start
                            If FileNotFoundEmail = EnumHelp.YesNo.Yes Then
                                IsMailSent = SendEmail(OrgId, OrgEmails, FileId, FileType, FileTypeName, InputFileType_Id, _
                                                       FileMovingMail, Helper.MailType.FileNotExist, InputFileTypeName)

                                If IsMailSent Then

                                    'Track the status
                                    PPS.ExecuteSQL(_Helper.SQLConnection, _Helper.SQLTransaction, CatchMessage, _Helper.GetEmailStatusSql & FileId & ",'" _
                                    & FileName & "'," & EnumHelp.YesNo.Yes & ",'" & OrgEmails & "'," & Helper.EmailMailType.ReportNotExist)

                                End If

                            End If
                            ' If mail need to send if no file - Stop

                        End If
                        'If file exist -stop
                      
                    End If
                    'If directory exists-stop

                Next
                'Loop thro the FileType Details - Stop 

            Next
            'Loop thro the File Details - Stop

        Catch ex As Exception

            'log error - Start
            Call _Helper.ErrorLog(OrgId, GetCurrentMethod().ToString(), ex.Message, _
                 Helper._ErrorType.Application)
            'log error - Stop
        Finally

            'Force Garbage Collecter
            GC.Collect(0)
        End Try


    End Sub

#End Region

#Region "Move file and Send Email "

    Private Function SendEmail(ByVal OrgId As Integer, ByRef OrgEmails As String, ByVal FileId As Integer, ByVal FileType As Short,
                               FileTypeName As String, InputFileType_Id As Short, ByVal FilemovingMail As Short, ByVal MessageType As Short,
                                                            InputFileTypeName As String) As Boolean

        Dim MailMessage As String = Nothing, MailSubject As String = Nothing
        Dim ReportMailBody As String = Nothing, IsMailSent As Boolean = False
        Dim BankUserEmail As String = Nothing, OrgName As String = Nothing
        Dim CatchMessage As String = Nothing

        'if Need to send mail when moving file - Start

        '  If FilemovingMail = EnumHelp.YesNo.Yes Then

        'Get the Organization details based on OrgId-start
        _Helper.GetOrgEmailIds(OrgId, OrgEmails, BankUserEmail, OrgName)
        'Get the Organization details based on OrgId-stop

        'Build Mail Body-start
        MailMessage = _Helper.GetMailMessage(OrgId, FileId, FileType, _
                             FileTypeName, InputFileType_Id, OrgName)

        'Get filename based on the fileTye-id
        ReportMailBody = _Helper.GetReportMailMessage(InputFileTypeName, MessageType)

        MailMessage = ReportMailBody & MailMessage

        'Build Mail Subject-start
        MailSubject = _Helper.GetReportMailSubject(InputFileTypeName, MessageType)
        'Build Mail Subject-stop

        'Sent Mail Start
        IsMailSent = _Mailer.SendEmail(OrgId, OrgEmails, MailSubject, MailMessage)

        'Else

        'IsMailSent = True

        'End If
        'if Need to send mail when moving file - Stop

        Return IsMailSent

    End Function

#End Region

End Class
