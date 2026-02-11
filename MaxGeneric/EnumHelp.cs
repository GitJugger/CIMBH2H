//******************************************************************
//Class Name     :   Enum
//Prog Id        :   MaxGeneric.Enum
//Purpose        :   Enumerators Help functions
//Author         :   Sujith Sharatchandran - T-Melmax Sdn Bhd
//Created        :   28/02/2006
//******************************************************************
using System;

namespace MaxGeneric
{
	/// <summary>
	/// All Enumerators delcared here
	/// </summary>
	public class EnumHelp
	{
		//for FormHelp.SetAttribute Function
		public enum Attribute {Readonly,Visible,Enabled}

		//for File Status Update
        public enum FileStatus
        {
            Pending = 0, Reviewed = 1, Authorized = 2,
            Submitted = 3, Successful = 4, Rejected = 5, Revised = 6,
            Hashed = 7, Pushed = 8, Crypted = 9, Processed = 10, Blocked = 11,
            Returned = 12, Failed = 13, Created = 14, Calculated = 15,
            Return_Created = 21, Return_Failed = 16, Done = 17,
            Stop_Payment = 18, External_Authorized = 19,
            Payment_Updated = 20, Output_Created = 22, PaymentDate = 23,
            Send_Statutory = 24
        }

		//for file workflow status
		public enum WorkflowStatus {Reserved = 1,Blocked = 2,
							Rejected = 3,Done = 4}

		//for content type
		public enum ContentType {Header = 1,Body = 2,Footer = 3, Body_Trailer = 4, Invoice = 5}

		//for adjustment flag
		public enum Adjustment {Increased = 0,Decreased = 1,Exact = 2}

		//Function Type
		public enum FunctionType {Adjustment = 0,Payment = 1,Inquiry = 2,
            Agency = 3,Collection = 4}

		//Lingual Parent
		public enum LingualParent {Title,Action,Status,Validation,Label}

		//File Listing
		public enum FileListing {Available = 0,Reserved = 1}

		//Status
		public enum LingualChild {Success,Failed,Required}

		//User Role
		public enum UserRole {System_Administrator = 0,System_Authorizer = 1,
			DataEntry = 2,Reviewer = 3,Authorizer = 4,Inquiry = 5,
            External_Authorizer = 6,Report_Viewer = 7,File_Manager = 8}

		//Module Description
		public enum ModuleDesc {Group_Creation = 0,Group_Modify = 1,
			User_Creation = 2,User_Modify = 3}

		//filler Type
		public enum FillerType {Prefix = 0,Suffix = 1}

		//Filler Characters
		public enum FillerChar {Zero = 0,Space = 1}

		//record type used for adjustments
		public enum RecordType {Save = 0,Delete = 1}

		//error type
		public enum ErrorType {Amount,Duplicate,Mandatory}

		//Body Fields Operator
		public enum FieldOperator {None = 0,Default = 1,Sum = 2,
			Subtract = 3,Max = 4,Min = 5,Count = 6,Concate = 7,Field_Sum = 8,
            Field_Subtract = 9,Distinct = 10, Count_Greater = 11}

		//Data Type
		public enum DataType {Numeric = 1,Character = 2,
			AlphaNumeric = 3,Currency = 4}

