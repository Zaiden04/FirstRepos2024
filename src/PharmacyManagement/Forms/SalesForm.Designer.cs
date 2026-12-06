namespace PharmacyManagement.Forms
{
    partial class SalesForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpNewSale = new System.Windows.Forms.GroupBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.cboEmployee = new System.Windows.Forms.ComboBox();
            this.lblPrescription = new System.Windows.Forms.Label();
            this.cboPrescription = new System.Windows.Forms.ComboBox();
            this.lblPayment = new System.Windows.Forms.Label();
            this.rbCash = new System.Windows.Forms.RadioButton();
            this.rbCard = new System.Windows.Forms.RadioButton();
            this.rbInsurance = new System.Windows.Forms.RadioButton();
            this.lblMedicine = new System.Windows.Forms.Label();
            this.cboMedicine = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblRxHint = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCompleteSale = new System.Windows.Forms.Button();
            this.btnClearSale = new System.Windows.Forms.Button();
            this.grpHistory = new System.Windows.Forms.GroupBox();
            this.chkDateRange = new System.Windows.Forms.CheckBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblPaymentFilter = new System.Windows.Forms.Label();
            this.cboPaymentFilter = new System.Windows.Forms.ComboBox();
            this.chkMySales = new System.Windows.Forms.CheckBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.lblItems = new System.Windows.Forms.Label();
            this.dgvSaleItems = new System.Windows.Forms.DataGridView();
            this.grpEditSale = new System.Windows.Forms.GroupBox();
            this.lblSelectedSale = new System.Windows.Forms.Label();
            this.lblEditCustomer = new System.Windows.Forms.Label();
            this.cboEditCustomer = new System.Windows.Forms.ComboBox();
            this.lblEditPayment = new System.Windows.Forms.Label();
            this.cboEditPayment = new System.Windows.Forms.ComboBox();
            this.lblEditPrescription = new System.Windows.Forms.Label();
            this.cboEditPrescription = new System.Windows.Forms.ComboBox();
            this.btnUpdateSale = new System.Windows.Forms.Button();
            this.btnDeleteSale = new System.Windows.Forms.Button();
            this.lblRoleHint = new System.Windows.Forms.Label();
            this.grpNewSale.SuspendLayout();
            this.grpHistory.SuspendLayout();
            this.grpEditSale.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleItems)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Sales";
            // 
            // grpNewSale
            // 
            this.grpNewSale.Controls.Add(this.lblCustomer);
            this.grpNewSale.Controls.Add(this.cboCustomer);
            this.grpNewSale.Controls.Add(this.lblEmployee);
            this.grpNewSale.Controls.Add(this.cboEmployee);
            this.grpNewSale.Controls.Add(this.lblPrescription);
            this.grpNewSale.Controls.Add(this.cboPrescription);
            this.grpNewSale.Controls.Add(this.lblPayment);
            this.grpNewSale.Controls.Add(this.rbCash);
            this.grpNewSale.Controls.Add(this.rbCard);
            this.grpNewSale.Controls.Add(this.rbInsurance);
            this.grpNewSale.Controls.Add(this.lblMedicine);
            this.grpNewSale.Controls.Add(this.cboMedicine);
            this.grpNewSale.Controls.Add(this.lblPrice);
            this.grpNewSale.Controls.Add(this.lblStock);
            this.grpNewSale.Controls.Add(this.lblRxHint);
            this.grpNewSale.Controls.Add(this.lblQuantity);
            this.grpNewSale.Controls.Add(this.nudQuantity);
            this.grpNewSale.Controls.Add(this.btnAddItem);
            this.grpNewSale.Controls.Add(this.btnRemoveItem);
            this.grpNewSale.Controls.Add(this.dgvCart);
            this.grpNewSale.Controls.Add(this.lblTotalCaption);
            this.grpNewSale.Controls.Add(this.lblTotal);
            this.grpNewSale.Controls.Add(this.btnCompleteSale);
            this.grpNewSale.Controls.Add(this.btnClearSale);
            this.grpNewSale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.grpNewSale.Location = new System.Drawing.Point(12, 48);
            this.grpNewSale.Name = "grpNewSale";
            this.grpNewSale.Size = new System.Drawing.Size(460, 620);
            this.grpNewSale.TabIndex = 1;
            this.grpNewSale.TabStop = false;
            this.grpNewSale.Text = "New sale";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(12, 31);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(62, 15);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Customer";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(110, 28);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(336, 23);
            this.cboCustomer.TabIndex = 3;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(12, 61);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(62, 15);
            this.lblEmployee.TabIndex = 4;
            this.lblEmployee.Text = "Employee";
            // 
            // cboEmployee
            // 
            this.cboEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmployee.FormattingEnabled = true;
            this.cboEmployee.Location = new System.Drawing.Point(110, 58);
            this.cboEmployee.Name = "cboEmployee";
            this.cboEmployee.Size = new System.Drawing.Size(336, 23);
            this.cboEmployee.TabIndex = 5;
            // 
            // lblPrescription
            // 
            this.lblPrescription.AutoSize = true;
            this.lblPrescription.Location = new System.Drawing.Point(12, 91);
            this.lblPrescription.Name = "lblPrescription";
            this.lblPrescription.Size = new System.Drawing.Size(70, 15);
            this.lblPrescription.TabIndex = 6;
            this.lblPrescription.Text = "Prescription";
            // 
            // cboPrescription
            // 
            this.cboPrescription.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPrescription.FormattingEnabled = true;
            this.cboPrescription.Location = new System.Drawing.Point(110, 88);
            this.cboPrescription.Name = "cboPrescription";
            this.cboPrescription.Size = new System.Drawing.Size(336, 23);
            this.cboPrescription.TabIndex = 7;
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Location = new System.Drawing.Point(12, 120);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(56, 15);
            this.lblPayment.TabIndex = 8;
            this.lblPayment.Text = "Payment";
            // 
            // rbCash
            // 
            this.rbCash.AutoSize = true;
            this.rbCash.Checked = true;
            this.rbCash.Location = new System.Drawing.Point(110, 118);
            this.rbCash.Name = "rbCash";
            this.rbCash.Size = new System.Drawing.Size(51, 19);
            this.rbCash.TabIndex = 9;
            this.rbCash.TabStop = true;
            this.rbCash.Text = "Cash";
            this.rbCash.UseVisualStyleBackColor = true;
            // 
            // rbCard
            // 
            this.rbCard.AutoSize = true;
            this.rbCard.Location = new System.Drawing.Point(180, 118);
            this.rbCard.Name = "rbCard";
            this.rbCard.Size = new System.Drawing.Size(50, 19);
            this.rbCard.TabIndex = 10;
            this.rbCard.Text = "Card";
            this.rbCard.UseVisualStyleBackColor = true;
            // 
            // rbInsurance
            // 
            this.rbInsurance.AutoSize = true;
            this.rbInsurance.Location = new System.Drawing.Point(250, 118);
            this.rbInsurance.Name = "rbInsurance";
            this.rbInsurance.Size = new System.Drawing.Size(76, 19);
            this.rbInsurance.TabIndex = 11;
            this.rbInsurance.Text = "Insurance";
            this.rbInsurance.UseVisualStyleBackColor = true;
            // 
            // lblMedicine
            // 
            this.lblMedicine.AutoSize = true;
            this.lblMedicine.Location = new System.Drawing.Point(12, 157);
            this.lblMedicine.Name = "lblMedicine";
            this.lblMedicine.Size = new System.Drawing.Size(58, 15);
            this.lblMedicine.TabIndex = 12;
            this.lblMedicine.Text = "Medicine";
            // 
            // cboMedicine
            // 
            this.cboMedicine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMedicine.FormattingEnabled = true;
            this.cboMedicine.Location = new System.Drawing.Point(110, 154);
            this.cboMedicine.Name = "cboMedicine";
            this.cboMedicine.Size = new System.Drawing.Size(336, 23);
            this.cboMedicine.TabIndex = 13;
            this.cboMedicine.SelectedIndexChanged += new System.EventHandler(this.cboMedicine_SelectedIndexChanged);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPrice.Location = new System.Drawing.Point(110, 183);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(50, 15);
            this.lblPrice.TabIndex = 14;
            this.lblPrice.Text = "Price: -";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStock.Location = new System.Drawing.Point(240, 183);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(60, 15);
            this.lblStock.TabIndex = 15;
            this.lblStock.Text = "In stock: -";
            // 
            // lblRxHint
            // 
            this.lblRxHint.AutoSize = false;
            this.lblRxHint.ForeColor = System.Drawing.Color.Firebrick;
            this.lblRxHint.Location = new System.Drawing.Point(110, 203);
            this.lblRxHint.Name = "lblRxHint";
            this.lblRxHint.Size = new System.Drawing.Size(336, 15);
            this.lblRxHint.TabIndex = 16;
            this.lblRxHint.Text = "";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(12, 232);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(53, 15);
            this.lblQuantity.TabIndex = 17;
            this.lblQuantity.Text = "Quantity";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(110, 229);
            this.nudQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(70, 23);
            this.nudQuantity.TabIndex = 18;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(190, 226);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(110, 28);
            this.btnAddItem.TabIndex = 19;
            this.btnAddItem.Text = "Add item";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Location = new System.Drawing.Point(308, 226);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(138, 28);
            this.btnRemoveItem.TabIndex = 20;
            this.btnRemoveItem.Text = "Remove item";
            this.btnRemoveItem.UseVisualStyleBackColor = true;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.AllowUserToResizeRows = false;
            this.dgvCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Location = new System.Drawing.Point(12, 266);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(434, 250);
            this.dgvCart.TabIndex = 21;
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalCaption.Location = new System.Drawing.Point(12, 532);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(50, 21);
            this.lblTotalCaption.TabIndex = 22;
            this.lblTotalCaption.Text = "Total:";
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.lblTotal.Location = new System.Drawing.Point(110, 528);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(60, 25);
            this.lblTotal.TabIndex = 23;
            this.lblTotal.Text = "0.00";
            // 
            // btnCompleteSale
            // 
            this.btnCompleteSale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCompleteSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCompleteSale.Location = new System.Drawing.Point(12, 570);
            this.btnCompleteSale.Name = "btnCompleteSale";
            this.btnCompleteSale.Size = new System.Drawing.Size(220, 36);
            this.btnCompleteSale.TabIndex = 24;
            this.btnCompleteSale.Text = "Complete sale";
            this.btnCompleteSale.UseVisualStyleBackColor = true;
            this.btnCompleteSale.Click += new System.EventHandler(this.btnCompleteSale_Click);
            // 
            // btnClearSale
            // 
            this.btnClearSale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClearSale.Location = new System.Drawing.Point(240, 570);
            this.btnClearSale.Name = "btnClearSale";
            this.btnClearSale.Size = new System.Drawing.Size(100, 36);
            this.btnClearSale.TabIndex = 25;
            this.btnClearSale.Text = "Clear";
            this.btnClearSale.UseVisualStyleBackColor = true;
            this.btnClearSale.Click += new System.EventHandler(this.btnClearSale_Click);
            // 
            // grpHistory
            // 
            this.grpHistory.Controls.Add(this.chkDateRange);
            this.grpHistory.Controls.Add(this.dtpFrom);
            this.grpHistory.Controls.Add(this.lblTo);
            this.grpHistory.Controls.Add(this.dtpTo);
            this.grpHistory.Controls.Add(this.lblPaymentFilter);
            this.grpHistory.Controls.Add(this.cboPaymentFilter);
            this.grpHistory.Controls.Add(this.chkMySales);
            this.grpHistory.Controls.Add(this.lblSearch);
            this.grpHistory.Controls.Add(this.txtSearch);
            this.grpHistory.Controls.Add(this.btnSearch);
            this.grpHistory.Controls.Add(this.btnReset);
            this.grpHistory.Controls.Add(this.lblCount);
            this.grpHistory.Controls.Add(this.dgvSales);
            this.grpHistory.Controls.Add(this.lblItems);
            this.grpHistory.Controls.Add(this.dgvSaleItems);
            this.grpHistory.Controls.Add(this.grpEditSale);
            this.grpHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpHistory.Location = new System.Drawing.Point(484, 48);
            this.grpHistory.Name = "grpHistory";
            this.grpHistory.Size = new System.Drawing.Size(704, 620);
            this.grpHistory.TabIndex = 26;
            this.grpHistory.TabStop = false;
            this.grpHistory.Text = "Sales history";
            // 
            // chkDateRange
            // 
            this.chkDateRange.AutoSize = true;
            this.chkDateRange.Location = new System.Drawing.Point(12, 29);
            this.chkDateRange.Name = "chkDateRange";
            this.chkDateRange.Size = new System.Drawing.Size(78, 19);
            this.chkDateRange.TabIndex = 27;
            this.chkDateRange.Text = "Date from";
            this.chkDateRange.UseVisualStyleBackColor = true;
            this.chkDateRange.CheckedChanged += new System.EventHandler(this.chkDateRange_CheckedChanged);
            // 
            // dtpFrom
            // 
            this.dtpFrom.Enabled = false;
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(100, 26);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(105, 23);
            this.dtpFrom.TabIndex = 28;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(212, 30);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(18, 15);
            this.lblTo.TabIndex = 29;
            this.lblTo.Text = "to";
            // 
            // dtpTo
            // 
            this.dtpTo.Enabled = false;
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(234, 26);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(105, 23);
            this.dtpTo.TabIndex = 30;
            // 
            // lblPaymentFilter
            // 
            this.lblPaymentFilter.AutoSize = true;
            this.lblPaymentFilter.Location = new System.Drawing.Point(352, 30);
            this.lblPaymentFilter.Name = "lblPaymentFilter";
            this.lblPaymentFilter.Size = new System.Drawing.Size(56, 15);
            this.lblPaymentFilter.TabIndex = 31;
            this.lblPaymentFilter.Text = "Payment";
            // 
            // cboPaymentFilter
            // 
            this.cboPaymentFilter.Items.AddRange(new object[] {
            "All payments",
            "Cash",
            "Card",
            "Insurance"});
            this.cboPaymentFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentFilter.FormattingEnabled = true;
            this.cboPaymentFilter.Location = new System.Drawing.Point(412, 26);
            this.cboPaymentFilter.Name = "cboPaymentFilter";
            this.cboPaymentFilter.Size = new System.Drawing.Size(120, 23);
            this.cboPaymentFilter.TabIndex = 32;
            // 
            // chkMySales
            // 
            this.chkMySales.AutoSize = true;
            this.chkMySales.Location = new System.Drawing.Point(546, 29);
            this.chkMySales.Name = "chkMySales";
            this.chkMySales.Size = new System.Drawing.Size(100, 19);
            this.chkMySales.TabIndex = 33;
            this.chkMySales.Text = "My sales only";
            this.chkMySales.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 62);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(42, 15);
            this.lblSearch.TabIndex = 34;
            this.lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(100, 59);
            this.txtSearch.MaxLength = 100;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(239, 23);
            this.txtSearch.TabIndex = 35;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(352, 57);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(84, 27);
            this.btnSearch.TabIndex = 36;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(444, 57);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(84, 27);
            this.btnReset.TabIndex = 37;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.DimGray;
            this.lblCount.Location = new System.Drawing.Point(546, 63);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(60, 15);
            this.lblCount.TabIndex = 38;
            this.lblCount.Text = "0 sale(s)";
            // 
            // dgvSales
            // 
            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.AllowUserToResizeRows = false;
            this.dgvSales.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSales.BackgroundColor = System.Drawing.Color.White;
            this.dgvSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSales.Location = new System.Drawing.Point(12, 94);
            this.dgvSales.MultiSelect = false;
            this.dgvSales.Name = "dgvSales";
            this.dgvSales.ReadOnly = true;
            this.dgvSales.RowHeadersVisible = false;
            this.dgvSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSales.Size = new System.Drawing.Size(680, 198);
            this.dgvSales.TabIndex = 39;
            this.dgvSales.SelectionChanged += new System.EventHandler(this.dgvSales_SelectionChanged);
            // 
            // lblItems
            // 
            this.lblItems.AutoSize = true;
            this.lblItems.Location = new System.Drawing.Point(12, 300);
            this.lblItems.Name = "lblItems";
            this.lblItems.Size = new System.Drawing.Size(150, 15);
            this.lblItems.TabIndex = 40;
            this.lblItems.Text = "Items of the selected sale";
            // 
            // dgvSaleItems
            // 
            this.dgvSaleItems.AllowUserToAddRows = false;
            this.dgvSaleItems.AllowUserToDeleteRows = false;
            this.dgvSaleItems.AllowUserToResizeRows = false;
            this.dgvSaleItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSaleItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSaleItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvSaleItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSaleItems.Location = new System.Drawing.Point(12, 320);
            this.dgvSaleItems.MultiSelect = false;
            this.dgvSaleItems.Name = "dgvSaleItems";
            this.dgvSaleItems.ReadOnly = true;
            this.dgvSaleItems.RowHeadersVisible = false;
            this.dgvSaleItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSaleItems.Size = new System.Drawing.Size(680, 130);
            this.dgvSaleItems.TabIndex = 41;
            // 
            // grpEditSale
            // 
            this.grpEditSale.Controls.Add(this.lblSelectedSale);
            this.grpEditSale.Controls.Add(this.lblEditCustomer);
            this.grpEditSale.Controls.Add(this.cboEditCustomer);
            this.grpEditSale.Controls.Add(this.lblEditPayment);
            this.grpEditSale.Controls.Add(this.cboEditPayment);
            this.grpEditSale.Controls.Add(this.lblEditPrescription);
            this.grpEditSale.Controls.Add(this.cboEditPrescription);
            this.grpEditSale.Controls.Add(this.btnUpdateSale);
            this.grpEditSale.Controls.Add(this.btnDeleteSale);
            this.grpEditSale.Controls.Add(this.lblRoleHint);
            this.grpEditSale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEditSale.Location = new System.Drawing.Point(12, 458);
            this.grpEditSale.Name = "grpEditSale";
            this.grpEditSale.Size = new System.Drawing.Size(680, 150);
            this.grpEditSale.TabIndex = 42;
            this.grpEditSale.TabStop = false;
            this.grpEditSale.Text = "Selected sale";
            // 
            // lblSelectedSale
            // 
            this.lblSelectedSale.AutoSize = false;
            this.lblSelectedSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSelectedSale.Location = new System.Drawing.Point(12, 24);
            this.lblSelectedSale.Name = "lblSelectedSale";
            this.lblSelectedSale.Size = new System.Drawing.Size(656, 15);
            this.lblSelectedSale.TabIndex = 43;
            this.lblSelectedSale.Text = "No sale selected.";
            // 
            // lblEditCustomer
            // 
            this.lblEditCustomer.AutoSize = true;
            this.lblEditCustomer.Location = new System.Drawing.Point(12, 53);
            this.lblEditCustomer.Name = "lblEditCustomer";
            this.lblEditCustomer.Size = new System.Drawing.Size(62, 15);
            this.lblEditCustomer.TabIndex = 44;
            this.lblEditCustomer.Text = "Customer";
            // 
            // cboEditCustomer
            // 
            this.cboEditCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEditCustomer.FormattingEnabled = true;
            this.cboEditCustomer.Location = new System.Drawing.Point(100, 50);
            this.cboEditCustomer.Name = "cboEditCustomer";
            this.cboEditCustomer.Size = new System.Drawing.Size(260, 23);
            this.cboEditCustomer.TabIndex = 45;
            this.cboEditCustomer.SelectedIndexChanged += new System.EventHandler(this.cboEditCustomer_SelectedIndexChanged);
            // 
            // lblEditPayment
            // 
            this.lblEditPayment.AutoSize = true;
            this.lblEditPayment.Location = new System.Drawing.Point(380, 53);
            this.lblEditPayment.Name = "lblEditPayment";
            this.lblEditPayment.Size = new System.Drawing.Size(56, 15);
            this.lblEditPayment.TabIndex = 46;
            this.lblEditPayment.Text = "Payment";
            // 
            // cboEditPayment
            // 
            this.cboEditPayment.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "Insurance"});
            this.cboEditPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEditPayment.FormattingEnabled = true;
            this.cboEditPayment.Location = new System.Drawing.Point(444, 50);
            this.cboEditPayment.Name = "cboEditPayment";
            this.cboEditPayment.Size = new System.Drawing.Size(120, 23);
            this.cboEditPayment.TabIndex = 47;
            // 
            // lblEditPrescription
            // 
            this.lblEditPrescription.AutoSize = true;
            this.lblEditPrescription.Location = new System.Drawing.Point(12, 83);
            this.lblEditPrescription.Name = "lblEditPrescription";
            this.lblEditPrescription.Size = new System.Drawing.Size(70, 15);
            this.lblEditPrescription.TabIndex = 48;
            this.lblEditPrescription.Text = "Prescription";
            // 
            // cboEditPrescription
            // 
            this.cboEditPrescription.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEditPrescription.FormattingEnabled = true;
            this.cboEditPrescription.Location = new System.Drawing.Point(100, 80);
            this.cboEditPrescription.Name = "cboEditPrescription";
            this.cboEditPrescription.Size = new System.Drawing.Size(260, 23);
            this.cboEditPrescription.TabIndex = 49;
            // 
            // btnUpdateSale
            // 
            this.btnUpdateSale.Location = new System.Drawing.Point(100, 112);
            this.btnUpdateSale.Name = "btnUpdateSale";
            this.btnUpdateSale.Size = new System.Drawing.Size(120, 28);
            this.btnUpdateSale.TabIndex = 50;
            this.btnUpdateSale.Text = "Update sale";
            this.btnUpdateSale.UseVisualStyleBackColor = true;
            this.btnUpdateSale.Click += new System.EventHandler(this.btnUpdateSale_Click);
            // 
            // btnDeleteSale
            // 
            this.btnDeleteSale.Location = new System.Drawing.Point(228, 112);
            this.btnDeleteSale.Name = "btnDeleteSale";
            this.btnDeleteSale.Size = new System.Drawing.Size(120, 28);
            this.btnDeleteSale.TabIndex = 51;
            this.btnDeleteSale.Text = "Delete sale";
            this.btnDeleteSale.UseVisualStyleBackColor = true;
            this.btnDeleteSale.Click += new System.EventHandler(this.btnDeleteSale_Click);
            // 
            // lblRoleHint
            // 
            this.lblRoleHint.AutoSize = true;
            this.lblRoleHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblRoleHint.Location = new System.Drawing.Point(360, 119);
            this.lblRoleHint.Name = "lblRoleHint";
            this.lblRoleHint.Size = new System.Drawing.Size(300, 15);
            this.lblRoleHint.TabIndex = 52;
            this.lblRoleHint.Text = "";
            // 
            // SalesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 680);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpNewSale);
            this.Controls.Add(this.grpHistory);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(1216, 719);
            this.Name = "SalesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sales";
            this.Load += new System.EventHandler(this.SalesForm_Load);
            this.grpNewSale.ResumeLayout(false);
            this.grpNewSale.PerformLayout();
            this.grpHistory.ResumeLayout(false);
            this.grpHistory.PerformLayout();
            this.grpEditSale.ResumeLayout(false);
            this.grpEditSale.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpNewSale;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cboEmployee;
        private System.Windows.Forms.Label lblPrescription;
        private System.Windows.Forms.ComboBox cboPrescription;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.RadioButton rbCash;
        private System.Windows.Forms.RadioButton rbCard;
        private System.Windows.Forms.RadioButton rbInsurance;
        private System.Windows.Forms.Label lblMedicine;
        private System.Windows.Forms.ComboBox cboMedicine;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblRxHint;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCompleteSale;
        private System.Windows.Forms.Button btnClearSale;
        private System.Windows.Forms.GroupBox grpHistory;
        private System.Windows.Forms.CheckBox chkDateRange;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblPaymentFilter;
        private System.Windows.Forms.ComboBox cboPaymentFilter;
        private System.Windows.Forms.CheckBox chkMySales;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.Label lblItems;
        private System.Windows.Forms.DataGridView dgvSaleItems;
        private System.Windows.Forms.GroupBox grpEditSale;
        private System.Windows.Forms.Label lblSelectedSale;
        private System.Windows.Forms.Label lblEditCustomer;
        private System.Windows.Forms.ComboBox cboEditCustomer;
        private System.Windows.Forms.Label lblEditPayment;
        private System.Windows.Forms.ComboBox cboEditPayment;
        private System.Windows.Forms.Label lblEditPrescription;
        private System.Windows.Forms.ComboBox cboEditPrescription;
        private System.Windows.Forms.Button btnUpdateSale;
        private System.Windows.Forms.Button btnDeleteSale;
        private System.Windows.Forms.Label lblRoleHint;
    }
}
