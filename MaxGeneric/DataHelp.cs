//******************************************************************
//Purpose        :   Data Help functions
//Author         :   Sujith Sharatchandran - T-Melmax Sdn Bhd
//Created        :   18/02/2006
//******************************************************************

#region Namespaces

using System;
using MaxGeneric;
using System.Data;
using System.Web.UI;
using System.Collections;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

#endregion

namespace MaxGeneric
{
	public class DataHelp
	{
		#region Data To Table 

		//Function Name		: DataToTable()
		//Arguments			: List of Controls
		//Return Value		: Data Table
		//Purpose			: To get data from controls and return as data table
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 18/02/2006
		public static DataTable DataToTable(params object[] objFormControls)
		{
			#region Declarations
			
			//create instance of Data Row
			DataRow drFormControlValue = null;
			
			//Create Instance of Data Table
			DataTable dtFormControlValue = new DataTable();

			//variable declarations
			string strControlName = null;string strControlValue = null;
			string strControlType = null;int intIndex = 0;object objFormControl = null;

			#endregion
									
			try
			{
				//loop thro the Web Controls
				for(intIndex = 0;intIndex < objFormControls.Length; intIndex++)
				{
					//get the Web Control from the list of web controls for given index
					objFormControl = objFormControls[intIndex];

					if(objFormControl != null)
					{
						//get web control type from the list of web controls for given index
						strControlType = objFormControls[intIndex].GetType().ToString();

						//get control name and control value
						GetControlData(strControlType,objFormControl,out strControlName,out strControlValue);

						//Remove the double underscore if available
						strControlName = strControlName.Replace("__","");

						//add Form Control Id as column
						dtFormControlValue.Columns.Add(new System.Data.DataColumn(strControlName,typeof(string)));

						//if Data Row is null
						if(drFormControlValue == null)
						{
							//add new row to data table
							drFormControlValue = dtFormControlValue.NewRow();
						}

						//assign value to data row
						drFormControlValue[strControlName] = strControlValue;
					}
				}

				//add row to data table
				dtFormControlValue.Rows.Add(drFormControlValue);

				return dtFormControlValue;
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region Get Value from control 

		//Function Name		: GetFormControlData()
		//Arguments			: Form Control
		//Return Value		: N/A
		//Purpose			: To get the Id and Value of the given form control
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 18/02/2006
		public static void GetControlData(string strControlType,object objFormControl,
			out string strControlName,out string strControlValue)
		{
			strControlName = "";			
			strControlValue = "";

			//if control is text box
			if(strControlType == "System.Web.UI.WebControls.TextBox")
			{
				System.Web.UI.WebControls.TextBox txtControl = 
					(System.Web.UI.WebControls.TextBox) objFormControl;
				strControlName = txtControl.ID;				//get textbox control id
				strControlValue = txtControl.Text;			//get textbox text
			}
				//if control is drop down list
			else if(strControlType == "System.Web.UI.WebControls.DropDownList")
			{
				System.Web.UI.WebControls.DropDownList ddlControl = 
					(System.Web.UI.WebControls.DropDownList) objFormControl;
				strControlName = ddlControl.ID;				//get Drop down list control id
				strControlValue = ddlControl.SelectedValue;	//get Drop down list selected value
			}
				//if control is radio button
			else if(strControlType == "System.Web.UI.WebControls.RadioButton")
			{
				System.Web.UI.WebControls.RadioButton rdControl = 
					(System.Web.UI.WebControls.RadioButton) objFormControl;
				strControlName = rdControl.ID;				//get radio button control id
				
				//Return Y or N 
				if(rdControl.Checked)
					strControlValue = "Y";	//get radio button checked
				else
					strControlValue = "N";	//get radio button unchecked
			}
				//if control is radio button list
			else if(strControlType == "System.Web.UI.WebControls.RadioButtonList")
			{
				System.Web.UI.WebControls.RadioButtonList rdlControl = 
					(System.Web.UI.WebControls.RadioButtonList) objFormControl;
				strControlName = rdlControl.ID;				//get radio button list control id
				strControlValue = rdlControl.SelectedValue;	//get radio button list selected value
			}
				//if control is Html Hidden box
			else if(strControlType == "System.Web.UI.HtmlControls.HtmlInputHidden")
			{
				System.Web.UI.HtmlControls.HtmlInputHidden hidControl = 
					(System.Web.UI.HtmlControls.HtmlInputHidden) objFormControl;
				strControlName = hidControl.ID;				//get hidden value control id
				strControlValue = hidControl.Value;			//get hidden box value
			}
            else if (strControlType == "System.Web.UI.HtmlControls.HtmlAnchor")
            {
                System.Web.UI.HtmlControls.HtmlAnchor _HtmlAnchor =
                    (System.Web.UI.HtmlControls.HtmlAnchor)objFormControl;
                strControlName = _HtmlAnchor.ID;
                strControlValue = string.Empty;
            }
				//if control is Check Box
			else if(strControlType == "System.Web.UI.WebControls.CheckBox")
			{
				System.Web.UI.WebControls.CheckBox chkControl = 
					(System.Web.UI.WebControls.CheckBox) objFormControl;
				strControlName = chkControl.ID;
				if(chkControl.Checked){strControlValue = "Y";} 
				else if(!chkControl.Checked){strControlValue = "N";} 
			}
            else if (strControlType == "System.Web.UI.WebControls.ListBox")
            {
                System.Web.UI.WebControls.ListBox _ListBox =
                    (System.Web.UI.WebControls.ListBox)objFormControl;
                strControlName = _ListBox.ID;
                strControlValue = _ListBox.SelectedValue;
            }
            else if (strControlType == "System.Web.UI.WebControls.Image")
            {
                System.Web.UI.WebControls.Image _Image =
                    (System.Web.UI.WebControls.Image)objFormControl;
                strControlName = _Image.ID;
                strControlValue = string.Empty;
            }
            else if (strControlType == "System.Web.UI.HtmlControls.HtmlImage")
            {
                System.Web.UI.HtmlControls.HtmlImage _Image =
                    (System.Web.UI.HtmlControls.HtmlImage)objFormControl;
                strControlName = _Image.ID;
                strControlValue = string.Empty;
            }
		}

		#endregion

		#region Add Columns to table 

		//Function Name		: ColumnToTable()
		//Arguments			: List of Column Name
		//Return Value		: Data Table
		//Purpose			: To add the columns to Table
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 21/02/2006
		public static DataTable ColumnToTable(params string[] arrColumns)
		{
			//Create Instance of Data Table
			DataTable dtColumnToTable = new DataTable();
			
			//variable decalarations
			int intIndex;string strColumnName = null;
			
			try
			{
				//loop thro the Web Controls
				for(intIndex = 0;intIndex < arrColumns.Length; intIndex++)
				{
					//Get Column Name
					strColumnName = arrColumns[intIndex].ToString();
					
					//create array value as column
					dtColumnToTable.Columns.Add(new System.Data.DataColumn(strColumnName,typeof(string)));
				}

				return dtColumnToTable;
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region Add Columns to table 

		//Function Name		: ColumnToTable()
		//Arguments			: List of Column Name
		//Return Value		: Data Table
		//Purpose			: To add the columns to Table
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 21/02/2006
		public static void ColumnToTable(ref DataTable DestinationTable, params string[] arrColumns)
		{
			//variable decalarations
			int intIndex;string strColumnName = null;
			
			try
			{
				//loop thro the Web Controls
				for(intIndex = 0;intIndex < arrColumns.Length; intIndex++)
				{
					//Get Column Name
					strColumnName = arrColumns[intIndex].ToString();
					
					//create array value as column
					DestinationTable.Columns.Add(
                        new System.Data.DataColumn(strColumnName,typeof(string)));
				}
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region Add Data to Column 

		//Function Name		: DataToColumn()
		//Arguments			: List of Data and Data Row
		//Return Value		: Data Row
		//Purpose			: To add the data to columns
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 21/02/2006
		public static DataRow DataToColumn(DataRow drDataToColumn,params string[] arrData)
		{
			try
			{
				//get number of columns
				int intTotalColumns = arrData.GetLength(0);
		
				//loop thro the columns
				for(int intCounter = 0;intCounter < intTotalColumns; intCounter++)
				{
					//add data for column
					drDataToColumn[intCounter] = arrData[intCounter].ToString();
				}

				return drDataToColumn;

			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region Data to Page 

		//Function Name		: DataToPage()
		//Arguments			: Data Table and WebForm
		//Return Value		: N/A
		//Purpose			: To get data from table and place in page
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 25/02/2006
		public static void DataToPage(DataTable dtPageData,Page objWebForm)
		{
			#region Declarations

			//create instance DataRow
			DataRow drPageData = null;

			//create instance of Page Control
			Control conPageData = null;

			//variable declarations
			string strColumnName;string strControlType;

			#endregion
			
			try
			{
                if (dtPageData.Rows.Count > 0)
                {
                    //populate data row
                    drPageData = dtPageData.Rows[0];

                    //loop thro the Columns in data table
                    foreach (DataColumn dcPageData in dtPageData.Columns)
                    {
                        //get column name
                        strColumnName = dcPageData.ColumnName;

                        //get page control matching column name
                        conPageData = objWebForm.FindControl(strColumnName);

                        //if control not found, continue
                        if (conPageData == null) continue;

                        //get control type 
                        strControlType = conPageData.GetType().ToString();

                        //set data to control
                        SetControlData(strControlType, conPageData, drPageData[strColumnName].ToString().Trim());
                    }
                }
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

        #region Data to Page using Content Place Holder 

        //Function Name		: DataToPage()
        //Arguments			: Data Table and WebForm
        //Return Value		: N/A
        //Purpose			: To get data from table and place in page
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 25/02/2006
        public static void DataToPage(DataTable dtPageData, 
                ContentPlaceHolder objContentPlaceHolder)
        {
            #region Declarations 

            //create instance DataRow
            DataRow drPageData = null;

            //create instance of Page Control
            Control conPageData = null;

            //variable declarations
            string strColumnName; string strControlType;

            #endregion

            try
            {
                //populate data row
                drPageData = dtPageData.Rows[0];

                //loop thro the Columns in data table
                foreach (DataColumn dcPageData in dtPageData.Columns)
                {
                    //get column name
                    strColumnName = dcPageData.ColumnName;

                    //get page control matching column name
                    conPageData = objContentPlaceHolder.FindControl(strColumnName);

                    //if control not found, continue
                    if (conPageData == null) continue;

                    //get control type 
                    strControlType = conPageData.GetType().ToString();

                    //set data to control
                    SetControlData(strControlType, conPageData,
                        drPageData[strColumnName].ToString().Trim());
                }
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

		#region Data to Page Using UserControl 

		//Function Name		: DataToPage()
		//Arguments			: Data Table and UserControls
		//Return Value		: N/A
		//Purpose			: To get data from table and UserControl Form and place in page 
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 25/02/2006
		public static void DataToPage(DataTable dtPageData,UserControl objUserControls)
		{
			#region Declarations
			
			//create instance DataRow
			DataRow drPageData = null;

			//create instance of Page Control
			Control conPageData = null;

			//variable declarations
			string strColumnName;string strControlType;

			#endregion
			
			try
			{
				//populate data row
				drPageData = dtPageData.Rows[0];

				//loop thro the Columns in data table
				foreach(DataColumn dcPageData in dtPageData.Columns)
				{
					//get column name
					strColumnName = dcPageData.ColumnName;

					//get page control matching column name
					conPageData = objUserControls.FindControl(strColumnName);

					//if control not found, continue
					if(conPageData == null)continue;

					//get control type 
					strControlType = conPageData.GetType().ToString();

					//set data to control
					SetControlData(strControlType,conPageData,
                        drPageData[strColumnName].ToString().Trim());
				}
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region Set Value To Control 

		//Function Name		: SetControlData()
		//Arguments			: Form Control
		//Return Value		: N/A
		//Purpose			: To Set the Value of the given form control
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 25/02/2006
		private static void SetControlData(string strControlType,object objFormControl,
			string strControlValue)
		{
			
			//if control is text box
			if(strControlType == "System.Web.UI.WebControls.TextBox")
			{
				System.Web.UI.WebControls.TextBox txtControl = 
					(System.Web.UI.WebControls.TextBox) objFormControl;
				txtControl.Text = strControlValue;			//Set textbox value
			}
				//if control is drop down list
			else if(strControlType == "System.Web.UI.WebControls.DropDownList")
			{
				System.Web.UI.WebControls.DropDownList ddlControl = 
					(System.Web.UI.WebControls.DropDownList) objFormControl;
				ddlControl.SelectedValue = strControlValue;	//set Drop down list selected value
			}
				//if control is radio button list
			else if(strControlType == "System.Web.UI.WebControls.RadioButtonList")
			{
				System.Web.UI.WebControls.RadioButtonList rdlControl = 
					(System.Web.UI.WebControls.RadioButtonList) objFormControl;
				rdlControl.SelectedValue = strControlValue;	//set radio button list selected value
			}
				//if control is Html Hidden box
			else if(strControlType == "System.Web.UI.HtmlControls.HtmlInputHidden")
			{
				System.Web.UI.HtmlControls.HtmlInputHidden hidControl = 
					(System.Web.UI.HtmlControls.HtmlInputHidden) objFormControl;
				hidControl.Value = strControlValue;			//set hidden box value
			}
				//if control is Check Box
			else if(strControlType == "System.Web.UI.WebControls.CheckBox")
			{
				System.Web.UI.WebControls.CheckBox chkControl = 
					(System.Web.UI.WebControls.CheckBox) objFormControl;
				if(strControlValue == "Y"){chkControl.Checked = true;} //set check box value
			}
            else if (strControlType == "System.Web.UI.WebControls.ListBox")
            {
                System.Web.UI.WebControls.ListBox _ListBox =
                    (System.Web.UI.WebControls.ListBox)objFormControl;
                _ListBox.SelectedValue = strControlValue;
            }
            else if (strControlType == "System.Web.UI.WebControls.Label")
            {
                System.Web.UI.WebControls.Label _Label =
                    (System.Web.UI.WebControls.Label)objFormControl;
                _Label.Text = strControlValue;
            }
        }

		#endregion

		#region Add Sql Parameter

		//Function Name		: DataToParam()
		//Arguments			: Data Table, SQL Command
		//Return Value		: N/A
		//Purpose			: To Convert Data from Table to SQL Parameter
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 27/02/2006
		public static void DataToParam(DataTable dtDataToParam,SqlCommand cmdDataToParam,int intRowNum)
		{
			#region Declarations
			
			//create instance of Data Row
			DataRow drDataToParam;
			
			//variable declarations
			string strParam;string strParamValue;

			#endregion
			
			try
			{
				//get data row from given table
				drDataToParam = dtDataToParam.Rows[intRowNum];

				//loop thro the columns in the data table
				foreach(DataColumn dcDataToParam in dtDataToParam.Columns)
				{
					//get param name
					strParam = dcDataToParam.ColumnName.ToString().Replace("__","");

					//get param value
					strParamValue = drDataToParam[strParam].ToString();

					//concate param
					strParam = "@in_" + strParam;

					//add to sql parameter
					cmdDataToParam.Parameters.Add(new SqlParameter(strParam,strParamValue));
				}
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}
		#endregion

		#region Datagrid to Data Table

		//Function Name		: GridToTable()
		//Arguments			: Data Table, Array String
		//Return Value		: Data Table
		//Purpose			: To Convert Data grid to datatable
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 02/03/2006
		public static DataTable GridToTable(DataGrid dgToTable,
			int intForeignKey,params string[] arrColumns)
		{
			#region Declarations
			
			//create instance of data row
			DataRow drGridToTable;
			
			//create instance of data table
			DataTable dtGridToTable;

			//variable declarations
			object objGridControls;int intColumns;string strControlType;
			string strControlValue;string strControlName;short Counter = 0;
			
			#endregion
			
			try
			{
				//get to Total Columns
				intColumns = Convert.ToInt16(arrColumns.GetLength(0));

				//add columns to table
				dtGridToTable = ColumnToTable(arrColumns);

				//set upper bound for array
				string[] arrValues = new string[intColumns];

				//loop thro the data grid
				foreach(DataGridItem dgiGridToTable in dgToTable.Items)
				{
					//reinitialise counter
					Counter = 0;
					
					//loop thro column
					for(int intCounter = 0; intCounter < intColumns; intCounter++)
					{
						if(intForeignKey > 0)
						{
							#region Foreign Key Available

							if(intCounter > 0)
							{
								//get control
								objGridControls = dgiGridToTable.FindControl(arrColumns[intCounter].ToString());

								if(objGridControls != null)
								{
									//get control type
									strControlType = objGridControls.GetType().ToString();

									//get value
									GetControlData(strControlType,objGridControls,out strControlName,out strControlValue);	
			
									//assign value to array
									arrValues[intCounter] = strControlValue;

									Counter++;
								}
							}
							else if(intCounter == 0)
							{
								//assign value to array
								arrValues[intCounter] = intForeignKey.ToString();
							}

							#endregion
						}
						else
						{
							#region Foreign Key Not Available
							
							//get control
							objGridControls = dgiGridToTable.FindControl(arrColumns[intCounter].ToString());

							//if control null, continue
							if(objGridControls != null)
							{
								//get control type
								strControlType = objGridControls.GetType().ToString();

								//get value
								GetControlData(strControlType,objGridControls,out strControlName,out strControlValue);	
			
								//assign value to array
								arrValues[intCounter] = strControlValue;

								Counter++;
							}

							#endregion
						}
					}

					if(Counter > 0)
					{
						//set new row to table
						drGridToTable = dtGridToTable.NewRow();

						//set values for data row
						drGridToTable = DataToColumn(drGridToTable,arrValues);

						//add row to table
						dtGridToTable.Rows.Add(drGridToTable);
					}
				}

				return dtGridToTable;
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region List Box to table 

		//Function Name		: ListBoxToTable()
		//Arguments			: 
		//Return Value		: Data Table
		//Purpose			: To Convert List Box items to datatable
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 13/03/2006
		public static DataTable ListboxToTable(ListBox lbxItems,string strColumn)
		{
			#region Declarations

			//create instance of datatable
			DataTable dtListBox = new DataTable();

			//create instance of data row
			DataRow drListBox;

			//variable declarations
			string strlbxValue;

			#endregion
			
			try
			{
				//set column name
				dtListBox.Columns.Add(strColumn);

				//get total number of columns
				int intTotalItems = lbxItems.Items.Count;

				//loop thro the list box items
				for(int intCounter = 0; intCounter < intTotalItems; intCounter++)
				{
					strlbxValue = lbxItems.Items[intCounter].Value.ToString();		//get list item value

					//add row to listbox
					drListBox = dtListBox.NewRow();

					drListBox[0] = strlbxValue;	//set listbox item text

					//add row to table
					dtListBox.Rows.Add(drListBox);
				}

				return dtListBox;
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

        #region Check Box List  to table 

        //Purpose			: To Convert Check box List items to datatable
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 07/06/2009
        public static DataTable CheckBoxListToTable(CheckBoxList _CheckBoxList, 
            string strColumn,bool IsSelected)
        {
            #region Declarations

            //create instance of datatable
            DataTable dtCheckBoxList = new DataTable();

            //create instance of data row
            DataRow drCheckBoxList;

            //variable declarations
            string strlbxValue;

            #endregion

            try
            {
                //set column name
                dtCheckBoxList.Columns.Add(strColumn);

                //get total number of columns
                int intTotalItems = _CheckBoxList.Items.Count;

                //loop thro the check box list items - Start
                for (int intCounter = 0; intCounter < intTotalItems; intCounter++)
                {
                    strlbxValue = _CheckBoxList.Items[intCounter].Value.ToString();		//get list item value

                    //add row to listbox
                    drCheckBoxList = dtCheckBoxList.NewRow();

                    drCheckBoxList[0] = strlbxValue;	//set listbox item text

                    //add row to table
                    if (!IsSelected)
                    {
                        dtCheckBoxList.Rows.Add(drCheckBoxList);
                    }
                    else
                    {
                        if (_CheckBoxList.Items[intCounter].Selected)
                        {
                            dtCheckBoxList.Rows.Add(drCheckBoxList);
                        }
                    }
                }
                //loop thro the check box list items - Stop

                return dtCheckBoxList;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

		#region DropDown Box to table

		//Return Value		: Data Table
		//Purpose			: To Convert Drop Down List items to datatable
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 13/03/2006
		public static DataTable DropDownboxToTable(DropDownList DropDownBox,string strColumn)
		{
			#region Declarations

			//create instance of datatable
			DataTable dtSelectBox = new DataTable();

			//create instance of data row
			DataRow drSelectBox;

			#endregion
			
			try
			{
				//set column name
				dtSelectBox.Columns.Add(strColumn);

				//add row to listbox
				drSelectBox = dtSelectBox.NewRow();

				drSelectBox[0] = DropDownBox.SelectedValue.ToString();

				//add row to table
				dtSelectBox.Rows.Add(drSelectBox);

				return dtSelectBox;
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region Remove Requested Column from Data Table

		//Function Name		: RemoveColumn()
		//Arguments			: Column Name
		//Return Value		: Data Table
		//Purpose			: To remove the requested columns
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 03/08/2006
		public static DataTable RemoveColumn(DataTable dtRemoveColumn,params string[] arrColumns)
		{
			//variable decalarations
			int intIndex;string strColumnName = null;
			
			try
			{
				//loop thro the Web Controls
				for(intIndex = 0;intIndex < arrColumns.Length; intIndex++)
				{
					//Get Column Name
					strColumnName = arrColumns[intIndex].ToString();
					
					//create array value as column
					dtRemoveColumn.Columns.Remove(strColumnName);
				}

				return dtRemoveColumn;
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}

		}

		#endregion

		#region Select Datagrid to Data Table 

		//Function Name		: GridToTable()
		//Arguments			: Data Table, Array String
		//Return Value		: Data Table
		//Purpose			: To Convert Selected Data grid rows to datatable
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 17/08/2006
		public static DataTable SelectGridToTable(DataGrid dgToTable,string CheckBoxId,
				int intForeignKey,params string[] arrColumns)
		{
			#region Declarations

			//create instance of data row
			DataRow drGridToTable;
			
			//variable declarations
			object objGridControls;int intColumns;string strControlType;
			string strControlValue;string strControlName;short Counter = 0;

			#endregion
			
			try
			{
				//get to Total Columns
				intColumns = Convert.ToInt16(arrColumns.GetLength(0));

				//add columns to table
				DataTable dtGridToTable = ColumnToTable(arrColumns);

				//set upper bound for array
				string[] arrValues = new string[intColumns];

				//loop thro the data grid
				foreach(DataGridItem dgiGridToTable in dgToTable.Items)
				{
					//get check box - Start
					CheckBox CheckBox = new CheckBox();
					CheckBox = (CheckBox)(dgiGridToTable.FindControl(CheckBoxId));
                    //get check box - Stop

					//if check box checked
					if(CheckBox.Checked)
					{
						//loop thro column
						for(int intCounter = 0; intCounter < intColumns; intCounter++)
						{
							if(intForeignKey > 0)
							{
								#region Foreign Key Available

								if(intCounter > 0)
								{
									//get control
									objGridControls = dgiGridToTable.FindControl(arrColumns[intCounter].ToString());

									if(objGridControls != null)
									{
										//get control type
										strControlType = objGridControls.GetType().ToString();

										//get value
										GetControlData(strControlType,objGridControls,out strControlName,out strControlValue);	
			
										//assign value to array
										arrValues[intCounter] = strControlValue;

										Counter++;
									}
								}
								else if(intCounter == 0)
								{
									//assign value to array
									arrValues[intCounter] = intForeignKey.ToString();

									Counter++;
								}

								#endregion
							}
							else
							{
								#region Foreign Key Not Available
							
								//get control
								objGridControls = dgiGridToTable.FindControl(arrColumns[intCounter].ToString());

								//if control not found, continue
								if(objGridControls != null)
								{
									//get control type
									strControlType = objGridControls.GetType().ToString();

									//get value
									GetControlData(strControlType,objGridControls,out strControlName,out strControlValue);	
			
									//assign value to array
									arrValues[intCounter] = strControlValue;

									Counter++;
								}

								#endregion
							}
						}

						if(Counter > 0)
						{
							//set new row to table
							drGridToTable = dtGridToTable.NewRow();

							//set values for data row
							drGridToTable = DataToColumn(drGridToTable,arrValues);

							//add row to table
							dtGridToTable.Rows.Add(drGridToTable);
						}
					}
				}

				return dtGridToTable;
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

        #region Select Datagrid to Data Table - Html Check Box 

        //Function Name		: GridToTable()
        //Arguments			: Data Table, Array String
        //Return Value		: Data Table
        //Purpose			: To Convert Selected Data grid rows to datatable
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/08/2006
        public static DataTable SelectInputGridToTable(DataGrid dgToTable, string CheckBoxId,
                int intForeignKey, params string[] arrColumns)
        {
            #region Declarations

            //create instance of data row
            DataRow drGridToTable;

            //variable declarations
            object objGridControls; int intColumns; string strControlType;
            string strControlValue; string strControlName; short Counter = 0;

            #endregion

            try
            {
                //get to Total Columns
                intColumns = Convert.ToInt16(arrColumns.GetLength(0));

                //add columns to table
                DataTable dtGridToTable = ColumnToTable(arrColumns);

                //set upper bound for array
                string[] arrValues = new string[intColumns];

                //loop thro the data grid
                foreach (DataGridItem dgiGridToTable in dgToTable.Items)
                {
                    //get check box - Start
                    HtmlInputCheckBox CheckBox = new HtmlInputCheckBox();
                    CheckBox = (HtmlInputCheckBox)(dgiGridToTable.FindControl(CheckBoxId));
                    //get check box - Stop

                    //if check box checked
                    if (CheckBox.Checked)
                    {
                        //loop thro column
                        for (int intCounter = 0; intCounter < intColumns; intCounter++)
                        {
                            if (intForeignKey > 0)
                            {
                                #region Foreign Key Available

                                if (intCounter > 0)
                                {
                                    //get control
                                    objGridControls = dgiGridToTable.FindControl(arrColumns[intCounter].ToString());

                                    if (objGridControls != null)
                                    {
                                        //get control type
                                        strControlType = objGridControls.GetType().ToString();

                                        //get value
                                        GetControlData(strControlType, objGridControls, out strControlName, out strControlValue);

                                        //assign value to array
                                        arrValues[intCounter] = strControlValue;

                                        Counter++;
                                    }
                                }
                                else if (intCounter == 0)
                                {
                                    //assign value to array
                                    arrValues[intCounter] = intForeignKey.ToString();

                                    Counter++;
                                }

                                #endregion
                            }
                            else
                            {
                                #region Foreign Key Not Available

                                //get control
                                objGridControls = dgiGridToTable.FindControl(arrColumns[intCounter].ToString());

                                //if control not found, continue
                                if (objGridControls != null)
                                {
                                    //get control type
                                    strControlType = objGridControls.GetType().ToString();

                                    //get value
                                    GetControlData(strControlType, objGridControls, out strControlName, out strControlValue);

                                    //assign value to array
                                    arrValues[intCounter] = strControlValue;

                                    Counter++;
                                }

                                #endregion
                            }
                        }

                        if (Counter > 0)
                        {
                            //set new row to table
                            drGridToTable = dtGridToTable.NewRow();

                            //set values for data row
                            drGridToTable = DataToColumn(drGridToTable, arrValues);

                            //add row to table
                            dtGridToTable.Rows.Add(drGridToTable);
                        }
                    }
                }

                return dtGridToTable;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

		#region Add Row to Data Table 
		
		//Purpose			: To Add given row to given data table
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 14/11/2006
		public static void RowToDataTable(DataRow SourceRow,ref DataTable DestinationTable)		
		{
			try
			{
				//create instance of data row
				DataRow DestinationRow = null;

				//add new row
				DestinationRow = DestinationTable.NewRow();
				
				//loop thro the items in the data row - start
				foreach(DataColumn _DataColumn in SourceRow.Table.Columns)
				{
					DestinationRow[_DataColumn.ColumnName.ToString()] = 
						SourceRow[_DataColumn.ColumnName.ToString()];
				}
				//loop thro the items in the data row - stop

				//add row to table
				DestinationTable.Rows.Add(DestinationRow);
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region Table To Grid
	
		//Purpose			: To get Data Table values to data grid
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 07/12/2006
		public static void TableToGrid(DataTable dtTableToGrid,ref DataGrid dgTableToGrid,
			string CheckId,params string[] arrGridControls)
		{
			#region Declarations
			
			//variables
			object objGridControl = null;
			object CheckIdControl = null;string strControlType = null;
			string strControlName = null;string strControlValue = null;

			#endregion
			
			try
			{
				//loop thro the items in the datagrid - start
				foreach(DataGridItem dgiTableToGrid in dgTableToGrid.Items)
				{
					//look for the control for the given Check id
					CheckIdControl = dgiTableToGrid.FindControl(CheckId);

					if(CheckIdControl != null)
					{
						strControlName = string.Empty;
						strControlValue = string.Empty;
						
						//get control type
						strControlType = CheckIdControl.GetType().ToString();

						//get value
						GetControlData(strControlType,CheckIdControl,out strControlName,out strControlValue);
					
						//loop thro the rows in the data table - start
						foreach(DataRow ItemRow in dtTableToGrid.Rows)
						{
							//if record matches
							if(ItemRow[CheckId].ToString() == strControlValue)	
							{
								#region Loop thro the Array Controls
								
								//loop thro the Web Controls
								for(short intIndex = 0;intIndex < arrGridControls.Length; intIndex++)
								{
									//get the grid Control from the list of controls for given index
									objGridControl = dgiTableToGrid.FindControl(arrGridControls[intIndex].ToString());

									if(objGridControl != null)
									{
										strControlName = string.Empty;
										strControlValue = string.Empty;
										
										//get grid control type from the list of grid controls for given index
										strControlType = objGridControl.GetType().ToString();

										//get value
										GetControlData(strControlType,objGridControl,out strControlName,out strControlValue);

										//set data to control
										SetControlData(strControlType,objGridControl,ItemRow[strControlName].ToString().Trim());
									}
								}

								#endregion

								break;
							}
						}
						//loop thro the rows in the data table - stop
					}
				}
				//loop thro the items in the datagrid - start
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}

		}

		#endregion

		#region Multiline to Datatable

		//Purpose			: To get the values from the multiline text box to data table
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 14/12/2006
		public static DataTable MultiTextBoxToDataTable(TextBox MultiLineTextBox,
			string Splitter,string ColumnName)
		{
			try
			{
				//add columns to data table
				DataTable dtMultiLine = ColumnToTable(ColumnName);

				//get textbox enteries to as array list
				string[] TextBoxValues = clsGeneric.SplitString(
					MultiLineTextBox.Text.ToString(),Splitter);

				//create instance of data row
				DataRow drMultiLine;

				//loop thro the Array List - start
				for(short Index = 0;Index < TextBoxValues.GetLength(0); Index++)
				{
					//if not null/blank
					if(!FormHelp.IsBlank(TextBoxValues[Index]))
					{
						drMultiLine = dtMultiLine.NewRow();
						drMultiLine[ColumnName] = TextBoxValues[Index].ToString();
						dtMultiLine.Rows.Add(drMultiLine);
					}
				}
				//loop thro the Array List - stop

				return dtMultiLine;
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region DataTable to Multiline

		//Purpose			: To get the values from the data table to multiline text box
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 14/12/2006
		public static void DataTableToMultiTextBox(ref TextBox MultiLineTextBox,
			DataTable MultiLine,string Splitter,string ColumnName)
		{
			//variable
			string TextBoxValues = null;
			
			try
			{
				//loop thro the Rows in the data table - start
				foreach(DataRow	drMultiLine in MultiLine.Rows)
				{
					//if not null/blank
					if(FormHelp.IsBlank(TextBoxValues))
					{
						TextBoxValues = drMultiLine[ColumnName].ToString();
					}
					else if(!FormHelp.IsBlank(TextBoxValues))
					{
						TextBoxValues += Splitter + drMultiLine[ColumnName].ToString();
					}
				}
				//loop thro the Rows in the data table - stop

				//if text box values not blank
				if(!FormHelp.IsBlank(TextBoxValues))
				{
					//assign text box values to Text Box control
					MultiLineTextBox.Text = TextBoxValues;
				}
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

        #region Get Distinct Rows 

        //Purpose			: To Get Distinct Rows From Data Table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 09/04/2007
        public static DataTable GetDistinctRows(DataTable DuplicateDataTable,
            string _DistinctColName)
        {
            #region Declarations 

            //create instance of data table
            DataTable DistinctDataTable = new DataTable();

            //variable
            string ColumnName = null; string[] DistinctColName = null;
            ArrayList _ArrayList = new ArrayList(); string DistinctColValue = null;

            #endregion

            try
            {
                //Split String to Array
                DistinctColName = clsGeneric.SplitString(_DistinctColName, ",");
                
                //clone data table schema
                DistinctDataTable = DuplicateDataTable.Clone();

                //loop thro the duplicate data table - start
                foreach(DataRow _DataRow in DuplicateDataTable.Rows)
                {
                    //loop thro distinct columns to get value & concate - start
                    for (short Index = 0; Index < DistinctColName.GetLength(0); Index++)
                    {
                        if (!FormHelp.IsBlank(DistinctColName[Index]))
                        {ColumnName = DistinctColName[Index].ToString();}

                        if (DuplicateDataTable.Columns.Contains(ColumnName))
                        {
                            if (FormHelp.IsBlank(DistinctColValue))
                            { DistinctColValue = _DataRow[ColumnName].ToString(); }
                            else
                            { DistinctColValue += "#" + _DataRow[ColumnName].ToString(); }
                        }
                    }
                    //loop thro distinct columns to get value & concate - stop

                    //if array list contains the distinct column value
                    if (!_ArrayList.Contains(DistinctColValue))
                    {
                        //add distinct column value to array list
                        _ArrayList.Add(DistinctColValue);

                        //import row
                        DistinctDataTable.ImportRow(_DataRow);
                    }

                    //clear values
                    DistinctColValue = string.Empty;
                }
                //loop thro the duplicate data table - stop

                return DistinctDataTable;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Distinct Col Name

        //Purpose			: To Get Distinct Column Name
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 10/04/2007
        public static string GetDistinctCol(DataTable FileSettings)
        {
            //variable declarations
            string DistinctColName = string.Empty;
            
            try
            {
                //loop thro the file settings to get the distinct col name - Start
                foreach (DataRow _DataRow in FileSettings.Rows)
                {
                    //if file settings contains duplicate/distinct key
                    if (_DataRow["Duplicate Key"].ToString() == "Y")
                    {
                        //get distinct column name
                        DistinctColName = _DataRow["Field Description"].ToString();

                        break;
                    }
                }
                //loop thro the file settings to get the distinct col name - Stop

                return DistinctColName;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Matching Rows 

        //Purpose			: To Rows matching the given condition
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 12/04/2007
        public static DataTable GetMatchingRows(DataTable UnMatchingRows,
            string MatchColumn, string MatchValue,out DataTable _UnMatchingRows)
        {
            //variable
            int Counter = 0;
            
            //Create Instance of DataTable
            DataTable MatchingRows = new DataTable();
            
            try
            {
                //clone Data Table
                MatchingRows = UnMatchingRows.Clone();
                _UnMatchingRows = UnMatchingRows.Clone();

                //Loop thro the data Table to remove Rows - Start
                foreach (DataRow _DataRow in UnMatchingRows.Rows)
                {
                    //if Row matches given conditions
                    if (clsGeneric.NullToString(_DataRow[MatchColumn]) == MatchValue)
                    {
                        //Import Row
                        MatchingRows.ImportRow(_DataRow);
                    }
                    else
                    {
                        //remove selected row
                        _UnMatchingRows.ImportRow(_DataRow);
                    }

                    Counter++;
                }
                //Loop thro the data Table to remove Rows - Stop

                return MatchingRows;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Matching Rows - Position 

        //Purpose			: To Rows matching the given condition
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 12/04/2007
        public static DataTable GetMatchingRows(DataTable UnMatchingRows,
            string MatchColumn, short StartPosition, short EndPosition, 
            string MatchValue, out DataTable _UnMatchingRows)
        {
            //variable
            int Counter = 0; string RowContent = null;

            //Create Instance of DataTable
            DataTable MatchingRows = new DataTable();

            try
            {
                //clone Data Table - Start
                MatchingRows = UnMatchingRows.Clone();
                _UnMatchingRows = UnMatchingRows.Clone();
                //clone Data Table - Stop

                //Loop thro the data Table to remove Rows - Start
                foreach (DataRow _DataRow in UnMatchingRows.Rows)
                {
                    //Get Row Content
                    RowContent = clsGeneric.NullToString(_DataRow[MatchColumn]);

                    //if Row matches given conditions
                    if (RowContent.Substring(StartPosition - 1,(
                        EndPosition - StartPosition) + 1) == MatchValue)
                    {
                        //Import Row
                        MatchingRows.ImportRow(_DataRow);
                    }
                    else
                    {
                        //remove selected row
                        _UnMatchingRows.ImportRow(_DataRow);
                    }

                    Counter++;
                }
                //Loop thro the data Table to remove Rows - Stop

                return MatchingRows;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Mark Duplicate Rows 

        //Purpose			: To Mark Duplicate Rows
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 11/06/2009
        public static void MarkDuplicateRows(ref DataTable TableToMark,
            string ColumnToValidate,string MarkColumn,string MarkValue)
        {

            try
            {
                //loop thro the Rows in the Data Table - Start
                for (int RowIndex = 0; RowIndex < TableToMark.Rows.Count; RowIndex++)
                {
                    //loop thro the Rows in the Data Table - Start
                    for (int RowIndex_1 = RowIndex + 1; RowIndex_1 < TableToMark.Rows.Count; RowIndex_1++)
                    {
                        //Get Values - Start
                        string ColumnValue = clsGeneric.NullToString(
                            TableToMark.Rows[RowIndex][ColumnToValidate]);
                        string ColumnValue_1 = clsGeneric.NullToString(
                            TableToMark.Rows[RowIndex_1][ColumnToValidate]);
                        //Get Values - Stop
                        
                        if (object.Equals(ColumnValue, ColumnValue_1))
                        {
                            TableToMark.Rows[RowIndex][MarkColumn] = MarkValue;
                            TableToMark.Rows[RowIndex_1][MarkColumn] = MarkValue;
                            break;
                        }
                    }
                    //loop thro the Rows in the Data Table - Stop
                }
                //loop thro the Rows in the Data Table - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Matching Rows - Multiple Columns 

        //Purpose			: To Rows matching the given condition
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 12/04/2007
        public static DataTable GetMatchingRows(DataTable UnMatchingRows,
            string[] MatchColumns, string MatchValue,
            out DataTable _UnMatchingRows)
        {
            #region Declarations 

            //variable
            int Counter = 0; string MatchColumn = null; bool IsColumnValue = false;

            //Create Instance of DataTable
            DataTable MatchingRows = new DataTable();

            #endregion

            try
            {
                //clone Data Table
                MatchingRows = UnMatchingRows.Clone();
                _UnMatchingRows = UnMatchingRows.Clone();

                //Loop thro the data Table to remove Rows - Start
                foreach (DataRow _DataRow in UnMatchingRows.Rows)
                {
                    //loop thro the matching columns array - Start
                    for (short Index = 0; Index < MatchColumns.GetLength(0); Index++)
                    {
                        //Get Match Column Name
                        MatchColumn = MatchColumns[Index].ToString();

                        //if the column matches
                        if (UnMatchingRows.Columns.Contains(MatchColumn))
                        {
                            if (clsGeneric.NullToString(_DataRow[MatchColumn]) == MatchValue)
                            { IsColumnValue = true; }
                            else
                            { IsColumnValue = false; break; }
                        }
                    }
                    //loop thro the matching columns array - Stop
                    
                    //if Row matches given conditions
                    if (IsColumnValue)
                    {MatchingRows.ImportRow(_DataRow);}
                    else
                    {_UnMatchingRows.ImportRow(_DataRow);}

                    Counter++;
                }
                //Loop thro the data Table to remove Rows - Stop

                return MatchingRows;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Matching Amount Rows 

        //Purpose			: To get the rows matching the given amount
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 12/04/2007
        public static DataTable GetMatchingAmountRows(DataTable UnMatchingRows,
            string MatchColumn, decimal AmountValue,short AmountCheck,
            out DataTable _UnMatchingRows)
        {
            //Create Instance of DataTable
            DataTable MatchingRows = new DataTable();

            try
            {
                bool IsMatch = false; decimal RowAmount = 0;

                //clone Data Table
                MatchingRows = UnMatchingRows.Clone();
                _UnMatchingRows = UnMatchingRows.Clone();

                //Loop thro the data Table to remove Rows - Start
                foreach (DataRow _DataRow in UnMatchingRows.Rows)
                {
                    //get row amount
                    RowAmount = clsGeneric.NullToDecimal(_DataRow[MatchColumn]);
                    
                    switch (AmountCheck)
                    {
                        #region View Code 

                        case (short)(EnumHelp.AmountCheckSymbols.Equal):

                            if (RowAmount == AmountValue)
                            { IsMatch = true; }
                            break;

                        case (short)(EnumHelp.AmountCheckSymbols.Greater):

                            if (RowAmount > AmountValue)
                            { IsMatch = true; }
                            break;

                        case (short)(EnumHelp.AmountCheckSymbols.Lesser):

                            if (RowAmount < AmountValue)
                            { IsMatch = true; }
                            break;

                        case (short)(EnumHelp.AmountCheckSymbols.GreaterEqual):

                            if (RowAmount >= AmountValue)
                            { IsMatch = true; }
                            break;

                        case (short)(EnumHelp.AmountCheckSymbols.LesserEqual):

                            if (RowAmount <= AmountValue)
                            { IsMatch = true; }
                            break;

                        #endregion
                    }

                    if (IsMatch)
                    { MatchingRows.ImportRow(_DataRow);}
                    else if (!IsMatch)
                    { _UnMatchingRows.ImportRow(_DataRow); }

                    IsMatch = false;
                }
                //Loop thro the data Table to remove Rows - Stop

                return MatchingRows;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Matching Amount Rows - Between 

        //Purpose			: To get the rows matching the given amount
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 12/04/2007
        public static DataTable GetMatchingAmountRows(DataTable UnMatchingRows,
            string MatchColumn, decimal StartAmountValue, decimal EndAmountValue,
            short AmountCheck, out DataTable _UnMatchingRows)
        {
            //Create Instance of DataTable
            DataTable MatchingRows = new DataTable();

            try
            {
                bool IsMatch = false; decimal RowAmount = 0;

                //clone Data Table - Start
                MatchingRows = UnMatchingRows.Clone();
                _UnMatchingRows = UnMatchingRows.Clone();
                //clone Data Table - Stop

                //Loop thro the data Table to remove Rows - Start
                foreach (DataRow _DataRow in UnMatchingRows.Rows)
                {
                    //get row amount
                    RowAmount = clsGeneric.NullToDecimal(_DataRow[MatchColumn]);

                    switch (AmountCheck)
                    {
                        #region View Code 

                        case (short)(EnumHelp.AmountCheckSymbols.Between):

                            if (RowAmount >= StartAmountValue && RowAmount <= EndAmountValue)
                            { IsMatch = true; }
                            break;

                        #endregion
                    }

                    if (IsMatch)
                    { MatchingRows.ImportRow(_DataRow); }
                    else if (!IsMatch)
                    { _UnMatchingRows.ImportRow(_DataRow); }

                    IsMatch = false;
                }
                //Loop thro the data Table to remove Rows - Stop

                return MatchingRows;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get UnMatching Rows 

        //Purpose			: To Get Rows not matching the given condition
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 15/12/2008
        public static DataTable GetUnMatchingRows(DataTable MatchingRows,
            string MatchColumn, string MatchValue, out DataTable _MatchingRows)
        {
            //variable
            int Counter = 0;

            //Create Instance of DataTable
            DataTable UnMatchingRows = new DataTable();

            try
            {
                //clone Data Table
                UnMatchingRows = MatchingRows.Clone();
                _MatchingRows = MatchingRows.Clone();

                //Loop thro the data Table to remove Rows - Start
                foreach (DataRow _DataRow in MatchingRows.Rows)
                {
                    //if Row matches given conditions
                    if (clsGeneric.NullToString( _DataRow[MatchColumn]) != MatchValue)
                    {
                        //Import Row
                        UnMatchingRows.ImportRow(_DataRow);
                    }
                    else
                    {
                        //remove selected row
                        _MatchingRows.ImportRow(_DataRow);
                    }

                    Counter++;
                }
                //Loop thro the data Table to remove Rows - Stop

                return UnMatchingRows;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Selected List Box to table

        //Purpose			: To Convert Selected List Box items to datatable
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 01/06/2007
        public static DataTable SelectedListboxToTable(ListBox lbxItems, string strColumn)
        {
            #region Declarations

            //create instance of datatable
            DataTable dtListBox = new DataTable();

            //create instance of data row
            DataRow drListBox;

            //variable declarations
            string strlbxValue;

            #endregion

            try
            {
                //set column name
                dtListBox.Columns.Add(strColumn);

                //get total number of columns
                int intTotalItems = lbxItems.Items.Count;

                //loop thro the list box items
                for (int intCounter = 0; intCounter < intTotalItems; intCounter++)
                {
                    if (lbxItems.Items[intCounter].Selected)
                    {
                        strlbxValue = lbxItems.Items[intCounter].Value.ToString();		//get list item value

                        //add row to listbox
                        drListBox = dtListBox.NewRow();

                        drListBox[0] = strlbxValue;	//set listbox item text

                        //add row to table
                        dtListBox.Rows.Add(drListBox);
                    }
                }

                return dtListBox;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Select Items in ListBox

        //Purpose			: To Convert Selected List Box items to datatable
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 01/06/2007
        public static void SelectListBoxItems(DataTable SelectListItems,
            ref ListBox _ListBox,string ColumnName)
        {
            try
            {
                //Loop thro the items in List Box - Start
                for (short Index = 0; Index < _ListBox.Items.Count; Index++)
                {
                    //Loop thro the rows in data table  - Start
                    foreach (DataRow _DataRow in SelectListItems.Rows)
                    {
                        //if List Item is available
                        if (_ListBox.Items[Index].Value == _DataRow[ColumnName].ToString())
                        {
                            //Set Select Item flag
                            _ListBox.Items[Index].Selected = true;
                            break;
                        }
                    }
                    //Loop thro the rows in data table  - Stop
                }
                //Loop thro the items in List Box - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Data Table to Array

        //Purpose			: To Convert Data table to array string
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 01/06/2007
        public static string TableToArrayString(DataTable ArrayTable,
            string ColumnName,string Delimiter)
        {
            //Declarations
            string ArrayString = null; string ColumnValue = null;

            try
            {
                //loop thro the Rows in the Data Table - Start
                foreach (DataRow _DataRow in ArrayTable.Rows)
                {
                    //Get Column Value
                    ColumnValue = _DataRow[ColumnName].ToString();

                    if (FormHelp.IsBlank(ArrayString))
                    {ArrayString = ColumnValue;}
                    else if (!FormHelp.IsBlank(ArrayString))
                    {ArrayString += Delimiter + ColumnValue;}
                }
                //loop thro the Rows in the Data Table - Stop

                return ArrayString;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Data Table Sum 

        //Purpose			: To get Sum of Column for given Data table and Column
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 22/08/2007
        public static decimal GetColumnSum(DataTable SourceTable,string FieldName)
        {
            try
            {
                decimal ColumnSum = (decimal)(SourceTable.Compute("SUM([" + FieldName + "])",""));
                return ColumnSum;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Data Table Sum 

        //Purpose			: To get Sum of Column for given Data table and Column
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 22/08/2007
        public static decimal GetColumnSum(DataTable SourceTable, string[] FieldNames)
        {
            try
            {
                decimal ColumnSum = 0;
                for (short Index = 0; Index < FieldNames.GetLength(0); Index++)
                {
                    ColumnSum += (decimal)(SourceTable.Compute("SUM([" + 
                        clsGeneric.NullToString(FieldNames[Index]) + "])", ""));
                }
                return ColumnSum;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Data Table Row Count 

        //Purpose			: To get Row count for given Data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 22/08/2007
        public static int GetRowCount(DataTable SourceTable)
        {
            try
            {
                int RowCount = SourceTable.Rows.Count;
                return RowCount;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Data Table Column Count 

        //Purpose			: To get Column numbers for given Data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 22/08/2007
        public static int GetColumnCount(DataTable SourceTable)
        {
            try
            {
                int ColumnCount = SourceTable.Columns.Count;
                return ColumnCount;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Distinct Column Value 

        //Purpose			: To get Distinct Column value for given Data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 22/08/2007
        public static string GetDistinctColumnValue(
            DataTable SourceTable,string FieldName)
        {
            try
            {
                //get Distinct Rows for given data table
                DataTable DistinctTable = GetDistinctRows(SourceTable, FieldName);

                //if has rows
                if (DistinctTable.Rows.Count > 0)
                {
                    return DistinctTable.Rows[0][FieldName].ToString();
                }

                return string.Empty;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }
        
        #endregion

        #region Get Distinct Amount 

        //Purpose			: To get Distinct Amount for given Data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 09/03/2008
        public static void GetDistinctAmount(ref DataTable DuplicateDataTable,
            string DistinctColumnName, string AmountColumn,string TableName)
        {
            #region Declarations 

            //variable            
            ArrayList TransAmountArray = new ArrayList();
            string[] _DistinctColumnName = null; string ColumnName = null;
            string DistinctColumnValue = null; string WhereCondition = null;
            decimal TransactionAmount = 0; ArrayList WhereClauseArray = new ArrayList();
            
            #endregion

            try
            {
                //Split String to Array
                _DistinctColumnName = clsGeneric.SplitString(
                    DistinctColumnName, ",");

                //loop thro the duplicate data table - start
                foreach (DataRow _DataRow in DuplicateDataTable.Rows)
                {
                    #region Get Where Condition 

                    //loop thro distinct columns to get value & concate - start
                    for (short Index = 0; Index < _DistinctColumnName.GetLength(0); Index++)
                    {
                        //get column name
                        ColumnName = clsGeneric.NullToString(
                            _DistinctColumnName[Index]);
                        
                        if (DuplicateDataTable.Columns.Contains(ColumnName))
                        {
                            //get distinct column value
                            DistinctColumnValue = clsGeneric.NullToString(
                                _DataRow[ColumnName].ToString());
                            
                            if (FormHelp.IsBlank(WhereCondition))
                            {WhereCondition = "[" + ColumnName + "] = '" + DistinctColumnValue + "'";}
                            else
                            { WhereCondition += " AND [" + ColumnName + "] = '" + DistinctColumnValue + "'"; }
                        }
                    }
                    //loop thro distinct columns to get value & concate - stop

                    #endregion

                    //if array list does not contains the where conditions
                    if (!WhereClauseArray.Contains(WhereCondition))
                    {
                        #region Update Conslidated Transaction Amount 

                        //add where condition to array list
                        WhereClauseArray.Add(WhereCondition);

                        if (!FormHelp.IsBlank(WhereCondition))
                        {
                            //get the consolidated amount for given transactions
                            TransactionAmount = Convert.ToDecimal(DuplicateDataTable.Compute(
                                "SUM([" + AmountColumn + "])", WhereCondition));

                            //add transaction amount to array
                            TransAmountArray.Add(TransactionAmount);

                            //update Transaction Amount
                            _DataRow[AmountColumn] = TransactionAmount;
                        }

                        #endregion
                    }
                    else if(WhereClauseArray.Contains(WhereCondition))
                    {
                        #region Update Conslidated Transaction Amount 

                        for (short Index = 0; Index < WhereClauseArray.Count; Index++)
                        {
                            if (WhereCondition == clsGeneric.NullToString(WhereClauseArray[Index]))
                            {
                                TransactionAmount = (clsGeneric.IsCurrency(TransAmountArray[Index]) ? 
                                    Convert.ToDecimal(TransAmountArray[Index]) : 0);
                                break;
                            }
                        }

                        //update Transaction Amount
                        _DataRow[AmountColumn] = TransactionAmount;

                        #endregion
                    }

                    #region Clear Values 

                    TransactionAmount = 0;
                    WhereCondition = string.Empty;

                    #endregion
                }
                //loop thro the duplicate data table - stop
            }
            finally 
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Data Table Columns to Array 

        //Purpose			: To Convert data table column names to Array
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 14/10/2008
        public static DataTable DataTableValueToColumns(
            DataTable _DataTable, string ColumnName)
        {
            //declarations
            string Columns = null;
            
            try
            {
                //if data table contains the column - start
                if (_DataTable.Columns.Contains(ColumnName))
                {
                    //loop thro the Data Table to get Column Value - Start
                    foreach (DataRow _DataRow in _DataTable.Rows)
                    {
                        if (FormHelp.IsBlank(Columns))
                        { Columns = clsGeneric.NullToString(_DataRow[ColumnName]); }
                        else
                        { Columns += "#" + clsGeneric.NullToString(_DataRow[ColumnName]); }
                    }
                    //loop thro the Data Table to get Column Value - Stop
                }
                //if data table contains the column - stop

                return ColumnToTable(clsGeneric.SplitString(Columns, "#"));
            }
            finally { }
        }

        #endregion

        #region Move Table rows to another table 

        //Purpose			: To move from table to table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 12/12/2008
        public static void TableToTable(DataTable SourceTable,
            ref DataTable DestinationTable)
        {
            try
            {
                //Loop thro the data Table to remove Rows - Start
                foreach (DataRow _DataRow in SourceTable.Rows)
                { DestinationTable.ImportRow(_DataRow); }
                //Loop thro the data Table to remove Rows - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Bulk Update Data Table 

        //Purpose			: To bulk update in a Data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 22/01/2010
        public static void BulkUpdateDataTable(ref DataTable UpdateDataTable, 
            string UpdateColumn, string UpdateValue)
        {
            try
            {
                //loop thro the Rows in the Data Table - Start
                foreach(DataRow _DataRow in UpdateDataTable.Rows)
                {
                    _DataRow[UpdateColumn] = UpdateValue;
                }
                //loop thro the Rows in the Data Table - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Bulk Update Data Table 

        //Purpose			: To bulk update in a Data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 22/01/2010
        public static void BulkUpdateDataTable(ref DataTable UpdateDataTable,
            string UpdateColumn, string UpdateValue, string WhereColumn, 
                string WhereCondition)
        {
            try
            {
                //loop thro the Rows in the Data Table - Start
                foreach (DataRow _DataRow in UpdateDataTable.Rows)
                {
                    //if the where column value matches - Start
                    if (clsGeneric.NullToString(_DataRow[WhereColumn]) == WhereCondition)
                    {
                        _DataRow[UpdateColumn] = UpdateValue;
                    }
                    //if the where column value matches - Stop
                }
                //loop thro the Rows in the Data Table - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Concate Row Id 

        //Purpose			: To Concate Row Id for given Data Table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 25/02/2010
        public static string ConcateRowId(DataTable _DataTable,
            string MatchColumn, string MatchValue, string ColumnName, 
                string DelimiterChar)
        {
            string RowIds = null;
            
            try
            {
                 //Loop thro the data Table to remove Rows - Start
                foreach (DataRow _DataRow in _DataTable.Rows)
                {
                    if (clsGeneric.NullToString(_DataRow[MatchColumn]) == MatchValue)
                    {
                        if (FormHelp.IsBlank(RowIds))
                        {
                            RowIds = clsGeneric.NullToString(_DataRow[ColumnName]);
                        }
                        else
                        {
                            RowIds += DelimiterChar + clsGeneric.NullToString(_DataRow[ColumnName]);
                        }
                    }
                }
                //Loop thro the data Table to remove Rows - Stop

                return RowIds;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion
    }
}