		//Predefined Options
		public enum OptionType 
        {
            None = 0,Account_Number = 1,Account_Name = 2,Total_Amount = 3,
			Credit_Amount = 4,Payment_Date = 5,Date_Field = 6,Hashtotal = 7,
			Record_Count = 8,File_Name = 9,Identifier = 10,IBG_Routing_No = 11,
			Paid_Amount = 12, Reference_ID = 13,Paid_Transaction = 14,
			Credit_Bank_Code = 15,Response_Status = 16,Primary_Key = 17,Organization_Code = 18,
			HashTotal_EON = 19,HashTotal_RHB = 20,Agent_Code = 21,Agent_Name = 22,Card_Holder = 23,
            IC_No = 24,Organization_Name = 25,Agent_Product = 26,Commission_Amount = 27,
            Approval_Date = 28,Cancel_Date = 29,Cancel_Condition = 30,Distinct_Filter = 31,
            HashTotal_RHB_IBG = 32,HashTotal_MBB = 33,Commission_Field = 34,
            Debit_Bank_Code = 37, HashTotal_RHB_FPX = 38,Creation_Date = 39,
            Debit_Amount = 40,Payment_Indicator = 41,Debit_Account_Number = 42,Debit_Account_Name = 43,
            Transaction_Identifier = 44,Service_Charge = 46,Unique_Id = 47,
            Transaction_Charge = 48,IBG_Transaction_Charge = 49,HashTotal_MBF_Collection = 50,
            HashTotal_TMX = 51,Sequence_Number = 52,Total_File_Lines = 53,Serial_Number = 54,
            ISO_Response_Code = 55,CheckDigit_EPF = 56,CheckDigit_SOCSO = 57,
            Response_Error_Code = 58,Annual_Fees = 59,HashTotal_MBB_Enrollment = 60,
            Condition_Field = 61,Response_Error_Desc = 62,MD5_Record = 63,Remove_InvalidChars = 64,
            File_Name_Extn = 65,RecordType_Header = 66,RecordType_Body = 67,RecordType_Footer = 68,
            HashTotal_MBB_EPF = 69,HashTotal_MBB_SOCSO = 70,HashTotal_MBB_IRB = 71,
            HashTotal_MBB_ZAKAT = 72,CheckDigit_IRB = 73,Employer_Contribution = 74,
            Employee_Contribution = 75, Employer_SOCSO_No = 76, Employee_SOCSO_No = 77,
            Employer_EPF_No = 78, Employee_EPF_No = 79, Employee_IRB_No = 80, Employer_IRB_No = 81,
            IRB_WifeCode = 82,PCB_Amount = 83,CP38_Amount = 84,Employer_ZAKAT_No = 85,Customer_Code = 86,
            HashTotal_TMX_EPF = 87, HashTotal_TMX_SOCSO = 88, HashTotal_TMX_LHDN = 89,
            Record_Count_Greater = 90, HashTotal_TMX_ZAKAT = 91,Beneficiary_Email = 92,
            Beneficiary_Mobile = 93, Id_Type = 94, Employee_Wages = 95, HashTotal_BIMB = 96,
            IC_Check = 97, RecordType_Invoice = 98,Parent_Reference = 99, Child_Reference = 100,
            Notify_Status = 101, HashTotal_RHB_AutoDebit = 102, MobileNumber_Validate = 103
        }

        //Hash Totals
        public enum HashTotalType {None = 0,HashTotal_RHB_IBG = 32, 
            HashTotal_EON = 19,HashTotal_RHB = 20, HashTotal_RHB_FPX = 38,
            HashTotal_MBF_Collection = 50, HashTotal_MBB = 33,
            HashTotal_TMX = 51, HashTotal_MBB_Enrollment = 60, 
            HashTotal_MBB_EPF = 69, HashTotal_MBB_SOCSO = 70,
            HashTotal_MBB_IRB = 71,HashTotal_MBB_ZAKAT = 72,
            HashTotal_TMX_EPF = 87, HashTotal_TMX_SOCSO = 88,
            HashTotal_TMX_LHDN = 89, HashTotal_TMX_ZAKAT = 91,
            HashTotal_BIMB = 96, HashTotal_RHB_AutoDebit = 102
        }

		//Payment Methods
		public enum PaymentMethod{Single_Bank = 1,IBG_Bank = 2,
            Multiple_Bank = 3,RENTAS_Bank = 4, Statutory_Payment = 5,
            Single_IBG_Bank = 6, Statutory_Collection = 7, Statutory = 8}

		//File Formats
		public enum FileFormat{Text = 1,Delimited = 2,Excel = 3}

		//File Types
		public enum FileType{Input = 1,Output = 2,Response = 3,Push = 4,
            Pull = 5,Agent = 6,Summary = 7,Return = 8,Service_Share = 9}

		//FTP Zone
		public enum FTPZone{Internal = 1,External = 2}

		//Delimiter Type
		public enum Delimiter{None = 0,Comma = 44,Pipe = 124, Caret = 94, Tilde = 126,
        NewLine = 10, CarriageReturn = 13}

		//FTP Type
		public enum FTPType{Push = 1,Pull = 2}

        //file type source
        public enum FileSource {Local = 1,FileTransfer = 2}

        //FTP Transfer Type
        public enum TransferMode{Binary = 1,ASCII = 2}

		//HashTransfer
		public enum HashTransfer{Hash = 1,Encrypt = 2,Decrypt = 3,
            Push = 4,Pull = 5,Staging = 6}

