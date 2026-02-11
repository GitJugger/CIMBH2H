#Region "NameSpaces "

Imports MaxGeneric
Imports System.Reflection.MethodBase

#End Region

Public Class Main

#Region "Sub Main "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Sub Main
    'Created        : 11/08/2012
    Public Shared Sub Main()

        'Create Instances
        Dim _Common As New Common()

        'Variable Decalarations
        Dim CommandArgs As String() = Nothing, ArrayElement As Object = Nothing

        Try

            'Get Command Arguments
            'CommandArgs = Environment.GetCommandLineArgs()

            'get the first element of the command arguments
            'ArrayElement = IIf(CommandArgs.Length > 1, CommandArgs(1), String.Empty)

            'If ArrayElement = Helper._Functions.Response.ToString() Then

            Dim _Response As New Response
            Call _Response.GetProcessedFiles()

            'End If

            'if has command args - start
            'If Not FormHelp.IsBlank(ArrayElement) Then

            '    'Do As requested action - Start
            '    'If ArrayElement = Helper._Functions.Response.ToString() Then

            '    '    Dim _Response As New Response
            '    '    Call _Response.GetProcessedFiles()

            '    'End If
            '    'Do As requested action - Stop

            'End If

        Catch ex As Exception

            'Log Error
            Call _Common.ErrorLog(GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

End Class
