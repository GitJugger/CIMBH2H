#Region "Namespaces "

Imports MaxGeneric
Imports System.Configuration.ConfigurationManager

#End Region

Public Class Helper

#Region "Constants "

    Public Const ProgramName As String = "MaxFileResponse"

#End Region

#Region "Enumerator "

    Public Enum _Functions
        Response = 1
    End Enum

#End Region

#Region "SQL Properties "

    Public Shared ReadOnly Property SQLErrorLog() As String
        Get
            Return "MPG_Error_Log "
        End Get
    End Property

    Public Shared ReadOnly Property SQLGetProcessedFiles() As String
        Get
            Return "MPG_Get_Processed_Files "
        End Get
    End Property

    Public Shared ReadOnly Property SQLUpdateTransactionSummary() As String
        Get
            Return "MPG_Update_TransAmount_Details "
        End Get
    End Property

#End Region

#Region "Config Properties "

    Public Shared ReadOnly Property ProcessedStatus() As String
        Get
            Return AppSettings("Status_Processed")
        End Get
    End Property

    Public Shared ReadOnly Property HeaderLines(ByVal FileType As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Header_Lines"))
        End Get
    End Property

    Public Shared ReadOnly Property FooterLines(ByVal FileType As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Footer_Lines"))
        End Get
    End Property

    Public Shared ReadOnly Property ProcessedFolder(ByVal FileType As String) As String
        Get
            Return clsGeneric.NullToString(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Response_Dir"))
        End Get
    End Property

    Public Shared ReadOnly Property ProcessedExtension(ByVal FileType As String) As String
        Get
            Return clsGeneric.NullToString(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Response_Extn"))
        End Get
    End Property

    Public Shared ReadOnly Property StatusCodeStart(ByVal FileType As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Status_Code_Start"))
        End Get
    End Property

    Public Shared ReadOnly Property StatusCodeEnd(ByVal FileType As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Status_Code_End"))
        End Get
    End Property

    Public Shared ReadOnly Property StatusDescStart(ByVal FileType As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Status_Desc_Start"))
        End Get
    End Property

    Public Shared ReadOnly Property StatusDescEnd(ByVal FileType As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Status_Desc_End"))
        End Get
    End Property

    Public Shared ReadOnly Property TotalWhereCols(ByVal FileType As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Where_Cols"))
        End Get
    End Property

    Public Shared ReadOnly Property WhereColumn(ByVal FileType As String,
        ByVal Counter As String) As String
        Get
            Return clsGeneric.NullToString(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Where_Field_" & Counter))
        End Get
    End Property

    Public Shared ReadOnly Property WhereValueStart(ByVal FileType As String,
        ByVal Counter As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Where_Value_Start_" & Counter))
        End Get
    End Property

    Public Shared ReadOnly Property WhereValueEnd(ByVal FileType As String,
        ByVal Counter As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Where_Value_End_" & Counter))
        End Get
    End Property

    Public Shared ReadOnly Property StatusCodeCol(ByVal FileType As String) As String
        Get
            Return clsGeneric.NullToString(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Status_Code_Col"))
        End Get
    End Property

    Public Shared ReadOnly Property StatusDescCol(ByVal FileType As String) As String
        Get
            Return clsGeneric.NullToString(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Status_Desc_Col"))
        End Get
    End Property

    Public Shared ReadOnly Property FileIdCol(ByVal FileType As String) As String
        Get
            Return clsGeneric.NullToString(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_FileId_Col"))
        End Get
    End Property

    Public Shared ReadOnly Property StatusFlagCol(ByVal FileType As String) As String
        Get
            Return clsGeneric.NullToString(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Status_Flag_Col"))
        End Get
    End Property

    Public Shared ReadOnly Property LineLimit() As Short
        Get
            Return clsGeneric.NullToShort(AppSettings("Line_Limit"))
        End Get
    End Property

    Public Shared ReadOnly Property UpdatedExtension() As String
        Get
            Return clsGeneric.NullToString(AppSettings("Updated_Extn"))
        End Get
    End Property

    Public Shared ReadOnly Property GenerateReport(ByVal FileType As String) As Short
        Get
            Return clsGeneric.NullToShort(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Generate_Report"))
        End Get
    End Property

    Public Shared ReadOnly Property ReportFolder(ByVal FileType As String) As String
        Get
            Return clsGeneric.NullToString(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Report_Dir"))
        End Get
    End Property

    Public Shared ReadOnly Property ReportLineLength(ByVal FileType As String) As Integer
        Get
            Return clsGeneric.NullToInteger(AppSettings(Replace(FileType, " ",
                  clsGeneric.AddUnderScore()) & "_Report_Line_Length"))
        End Get
    End Property

    Public Shared ReadOnly Property ErrorExtension() As String
        Get
            Return clsGeneric.NullToString(AppSettings("Error_Extn"))
        End Get
    End Property

#End Region

#Region "Column Properties "

    Public Shared ReadOnly Property ColFileId() As String
        Get
            Return "File_Id"
        End Get
    End Property

    Public Shared ReadOnly Property ColOrgId() As String
        Get
            Return "Org_Id"
        End Get
    End Property

    Public Shared ReadOnly Property ColFileName() As String
        Get
            Return "File_Name"
        End Get
    End Property

    Public Shared ReadOnly Property ColFileType() As String
        Get
            Return "File_Type"
        End Get
    End Property

    Public Shared ReadOnly Property ColFileTypeId() As String
        Get
            Return "FileType_Id"
        End Get
    End Property

    Public Shared ReadOnly Property ColTableName() As String
        Get
            Return "Table_Name"
        End Get
    End Property

#End Region

End Class