		//Limit Operator
		public enum LimitOperator{Lesser = 1,Greater = 2,Equals = 3}

		//Programs
		public enum Programs
        {
            None = 0,CIMB_Cryption = 1,CIMB_Hash = 2,
            EON_Cryption = 3,EON_Hash = 4,BMMB_Cryption = 5,BMMB_Hash = 6,
            InHouse_FTP = 7,EON_FTP = 8,Dial_Up = 9,WinSCP3 = 10,
            DialUp_CoreFtp = 11, CoreFtp = 12, MD5_Hash = 13, 
            HLB_Cryption = 14, HLB_Ibg_Cryption = 15, HLB_Rentas_Cryption = 16
        }

        //Industry Type
        public enum Industry {Credit_Cards = 1}

        //Invoicing
        public enum Invoicing {Daily = 1,Weekly = 2,Monthly = 3,Fortnightly = 4}

        //Status
        public enum Status {Active = 1,Inactive = 2,Cancelled = 3}

        //Table Column
        public enum TableColumn {Table_List = 1,Table_Columns = 2}

        //Product Range
        public enum ProductRange {Amount = 1, Unit = 2,Day = 3}

        //Product Commission
        public enum ProductCommission {Percentage = 1,Fixed = 2}

        //Commission Type
        public enum CommissionType {Tree = 1,Parallel = 2}

        //Commission Charge
        public enum CommissionCharge {Exclude = 1,Include = 2}

        //Command Buttons
        public enum CommandButton {Add = 1,Update = 2,Delete = 3,View = 4}

        //Yes No
        public enum YesNo {None = 0,No = 1,Yes = 2}

        //Service Type
        public enum ServiceType {None = 0,Transaction_Charge = 1,
            Commission_Field = 2,Annual_Fees = 3}

        //Service Method
        public enum ServiceMethod {Fixed = 1, Percentage = 2}

        //Transaction Type
        public enum TransactionType
        {
            None = 0, Credit = 1, Debit = 2, EPF = 3,
            SOCSO = 4, IRB = 5, ZAKAT = 6, InterBankGiro = 7, EPF_Payment = 8,
            SOCSO_Payment = 9, LHDN_Payment = 10, ZAKAT_Payment = 11,
            EPF_Collection = 12, SOCSO_Collection = 13, LHDN_Collection = 14, 
            ZAKAT_Collection = 15,Statutory_Submission = 16
        }

        //Transaction Status
        public enum TransactionStatus { None = 0, All = 1, Successful = 2, 
            Rejected = 3, Successful_Rejected = 4 }

        //Product Type
        public enum ProductType { Agency_Payment = 5, Host2Host = 6,
            MaxPayroll = 7, Enrollment = 8}

        //Mail Format
        public enum MailFormat { HTML = 1, TEXT = 2}

        //Mail Priority
        public enum MailPriority {Low = 1, Normal = 2,High = 3}

        //Max Stage Functions
        public enum MaxStage { SendFile = 1, GetFile = 2, CustomerFolder = 3,
        Host2Host = 4, AutoUpload = 5, SFTPCustomer = 6}

        //Upload Failed Code
        public enum UploadFailed
        {
            Invalid_PaymentDate = 1, Invalid_HashTotal = 2,
            Invalid_TotalAmount = 3, Invalid_FileContents = 4,Invalid_TotalTrans = 5
        }

        public enum FileSentMode {None = 0, Email = 1, 
            FileTransfer = 2, Both = 3}

        public enum AmountCheckSymbols {Equal = 0, Greater = 1, Lesser = 2, 
            GreaterEqual = 3, LesserEqual = 4, Between = 5 }

        public enum MpgUserRoles 
        { 
            Customer_Admin = 1, 
            Customer_Auth = 2, 
            Uploader = 3,
            Reviewer = 4,
            Approver = 5,
            Interceptor = 6 
        }

        public enum MpgServiceType
        {
            NONE = 0,
            PAYMENT = 1,
            EPF = 2,
            SOCSO = 3,
            LHDN = 4,
            ZAKAT = 5,
            COLLECTION = 6,
            IBG = 7
        }

        public enum FileChanges
        {
            File_Status = 1,
            Payment_Date = 2
        }

        public enum GenerationType
        {
            Collection = 1,
            Statutory = 2,
            Payment = 3
        }

        public enum NotifyType
        {
            None = 0, SMS = 1,
            Email = 2, SMS_Email = 3
        }

	}
}

