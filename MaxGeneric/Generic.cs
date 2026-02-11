#region NameSpaces 

using System;
using System.IO;
using System.Web;
using System.Text;
using System.Data;
using System.Diagnostics;
using System.Configuration;
using System.Globalization;
using System.Data.SqlClient;
using Microsoft.VisualBasic;
using System.Text.RegularExpressions;

#endregion

namespace MaxGeneric
{
	public class clsGeneric
	{
		#region Global variables 

		//global variables declarations	
		public static SqlConnection cnnSQLServer;
		public static SqlTransaction trnSQLServer;

        protected string _CryptText;
        protected int[] arrBox = new int[256];
        protected int[] arrKey = new int[256];

		#endregion

        #region Property 

        private string CryptText
        {
            set { _CryptText = value; }
            get { return _CryptText; }
        }

        public static bool SQLConnNotEncrypted
        {
            get
            {
                return FormHelp.IsBlank(NullToString(
                    ConfigurationManager.AppSettings["Key"]));
            }
        }

        private static string LogFileDirectory
        {
            get
            {
                return NullToString(ConfigurationManager.AppSettings["LOGFILE_PATH"]);
            }
        }

        private static string ErrorLogStoredProc
        {
            get
            {
                if (ConfigurationManager.AppSettings["ERROR_LOG"] != null)
                { return ConfigurationManager.AppSettings["ERROR_LOG"].ToString(); }
                else { return string.Empty; };
            }
        }

        private static string LogFileName
        {
            get
            {
                return String.Format("{0:dd}", DateTime.Today.Day.ToString()) +
                    String.Format("{0:MM}", DateTime.Today.Month.ToString()) +
                    String.Format("{0:yyyy}", DateTime.Today.Year.ToString()) + ".log";
            }
        }

        public static short SQLConnectionTimeOut
        {
            get
            {
                if (NullToShort(ConfigurationManager.AppSettings["TIMEOUT"]) == 0)
                {
                    return 30;
                }
                else
                {
                    return NullToShort(ConfigurationManager.AppSettings["TIMEOUT"]);
                }
            }
        }

        #endregion
         
		#region Write to event log 

		//Procedure Name	: prcWriteToLog()
		//Arguments			: N/A
		//Purpose			: To write error message to event log
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 12/12/2005
		public static void prcWriteToLog(string strEventLogEntry)
		{
			try
			{
				// Create the source, if it does not exist.
				if(!EventLog.SourceExists("MaxGeneric"))
				{
					EventLog.CreateEventSource("MaxGeneric","MaxGenericLog");
				}

				// Create an EventLog instance and assign its source.
				EventLog logMaxGeneric = new EventLog();
				logMaxGeneric.Source = "MaxGeneric";

				//Write error message to the event log.
				logMaxGeneric.WriteEntry(strEventLogEntry);
				
			}
			catch(Exception)
			{
			}
			finally
			{
				//force garbage collection
				GC.Collect();
			}
		}

		#endregion

		#region Numeric Check 

		//Procedure Name	: IsNumeric()
		//Arguments			: ValueToCheck
		//Purpose			: To Check if the given string contains only Numeric
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 19/06/2006
		public static bool IsNumeric(object ValueToCheck)
		{
			try
			{
				if(ValueToCheck == null)
					return false;

				Int64.Parse(ValueToCheck.ToString(),NumberStyles.Any,
					NumberFormatInfo.CurrentInfo);
				
				return true;
			}
			catch(Exception)
			{
				return false;
			}
		}

		#endregion

        #region Date Check 

