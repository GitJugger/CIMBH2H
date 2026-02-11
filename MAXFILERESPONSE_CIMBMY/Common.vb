#Region "NameSpaces "

Imports MaxGeneric
Imports MaxModule
Imports System.IO
Imports System.Reflection.MethodBase

#End Region

Public Class Common

#Region "Global Declarations "

    'Create Instances - Start
    Private _Helper As New Helper()
    Private _DataBase As New MaxModule.DataBase()
    'Create Instances - Stop

#End Region

#Region "Error Log "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Error Log
    'Created        : 11/08/2012
    Public Sub ErrorLog(ByVal ErrorModule As String, ByVal ErrorMessage As String)

        'Build SqlStatement - Start
        Dim SqlStatement As String = Helper.SQLErrorLog & 0
        SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(
            Helper.ProgramName & clsGeneric.AddDot() & ErrorModule)
        SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(
            clsGeneric.ReplaceInvalidSQLChars(ErrorMessage))
        'Build SqlStatement - Stop

        'Track Error log
        Call _DataBase.ExecuteSQL(SqlStatement)

    End Sub

#End Region

#Region "Get Processed Files "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Processed Files
    'Created        : 11/08/2012
    Public Function GetProcessedFiles() As DataTable

        'Build SqlStatement - Start
        Dim SqlStatement As String = Helper.SQLGetProcessedFiles & Helper.ProcessedStatus
        'Build SqlStatement - Stop

        'get processed file details
        Return _DataBase.GetData(SqlStatement)

    End Function

#End Region

#Region "Get Array Length "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To Set the Array Length
    'Created        : 12/08/2012
    Public Function SetArrayLength(ByVal TotalLines As Integer) As Short

        'Variable Declaration - Start
        Dim StartDigits As Short = 0, DecimalDigits As Short = 0
        Dim DivideResult As Decimal = 0, ArrayLength As Short = 0
        'Variable Declaration - Stop

        Try

            'Divide Line Lmit with total number of lines - Start
            DivideResult = clsGeneric.NullToDecimal(TotalLines) /
                clsGeneric.NullToInteger(Helper.LineLimit)
            'Divide Line Lmit with total number of lines - Stop

            ArrayLength = Math.Round(DivideResult)

            'Check the division contain any decimal or Not
            'If clsGeneric.GetRepeatCount(DivideResult, clsGeneric.AddDot()) > 0 Then

            '    'Get the Value before decimal - Start
            '    StartDigits = clsGeneric.NullToShort(Mid(DivideResult,
            '        1, DivideResult.IndexOf(clsGeneric.AddDot())))
            '    'Get the Value up to decimal - Stop

            '    'get the value after decimal - Start
            '    DecimalDigits = clsGeneric.NullToShort(Mid(DivideResult,
            '        DivideResult.IndexOf(clsGeneric.AddDot()) + 2, 2))
            '    'get the value after decimal - Stop

            '    'check if division does't have reminder and value > 1 - Start
            '    If DecimalDigits = 0 And StartDigits > 1 Then
            '        ArrayLength = StartDigits - 1
            '    Else
            '        ArrayLength = StartDigits
            '    End If
            '    'check if division does't have reminder and value > 1 - Stop

            'Else
            '    'Return Division Result minus 1, since index starts from 0
            '    ArrayLength = clsGeneric.NullToInteger(DivideResult) - 1
            'End If

            Return ArrayLength

        Catch ex As Exception

            'Log Error
            Call ErrorLog(GetCurrentMethod.ToString(), ex.Message)

            Return False

        End Try

    End Function

#End Region

#Region "Get Position Value "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : get Position value from text file
    'Created        : 17/03/2008
    Public Function GetPositionValue(ByVal LineContent As String, _
        ByVal StartPosition As Short, ByVal EndPosition As Short, _
        ByVal ColumnPosition As Short, ByVal Delimiter As Short) As String

        'Variable Declarations - Start
        Dim MidLength As Integer = (EndPosition - StartPosition) + 1
        Dim LineContentLength As Integer = Len(LineContent), LineColumns As String() = Nothing
        'Variable Declarations - Stop    

        Try
            'Get Data for given Position Details - Start
            If LineContentLength > MidLength And (StartPosition > 0 And EndPosition > 0) Then

                'Get Fixed Position Value
                Return Mid(LineContent, StartPosition, (EndPosition - StartPosition) + 1)

            ElseIf (StartPosition = 0 And EndPosition = 0) And ColumnPosition > 0 Then

                'Get Columns as Array - Start
                LineColumns = clsGeneric.SplitString(LineContent, _
                    Chr(Delimiter).ToString())
                'Get Columns as Array - Stop

                'Check Column Position - Start
                If ColumnPosition <= LineColumns.Length Then
                    'Get Column Index value
                    Return clsGeneric.NullToString(LineColumns(ColumnPosition - 1))
                End If
                'Check Column Position - Stop

            End If
            'Get Data for given Position Details - Start

            Return String.Empty

        Catch ex As Exception

            'log error
            Call ErrorLog(GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        End Try

    End Function

#End Region

#Region "Stream Reader Destruct "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Destroy Stream Reader
    'Created        : 17/03/2008
    Public Sub DestroyStreamReader(ByVal _StreamReader As StreamReader)

        If Not _StreamReader Is Nothing Then

            _StreamReader.Close()
            _StreamReader = Nothing

        End If

    End Sub

#End Region

#Region "Rename File "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Rename File
    'Created        : 17/03/2008
    Public Sub RenameFile(ByVal CurrentFileName As String,
        ByVal NewFileName As String, ByVal DeleteFile As Boolean)

        Try

            'Rename File
            Call File.Move(CurrentFileName, NewFileName)

            'check if old file to be deleted - Start
            If File.Exists(NewFileName) And DeleteFile Then
                Call File.Delete(CurrentFileName)
            End If
            'check if old file to be deleted - Stop

        Catch ex As Exception

            'log error
            Call ErrorLog(GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

End Class
