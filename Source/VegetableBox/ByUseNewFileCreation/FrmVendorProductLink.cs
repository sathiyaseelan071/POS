using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VegetableBox
{
    public partial class FrmVendorProductLink : Form
    {

        ClsFrmVendorProductLink clsFrmVendorProductLink = new ClsFrmVendorProductLink();
        public FrmVendorProductLink()
        {
            InitializeComponent();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you want to exit ?", "Vegetable Box", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    if (Global.mdiVegetableBox != null)
                        Global.mdiVegetableBox.CloseForm(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void FrmVendorPayment_Load(object sender, EventArgs e)
        {
            try
            {
                this.LoadControls();
                this.ClearEntry();
                this.ClearAndLoadView();
                this.CmbVendorName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void LoadControls()
        {
            try
            {
                this.clsFrmVendorProductLink = new ClsFrmVendorProductLink();

                this.clsFrmVendorProductLink.GetVendorBillDetails();

                this.clsFrmVendorProductLink.GetMasterData();

                if (this.clsFrmVendorProductLink.VendorMaster.IsDataTableValid())
                {
                    FillControls.ComboBoxFill(this.CmbVendorName, this.clsFrmVendorProductLink.VendorMaster, "Code", "Name", false, "");
                }

            }
            catch
            {
                throw;
            }
        }

        private void ClearEntry()
        {
            try
            {
                this.DgvVendorInvoiceDetails.DataSource = null;

                this.CmbVendorName.Tag = null; //TranNo
                this.CmbVendorName.SelectedIndex = -1;
                this.TxtBillNo.Tag = null; //RefTranNo
                this.TxtBillNo.Text = string.Empty;

                this.DgvVendorInvoiceDetails.DataSource = null;
                this.DgvVendorInvoiceDetails.ClearSelection();
                
                this.TxtTotalBillAmount.Text = string.Empty;
                
                this.CmbVendorName.Enabled = true;
                this.DgvVendorInvoiceDetails.Enabled = true;

                this.ErrorProvider.Clear();
                this.BtnSave.Text = "&Save";

                if (Global.currentUserId == 1) //ADMIN
                {
                    this.BtnEdit.Enabled = true;
                }
                else
                {
                    this.BtnEdit.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void ClearAndLoadView()
        {
            try
            {
                this.DGView.DataSource = null;
                this.DGView.ClearSelection();

                this.clsFrmVendorProductLink.View();
                this.DGView.DataSource = clsFrmVendorProductLink.VendorPaymentData.Copy();

                this.SetGridStyle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        #region "Common TextBox KeyPress Events"

        private void TextBox_Enter(object sender, EventArgs e)
        {
            try
            {
                TextBox TextBox = (TextBox)sender;
                TextBox.BackColor = Color.White;
                if (TextBox.Text.Length > 0)
                {
                    TextBox.SelectionStart = 0;
                    TextBox.SelectionLength = TextBox.Text.Length;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            try
            {
                TextBox TextBox = (TextBox)sender;
                TextBox.BackColor = Color.WhiteSmoke;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void Decimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                // allows 0-9, backspace, and decimal
                if (((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != 46))
                {
                    e.Handled = true;
                    return;
                }

                // checks to make sure only 1 decimal is allowed
                if (e.KeyChar == 46)
                {
                    if ((sender as TextBox).Text.IndexOf(e.KeyChar) != -1)
                        e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void Number_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void AlphaNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void ReadOnlyTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private string ToConvertDecimalFormatString(string value)
        {
            try
            {
                return (value.Trim() == string.Empty ? "0.00" : Math.Round(Convert.ToDecimal(value.Trim()), 2).ToString("0.00"));
            }
            catch
            {
                throw;
            }
        }

        private void ComboBox_Enter(object sender, EventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox != null)
            {
                this.BeginInvoke(new Action(() => comboBox.DroppedDown = true));
            }
        }

        #endregion

        private void FrmVendorPayment_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter && !DgvVendorInvoiceDetails.Focused)
                    SendKeys.Send("{TAB}");

                if (e.Control && e.KeyCode == Keys.G)
                    DGView.Focus();

                if (e.KeyCode == Keys.F1)
                    CmbVendorName.Focus();

                if (e.KeyCode == Keys.Escape)
                    BtnExit.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void FrmVendorPayment_Activated(object sender, EventArgs e)
        {
            try
            {
                this.CmbVendorName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validation();

                clsFrmVendorProductLink.VendorCode = (int)this.CmbVendorName.SelectedValue;
                clsFrmVendorProductLink.BillNo = this.TxtBillNo.Text.Trim();
                clsFrmVendorProductLink.RefTranNo = this.TxtBillNo.Tag != null ? Convert.ToInt32(this.TxtBillNo.Tag) : 0;
                clsFrmVendorProductLink.TranNo = this.CmbVendorName.Tag != null ? Convert.ToInt32(this.CmbVendorName.Tag) : 0;

                if (BtnSave.Text.ToUpper() == "&SAVE")
                {
                    clsFrmVendorProductLink.Save();
                    MessageBox.Show("Saved Successfully...");
                }
                else
                {
                    clsFrmVendorProductLink.Update();
                    MessageBox.Show("Update Successfully...");
                }

                this.LoadControls();
                this.ClearEntry();
                this.ClearAndLoadView();

                this.CmbVendorName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void Validation()
        {
            try
            {
                bool IsValid = true;
                this.ErrorProvider.Clear();

                if (this.CmbVendorName.SelectedValue == null || this.CmbVendorName.SelectedValue.ToString() == string.Empty)
                {
                    this.ErrorProvider.SetError(this.CmbVendorName, "Please select the vendor.");
                    IsValid = false;
                }

                if (string.IsNullOrEmpty(this.TxtBillNo.Text.Trim()))
                {
                    this.ErrorProvider.SetError(this.TxtBillNo, "Please enter the bill no.");
                    IsValid = false;
                }

                if (IsValid == false)
                {
                    throw new Exception("Please enter the valid input...");
                }
            }
            catch
            {
                throw;
            }
        }

        private void SetGridStyle()
        {
            try
            {
                DGView.Columns[VendorPaymentTable.ColumnName.SNo].Visible = false;
                DGView.Columns[VendorPaymentTable.ColumnName.TranNo].Visible = true;
                DGView.Columns[VendorPaymentTable.ColumnName.VendorCode].Visible = false;
                DGView.Columns[VendorPaymentTable.ColumnName.PaymentTypeCode].Visible = false;
                DGView.Columns[VendorPaymentTable.ColumnName.TransTypeCode].Visible = false;
                DGView.Columns[VendorPaymentTable.ColumnName.RefTranNo].Visible = false;

                DGView.Columns[VendorPaymentTable.ColumnName.TranNo].HeaderText = "TranNo";
                DGView.Columns[VendorPaymentTable.ColumnName.VendorName].HeaderText = "Vendor Name";
                DGView.Columns[VendorPaymentTable.ColumnName.TransType].HeaderText = "Trans-Type";
                DGView.Columns[VendorPaymentTable.ColumnName.BillNo].HeaderText = "Bill No";
                DGView.Columns[VendorPaymentTable.ColumnName.BillDate].HeaderText = "Bill Date";
                DGView.Columns[VendorPaymentTable.ColumnName.AmountPaid].HeaderText = "Amount Paid";
                DGView.Columns[VendorPaymentTable.ColumnName.PaymentType].HeaderText = "Payment-Type";
                DGView.Columns[VendorPaymentTable.ColumnName.Remarks].HeaderText = "Remarks";
                DGView.Columns[VendorPaymentTable.ColumnName.UpdatedBy].HeaderText = "UpdatedBy";
                DGView.Columns[VendorPaymentTable.ColumnName.UpdatedDate].HeaderText = "UpdatedDate";

                foreach (DataGridViewColumn DGVColumn in DGView.Columns)
                {
                    if (DGVColumn.Name == VendorPaymentTable.ColumnName.VendorName || DGVColumn.Name == VendorPaymentTable.ColumnName.TransType)
                        DGVColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    else if (DGVColumn.Name == VendorPaymentTable.ColumnName.AmountPaid)
                        DGVColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    else
                        DGVColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;

                    if (DGVColumn.Name == VendorPaymentTable.ColumnName.AmountPaid)
                    {
                        DGVColumn.DefaultCellStyle.Format = "0.00";
                        DGVColumn.ValueType = typeof(decimal);
                        DGVColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        private int DGSelectedRowIndex = 0;
        private void DGView_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DGSelectedRowIndex = e.RowIndex;
                if (e.RowIndex >= 0)
                {
                    DGView.Rows[e.RowIndex].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGView.SelectedRows.Count > 0)
                {
                    this.ClearEntry();
                    this.ErrorProvider.Clear();

                    int _TransNo = Convert.ToInt32(DGView[VendorPaymentTable.ColumnName.TranNo, DGSelectedRowIndex].Value);

                    if (clsFrmVendorProductLink.VendorPaymentData.AsEnumerable().Where(x => x.Field<int>(VendorPaymentTable.ColumnName.TranNo) == _TransNo).Count() > 0)
                    {
                        DataRow? _DataRow = clsFrmVendorProductLink.VendorPaymentData.AsEnumerable().Where(x => x.Field<int>(VendorPaymentTable.ColumnName.TranNo) == _TransNo).FirstOrDefault();

                        this.CmbVendorName.Tag = Convert.ToInt32(_DataRow[VendorPaymentTable.ColumnName.TranNo]);
                        this.CmbVendorName.SelectedValue = _DataRow[VendorPaymentTable.ColumnName.VendorCode].ToString();

                        this.TxtBillNo.Text = _DataRow[VendorPaymentTable.ColumnName.BillNo].ToString();
                        this.TxtBillNo.Tag = _DataRow[VendorPaymentTable.ColumnName.RefTranNo].ToString();
                        
                        this.CmbVendorName.Enabled = false;
                        this.DgvVendorInvoiceDetails.Enabled = false;

                        this.BtnSave.Text = "&Update";                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.ClearEntry();
                this.CmbVendorName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void TxtFilterVendor_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (clsFrmVendorProductLink.VendorPaymentData.Rows.Count > 0)
                {
                    this.SetGridStyle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void CmbFilterTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (clsFrmVendorProductLink.VendorPaymentData.Rows.Count > 0)
                {
                    this.SetGridStyle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void DoFillVendorBillSearchGridControl(int? FilterProduct)
        {
            try
            {
                DataTable _DtSearch = new DataTable();
                if (FilterProduct != null && FilterProduct >= 0)
                {
                    if (clsFrmVendorProductLink.VendorBillDetailsData != null && clsFrmVendorProductLink.VendorBillDetailsData.Rows.Count > 0)
                    {
                        _DtSearch.Columns.Add(VendorBillDetailsData.ColumnName.TranNo, typeof(int));
                        _DtSearch.Columns.Add(VendorBillDetailsData.ColumnName.VendorCode, typeof(int));
                        _DtSearch.Columns.Add(VendorBillDetailsData.ColumnName.BillNo, typeof(string));
                        _DtSearch.Columns.Add(VendorBillDetailsData.ColumnName.BillDate, typeof(DateTime));
                        _DtSearch.Columns.Add(VendorBillDetailsData.ColumnName.BillAmount, typeof(decimal));
                        _DtSearch.Columns.Add(VendorBillDetailsData.ColumnName.PaidTillNow, typeof(decimal));
                        _DtSearch.Columns.Add(VendorBillDetailsData.ColumnName.PendingAmount, typeof(decimal));

                        if (clsFrmVendorProductLink.VendorBillDetailsData.AsEnumerable().Where(x => x.Field<int>(VendorBillDetailsData.ColumnName.VendorCode) == FilterProduct).Count() > 0)
                        {
                            _DtSearch = clsFrmVendorProductLink.VendorBillDetailsData.AsEnumerable()
                                .Where(x => x.Field<int>(VendorBillDetailsData.ColumnName.VendorCode) == FilterProduct)
                                .OrderBy(x => x.Field<DateTime>(VendorBillDetailsData.ColumnName.BillDate))
                                .Select(g =>
                                {
                                    var row = _DtSearch.NewRow();
                                    row[VendorBillDetailsData.ColumnName.TranNo] = g.Field<int>(VendorBillDetailsData.ColumnName.TranNo);
                                    row[VendorBillDetailsData.ColumnName.VendorCode] = g.Field<int>(VendorBillDetailsData.ColumnName.VendorCode);
                                    row[VendorBillDetailsData.ColumnName.BillNo] = g.Field<string>(VendorBillDetailsData.ColumnName.BillNo);
                                    row[VendorBillDetailsData.ColumnName.BillDate] = g.Field<DateTime>(VendorBillDetailsData.ColumnName.BillDate);
                                    row[VendorBillDetailsData.ColumnName.BillAmount] = g.Field<decimal>(VendorBillDetailsData.ColumnName.BillAmount);
                                    row[VendorBillDetailsData.ColumnName.PaidTillNow] = g.Field<decimal>(VendorBillDetailsData.ColumnName.PaidTillNow);
                                    row[VendorBillDetailsData.ColumnName.PendingAmount] = g.Field<decimal>(VendorBillDetailsData.ColumnName.PendingAmount);
                                    return row;
                                }
                                ).CopyToDataTable();
                        }

                        DgvVendorInvoiceDetails.DataSource = _DtSearch;

                        DgvVendorInvoiceDetails.Columns[VendorBillDetailsData.ColumnName.TranNo].Visible = false;
                        DgvVendorInvoiceDetails.Columns[VendorBillDetailsData.ColumnName.VendorCode].Visible = false;

                        DgvVendorInvoiceDetails.Columns[VendorBillDetailsData.ColumnName.BillNo].HeaderText = "Bill No";
                        DgvVendorInvoiceDetails.Columns[VendorBillDetailsData.ColumnName.BillDate].HeaderText = "Bill Date";
                        DgvVendorInvoiceDetails.Columns[VendorBillDetailsData.ColumnName.BillAmount].HeaderText = "Bill Amount";
                        DgvVendorInvoiceDetails.Columns[VendorBillDetailsData.ColumnName.PaidTillNow].HeaderText = "Paid Till Now";
                        DgvVendorInvoiceDetails.Columns[VendorBillDetailsData.ColumnName.PendingAmount].HeaderText = "Pending Amount";

                        foreach (DataGridViewColumn DGVColumn in DgvVendorInvoiceDetails.Columns)
                        {
                            //if (DGVColumn.Name == VendorBillDetailsData.ColumnName.BillAmount)
                            //    DGVColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
                            //else

                            DGVColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                            if (DGVColumn.Name == VendorBillDetailsData.ColumnName.BillAmount || DGVColumn.Name == VendorBillDetailsData.ColumnName.PaidTillNow
                                || DGVColumn.Name == VendorBillDetailsData.ColumnName.PendingAmount)
                            {
                                DGVColumn.DefaultCellStyle.Format = "0.00";
                                DGVColumn.ValueType = typeof(decimal);
                                DGVColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                        }


                    }
                }
                else
                {
                    DgvVendorInvoiceDetails.DataSource = _DtSearch;
                }
                this.DgvVendorInvoiceDetails.ClearSelection();
            }
            catch
            {
                throw;
            }
        }

        private void ClearLoadedBillDetails()
        {
            try
            {
                this.TxtBillNo.Tag = string.Empty;
                this.TxtBillNo.Text = string.Empty;
                this.TxtTotalBillAmount.Text = string.Empty;            }
            catch
            {
                throw;
            }
        }

        private void LoadCurrentBillSelection()
        {
            try
            {
                this.ClearLoadedBillDetails();

                if (DgvVendorInvoiceDetails.Rows.Count > 0)
                {
                    this.TxtBillNo.Tag = (int)DgvVendorInvoiceDetails.CurrentRow.Cells[VendorBillDetailsData.ColumnName.TranNo].Value;
                    this.TxtBillNo.Text = Convert.ToString(DgvVendorInvoiceDetails.CurrentRow.Cells[VendorBillDetailsData.ColumnName.BillNo].Value);
                    this.TxtTotalBillAmount.Text = Convert.ToString(DgvVendorInvoiceDetails.CurrentRow.Cells[VendorBillDetailsData.ColumnName.BillAmount].Value);
                }
            }
            catch
            {
                throw;
            }
        }

        private void CmbVendorName_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.CmbVendorName.Focused)
                    this.ErrorProvider.Clear();

                if (this.CmbVendorName.Focused && this.CmbVendorName.SelectedIndex >= 0)
                {
                    this.ClearLoadedBillDetails();
                    this.DoFillVendorBillSearchGridControl(Convert.ToInt32(this.CmbVendorName.SelectedValue));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private int DGVendorSelectedRowIndex = 0;
        private void DgvVendorInvoiceDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DGVendorSelectedRowIndex = e.RowIndex;
                if (e.RowIndex >= 0)
                {
                    DgvVendorInvoiceDetails.Rows[e.RowIndex].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void DgvVendorInvoiceDetails_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter && DgvVendorInvoiceDetails.Rows.Count > 0)
                {
                    this.ErrorProvider.Clear();
                    this.LoadCurrentBillSelection();
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void DgvVendorInvoiceDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (DgvVendorInvoiceDetails.Rows.Count > 0)
                {
                    this.ErrorProvider.Clear();
                    this.LoadCurrentBillSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }

        private void CmbVendorName_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                this.ClearLoadedBillDetails();
                this.DoFillVendorBillSearchGridControl(Convert.ToInt32(this.CmbVendorName.SelectedValue));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vegetable Box");
            }
        }
    }
}