        //Purpose			: To Check if the given string is a valid date
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 19/06/2006
        public static bool IsDate(object ValueToCheck)
        {
            try
            {
                if (ValueToCheck == null)
                    return false;

                DateTime.Parse(ValueToCheck.ToString());

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

		#region Convert to Int 

		//Procedure Name	: ConvertToInt()
		//Arguments			: ValueToConvert
		//Purpose			: To Convert the given object to Integer
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 19/06/2006
		public static int ConvertToInt(object ValueToConvert)
		{
			try
			{
				if(ValueToConvert == null)
					return 0;

				int NumericValue = int.Parse(ValueToConvert.ToString(),NumberStyles.Any,
					NumberFormatInfo.CurrentInfo);

				return NumericValue;
			}
			catch(Exception)
			{
				return 0;
			}
		}

		#endregion

		#region Currency Check 

		//Procedure Name	: IsCurrency()
		//Arguments			: ValueToCheck
		//Purpose			: To Check if the given string is currency value
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 19/06/2006
		public static bool IsCurrency(object ValueToCheck)
		{
			try
			{
				if(ValueToCheck == null)
					return false;

				decimal CurrencyValue = decimal.Parse(ValueToCheck.ToString(),NumberStyles.Currency,
					NumberFormatInfo.CurrentInfo);

				return true;
			}
			catch(Exception)
			{
				return false;
			}
		}

		#endregion

		#region Character Check 

		//Procedure Name	: IsCharacter()
		//Arguments			: ValueToCheck
		//Purpose			: To Check if the given string contains only Character
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 19/06/2006		
		public static bool IsCharacter(object ValueToCheck)
		{
			try
			{
				if(ValueToCheck == null)
					return false;

				string CheckValue = ValueToCheck.ToString().Trim();
				int Length = ValueToCheck.ToString().Trim().Length;

				//loop thro the string
				for(int Index = 0; Index < Length; Index++)
				{
					if(!Char.IsLetter(CheckValue,Index))
					{
						return false;
					}
				}

				return true;
			}
			catch(Exception)
			{
				return false;
			}
		}

		#endregion

		#region Filler 

		//Procedure Name	: Filler()
		//Arguments			: String to fill,string to prefix/suffix,Length of Prefix/Suffix String
		//Purpose			: To Suffix/Prefix the given text
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 19/06/2006
		public static string Filler(string FillText,string FillCharacter,
				int TextLength,bool Prefix)
		{
			string Filler = null;
			int FillLength = TextLength - FillText.Length;

			//loop thro the number of times fill counter
			for(int Counter = 0; Counter < FillLength; Counter++)
			{
				Filler = Filler + FillCharacter;			
			}

			if(Prefix)
				{return Filler + FillText;}
			else
				{return FillText + Filler;}
		}

		#endregion

		#region Get Count of character Repeated in string

		//Procedure Name	: GetRepeatCount()
		//Arguments			: String To Check, Character to check
		//Purpose			: Get Count of character Repeated in string
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 23/06/2006
		public static int GetRepeatCount(string TextToCheck,
            string CharacterToCheck)
		{
			//get Length of Text
			int Length = TextToCheck.Length;

			//initialise Counter
			int Count = 0;

			//loop thro the text
			for(int Index = 0; Index < Length; Index++)
			{
				//check if matches the character to check
				if(TextToCheck.Substring(Index,1) == CharacterToCheck)
				{
					//if matches, increament counter
					Count = Count + 1;
				}
			}

			return Count;
		}

		#endregion

		#region Split String

		//Purpose			: Split given string using Splitter char and return as array
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 18/09/2006
		public static string[] SplitString(string TextToSplit,string Splitter)
		{
			//define which character is seperating fields
			char[] SplitterChar = {Convert.ToChar(Splitter)};

			//return as array
			return TextToSplit.Split(SplitterChar);
		}

		#endregion

		#region Replace String

		//Purpose			: Replace the string with the given string
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 15/10/2006
		public static object ReplaceString(object TextToReplace,string OldValue,string NewValue)
		{
			if(!FormHelp.IsBlank(TextToReplace))
			{
				return TextToReplace.ToString().Replace(OldValue,NewValue);
			}
			else
			{
				return TextToReplace;
			}
		}

		#endregion

		#region String Filler
	
		//Purpose			: To Fill the given string and given filler
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 15/10/2006
		public static object StringFiller(object TextToFill,
			short RequiredLength,short FillerType,string FillerChar)
		{
			string StringToFill = TextToFill.ToString().Trim();
				
			//get the filler length
			string Filler = null;
			short FillerLength = (short)(RequiredLength - StringToFill.Length);

			//build filler string - start
			for(int Counter = 0; Counter < FillerLength; Counter++)
			{
				//concate filler character
				Filler = Filler + FillerChar;
			}
			//build filler string - stop

			//return string with filler character
			return (FillerType == (short)(EnumHelp.FillerType.Prefix) ? 
				(Filler + StringToFill) : (StringToFill + Filler));
		}

		#endregion

		#region Shell Execute 

		public static bool ShellExecute(bool UseShellExecute,
            string ProgramName,string CommandArgs)
		{
			#region Declarations 

			//create instance of Process Class
			Process _Process;

			//create instance of Proc Info Class
			ProcessStartInfo _ProcessStartInfo;

			#endregion
			
			try
			{
				_ProcessStartInfo = new ProcessStartInfo();
                _ProcessStartInfo.UseShellExecute = UseShellExecute;
				_ProcessStartInfo.FileName = ProgramName;
                _ProcessStartInfo.Arguments = CommandArgs;
                _ProcessStartInfo.CreateNoWindow = false;
                
                //start process
                _Process = Process.Start(_ProcessStartInfo);

                //wait for the command prompt to exit
                _Process.WaitForExit();

                //if exit, then kill object
                if (!_Process.HasExited)
                {
                    _Process.Kill();
                }

				return true;
			}
			finally
			{
				//force Garbage collection
				GC.Collect(0);
			}
		}

		#endregion

        #region Shell Batch Execute 

        public static bool ShellBatchExecute(bool UseShellExecute,
            string BatchFile, string CommandArgs, string WorkingDirectory,
                ref string ShellOutput, ref string ShellError)
        {
            StreamReader _StreamReader = null;

            try
            {
                Process _Process = new Process();
                ProcessStartInfo _ProcessStartInfo = new ProcessStartInfo(BatchFile, CommandArgs);
                _ProcessStartInfo.UseShellExecute = UseShellExecute;
                _ProcessStartInfo.CreateNoWindow = true;
                if (!UseShellExecute)
                {
                    _ProcessStartInfo.RedirectStandardError = true;
                    _ProcessStartInfo.RedirectStandardOutput = true;
                }
                _ProcessStartInfo.WindowStyle = ProcessWindowStyle.Hidden;

                if (!FormHelp.IsBlank(WorkingDirectory))
                {
                    _ProcessStartInfo.WorkingDirectory = WorkingDirectory;
                }

                _Process.StartInfo = _ProcessStartInfo;
                _Process.Start();

                
                if (!UseShellExecute)
                {
                    //get error - Start
                    _StreamReader = _Process.StandardError;
                    ShellError = _StreamReader.ReadToEnd();
                    //get error - Stop

                    //get output - Start
                    _StreamReader = _Process.StandardOutput;
                    ShellOutput = _StreamReader.ReadToEnd();
                    //get output - Stop
                }

                //wait for the command prompt to exit
                _Process.WaitForExit();

                //if exit, then kill object
                if (!_Process.HasExited)
                {
                    _Process.Kill();
                }

                return true;
            }
            finally
            {
                //force Garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Enable Shell Program 

        public static void EnableShellProgram(string ProgramName,ref 
            Process _Process)
        {
            try
            {
                _Process = new Process();
                _Process.EnableRaisingEvents = false;
                _Process.StartInfo.FileName = ProgramName;
                _Process.Start();
            }
            finally
            {
                //force Garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Kill Shell Program 

        public static void KillShellProgram(Process _Process)
        {
            try
            {
                _Process.Kill();
            }
            finally
            {
                //force Garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Shell Execute 

        public static bool ShellExecute(bool UseShellExecute,
            string ProgramName, string CommandArgs,string WorkingDirectory,
            ref string ShellOutput,ref string ErrorDetails)
        {
            #region Declarations 

            //create instances - Start
            Process _Process =  null;
            StreamReader _StreamReader = null;
            ProcessStartInfo _ProcessStartInfo = null;
            //create instances - Stop
            
            #endregion

            try
            {
                _ProcessStartInfo = new ProcessStartInfo();                
                _ProcessStartInfo.FileName = ProgramName;
                _ProcessStartInfo.Arguments = CommandArgs;
                _ProcessStartInfo.RedirectStandardError = true;
                _ProcessStartInfo.RedirectStandardOutput = true;
                _ProcessStartInfo.UseShellExecute = UseShellExecute;

                if (!FormHelp.IsBlank(WorkingDirectory))
                {
                    _ProcessStartInfo.WorkingDirectory = WorkingDirectory;
                }
                
                //start process
                _Process = Process.Start(_ProcessStartInfo);
                
                //get error - Start
                _StreamReader = _Process.StandardError;
                ErrorDetails = _StreamReader.ReadToEnd();
                //get error - Stop

                //get output - Start
                _StreamReader = _Process.StandardOutput;
                ShellOutput = _StreamReader.ReadToEnd();
                //get output - Stop

                //wait for the command prompt to exit
                _Process.WaitForExit();

                //if exit, then kill object
                if (!_Process.HasExited)
                {
                    _Process.Kill();
                }

                return true;
            }          

            finally
            {
                //force Garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Date Format

        //Purpose			: To Get the Date format
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 06/06/2006
        public static string GetDateFormat(string DateString,
            string DateFormat)
        {
            #region Declarations

            string DateInFormat = null;
            int Position = 0; string ReturnDate = string.Empty;
            string[] ArrPaymentDate = null; string DateOutFormat = null;

            #endregion

            #region Get Input/Output Date Format

            //Get Date In format and Date out format - start
            ArrPaymentDate = clsGeneric.SplitString(DateFormat, "#");

            if (ArrPaymentDate.Length > 0)
            {
                DateInFormat = ArrPaymentDate[ArrPaymentDate.GetLowerBound(0)].ToString();
                DateOutFormat = ArrPaymentDate[ArrPaymentDate.GetUpperBound(0)].ToString();
            }
            else
            {
                DateInFormat = DateFormat;
                DateOutFormat = DateFormat;
            }
            //Get Date In format and Date out format - stop

            #endregion

            #region Get Date For given Input Format

            //get Day position from Date format
            Position = DateInFormat.IndexOf("D");

            //get day from date string
            string Day = DateString.Substring(Position, 2);

            //get month position from date format
            Position = DateInFormat.IndexOf("M");

            //get month from date string
            string Month = DateString.Substring(Position, 2);

            //get year position from Date format
            Position = DateInFormat.IndexOf("Y");

            //get year from Date string
            string Year = DateString.Substring(Position, clsGeneric.GetRepeatCount(DateInFormat, "Y"));

            #endregion

            #region Get Date For given Output Format

            //Set initial value
            ReturnDate = DateOutFormat;

            //get Day position from Date Out format
            Position = DateOutFormat.IndexOf("D");

            //replace day 
            ReturnDate = ReturnDate.Remove(Position, 2);
            ReturnDate = ReturnDate.Insert(Position, Day);

            //get month position from date out format
            Position = DateOutFormat.IndexOf("M");

            //replace month
            ReturnDate = ReturnDate.Remove(Position, 2);
            ReturnDate = ReturnDate.Insert(Position, Month);

            //get year position from Date out format
            Position = DateOutFormat.IndexOf("Y");

            //replace year
            if (clsGeneric.GetRepeatCount(DateOutFormat, "Y") !=
                    clsGeneric.GetRepeatCount(DateInFormat, "Y"))
            {
                Year = "20" + Year;
                ReturnDate = ReturnDate.Remove(Position, clsGeneric.GetRepeatCount(DateOutFormat, "Y"));
                ReturnDate = ReturnDate.Insert(Position, Year);
            }
            else
            {
                ReturnDate = ReturnDate.Remove(Position, clsGeneric.GetRepeatCount(DateInFormat, "Y"));
                ReturnDate = ReturnDate.Insert(Position, Year);
            }

            #endregion

            return ReturnDate;
        }

        #endregion

        #region Build Payment Date 

        //Purpose			: To Build the Payment Date based on the given Format and Date
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/12/2006
        public static string BuildPaymentDate(string DateString)
        {
            if (DateString.Length == 8)
            {
                //build Payment Date
                return DateString.Substring(0, 2) + "/" + 
                    DateString.Substring(2, 2) + "/" + 
                        DateString.Substring(4, 4);
            }
            else if (DateString.Length == 6)
            {
                //build Payment Date
                return DateString.Substring(0, 2) + "/" + 
                    DateString.Substring(2, 2) + "/" + 
                        DateString.Substring(4, 2);
            }

            return string.Empty;
        }

        #endregion

        #region Build Payment Date 

        //Purpose			: To Build the Payment Date based on the given Format and Date
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/12/2006
        public static string BuildPaymentDate(string DateString, 
            string DateDelimiter)
        {
            if (DateString.Length == 8)
            {
                //build Payment Date
                return DateString.Substring(0, 2) + DateDelimiter +
                    DateString.Substring(2, 2) + DateDelimiter +
                        DateString.Substring(4, 4);
            }
            else if (DateString.Length == 6)
            {
                //build Payment Date
                return DateString.Substring(0, 2) + DateDelimiter +
                    DateString.Substring(2, 2) + DateDelimiter +
                        DateString.Substring(4, 2);
            }

            return string.Empty;
        }

        #endregion

        #region Create File 

        //Purpose			: Create File
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/04/2007
        public static void CreateFile(string FileName, bool IsAppend, string FileContents)
        {
            //create instance of StreamWriter
            StreamWriter _StreamWriter = null;

            try
            {
                _StreamWriter = new StreamWriter(FileName, IsAppend);
                _StreamWriter.WriteLine(FileContents);
                _StreamWriter.Flush();
                _StreamWriter.Close();
            }
            finally
            {
                if (_StreamWriter != null)
                {
                    _StreamWriter.Close();
                    _StreamWriter = null;
                }
            }
        }

        #endregion

        #region Create File - Data Table 

        //Purpose			: Create File from Data Table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 06/12/2009
        public static void CreateFile(string FileName, DataTable FileContents,
            bool IsAppend ,short Delimiter)
        {
            //create instances - Start
            string RowContent = null; string ColumnValue = null;
            StreamWriter _StreamWriter = null; string FileContent = null;
            //create instances - Stop

            try
            {
                //loop thro the Rows in the Data Table - Start
                foreach (DataRow _DataRow in FileContents.Rows)
                {
                    //Clear Row Content
                    RowContent = null;

                    //loop thro the Columns in the Data Row - Start
                    foreach (DataColumn _DataColumn in FileContents.Columns)
                    {
                        //get column value - Start
                        ColumnValue = clsGeneric.NullToString(
                                _DataRow[_DataColumn.ColumnName]);
                        //get column value - Stop

                        if (FormHelp.IsBlank(RowContent))
                        { RowContent = ColumnValue; }
                        else
                        { RowContent += ((char)(Delimiter)).ToString() + ColumnValue; }
                    }
                    //loop thro the Columns in the Data Row - Stop

                    //Build file contents
                    FileContent += RowContent + Environment.NewLine;
                }
                //loop thro the Rows in the Data Table - Start

                //Create File - Start
                _StreamWriter = new StreamWriter(FileName, IsAppend);
                _StreamWriter.WriteLine(FileContent);
                _StreamWriter.Flush();
                _StreamWriter.Close();
                //Create File - Stop
            }
            finally
            {
                //destroy instance - Start
                if (_StreamWriter != null)
                {
                    _StreamWriter.Close();
                    _StreamWriter = null;
                }
                //destroy instance - Stop
            }
        }

        #endregion

        #region Get Julian Date

        //Purpose			: Get Julian Date
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 24/07/2007
        public static int GetJulianDate(string DateString)
        {
            GregorianCalendar _GregorianCalendar = new GregorianCalendar();

            try
            {
                return _GregorianCalendar.GetDayOfYear(Convert.ToDateTime(DateString));
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Generate Password/AuthCode

        //Purpose			: Generate Password/AuthCode
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 03/08/2007
        public static string GeneratePassAuth(short StringLength)
        {
            //generate GUID
            string DynamicText = System.Guid.NewGuid().ToString();

            //Remove Hyphen
            DynamicText = DynamicText.Replace("-", "");

            //get only required length of characters
            return DynamicText.Substring(0, StringLength);
        }

        #endregion

        #region Encryption/Decryption 

        //Purpose			: Encryption/Decryption
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 30/01/2008
        public static string Cryption(string CryptionText)
        {
            //variable Declarations
            int TempInteger = 0; int AscValue = 0; string TempString = null;

            try
            {
                for (short Counter = 0; Counter < CryptionText.Length; Counter++)
                {
                    //get Char Code
                    char CharCode = CryptionText.Substring(
                        Counter, 1).ToCharArray()[0];

                    //Get Ascii Value
                    AscValue = Microsoft.VisualBasic.Strings.Asc(CharCode);

                    if (CharCode < 128)
                    { TempInteger = AscValue + 128; }
                    else if (CharCode > 128)
                    { TempInteger = AscValue - 128; }

                    TempString += Microsoft.VisualBasic.Strings.Chr(TempInteger).ToString();
                }

                return TempString;
            }
            finally { }
        }

        #endregion

        #region Cryption 

        //Purpose			: Encryption/Decryption Program
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 30/01/2008
        public string Crypt()
        {
            #region Declarations

            //variables
            int CryptographBy = 0;
            int ModResult = 0; int ModResult_1 = 0; int ModResult_2 = 0;
            string Cryptograph = string.Empty; int Counter = 0; int TempInteger = 0;

            #endregion

            try
            {
                SecretKey("MaxGeneric");

                //loop until reach the Cryption text - Start
                for (Counter = 1; Counter <= _CryptText.Length; Counter++)
                {
                    ModResult = (ModResult + 1) % 256;
                    ModResult_1 = (ModResult_1 + arrBox[ModResult]) % 256;
                    TempInteger = arrBox[ModResult];
                    arrBox[ModResult] = arrBox[ModResult_1];
                    arrBox[ModResult_1] = TempInteger;
                    ModResult_2 = arrBox[(arrBox[ModResult] + arrBox[ModResult_1]) % 256];
                    char CharCode = _CryptText.Substring(Counter - 1, 1).ToCharArray()[0];
                    TempInteger = Microsoft.VisualBasic.Strings.Asc(CharCode);
                    CryptographBy = TempInteger ^ ModResult_2;
                    Cryptograph += Microsoft.VisualBasic.Strings.Chr(CryptographBy);
                }
                //loop until reach the Cryption text - Stop

                return Cryptograph;
            }
            finally { }
        }

        #endregion

        #region Secret Key 

        //Purpose			: Secret Key Program
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 30/01/2008
        private void SecretKey(string CryptionKey)
        {
            #region Declarations

            //variables
            int CryptKeyLen = 0; short Counter_1 = 0;
            int TempSwap = 0; short Counter = 0; int ModResult = 0;

            #endregion

            try
            {
                //get crypt key length
                CryptKeyLen = CryptionKey.Length;

                //loop thro the Crypt key - start
                for (Counter = 0; Counter <= 255; Counter++)
                {
                    //Get Char Code
                    char CharCode = CryptionKey.Substring(
                        Counter % CryptKeyLen, 1).ToCharArray()[0];

                    //assign to array
                    arrKey[Counter] = Microsoft.VisualBasic.Strings.Asc(CharCode);
                    arrBox[Counter] = Counter;
                }
                //loop thro the Crypt key - stop

                //loop thro the Modulus Result - start
                for (Counter_1 = 0; Counter_1 <= 255; Counter_1++)
                {
                    ModResult = (ModResult + arrBox[Counter_1] + arrKey[Counter_1]) % 256;
                    TempSwap = arrBox[Counter_1];
                    arrBox[Counter_1] = arrBox[ModResult];
                    arrBox[ModResult] = TempSwap;
                }
                //loop thro the Modulus Result - stop

            }
            finally { }
        }


        #endregion

        #region Write to Log 

        //Purpose			: Error to log file
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 06/06/2006
        public static void WriteToLog(string ErrorMessage)
        {
            try
            {
                //create/append log file
                if (!FormHelp.IsBlank(LogFileDirectory))
                {
                    CreateFile(LogFileDirectory + LogFileName, true, ErrorMessage);
                }
            }
            finally{}
        }


        #endregion

        #region Write to Log 

        //Purpose			: Error to log file
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 06/06/2006
        public static void prcLogError(string ErrorMessage, string ErrorSource)
        {
            try
            {
                //create/append log file
                if (!FormHelp.IsBlank(LogFileDirectory))
                {
                    CreateFile(LogFileDirectory + LogFileName, true, 
                        ErrorMessage + AddUnderScore() + ErrorSource);
                }
            }
            finally { }
        }


        #endregion

        #region Null To String Empty 

        //Purpose			: Null to empty string
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 11/02/2008
        public static string NullToString(object _object)
        {
            try
            {
                if (FormHelp.IsBlank(_object))
                { return string.Empty; }
                else if (!FormHelp.IsBlank(_object))
                { return _object.ToString().Trim(); }

                return string.Empty;
            }
            catch
            { return string.Empty; }
            finally { }
        }

        #endregion

        #region Null To Integer 

        //Purpose			: Null to Integer
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 07/04/2008
        public static int NullToInteger(object _object)
        {
            try
            {
                int IntegerValue = 0;

                if (IsNumeric(_object))
                { IntegerValue = Convert.ToInt32(_object); }

                return IntegerValue;
            }
            catch { return 0; }
            finally { }
        }

        #endregion

        #region Null To Short 

        //Purpose			: Null to Integer
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 07/04/2008
        public static short NullToShort(object _object)
        {
            try
            {
                short ShortValue = 0;

                if (IsNumeric(_object))
                { ShortValue = Convert.ToInt16(_object); }

                return ShortValue;
            }
            catch { return 0; }
            finally { }
        }

        #endregion

        #region Null To Currency 

        //Purpose			: Null to Currecny
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 03/06/2008
        public static decimal NullToDecimal(object _object)
        {
            try
            {
                decimal DecimalValue = 0;

                if (IsCurrency(_object))
                { DecimalValue = Convert.ToDecimal(_object); }

                return DecimalValue;
            }
            catch { return 0; }
            finally { }
        }

        #endregion

        #region Null To Long 

        //Purpose			: Null to Long
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 02/05/2008
        public static long NullToLong(object _object)
        {
            try
            {
                long IntegerValue = 0;

                if (IsNumeric(_object))
                { IntegerValue = Convert.ToInt64(_object); }

                return IntegerValue;
            }
            finally { }
        }

        #endregion

        #region Null to Boolean 

        //Purpose			: Null to Boolean
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 02/05/2008
        public static bool NullToBoolean(object _object)
        {
            try
            {
                if (FormHelp.IsBlank(_object)) { return false; }
                else if (NullToString(_object).ToUpper() == "TRUE") { return true; }
                else if (NullToShort(_object) == 1) { return true; }
                else { return false; }
           }
            finally { }
        }

        #endregion

        #region Right Function

        //Purpose			: Equivalent of VB Right
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 25/02/2008
        public static string Right(string TextToRight,int RightLength)
        {
            try
            {
                string Result = TextToRight.Substring(
                    TextToRight.Length - RightLength, RightLength);
                return Result;
            }
            finally { }
        }

        #endregion

        #region Get Array String 

        public static string[] GetStringArray(params string[] TextArray)
        {
            return TextArray;
        }

        #endregion

        #region Currency Format 

        public static string SetCurrencyFormat(Decimal DecimalAmount)
        {
            try
            {
                return String.Format("{0:#,##0.00}", DecimalAmount);
            }
            finally{}
        }

        #endregion

        #region Remove Currency Format 

        public static string RemoveCurrencyFormat(string DecimalAmount)
        {
            try
            {
                DecimalAmount = DecimalAmount.Replace(".",string.Empty);
                DecimalAmount = DecimalAmount.Replace(",",string.Empty);
                return DecimalAmount;
            }
            finally { }
        }

        #endregion

        #region Split & Concate String 

        //Purpose			: Split & Concate String
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 24/09/2008
        public static string SplitConcate(string TextToSplitConcate,string Splitter)
        {
            try
            {
                //variable declarations
                string SplitConcateString = null;
                string SplitConcateString_1 = null;
                
                //Split String for given splitter
                string[] SplitArray = SplitString(
                    TextToSplitConcate, Splitter);

                //loop thro the Split String Array - Start
                for (short Index = 0; Index < SplitArray.GetLength(0); Index++)
                {
                    SplitConcateString_1 = NullToString(SplitArray[Index]);
                    SplitConcateString = SplitConcateString + SplitConcateString_1;
                }
                //loop thro the Split String Array - Stop

                return SplitConcateString;
            }
            finally { }
        }

        #endregion

        #region New Line

        public static string SetNewLine(string CharCode)
        {
            try
            {
                if (CharCode == "\n") { return "\r\n"; }
                return CharCode;
            }
            finally { }
        }

        #endregion

        #region Get File Line Count 

        //Purpose			: To Get Line Count for given file
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 06/06/2006
        public static short GetLineCount(string FileName, short HeaderLines, short FooterLines)
        {
            //create instance of File Stream Reader
            StreamReader FileReader = null;

            try
            {
                //open File as Text
                FileReader = File.OpenText(FileName);

                int LineCount = 0;

                //loop thro the lines in the file - start
                while (FileReader.ReadLine() != null)
                {
                    LineCount = LineCount + 1;
                }
                //loop thro the lines in the file - stop

                return Convert.ToInt16(LineCount - (HeaderLines + FooterLines));
            }
            finally
            {
                if (FileReader != null)
                {
                    FileReader.Close();
                    FileReader = null;
                }
            }
        }

        #endregion

        #region Add Quotes 

        public static string AddQuotes(string TextToAdd)
        {
            return "'" + TextToAdd + "'";
        }

        #endregion

        #region Add Comma 

        public static string AddComma()
        {
            return ",";
        }

        #endregion

        #region Add Square Brackets 

        public static string AddSquareBracket(string TextToAdd)
        {
            return "[" + TextToAdd +"]";
        }

        #endregion

        #region Add Brackets 

        public static string AddBracket(string TextToAdd)
        {
            return "(" + TextToAdd + ")";
        }

        #endregion

        #region Add Dot 

        public static string AddDot()
        {
            return ".";
        }

        #endregion

        #region Add Equal 

        public static string AddEqual()
        {
            return "=";
        }

        #endregion

        #region Add UnderScore 

        public static string AddUnderScore()
        {
            return "_";
        }

        #endregion

        #region Add Hyphen 

        public static string AddHyphen()
        {
            return "-";
        }

        #endregion

        #region Add BackSlash 

        public static string AddBackSlash()
        {
            return "\\";
        }

        #endregion

        #region Add ForwardSlash 

        public static string AddForwardSlash()
        {
            return "/";
        }

        #endregion

        #region Add Asterix 

        public static string AddAsterix()
        {
            return "*";
        }

        #endregion

        #region Add SemiColon 

        public static string AddSemiColon()
        {
            return ";";
        }

        #endregion

        #region Add Apostrophe 

        public static string AddApostrophe()
        {
            return "'";
        }

        #endregion

        #region Repeated Check 

        //Purpose			: To do Repeated check for given text
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/05/2009
        public static bool IsRepeated(string TextToCheck)
        {
            try
            {
                //loop thro the chars in the Text - Start
                for (short Index = 0; Index < TextToCheck.Length - 1; Index++)
                {
                    //if the chars are repeated - Start
                    if (TextToCheck.Substring(Index, 1) == TextToCheck.Substring(Index + 1, 1))
                    {
                        return true;
                    }
                    //if the chars are repeated - Stop
                }
                //loop thro the chars in the Text - Stop

                return false;
            }
            finally { }
        }

        #endregion

        #region Sequence Check 

        //Purpose			: To do Sequence check for given text
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/05/2009
        public static bool IsSequence(string TextToCheck)
        {
            try
            {
                //loop thro the chars in the Text - Start
                for (short Index = 0; Index < TextToCheck.Length - 1; Index++)
                {
                    //if the chars are in sequence - Start
                    if(Strings.Asc(TextToCheck.Substring(Index, 1)) + 1 == Strings.Asc(
                            TextToCheck.Substring(Index + 1, 1)))
                    {
                        return true;
                    }
                    //if the chars are in sequence - Stop
                }
                //loop thro the chars in the Text - Stop

                return false;
            }
            finally { }
        }

        #endregion

        #region Replace SQL Invalid Chars 

        //Purpose			: To Replace Invalid SQL Chars
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 12/06/2009
        public static string ReplaceInvalidSQLChars(string TextToReplace)
        {
            try
            {
                TextToReplace = TextToReplace.Replace("'", "''");
                return TextToReplace;
            }
            finally { }
        }

        #endregion

        #region Get New Line 

        //Purpose			: To Insert New Line
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 12/06/2009
        public static string GetNewLine(short NoOfLines)
        {
            try
            {
                string NewLine = null;
                for (short Counter = 1; Counter == NoOfLines; Counter++)
                {
                    NewLine = NewLine + Environment.NewLine;
                }
                return NewLine;
            } 
            finally { }
        }

        #endregion

        #region SetTimeFormat 

        //Purpose			: To Set the time format
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/06/2009
        public static string SetTimeFormat(object TextToFormat)
        {
            return String.Format("{0:hh:mm tt}", TextToFormat);
        }

        #endregion

        #region SetDateFormat 

        //Purpose			: To Set the Date format
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/06/2009
        public static string SetDateFormat(object TextToFormat)
        {
            return String.Format("{0:dd/MM/yyyy}", TextToFormat);
        }

        #endregion

        #region Set Date Display Format 

        //Purpose			: To Set the Date format
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/06/2009
        public static string SetDateDisplayFormat(object TextToFormat)
        {
            return String.Format("{0:dd MMM yyyy}", TextToFormat);
        }

        #endregion

        #region Set Integer Format 

        //Purpose			: To Set the Integer format
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/06/2009
        public static string SetIntegerFormat(int NoToFormat)
        {
            return NoToFormat.ToString("#,##0");
        }

        #endregion

        #region Add Query String 

        public static string AddQueryString() 
        {
            return "&";
        }

        #endregion

        #region Date Time Stamp 

        public static string GetDateTimeStamp()
        {
            string SystemDateTime = null;
            SystemDateTime = clsGeneric.StringFiller(DateTime.Now.Day, 2,
               (short)(EnumHelp.FillerType.Prefix), "0").ToString();
            SystemDateTime += clsGeneric.StringFiller(DateTime.Now.Month, 2,
               (short)(EnumHelp.FillerType.Prefix), "0").ToString();
            SystemDateTime += DateTime.Now.Year.ToString();
            SystemDateTime += clsGeneric.StringFiller(DateTime.Now.Hour, 2,
                   (short)(EnumHelp.FillerType.Prefix), "0").ToString();
            SystemDateTime += clsGeneric.StringFiller(DateTime.Now.Minute, 2,
                (short)(EnumHelp.FillerType.Prefix), "0").ToString();
            SystemDateTime += clsGeneric.StringFiller(DateTime.Now.Second, 2,
                (short)(EnumHelp.FillerType.Prefix), "0").ToString();

            return SystemDateTime;
        }

        #endregion

        #region Remove Chars from text 

        public static string ReplaceCharsWithZero(string TextToRemove)
        {
            string TextAfterRemove = null;
            for (short Index = 0; Index < TextToRemove.Length; Index++)
            {
                TextAfterRemove += NullToShort(TextToRemove.Substring(Index, 1));
            }
            return TextAfterRemove;
        }

        #endregion

        #region Check & Add Data to String 

        //Purpose			: Check & Add Data to Array 
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 06/12/2009
        public static void CheckAddDataToString(ref string StringToAdd, 
            string Value, string Delimiter)
        {
            try
            {
                if (FormHelp.IsBlank(Value))
                {
                    return;
                }

                if (!FormHelp.IsBlank(StringToAdd))
                {
                    if (!StringToAdd.Contains(Value))
                    {
                        StringToAdd += Delimiter + Value;
                    }
                }
                else
                {
                    StringToAdd = Value;
                }
            }
            finally { }
        }

        #endregion

        #region Reverse String 

        //Purpose			: Reverse String 
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 06/12/2009
        public static string ReverseText(string TextToReverse)
        {
            char[] _ReverseText = TextToReverse.ToCharArray();
            Array.Reverse(_ReverseText);
            return (new string(_ReverseText));
        }


        #endregion

        #region Delimited Split 

        //Purpose			: Reverse String 
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 05/10/2011
        public static string[] DelimitedSplit(string TextToSplit, string Splitter)
        {
            Regex _Regex = new Regex("(?<=,(\"|\')).*?(?=(\"|\'),)|(^.*?(?=,))|((?<=,).*?(?=,))|((?<=,).*?$)");
            return _Regex.Split(TextToSplit);
        }


        #endregion

    }
}

