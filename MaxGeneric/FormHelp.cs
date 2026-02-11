    //******************************************************************
//Class Name     :   FormHelp
//Prog Id        :   MaxGeneric.FormHelp
//Purpose        :   Form Help functions
//Author         :   Sujith Sharatchandran - T-Melmax Sdn Bhd
//Created        :   28/02/2006
//******************************************************************
using System;
using System.Data;
using System.Web.UI;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace MaxGeneric
{
	public class FormHelp
	{
		#region Check Box to List Box

		//Function Name		: CheckToList()
		//Arguments			: CheckBoxList, ListBox
		//Return Value		: N/A
		//Purpose			: To Move Selected Items from Check Box to List Box
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 28/02/2006
		public static DataTable CheckToList(CheckBoxList chkControl,ListBox lbxControl)
		{
			//create instance of Data table
			DataTable dtListItem = new DataTable();			
						
			//create instance of data row
			DataRow drListItem = null;
			
			//variable declarations
			string strDataText;string strDataValue;
			
			try
			{
				//add column to Data Table
				dtListItem.Columns.Add(new System.Data.DataColumn("Param",typeof(string)));

				//get selected account no and add to list box
				for(int intCounter = 0; intCounter < chkControl.Items.Count; intCounter++)
				{
					if(chkControl.Items[intCounter].Selected)
					{
						strDataText = chkControl.Items[intCounter].Text;				//get Checkbox list Text
						strDataValue = chkControl.Items[intCounter].Value;				//get check box list value
						lbxControl.Items.Add(new ListItem(strDataText,strDataValue));	//add to List Box

						//add new row
						drListItem = dtListItem.NewRow();

						//set value
						drListItem["Param"] = strDataValue;

						//add to table
						dtListItem.Rows.Add(drListItem);
					}
					
				}

				return dtListItem;
			}
			catch(Exception)
			{
				return dtListItem;
			}
			finally
			{
				//force garbage collection
				GC.Collect();
			}
		}

		#endregion

		#region Attribute Control
		
		//Function Name		: ControlAttributes()
		//Arguments			: Boolean,Attribute Type.Form Controls
		//Return Value		: N/A
		//Purpose			: To Hide/Show Controls
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 28/02/2006
		public static void SetAttribute(bool blnAttribute,Enum enmAttribute,
					params object[] objFormControls)
		{
			//variable declarations
			string strAttribute = "";
			int intIndex = 0;object objFormControl;string strControlType;
			
			try
			{
				//get attribute
				strAttribute = enmAttribute.ToString().Substring(0,1).ToUpper();
				
				//loop thro the Web Controls
				for(intIndex = 0;intIndex < objFormControls.Length; intIndex++)
				{
					//get the Web Control from the list of web controls for given index
					objFormControl = objFormControls[intIndex];

					//get control type
					strControlType = objFormControls[intIndex].GetType().ToString();
				
					//perform action
					ControlType(strControlType,blnAttribute,strAttribute,objFormControl);
				}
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

		#region Control Type 

		//Function Name		: ControlAttributes()
		//Arguments			: Control Type as string, Attributes as integer	
		//Return Value		: N/A
		//Purpose			: To Control attributes
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 28/02/2006
		private static void ControlType(string strControlType,bool blnAttribute,
				string strAttribute,object objFormControl)
		{
			try
			{
				//V - Visible
				//R - Readonly
				//E - Enabled
				
				//if control is text box
				if(strControlType == "System.Web.UI.WebControls.TextBox")
				{
					System.Web.UI.WebControls.TextBox txtControl = 
						(System.Web.UI.WebControls.TextBox) objFormControl;
					
					if(strAttribute == "V")
					{txtControl.Visible = blnAttribute;}
					else if(strAttribute == "R")
					{txtControl.ReadOnly = blnAttribute;}
					else if(strAttribute == "E")
					{txtControl.Enabled = blnAttribute;}
				}
					//if control is drop down list
				else if(strControlType == "System.Web.UI.WebControls.DropDownList")
				{
					System.Web.UI.WebControls.DropDownList ddlControl = 
						(System.Web.UI.WebControls.DropDownList) objFormControl;
					
					if(strAttribute == "V")
					{
						ddlControl.Visible = blnAttribute;}
					else if(strAttribute == "E")
					{ddlControl.Enabled = blnAttribute;}
				}
					//if control is radio button list
				else if(strControlType == "System.Web.UI.WebControls.RadioButtonList")
				{
					System.Web.UI.WebControls.RadioButtonList rdlControl = 
						(System.Web.UI.WebControls.RadioButtonList) objFormControl;
					
					if(strAttribute == "V")
					{rdlControl.Visible = blnAttribute;}
					else if(strAttribute == "E")
					{rdlControl.Enabled = blnAttribute;}
				}
					//if control is Check Box
				else if(strControlType == "System.Web.UI.WebControls.CheckBox")
				{
					System.Web.UI.WebControls.CheckBox chkControl = 
						(System.Web.UI.WebControls.CheckBox) objFormControl;
					
					if(strAttribute == "V")
					{chkControl.Visible = blnAttribute;}
					else if(strAttribute == "E")
					{chkControl.Enabled = blnAttribute;}
				}
					//if control is Check Box List
				else if(strControlType == "System.Web.UI.WebControls.CheckBoxList")
				{
					System.Web.UI.WebControls.CheckBoxList chlControl = 
						(System.Web.UI.WebControls.CheckBoxList) objFormControl;
					
					if(strAttribute == "V")
					{chlControl.Visible = blnAttribute;}
					else if(strAttribute == "E")
					{chlControl.Enabled = blnAttribute;}
				}
					//if control is Table Row
				else if(strControlType == "System.Web.UI.WebControls.TableRow")
				{
					System.Web.UI.WebControls.TableRow trControl = 
						(System.Web.UI.WebControls.TableRow) objFormControl;
					
					if(strAttribute == "V")
					{trControl.Visible = blnAttribute;}
				}
					//if control is Table
				else if(strControlType == "System.Web.UI.WebControls.Table")
				{
					System.Web.UI.WebControls.Table tblControl = 
						(System.Web.UI.WebControls.Table) objFormControl;
					
					if(strAttribute == "V")
					{tblControl.Visible = blnAttribute;}
				}
					//if control is Button
				else if(strControlType == "System.Web.UI.WebControls.Button")
				{
					System.Web.UI.WebControls.Button btnControl = 
						(System.Web.UI.WebControls.Button) objFormControl;
					
					if(strAttribute == "V")
					{btnControl.Visible = blnAttribute;}
					else if(strAttribute == "E")
					{btnControl.Enabled = blnAttribute;}
				}
					//if control is List box
				else if(strControlType == "System.Web.UI.WebControls.ListBox")
				{
					System.Web.UI.WebControls.ListBox lbxControl = 
						(System.Web.UI.WebControls.ListBox) objFormControl;
					
					if(strAttribute == "V")
					{lbxControl.Visible = blnAttribute;}
					else if(strAttribute == "E")
					{lbxControl.Enabled = blnAttribute;}
				}
					//if html button
				else if(strControlType == "System.Web.UI.HtmlControls.HtmlInputButton")
				{
					System.Web.UI.HtmlControls.HtmlInputButton btnControl = 
						(System.Web.UI.HtmlControls.HtmlInputButton) objFormControl;
					
					if(strAttribute == "V")
					{btnControl.Visible = blnAttribute;}
				}

                else if (strControlType == "System.Web.UI.HtmlControls.HtmlInputReset")
                {
                    System.Web.UI.HtmlControls.HtmlInputReset btnControl =
                        (System.Web.UI.HtmlControls.HtmlInputReset)objFormControl;

                    if (strAttribute == "V")
                    { btnControl.Visible = blnAttribute; }
                }
					//if table cell
				else if(strControlType == "System.Web.UI.WebControls.TableCell")
				{
					System.Web.UI.WebControls.TableCell tcControl = 
						(System.Web.UI.WebControls.TableCell) objFormControl;
					
					if(strAttribute == "V")
					{tcControl.Visible = blnAttribute;}
				}

					//if Data Grid
				else if(strControlType == "System.Web.UI.WebControls.DataGrid")
				{
					System.Web.UI.WebControls.DataGrid dgControl =
						(System.Web.UI.WebControls.DataGrid) objFormControl;

					if(strAttribute == "V")
					{dgControl.Visible = blnAttribute;}
					else if(strAttribute == "E")
					{dgControl.Enabled = blnAttribute;}
				}
                else if (strControlType == "System.Web.UI.WebControls.GridView")
                {
                    System.Web.UI.WebControls.GridView dgControl =
                        (System.Web.UI.WebControls.GridView)objFormControl;

                    if (strAttribute == "V")
                    { dgControl.Visible = blnAttribute; }
                    else if (strAttribute == "E")
                    { dgControl.Enabled = blnAttribute; }
                }
				else if(strControlType == "System.Web.UI.WebControls.BoundColumn")
				{
					System.Web.UI.WebControls.BoundColumn BoundColumn =
						(System.Web.UI.WebControls.BoundColumn)(objFormControl);

					if(strAttribute == "V")
					{BoundColumn.Visible = blnAttribute;}
				}
				else if(strControlType == "System.Web.UI.WebControls.TemplateColumn")
				{
					System.Web.UI.WebControls.TemplateColumn TempColumn =
						(System.Web.UI.WebControls.TemplateColumn)(objFormControl);

					if(strAttribute == "V")
					{TempColumn.Visible = blnAttribute;}
				}
				else if(strControlType == "System.Web.UI.WebControls.DataGridItem")
				{
					System.Web.UI.WebControls.DataGridItem GridItem =
						(System.Web.UI.WebControls.DataGridItem)(objFormControl);

					if(strAttribute == "V")
					{GridItem.Visible = blnAttribute;}
				}
				else if(strControlType == "System.Web.UI.WebControls.LinkButton")
				{
					System.Web.UI.WebControls.LinkButton linkBtn =
						(System.Web.UI.WebControls.LinkButton)(objFormControl);

					if(strAttribute == "V")
					{linkBtn.Visible = blnAttribute;}
				}
                else if (strControlType == "System.Web.UI.WebControls.Label")
                {
                    System.Web.UI.WebControls.Label _Label =
                        (System.Web.UI.WebControls.Label)(objFormControl);

                    if (strAttribute == "V")
                    { _Label.Visible = blnAttribute; }
                }
                else if (strControlType == "System.Web.UI.WebControls.RequiredFieldValidator")
                {
                    System.Web.UI.WebControls.RequiredFieldValidator _RequiredFieldValidator =
                        (System.Web.UI.WebControls.RequiredFieldValidator)(objFormControl);

                    if (strAttribute == "V")
                    { _RequiredFieldValidator.Visible = blnAttribute; }
                    else if (strAttribute == "E")
                    { _RequiredFieldValidator.Enabled = blnAttribute; }
                }
                else if (strControlType == "System.Web.UI.WebControls.Table")
                {
                    System.Web.UI.WebControls.Table _Table =
                        (System.Web.UI.WebControls.Table)(objFormControl);

                    if (strAttribute == "V")
                    { _Table.Visible = blnAttribute; }
                    else if (strAttribute == "E")
                    { _Table.Enabled = blnAttribute; }
                }
			}
			finally
			{
				//force garbage collection
				GC.Collect();
			}
		}
		
		#endregion

		#region Select Check Box Items

		//Function Name		: CheckBoxSelect()
		//Arguments			: CheckBoxList, Data Table
		//Return Value		: N/A
		//Purpose			: To Select the check box items
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 28/02/2006
		public static void CheckBoxSelect(CheckBoxList chkControl,DataTable dtSelectItem)
		{
			//variable declarations
			int intParamId;
			
			try
			{
				//loop thro the Data Set and get selected 
				for(int intCounter = 0; intCounter < chkControl.Items.Count; intCounter++)
				{
					//get id
					intParamId = Convert.ToInt32(chkControl.Items[intCounter].Value);

					//get the selected 
					foreach(DataRow drSelectItem in dtSelectItem.Rows)
					{
						//check if id matches,
						if(intParamId == Convert.ToInt32(drSelectItem[0]))
						{
							chkControl.Items[intCounter].Selected = true;
							break;
						}
					}
				}
			}
			finally
			{
				//force garbage collection
				GC.Collect();
			}
		}

		#endregion

		#region Check Is Blank 

		//Function Name		: IsBlank()
		//Arguments			: Object
		//Return Value		: Boolean
		//Purpose			: To Check if object is blank
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 28/02/2006
		public static bool IsBlank(object objVal)
		{
			if(objVal == null)
				return true;

			if(objVal.ToString().Trim().Length == 0)
				return true;

			return false;
		}

		#endregion

		#region Grid Column Name

//		public static void FriendlyName(DataTable dtFriendlyName,
//					out DataGrid dgFieldName,int StartIndex,int EndIndex)
//		{
//			//variable declarations
//			int Index = 0;bool IsFriendly = false;
//			
//			try
//			{
//				//loop thro the Datagrid
//				foreach(DataGridColumn dgcFieldName in dgFieldName.Columns)
//				{
//					if((Index > StartIndex) && (Index <= EndIndex))
//					{
//						//loop thro the friendly name datatable
//						foreach(DataRow drFriendly in dtFriendlyName.Rows)
//						{
//							//if column name & friendly field name matches
//							if(dgcFieldName.HeaderText == drFriendly[0].ToString())
//							{
//								IsFriendly = true;
//								//Rename Column Name with friendly name
//								dgcFieldName.HeaderText = drFriendly[1].ToString();
//							}
//						}
//
//						if(!IsFriendly)
//						{
//							//hide the column if no friendly name available
//							dgFriendlyName.Columns[Index].Visible = false;
//						}
//					}
//
//					//increment index
//					Index = Index + 1;
//				}
//			}
//			catch(Exception)
//			{
//				
//			}
//			finally
//			{
//				//force Garbage collection
//				GC.Collect();
//			}
//		}

		#endregion

		#region Remove Control from datagrid

		//Function Name		: RemoveControl()
		//Arguments			: Datagrid, Column Index & Row to be ignored
		//Return Value		: Boolean
		//Purpose			: To remove controls for given column index in datagrid
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 19/07/2006
		public static void RemoveControl(ref DataGrid ControlGrid,int ColumnIndex,
					int IgnoreRowId)
		{
			try
			{
				int RowCounter = 0;
				
				//loop thro the Datagrid items in datagrid - start
				foreach(DataGridItem dgiControlGrid in ControlGrid.Items)
				{
					
					if(RowCounter != IgnoreRowId)
					{
						dgiControlGrid.Cells[ColumnIndex].Controls.Clear();
					}

					//increment row counter
					RowCounter = RowCounter + 1;
				}
				//loop thro the Datagrid items in datagrid - stop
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

		#region Remove unSelected Rows 

		//Purpose			: To remove rows from data table which have not 
		//					  been selected in the datagrid
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 19/07/2006
		public static void RemoveDataTableRows(ref DataGrid ItemGrid,ref DataTable ItemTable,
				string CheckBoxId)
		{
			//variable
			int Counter = 0;

            try
            {
                //loop thro the datagrid items in datagrid - start
                foreach (DataGridItem dgiGridItems in ItemGrid.Items)
                {

                    CheckBox CheckBox = new CheckBox();
                    CheckBox = (CheckBox)(dgiGridItems.FindControl(CheckBoxId));

                    //if check box not checked
                    if (!CheckBox.Checked)
                    {
                        //remove unselected records
                        ItemTable.Rows[Counter].Delete();
                    }

                    //increment Counter
                    Counter = Counter + 1;
                }
                //loop thro the datagrid items in datagrid - stop
            }
            finally { }
		}

		#endregion

        #region Get Grid Selected Item Count 

        //Purpose			: To get the number of Items selected in the datagrid
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 19/07/2006
        public static int GetGridSelectedCount(ref DataGrid ItemGrid,string CheckBoxId)
        {
            //variable
            int Counter = 0;

            try
            {
                //loop thro the datagrid items in datagrid - start
                foreach (DataGridItem dgiGridItems in ItemGrid.Items)
                {
                    HtmlInputCheckBox _HtmlInputCheckBox = new HtmlInputCheckBox();
                    _HtmlInputCheckBox = (HtmlInputCheckBox)(dgiGridItems.FindControl(CheckBoxId));

                    if (_HtmlInputCheckBox.Checked)
                    {
                        Counter++;
                    }
                }
                //loop thro the datagrid items in datagrid - stop

                return Counter;
            }
            finally { }
        }

        #endregion

		#region Hide Rows in Datagrid 

        //Purpose			: To Hide rows from data grid which have not been selected
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 19/07/2006
		public static void HideDataGridRows(DataGrid ItemGrid,string CheckBoxId)
		{
			//variable
			int Counter = 0;

			try
			{
				//loop thro the datagrid items in datagrid - start
				foreach(DataGridItem dgiGridItems in ItemGrid.Items)
				{
					
					CheckBox CheckBox = new CheckBox();
					CheckBox = (CheckBox)(dgiGridItems.FindControl(CheckBoxId));

        			//if check box not checked
					if(!CheckBox.Checked)
					{
						ItemGrid.Items[Counter].Visible = false;
					}

					//increment Counter
					Counter = Counter + 1;
				}
				//loop thro the datagrid items in datagrid - stop
			}
			finally
			{
				//force garbage collection
				GC.Collect();
			}
		}

		#endregion

        #region Hide Rows in Datagrid - Html Check Box 

        //Purpose			: To Hide rows from data grid which have not been selected
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 19/07/2006
        public static void HideDataGridRows(string CheckBoxId,DataGrid ItemGrid)
        {
            //variable
            int Counter = 0;

            try
            {
                //loop thro the datagrid items in datagrid - start
                foreach (DataGridItem dgiGridItems in ItemGrid.Items)
                {

                    HtmlInputCheckBox _HtmlInputCheckBox = new HtmlInputCheckBox();
                    _HtmlInputCheckBox = (HtmlInputCheckBox)(dgiGridItems.FindControl(CheckBoxId));

                    //if check box not checked
                    if (!_HtmlInputCheckBox.Checked)
                    {
                        ItemGrid.Items[Counter].Visible = false;
                    }

                    //increment Counter
                    Counter = Counter + 1;
                }
                //loop thro the datagrid items in datagrid - stop
            }
            finally
            {
                //force garbage collection
                GC.Collect();
            }
        }

        #endregion

		#region Set Selected Records for Datagrid 

		//Purpose			: To select rows from data grid which matches in the given array
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 31/07/2006
		public static void DataGridSelect(ref DataGrid ItemGrid,
			string CheckBoxId,string HiddenBoxId,
			string MatchColumnName,DataTable ItemTable)
		{
			CheckBox _CheckBox;HtmlInputHidden _HtmlInputHidden;
			
			try
			{
				//loop thro the items in the data grid - start
				foreach(DataGridItem dgiItemGrid in ItemGrid.Items)
				{
					//get hidden box from datagrid
					_HtmlInputHidden = new HtmlInputHidden();
					_HtmlInputHidden = (HtmlInputHidden)(dgiItemGrid.FindControl(HiddenBoxId));
                    					
					//get check box from datagrid
					_CheckBox = new CheckBox();
					_CheckBox = (CheckBox)(dgiItemGrid.FindControl(CheckBoxId));

					//loop thro the array to check if row id is available
					foreach(DataRow drItemRow in ItemTable.Rows)
					{
						//if row counter available
						if(_HtmlInputHidden.Value.ToString() == drItemRow[MatchColumnName].ToString())
						{
							//if available set check box to selected
							_CheckBox.Checked = true;
							break;
						}
					}
                }
				//loop thro the items in the data grid - stop
			}
			finally
			{
				//force garbage collection
				GC.Collect();
			}
		}

		#endregion

		#region Select Datagrid Items

		//Function Name		: DataGridSelect()
		//Arguments			: Datagrid, Data Table
		//Purpose			: To select rows from data grid which matches in the Data table
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 16/08/2006
		public static void MultiDataGridSelect(DataGrid ItemGrid,DataTable dtSelectedItem,
				string HiddenBoxId,params string[] arrCheckBoxId)
		{
			//variable declarations
			string HiddenBoxValue = null;string ColumName = null;
			
			try
			{
				//loop thro the items in the data grid - start
				foreach(DataGridItem dgiItemGrid in ItemGrid.Items)
				{
					//get hidden box
					HtmlInputHidden HiddenBox = new HtmlInputHidden();
					HiddenBox = (HtmlInputHidden)(dgiItemGrid.FindControl(HiddenBoxId));
					HiddenBoxValue = HiddenBox.Value.ToString();
					
					//get the selected 
					foreach(DataRow drSelectItem in dtSelectedItem.Rows)
					{
						//check if id matches,
						if(HiddenBoxValue == drSelectItem[0].ToString())
						{													
							//loop thro the Web Controls
							for(int Index = 0;Index < arrCheckBoxId.Length; Index++)
							{
								//get column/control id name
								ColumName = arrCheckBoxId[Index].ToString();
						
								if(dtSelectedItem.Columns.Contains(ColumName))
								{
									if(drSelectItem[ColumName].ToString() == "Y")
									{
										//get check box
										CheckBox CheckBox = new CheckBox();
										CheckBox = (CheckBox)(dgiItemGrid.FindControl(ColumName));
										CheckBox.Checked = true;
									}
								}
							}
						}
					}
				}
				//loop thro the items in the data grid - stop
			}
			finally
			{
				//force garbage collection
				GC.Collect(0);
			}
		}

		#endregion

		#region Select Drop Down List Box Items

		//Purpose			: To Select the Drop Down List Items
		//Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
		//Created Date		: 22/09/2006
		public static void DropDownListSelect(DropDownList ddlControl,
				DataTable dtSelectItem,int RowIndex,int ColumnIndex)
		{
			try
			{
				ddlControl.SelectedValue = dtSelectItem.Rows[RowIndex][ColumnIndex].ToString();
			}
			finally
			{
				//force garbage collection
				GC.Collect();
			}
		}

		#endregion

        #region Move Items Between List Boxes

        //Purpose			: To Move Items between List Boxes
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 09/05/2007
        public static void MoveListItem(ref ListBox MoveFromList, ref ListBox MoveToList,
            bool IsSelectedList)
        {
            try
            {
                //loop thro the Move from Listbox Items - Start
                for (short Counter = 0; Counter < MoveFromList.Items.Count; Counter++)
                {
                    //if the Item meets the requested Selected status
                    if (MoveFromList.Items[Counter].Selected == IsSelectedList)
                    {
                        //Add Item to Move To List Box
                        MoveToList.Items.Add(MoveFromList.Items[Counter]);

                        //Remove the Item from Move From List Box
                        MoveFromList.Items.RemoveAt(Counter);
                    }
                }
                //loop thro the Move from Listbox Items - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }

        }

        #endregion

        #region Populate Drop Down List - Data Table 

        //Purpose			: To populate drop down box,select item using hidden box and data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/05/2007
        public static void DropDownListPopSelect(DataGridItem _DataGridItem,
            string DropDownListId,string HiddenBoxId,DataTable _DataTable,
            string DataTextField,string DataValueField,bool PopulateDropDown)
        {
            try
            {
                DropDownList _DropDownList = (DropDownList)(_DataGridItem.FindControl(DropDownListId));
                HtmlInputHidden _HtmlInputHidden = (HtmlInputHidden)(_DataGridItem.FindControl(HiddenBoxId));

                if (PopulateDropDown)
                {
                    //Populate Drop Down List - Start
                    _DropDownList.DataSource = _DataTable;
                    _DropDownList.DataTextField = DataTextField;
                    _DropDownList.DataValueField = DataValueField;
                    _DropDownList.DataBind();
                    //Populate Drop Down List - Stop
                }
                
                //If Drop Down List Selected value is not null
                if (!FormHelp.IsBlank(_HtmlInputHidden.Value))
                {
                    //Set Selected Drop Down List Item
                    _DropDownList.SelectedValue = _HtmlInputHidden.Value;
                }
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Add Row To DataGrid

        //Purpose			: To Add Row to DataGrid
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/05/2007
        public static void AddRowDataGrid(DataTable _DataTable,ref DataGrid _DataGrid)
        {
            try
            {
                //Add Row to Data Table
                DataRow _DataRow = _DataTable.NewRow();
                _DataTable.Rows.Add(_DataRow);

                //Bind Datagrid
                _DataGrid.DataSource = _DataTable;
                _DataGrid.DataBind();
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }

        }


        #endregion

        #region Populate Drop Down List 

        //Purpose			: To Populate Drop Down List
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/05/2007
        public static void PopulateDropDownList(DataTable _DataTable,
            ref DropDownList _DropDownList,string _DataTextField,
            string _DataValueField)
        {
            try
            {
                //Populate Drop Down List Box - Start
                _DropDownList.DataSource = _DataTable;
                _DropDownList.DataTextField = _DataTextField;
                _DropDownList.DataValueField = _DataValueField;
                _DropDownList.DataBind();
                //Populate Drop Down List Box - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Populate Check Box List 

        //Purpose			: To Check Box List
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 06/06/2009
        public static void PopulateCheckBoxList(DataTable _DataTable,
            ref CheckBoxList _CheckBoxList, string _DataTextField,
            string _DataValueField)
        {
            try
            {
                //Populate Check Box List Box - Start
                _CheckBoxList.DataSource = _DataTable;
                _CheckBoxList.DataTextField = _DataTextField;
                _CheckBoxList.DataValueField = _DataValueField;
                _CheckBoxList.DataBind();
                //Populate Check Box List Box - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Populate Data Grid 

        //Purpose			: To Populate Drop Down List
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/05/2007
        public static void PopulateDataGrid(DataTable _DataTable,
            ref DataGrid _DataGrid)
        {
            try
            {
                //Populate Datagrid - Start
                _DataGrid.DataSource = _DataTable;
                _DataGrid.DataBind();
                //Populate Datagrid - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Populate Grid View 

        //Purpose			: To Populate Drop Down List
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/05/2007
        public static void PopulateGridView(DataTable _DataTable,
            ref GridView _GridView)
        {
            try
            {
                //Populate Datagrid - Start
                _GridView.DataSource = _DataTable;
                _GridView.DataBind();
                //Populate Datagrid - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Populate List Box

        //Purpose			: To Populate List Box
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/05/2007
        public static void PopulateListBox(DataTable _DataTable,
            ref ListBox _ListBox, string _DataTextField,
            string _DataValueField)
        {
            try
            {
                //Populate List Box - Start
                _ListBox.DataSource = _DataTable;
                _ListBox.DataTextField = _DataTextField;
                _ListBox.DataValueField = _DataValueField;
                _ListBox.DataBind();
                //Populate List Box - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Enum To Drop Down List 

        //Purpose			: To Enumerator to Drop Down List Values
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 21/05/2007
        public static void EnumToDropDown(Type _EnumType,ref DropDownList _DropDownList,
            bool ClearItems)
        {
            try
            {
                if (ClearItems)
                {_DropDownList.Items.Clear();}

                //Convert Enum Values to Array
                Array EnumArray = Enum.GetValues(_EnumType);

                //Add Enum Values to Drop Down List - Start
                for (int Index = 0; Index < EnumArray.GetLength(0); Index++)
                {
                    int EnumValue = (int)(EnumArray.GetValue(Index));
                    string EnumName = EnumArray.GetValue(Index).ToString();
                    _DropDownList.Items.Add(new ListItem(EnumName, EnumValue.ToString()));
                }
                //Add Enum Values to Drop Down List - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Enum To Drop Down List - Name as Value 

        //Purpose			: To Enumerator to Drop Down List Values
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 21/05/2007
        public static void EnumToDropDownName(Type _EnumType, ref DropDownList _DropDownList,
            bool ClearItems)
        {
            try
            {
                if (ClearItems)
                { _DropDownList.Items.Clear(); }

                //Convert Enum Values to Array
                Array EnumArray = Enum.GetValues(_EnumType);

                //Add Enum Values to Drop Down List - Start
                for (int Index = 0; Index < EnumArray.GetLength(0); Index++)
                {
                    string EnumName = EnumArray.GetValue(Index).ToString();
                    _DropDownList.Items.Add(new ListItem(EnumName, EnumName));
                }
                //Add Enum Values to Drop Down List - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Enum To Drop Down List - Remove UnderScore 

        //Purpose			: To Enumerator to Drop Down List Values
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 21/05/2007
        public static void EnumToDropDown(Type _EnumType, ref DropDownList _DropDownList,
            bool ClearItems,bool RemoveUnderScore)
        {
            try
            {
                if (ClearItems)
                { _DropDownList.Items.Clear(); }

                //Convert Enum Values to Array
                Array EnumArray = Enum.GetValues(_EnumType);

                //Add Enum Values to Drop Down List - Start
                for (int Index = 0; Index < EnumArray.GetLength(0); Index++)
                {
                    int EnumValue = (int)(EnumArray.GetValue(Index));
                    string EnumName = EnumArray.GetValue(Index).ToString();
                    if (RemoveUnderScore)
                    {
                        EnumName = EnumName.Replace("_", " ");
                    }
                    _DropDownList.Items.Add(new ListItem(EnumName, EnumValue.ToString()));
                }
                //Add Enum Values to Drop Down List - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Enum To Radion Button List 

        //Purpose			: To Enumerator to Radio Button List Values
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 28/05/2009
        public static void EnumToRadioButton(Type _EnumType, ref RadioButtonList _RadioButtonList,
            bool ClearItems,bool RemoveUnderScore)
        {
            try
            {
                if (ClearItems)
                { _RadioButtonList.Items.Clear(); }

                //Convert Enum Values to Array
                Array EnumArray = Enum.GetValues(_EnumType);

                //Add Enum Values to Drop Down List - Start
                for (int Index = 0; Index < EnumArray.GetLength(0); Index++)
                {
                    int EnumValue = (int)(EnumArray.GetValue(Index));
                    string EnumName = EnumArray.GetValue(Index).ToString();
                    if (RemoveUnderScore)
                    {
                        EnumName = EnumName.Replace("_"," ");
                    }
                    _RadioButtonList.Items.Add(new ListItem(EnumName, EnumValue.ToString()));
                }
                //Add Enum Values to Drop Down List - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Array To Drop Down List

        //Purpose			: Array to Drop Down List Values
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 21/05/2007
        public static void ArrayToDropDown(Array _Array, ref DropDownList _DropDownList,
            bool ClearItems)
        {
            try
            {
                if (ClearItems)
                { _DropDownList.Items.Clear(); }

                //Add Array Values to Drop Down List - Start
                for (int Index = 0; Index < _Array.GetLength(0); Index++)
                {
                    int ArrayValue = (int)(_Array.GetValue(Index));
                    string ArrayName = _Array.GetValue(Index).ToString();
                    _DropDownList.Items.Add(new ListItem(ArrayName, ArrayValue.ToString()));
                }
                //Add Array Values to Drop Down List - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Get Datagrid Item Control Value 

        //Purpose			: Get Datagrid Item Control Value
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 28/05/2007
        public static Control GetDatagridItemControl(DataGridItem _DataGridItem,
            string ControlName,out string ControlValue)
        {
            //Declarations
            Control DataGridControl = null; string ControlType = null;
            
            try
            {
                //Clear Control Value String
                ControlValue = string.Empty;

                //Get Datagrid Item Control
                DataGridControl = _DataGridItem.FindControl(ControlName);

                //if Contol Not found
                if (DataGridControl == null) return null;

                //Get Control Type
                ControlType = DataGridControl.GetType().ToString();

                //Get Control Value
                DataHelp.GetControlData(ControlType, DataGridControl, 
                    out ControlName, out ControlValue);

                return DataGridControl;
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Enum To List Box

        //Purpose			: To Enumerator to List Box Values
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 21/05/2007
        public static void EnumToListBox(Type _EnumType, ref ListBox _ListBox,
            bool ClearItems)
        {
            try
            {
                if (ClearItems)
                { _ListBox.Items.Clear(); }

                //Convert Enum Values to Array
                Array EnumArray = Enum.GetValues(_EnumType);

                //Add Enum Values to Drop Down List - Start
                for (int Index = 0; Index < EnumArray.GetLength(0); Index++)
                {
                    int EnumValue = (int)(EnumArray.GetValue(Index));
                    string EnumName = EnumArray.GetValue(Index).ToString();
                    _ListBox.Items.Add(new ListItem(EnumName, EnumValue.ToString()));
                }
                //Add Enum Values to Drop Down List - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Counter To Drop Down List

        //Purpose			: To Counter to Drop Down List Values
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 16/08/2007
        public static void CounterToDropDown(int Counter, int StartIndex,
            ref DropDownList _DropDownList,bool ClearItems)
        {
            try
            {
                if (ClearItems)
                { _DropDownList.Items.Clear(); }

                for (int Index = StartIndex; Index <= Counter; Index++)
                {
                    _DropDownList.Items.Add(
                        new ListItem(Index.ToString(), Index.ToString()));
                }
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Populate Drop Down List 

        //Purpose			: To populate drop down box,select item using hidden box and data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/05/2007
        public static void DropDownListPopSelect(DataGridItem _DataGridItem,
            string DropDownListId, string HiddenBoxId, Type _EnumType,
            bool PopulateDropDown)
        {
            try
            {
                DropDownList _DropDownList = (DropDownList)(_DataGridItem.FindControl(DropDownListId));
                HtmlInputHidden _HtmlInputHidden = (HtmlInputHidden)(_DataGridItem.FindControl(HiddenBoxId));

                if (PopulateDropDown)
                {
                    //Convert Enum Values to Array
                    Array EnumArray = Enum.GetValues(_EnumType);

                    //Add Enum Values to Drop Down List - Start
                    for (int Index = 0; Index < EnumArray.GetLength(0); Index++)
                    {
                        int EnumValue = (int)(EnumArray.GetValue(Index));
                        string EnumName = EnumArray.GetValue(Index).ToString();
                        _DropDownList.Items.Add(new ListItem(EnumName, EnumValue.ToString()));
                    }
                    //Add Enum Values to Drop Down List - Stop
                }

                //If Drop Down List Selected value is not null
                if (!FormHelp.IsBlank(_HtmlInputHidden.Value))
                {
                    //Set Selected Drop Down List Item
                    _DropDownList.SelectedValue = _HtmlInputHidden.Value;
                }
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Populate Drop Down List 

        //Purpose			: To populate drop down box,select item using hidden box and data table
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 17/05/2007
        public static void DropDownListPopSelect(DataGridItem _DataGridItem,
            string DropDownListId, string HiddenBoxId, short RowNumMax,
            bool PopulateDropDown)
        {
            try
            {
                DropDownList _DropDownList = (DropDownList)(_DataGridItem.FindControl(DropDownListId));
                HtmlInputHidden _HtmlInputHidden = (HtmlInputHidden)(_DataGridItem.FindControl(HiddenBoxId));

                if (PopulateDropDown)
                {
                    //Add Enum Values to Drop Down List - Start
                    for (int Index = 1; Index < RowNumMax + 1; Index++)
                    {
                        _DropDownList.Items.Add(new ListItem(Index.ToString(), Index.ToString()));
                    }
                    //Add Enum Values to Drop Down List - Stop
                }

                //If Drop Down List Selected value is not null
                if (!FormHelp.IsBlank(_HtmlInputHidden.Value))
                {
                    //Set Selected Drop Down List Item
                    _DropDownList.SelectedValue = _HtmlInputHidden.Value;
                }
            }
            finally
            {
                //force garbage collection
                GC.Collect(0);
            }
        }

        #endregion

        #region Hide Rows in Datagrid 

        //Purpose			: To Hide rows from data grid which have not 
        //					  been selected
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 19/07/2006
        public static void HideDataGridRows(DataGrid ItemGrid,string CheckBoxId,
            bool HideCheckBoxColumn,short CheckBoxColumnIndex)
        {
            //variable
            int Counter = 0;

            try
            {
                //loop thro the datagrid items in datagrid - start
                foreach (DataGridItem dgiGridItems in ItemGrid.Items)
                {
                    CheckBox CheckBox = new CheckBox();
                    CheckBox = (CheckBox)(dgiGridItems.FindControl(CheckBoxId));

                    //if check box not checked
                    if (!CheckBox.Checked)
                    {
                        ItemGrid.Items[Counter].Visible = false;
                    }

                    //increment Counter
                    Counter = Counter + 1;
                }
                //loop thro the datagrid items in datagrid - stop

                if (HideCheckBoxColumn)
                { ItemGrid.Columns[CheckBoxColumnIndex].Visible = false; }
            }
            finally
            {
                //force garbage collection
                GC.Collect();
            }
        }

        #endregion

        #region Get Grid View Row Control 

        //Purpose			: To Get the GridView Row Control
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 16/05/2009
        public static void GetGridViewControl(ref GridViewRow _GridViewRow,
            string ControlName, ref Control _Control)
        {
            try
            {
                _Control = _GridViewRow.FindControl(ControlName);
            }
            finally
            {
                //force garbage collection
                GC.Collect();
            }
        }

        #endregion 

        #region Get Data Grid Control 

        //Purpose			: To Get the Data Grid Row Control
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 27/05/2009
        public static void GetDataGridControl(ref DataGridItem _DataGridItem,
            string ControlName, ref Control _Control)
        {
            try
            {
                _Control = _DataGridItem.FindControl(ControlName);
            }
            finally
            {
                //force garbage collection
                GC.Collect();
            }
        }

        #endregion 

        #region Get Data Grid Control 

        //Purpose			: To Get the Data Grid Row Control
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 27/05/2009
        public static Control GetDataGridControl(DataGridItem _DataGridItem,
            string ControlName)
        {
            try
            {
                return _DataGridItem.FindControl(ControlName);
            }
            finally
            {
                //force garbage collection
                GC.Collect();
            }
        }

        #endregion 

        #region Check Box List Select 

        //Purpose			: To Select the Check Box List Item
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 07/06/2009
        public static void CheckBoxListSelect(ref CheckBoxList _CheckBoxList,
            DataTable ItemsToBeSelected, string ColumnName)
        {
            try
            {
                //loop thro the Data Table - Start
                foreach (DataRow _DataRow in ItemsToBeSelected.Rows)
                {
                    //loop thro the Check Box List Items - Start
                    for (short Index = 0; Index < _CheckBoxList.Items.Count; Index++)
                    {
                        //if the Check Box List Value and Selected Items matches - Start
                        if (_CheckBoxList.Items[Index].Value == 
                            clsGeneric.NullToString(_DataRow[ColumnName]))
                        {
                            _CheckBoxList.Items[Index].Selected = true;
                        }
                        //if the Check Box List Value and Selected Items matches - Stop
                    }
                    //loop thro the Check Box List Items - Stop
                }
                //loop thro the Data Table - Stop
            }
            finally
            {
                //force garbage collection
                GC.Collect();
            }
        }

        #endregion

        #region Reset Page Controls 

        //Purpose			: To Reset Page Controls 
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/08/2009
        public static void ResetFormControls(Page _Webform, 
            params object[] _WebFormControls)
        {

            //variable declarations - Start
            object _WebFormControl = null; string ControlType = null;
            //variable declarations - Stop
            
            try
            {
                //loop thro the Web Controls - Start
                for (short Index = 0; Index < _WebFormControls.Length; Index++)
                {
                    //get the Web Control from the list of web controls for given index
                    _WebFormControl = _WebFormControls[Index];

                    if (_WebFormControl != null)
                    {
                        //get web control type from the list of web controls for given index
                        ControlType = _WebFormControls[Index].GetType().ToString();

                        //reset Control
                        ResetControl(ControlType, _WebFormControl);
                    }
                }
                //loop thro the Web Controls - Stop
            }
            finally { }
        }

        #endregion

        #region Reset UserControl Controls 
         
        //Purpose			: To Reset Page Controls 
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/08/2009
        public static void ResetFormControls(UserControl _UserControl,
            params object[] _UserControls)
        {

            //variable declarations - Start
            object _UserWebControl = null; string ControlType = null;
            //variable declarations - Stop

            try
            {
                //loop thro the Web Controls - Start
                for (short Index = 0; Index < _UserControls.Length; Index++)
                {
                    //get the Web Control from the list of web controls for given index
                    _UserWebControl = _UserControls[Index];

                    if (_UserWebControl != null)
                    {
                        //get web control type from the list of web controls for given index
                        ControlType = _UserControls[Index].GetType().ToString();

                        //reset Control
                        ResetControl(ControlType, _UserWebControl);
                    }
                }
                //loop thro the Web Controls - Stop
            }
            finally { }
        }

        #endregion

        #region Reset Controls 

        private static void ResetControl(string ControlType,object WebControl)
        {
            try
            {
                switch (ControlType)
                {
                    case "System.Web.UI.WebControls.TextBox":
                        TextBox _TextBox = (TextBox)(WebControl);
                        _TextBox.Text = string.Empty;
                        break;
                    case "System.Web.UI.WebControls.DropDownList":
                        DropDownList _DropDownList = (DropDownList)(WebControl);
                        _DropDownList.SelectedIndex = 0;
                        break;
                    case "System.Web.UI.WebControls.RadioButtonList":
                        RadioButtonList _RadioButtonList = (RadioButtonList)(WebControl);
                        _RadioButtonList.SelectedIndex = 0;
                        break;
                    case "System.Web.UI.WebControls.HtmlInputHidden":
                        HtmlInputHidden _HtmlInputHidden = (HtmlInputHidden)(WebControl);
                        _HtmlInputHidden.Value = string.Empty;
                        break;
                    case "System.Web.UI.WebControls.CheckBox":
                        CheckBox _CheckBox = (CheckBox)(WebControl);
                        _CheckBox.Checked = false;
                        break;
                    case "System.Web.UI.WebControls.ListBox":
                        ListBox _ListBox = (ListBox)(WebControl);
                        _ListBox.ClearSelection();
                        break;
                }
            }
            finally { }
        }

        #endregion

        #region Get Page Controls 

        //Purpose			: To Get Page Controls 
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/11/2011
        public static void GetPageObject(Page _Webform, 
            string ControlName, ref Control _Control)
        {

            _Control = _Webform.FindControl(ControlName);
        }

        #endregion 

        #region Get UserControl Controls 

        //Purpose			: To Get Usercontrol Controls 
        //Author			: Sujith Sharatchandran - T-Melmax Sdn Bhd
        //Created Date		: 18/11/2011
        public static void GetUserControlObject(UserControl _UserControl,
            string ControlName, ref Control _Control)
        {

            _Control = _UserControl.FindControl(ControlName);
        }

        #endregion 
    }
}

