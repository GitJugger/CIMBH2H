#region Namespaces 

using System;
using System.IO;
using System.Net.Mail;
using System.Configuration;

#endregion

namespace MaxMail
{
	public class Mailer
	{
		#region Global Variables 

		//global variables
		private bool _MailSSL; 
		private string _MailTo;
		private string _MailCc;
		private string _MailBcc;
		private string _MailFrom;
		private string _MailBody;
		private int _MailServerPort;
		private string _MailSubject;
		private string _MailUserName; 
		private string _MailPassword;
		private string _MailServerName;
        private string[] _MailAttachments;
		private MessageFormat _MessageFormat;
		private MessagePriority _MessagePriority;
					
		#endregion

		#region Enumerators 

		public enum MessageFormat {Html,Text}
		public enum MessagePriority {High,Low,Normal}

		#endregion

		#region Property 

		public string MailServerName
		{
			get{return _MailServerName;}
			set{_MailServerName = value;}
		}

        public short MailPort
        {
            get 
            { 
                return Convert.ToInt16(ConfigurationManager.AppSettings["MAIL_PORT"]);
            }
        }

		public string MailUserName
		{
			get{return _MailUserName;}
			set{_MailUserName = value;}
		}

		public string MailPassword
		{
			get{return _MailPassword;}
			set{_MailPassword = value;}
		}

		public bool MailSSL
		{
			get{return _MailSSL;}
			set{_MailSSL = value;}
		}

		public int MailServerPort
		{
			get{return _MailServerPort;}
			set{_MailServerPort = value;}
		}

		public string MailFrom
		{
			get{return _MailFrom;}
			set{_MailFrom = value;}
		}

		public string MailTo
		{
			get{return _MailTo;}
			set{_MailTo = value;}
		}

		public string MailSubject
		{
			get{return _MailSubject;}
			set{_MailSubject = value;}
		}

		public string MailBody
		{
			get{return _MailBody;}
			set{_MailBody = value;}
		}

        public string[] MailAttachments
        {
            get { return _MailAttachments; }
            set { _MailAttachments = value; }
        }

		public string MailCc
		{
			get{return _MailCc;}
			set{_MailCc = value;}
		}

		public string MailBcc
		{
			get{return _MailBcc;}
			set{_MailBcc = value;}
		}

		public MessageFormat Format
		{
			get{return _MessageFormat;}
			set{_MessageFormat = value;}
		}

		public MessagePriority Priority
		{
			get{return _MessagePriority;}
			set{_MessagePriority = value;}
		}

		#endregion

		#region Send Mail 

		public void SendMail()
		{
            //create instance smtp mail object
            SmtpClient SmtpMail = new SmtpClient();
            SmtpMail.EnableSsl = true;
            //create instance of Mail Message class
			MailMessage _MailMessage = new MailMessage();

            //create instance of Mail Address Class
            MailAddress _MailAddress = new MailAddress(MailFrom);

			try
			{
                _MailMessage.To.Add(MailTo);                
				_MailMessage.Body = MailBody;
                _MailMessage.From = _MailAddress;
				_MailMessage.Subject = MailSubject;
                                
                if (!IsBlank(MailPassword))
                {
                    SmtpMail.Credentials = new System.Net.NetworkCredential(MailFrom, MailPassword);
                }
                               
                #region Attachements 

                if (MailAttachments != null)
                {
                    for(short Index = 0; Index < MailAttachments.Length; Index++)
                    {
                        if (!IsBlank(MailAttachments[Index]))
                        {
                            Attachment _Attachment = new Attachment(
                                MailAttachments[Index].ToString());

                            if (File.Exists(MailAttachments[Index].ToString()))
                            { _MailMessage.Attachments.Add(_Attachment); }
                        }
                    }
                }

                #endregion

                #region Cc/Bcc 

                if (!IsBlank(MailCc))
				{_MailMessage.CC.Add(MailCc);}

				if(!IsBlank(MailBcc))
				{_MailMessage.Bcc.Add(MailBcc);}

				#endregion
				
				#region Mail Format 

				switch(Format)
				{
					case MessageFormat.Html:
						_MailMessage.IsBodyHtml = true;
						break;
					case MessageFormat.Text:
						_MailMessage.IsBodyHtml = false;
						break;
				}
				
				#endregion

				#region Mail priority 

				switch(Priority)
				{
					case MessagePriority.High:
						_MailMessage.Priority = MailPriority.High;
						break;
					case MessagePriority.Low:
						_MailMessage.Priority = MailPriority.Low;
						break;
					case MessagePriority.Normal:
						_MailMessage.Priority = MailPriority.Normal;
						break;
				}

				#endregion

                SmtpMail.Host = MailServerName;
       		    SmtpMail.Send(_MailMessage);
			}
			finally
			{
                if (_MailMessage != null)
                {
                    _MailMessage.Dispose();
                }
			}
		}

		#endregion

		#region Check Is Blank 

		//Purpose			: To Check if object is blank
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 28/02/2006
		private static bool IsBlank(object objVal)
		{
			if(objVal == null)
				return true;

			if(objVal.ToString().Trim().Length == 0)
				return true;

			return false;
		}

		#endregion
	}
}
