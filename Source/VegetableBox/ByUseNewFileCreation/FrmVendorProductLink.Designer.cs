namespace VegetableBox
{
    partial class FrmVendorProductLink
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            DGView = new DataGridView();
            tableLayoutPanel5 = new TableLayoutPanel();
            BtnEdit = new Button();
            BtnExit = new Button();
            tableLayoutPanel6 = new TableLayoutPanel();
            panel1 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            BtnCancel = new Button();
            BtnSave = new Button();
            label1 = new Label();
            CmbVendorName = new ComboBox();
            DgvVendorInvoiceDetails = new DataGridView();
            label7 = new Label();
            TxtBillNo = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            TxtTotalBillAmount = new TextBox();
            label5 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            ErrorProvider = new ErrorProvider(components);
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGView).BeginInit();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvVendorInvoiceDetails).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel4, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel6, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1402, 654);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(DGView, 0, 1);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel5, 0, 3);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(423, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 5;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 19.8374882F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 59.5124664F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 7.09815931F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 8.592508F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 4.959372F));
            tableLayoutPanel4.Size = new Size(976, 648);
            tableLayoutPanel4.TabIndex = 1;
            // 
            // DGView
            // 
            DGView.AllowUserToAddRows = false;
            DGView.AllowUserToDeleteRows = false;
            DGView.AllowUserToResizeRows = false;
            DGView.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = Color.IndianRed;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle1.SelectionForeColor = Color.IndianRed;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DGView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DGView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(0, 64, 64);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle2.SelectionForeColor = Color.ForestGreen;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DGView.DefaultCellStyle = dataGridViewCellStyle2;
            DGView.Dock = DockStyle.Fill;
            DGView.Location = new Point(3, 131);
            DGView.MultiSelect = false;
            DGView.Name = "DGView";
            DGView.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = Color.Maroon;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            DGView.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            DGView.RowHeadersVisible = false;
            DGView.RowTemplate.Height = 25;
            DGView.Size = new Size(970, 379);
            DGView.TabIndex = 0;
            DGView.CellEnter += DGView_CellEnter;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 9;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6666641F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel5.Controls.Add(BtnEdit, 7, 0);
            tableLayoutPanel5.Controls.Add(BtnExit, 8, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(3, 561);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Size = new Size(970, 49);
            tableLayoutPanel5.TabIndex = 1;
            // 
            // BtnEdit
            // 
            BtnEdit.Dock = DockStyle.Fill;
            BtnEdit.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            BtnEdit.ForeColor = Color.Maroon;
            BtnEdit.Location = new Point(647, 3);
            BtnEdit.Name = "BtnEdit";
            BtnEdit.Size = new Size(155, 43);
            BtnEdit.TabIndex = 7;
            BtnEdit.Text = "&De-Link";
            BtnEdit.UseVisualStyleBackColor = false;
            BtnEdit.Click += BtnEdit_Click;
            // 
            // BtnExit
            // 
            BtnExit.Dock = DockStyle.Fill;
            BtnExit.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            BtnExit.ForeColor = Color.Crimson;
            BtnExit.Location = new Point(808, 3);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(159, 43);
            BtnExit.TabIndex = 8;
            BtnExit.Text = "E&xit";
            BtnExit.UseVisualStyleBackColor = false;
            BtnExit.Click += BtnExit_Click;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 1;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.Controls.Add(panel1, 0, 1);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 3);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 3;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 6.43274832F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 85.81871F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 7.748538F));
            tableLayoutPanel6.Size = new Size(414, 648);
            tableLayoutPanel6.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 44);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(3);
            panel1.Size = new Size(408, 550);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 4;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.49519F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 95.00961F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.49519F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 2, 9);
            tableLayoutPanel2.Controls.Add(label1, 1, 1);
            tableLayoutPanel2.Controls.Add(CmbVendorName, 2, 1);
            tableLayoutPanel2.Controls.Add(DgvVendorInvoiceDetails, 1, 5);
            tableLayoutPanel2.Controls.Add(label7, 1, 3);
            tableLayoutPanel2.Controls.Add(TxtBillNo, 2, 3);
            tableLayoutPanel2.Controls.Add(label2, 1, 2);
            tableLayoutPanel2.Controls.Add(textBox2, 2, 2);
            tableLayoutPanel2.Controls.Add(label4, 1, 6);
            tableLayoutPanel2.Controls.Add(TxtTotalBillAmount, 2, 6);
            tableLayoutPanel2.Controls.Add(label5, 1, 7);
            tableLayoutPanel2.Controls.Add(textBox1, 2, 7);
            tableLayoutPanel2.Controls.Add(label3, 1, 4);
            tableLayoutPanel2.Controls.Add(textBox3, 2, 4);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 11;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.19117641F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.476105F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.476105F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.476105F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.476105F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 25.8088F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.476105F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.476105F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.476105F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.476105F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7.19117641F));
            tableLayoutPanel2.Size = new Size(400, 542);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.5686283F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39.2156868F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39.2156868F));
            tableLayoutPanel3.Controls.Add(BtnCancel, 2, 0);
            tableLayoutPanel3.Controls.Add(BtnSave, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(113, 457);
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(279, 40);
            tableLayoutPanel3.TabIndex = 21;
            // 
            // BtnCancel
            // 
            BtnCancel.Dock = DockStyle.Fill;
            BtnCancel.ForeColor = Color.Crimson;
            BtnCancel.Location = new Point(172, 3);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(104, 34);
            BtnCancel.TabIndex = 1;
            BtnCancel.Text = "&Cancel";
            BtnCancel.UseVisualStyleBackColor = false;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // BtnSave
            // 
            BtnSave.Dock = DockStyle.Fill;
            BtnSave.ForeColor = Color.DarkGreen;
            BtnSave.Location = new Point(63, 3);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(103, 34);
            BtnSave.TabIndex = 0;
            BtnSave.Text = "&Link";
            BtnSave.UseVisualStyleBackColor = false;
            BtnSave.Click += BtnSave_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(163, 0, 34);
            label1.Location = new Point(10, 49);
            label1.Name = "label1";
            label1.Size = new Size(100, 18);
            label1.TabIndex = 0;
            label1.Text = "Vendor Name*";
            // 
            // CmbVendorName
            // 
            CmbVendorName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            CmbVendorName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CmbVendorName.AutoCompleteSource = AutoCompleteSource.ListItems;
            CmbVendorName.FormattingEnabled = true;
            CmbVendorName.Location = new Point(115, 46);
            CmbVendorName.Margin = new Padding(2);
            CmbVendorName.Name = "CmbVendorName";
            CmbVendorName.Size = new Size(275, 26);
            CmbVendorName.TabIndex = 1;
            CmbVendorName.SelectedValueChanged += CmbVendorName_SelectedValueChanged;
            CmbVendorName.Validating += CmbVendorName_Validating;
            // 
            // DgvVendorInvoiceDetails
            // 
            DgvVendorInvoiceDetails.AllowUserToAddRows = false;
            DgvVendorInvoiceDetails.AllowUserToDeleteRows = false;
            DgvVendorInvoiceDetails.AllowUserToResizeColumns = false;
            DgvVendorInvoiceDetails.AllowUserToResizeRows = false;
            DgvVendorInvoiceDetails.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Calibri", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle4.ForeColor = Color.IndianRed;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle4.SelectionForeColor = Color.IndianRed;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            DgvVendorInvoiceDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            DgvVendorInvoiceDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableLayoutPanel2.SetColumnSpan(DgvVendorInvoiceDetails, 2);
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Calibri", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(0, 64, 64);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle5.SelectionForeColor = Color.ForestGreen;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            DgvVendorInvoiceDetails.DefaultCellStyle = dataGridViewCellStyle5;
            DgvVendorInvoiceDetails.Dock = DockStyle.Fill;
            DgvVendorInvoiceDetails.Location = new Point(10, 201);
            DgvVendorInvoiceDetails.MultiSelect = false;
            DgvVendorInvoiceDetails.Name = "DgvVendorInvoiceDetails";
            DgvVendorInvoiceDetails.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Control;
            dataGridViewCellStyle6.Font = new Font("Calibri", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle6.ForeColor = Color.Maroon;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            DgvVendorInvoiceDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            DgvVendorInvoiceDetails.RowHeadersVisible = false;
            DgvVendorInvoiceDetails.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            DgvVendorInvoiceDetails.RowTemplate.Height = 25;
            DgvVendorInvoiceDetails.Size = new Size(379, 133);
            DgvVendorInvoiceDetails.TabIndex = 2;
            DgvVendorInvoiceDetails.CellClick += DgvVendorInvoiceDetails_CellClick;
            DgvVendorInvoiceDetails.CellEnter += DgvVendorInvoiceDetails_CellEnter;
            DgvVendorInvoiceDetails.KeyDown += DgvVendorInvoiceDetails_KeyDown;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(163, 0, 34);
            label7.Location = new Point(10, 129);
            label7.Name = "label7";
            label7.Size = new Size(100, 18);
            label7.TabIndex = 3;
            label7.Text = "Vendor Name";
            // 
            // TxtBillNo
            // 
            TxtBillNo.Anchor = AnchorStyles.Left;
            TxtBillNo.BackColor = Color.WhiteSmoke;
            TxtBillNo.ForeColor = Color.ForestGreen;
            TxtBillNo.Location = new Point(116, 125);
            TxtBillNo.MaxLength = 10;
            TxtBillNo.Name = "TxtBillNo";
            TxtBillNo.ReadOnly = true;
            TxtBillNo.Size = new Size(273, 26);
            TxtBillNo.TabIndex = 4;
            TxtBillNo.Enter += TextBox_Enter;
            TxtBillNo.KeyPress += Decimal_KeyPress;
            TxtBillNo.Leave += TextBox_Leave;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(163, 0, 34);
            label2.Location = new Point(10, 89);
            label2.Name = "label2";
            label2.Size = new Size(100, 18);
            label2.TabIndex = 7;
            label2.Text = "Vendor Code";
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Left;
            textBox2.BackColor = Color.WhiteSmoke;
            textBox2.ForeColor = Color.ForestGreen;
            textBox2.Location = new Point(116, 85);
            textBox2.MaxLength = 10;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(92, 26);
            textBox2.TabIndex = 4;
            textBox2.Enter += TextBox_Enter;
            textBox2.KeyPress += Decimal_KeyPress;
            textBox2.Leave += TextBox_Leave;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(163, 0, 34);
            label4.Location = new Point(10, 348);
            label4.Name = "label4";
            label4.Size = new Size(100, 18);
            label4.TabIndex = 7;
            label4.Text = "Product Code";
            // 
            // TxtTotalBillAmount
            // 
            TxtTotalBillAmount.Anchor = AnchorStyles.Left;
            TxtTotalBillAmount.BackColor = Color.WhiteSmoke;
            TxtTotalBillAmount.ForeColor = Color.ForestGreen;
            TxtTotalBillAmount.Location = new Point(116, 344);
            TxtTotalBillAmount.MaxLength = 13;
            TxtTotalBillAmount.Name = "TxtTotalBillAmount";
            TxtTotalBillAmount.ReadOnly = true;
            TxtTotalBillAmount.Size = new Size(92, 26);
            TxtTotalBillAmount.TabIndex = 8;
            TxtTotalBillAmount.TextAlign = HorizontalAlignment.Right;
            TxtTotalBillAmount.Enter += TextBox_Enter;
            TxtTotalBillAmount.KeyPress += Decimal_KeyPress;
            TxtTotalBillAmount.Leave += TextBox_Leave;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(163, 0, 34);
            label5.Location = new Point(10, 388);
            label5.Name = "label5";
            label5.Size = new Size(100, 18);
            label5.TabIndex = 7;
            label5.Text = "Product Name";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Left;
            textBox1.BackColor = Color.WhiteSmoke;
            textBox1.ForeColor = Color.ForestGreen;
            textBox1.Location = new Point(116, 384);
            textBox1.MaxLength = 13;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(273, 26);
            textBox1.TabIndex = 8;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.Enter += TextBox_Enter;
            textBox1.KeyPress += Decimal_KeyPress;
            textBox1.Leave += TextBox_Leave;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(163, 0, 34);
            label3.Location = new Point(10, 169);
            label3.Name = "label3";
            label3.Size = new Size(100, 18);
            label3.TabIndex = 3;
            label3.Text = "Product Search";
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.Left;
            textBox3.BackColor = Color.White;
            textBox3.ForeColor = Color.ForestGreen;
            textBox3.Location = new Point(116, 165);
            textBox3.MaxLength = 10;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(273, 26);
            textBox3.TabIndex = 4;
            textBox3.Enter += TextBox_Enter;
            textBox3.KeyPress += Decimal_KeyPress;
            textBox3.Leave += TextBox_Leave;
            // 
            // ErrorProvider
            // 
            ErrorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            ErrorProvider.ContainerControl = this;
            // 
            // FrmVendorProductLink
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1402, 654);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            ForeColor = Color.FromArgb(0, 64, 64);
            KeyPreview = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmVendorProductLink";
            Text = "Vendor & Product Links";
            Activated += FrmVendorPayment_Activated;
            Load += FrmVendorPayment_Load;
            KeyDown += FrmVendorPayment_KeyDown;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DGView).EndInit();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvVendorInvoiceDetails).EndInit();
            ((System.ComponentModel.ISupportInitialize)ErrorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label1;
        private Label label4;
        private TextBox TxtTotalBillAmount;
        private TableLayoutPanel tableLayoutPanel3;
        private Button BtnSave;
        private Button BtnCancel;
        private TableLayoutPanel tableLayoutPanel4;
        private DataGridView DGView;
        private TableLayoutPanel tableLayoutPanel5;
        private Button BtnEdit;
        private Button BtnExit;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel6;
        private ErrorProvider ErrorProvider;
        private ComboBox CmbVendorName;
        private Label label7;
        private TextBox TxtBillNo;
        private DataGridView DgvVendorInvoiceDetails;
        private Label label2;
        private TextBox textBox2;
        private Label label5;
        private TextBox textBox1;
        private Label label3;
        private TextBox textBox3;
    }
}