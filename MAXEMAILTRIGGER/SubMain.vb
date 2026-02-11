#Region "NameSpaces "

Imports MaxMiddleware
Imports System.Reflection.MethodBase

#End Region

Public Class SubMain

#Region "Main "

    Public Shared Sub Main()

        'Insatnces Declaration - Start
        Dim _Helper As New Helper()
        Dim _CheckFiles As New CheckFiles()
        'Insatnces Declaration - Stop

        'Varable Declaration 
        Dim ArrayElement As Object = Nothing, CommandArgs As String() = Nothing

        'ArrayElement = "Report"
        Try

            'ArrayElement = "Outward"
            'Get the Command Arguments from Exe
            CommandArgs = System.Environment.GetCommandLineArgs()

            'Check the Command Argument
            ArrayElement = (IIf(CommandArgs.Length > 1, CommandArgs(1), String.Empty))

            'If Has array Eliments - Start
            If Not MaxMiddleware.Helper.IsBlank(ArrayElement) Then

                'if  output File-start
                If ArrayElement.ToString() = PPS.FileType.Outward.ToString() Then
                    _CheckFiles.GetGeneratedFiles(PPS.FileType.Outward)
                End If
                'if  output File-stop

                'if  Response File-start
                If ArrayElement.ToString() = PPS.FileType.Response.ToString() Then
                    _CheckFiles.GetGeneratedFiles(PPS.FileType.Response)
                End If
                'if  Response File-stop

                'if  Response File-start
                If ArrayElement.ToString() = "Report" Then

                    Dim _Report As New Report()
                    _Report.HostReport()

                End If

            End If
            'If Has array Eliments - Stop

        Catch ex As Exception

            'log error - Start
            Call _Helper.ErrorLog(0, GetCurrentMethod().ToString(), ex.Message, _
                 Helper._ErrorType.Application)
            'log error - Stop

        Finally

            'Force gorbage collection
            Call GC.Collect(0)

        End Try

    End Sub

#End Region

End Class
