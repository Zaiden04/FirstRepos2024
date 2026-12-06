namespace PharmacyManagement.Forms
{
    partial class MedicinesForm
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
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblMedicineName = new System.Windows.Forms.Label();
            this.txtMedicineName = new System.Windows.Forms.TextBox();
            this.lblGenericName = new System.Windows.Forms.Label();
            this.txtGenericName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cboSupplier = new System.Windows.Forms.ComboBox();
            this.lblDosageForm = new System.Windows.Forms.Label();
            this.cboDosageForm = new System.Windows.Forms.ComboBox();
            this.lblStrength = new System.Windows.Forms.Label();
            this.txtStrength = new System.Windows.Forms.TextBox();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblReorderLevel = new System.Windows.Forms.Label();
            this.nudReorderLevel = new System.Windows.Forms.NumericUpDown();
            this.lblExpiry = new System.Windows.Forms.Label();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.chkRequiresPrescription = new System.Windows.Forms.CheckBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.grpPicture = new System.Windows.Forms.GroupBox();
            this.picMedicine = new System.Windows.Forms.PictureBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnRemoveImage = new System.Windows.Forms.Button();
            this.lblImageHint = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cboCategoryFilter = new System.Windows.Forms.ComboBox();
            this.chkActiveOnly = new System.Windows.Forms.CheckBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.rbStockAll = new System.Windows.Forms.RadioButton();
            this.rbLowStock = new System.Windows.Forms.RadioButton();
            this.rbOutOfStock = new System.Windows.Forms.RadioButton();
            this.chkExpiringSoon = new System.Windows.Forms.CheckBox();
            this.chkPrescriptionOnly = new System.Windows.Forms.CheckBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblLegendExpired = new System.Windows.Forms.Label();
            this.lblLegendLowStock = new System.Windows.Forms.Label();
            this.dgvMedicines = new System.Windows.Forms.DataGridView();
            this.grpDetails.SuspendLayout();
            this.grpPicture.SuspendLayout();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReorderLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMedicine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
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
            this.lblTitle.Text = "Medicines";
            // 
            // grpDetails
            // 
            this.grpDetails.Controls.Add(this.lblMedicineName);
            this.grpDetails.Controls.Add(this.txtMedicineName);
            this.grpDetails.Controls.Add(this.lblGenericName);
            this.grpDetails.Controls.Add(this.txtGenericName);
            this.grpDetails.Controls.Add(this.lblCategory);
            this.grpDetails.Controls.Add(this.cboCategory);
            this.grpDetails.Controls.Add(this.lblSupplier);
            this.grpDetails.Controls.Add(this.cboSupplier);
            this.grpDetails.Controls.Add(this.lblDosageForm);
            this.grpDetails.Controls.Add(this.cboDosageForm);
            this.grpDetails.Controls.Add(this.lblStrength);
            this.grpDetails.Controls.Add(this.txtStrength);
            this.grpDetails.Controls.Add(this.lblUnitPrice);
            this.grpDetails.Controls.Add(this.txtUnitPrice);
            this.grpDetails.Controls.Add(this.lblQuantity);
            this.grpDetails.Controls.Add(this.nudQuantity);
            this.grpDetails.Controls.Add(this.lblReorderLevel);
            this.grpDetails.Controls.Add(this.nudReorderLevel);
            this.grpDetails.Controls.Add(this.lblExpiry);
            this.grpDetails.Controls.Add(this.dtpExpiry);
            this.grpDetails.Controls.Add(this.chkRequiresPrescription);
            this.grpDetails.Controls.Add(this.chkActive);
            this.grpDetails.Location = new System.Drawing.Point(12, 50);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(360, 366);
            this.grpDetails.TabIndex = 1;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Details";
            // 
            // lblMedicineName
            // 
            this.lblMedicineName.AutoSize = true;
            this.lblMedicineName.Location = new System.Drawing.Point(15, 29);
            this.lblMedicineName.Name = "lblMedicineName";
            this.lblMedicineName.Size = new System.Drawing.Size(80, 15);
            this.lblMedicineName.TabIndex = 2;
            this.lblMedicineName.Text = "Name:";
            // 
            // txtMedicineName
            // 
            this.txtMedicineName.Location = new System.Drawing.Point(120, 26);
            this.txtMedicineName.MaxLength = 100;
            this.txtMedicineName.Name = "txtMedicineName";
            this.txtMedicineName.Size = new System.Drawing.Size(225, 23);
            this.txtMedicineName.TabIndex = 3;
            // 
            // lblGenericName
            // 
            this.lblGenericName.AutoSize = true;
            this.lblGenericName.Location = new System.Drawing.Point(15, 59);
            this.lblGenericName.Name = "lblGenericName";
            this.lblGenericName.Size = new System.Drawing.Size(80, 15);
            this.lblGenericName.TabIndex = 4;
            this.lblGenericName.Text = "Generic name:";
            // 
            // txtGenericName
            // 
            this.txtGenericName.Location = new System.Drawing.Point(120, 56);
            this.txtGenericName.MaxLength = 100;
            this.txtGenericName.Name = "txtGenericName";
            this.txtGenericName.Size = new System.Drawing.Size(225, 23);
            this.txtGenericName.TabIndex = 5;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(15, 89);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(80, 15);
            this.lblCategory.TabIndex = 6;
            this.lblCategory.Text = "Category:";
            // 
            // cboCategory
            // 
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(120, 86);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(225, 23);
            this.cboCategory.TabIndex = 7;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(15, 119);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(80, 15);
            this.lblSupplier.TabIndex = 8;
            this.lblSupplier.Text = "Supplier:";
            // 
            // cboSupplier
            // 
            this.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier.FormattingEnabled = true;
            this.cboSupplier.Location = new System.Drawing.Point(120, 116);
            this.cboSupplier.Name = "cboSupplier";
            this.cboSupplier.Size = new System.Drawing.Size(225, 23);
            this.cboSupplier.TabIndex = 9;
            // 
            // lblDosageForm
            // 
            this.lblDosageForm.AutoSize = true;
            this.lblDosageForm.Location = new System.Drawing.Point(15, 149);
            this.lblDosageForm.Name = "lblDosageForm";
            this.lblDosageForm.Size = new System.Drawing.Size(80, 15);
            this.lblDosageForm.TabIndex = 10;
            this.lblDosageForm.Text = "Dosage form:";
            // 
            // cboDosageForm
            // 
            this.cboDosageForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDosageForm.FormattingEnabled = true;
            this.cboDosageForm.Location = new System.Drawing.Point(120, 146);
            this.cboDosageForm.Name = "cboDosageForm";
            this.cboDosageForm.Size = new System.Drawing.Size(225, 23);
            this.cboDosageForm.TabIndex = 11;
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Location = new System.Drawing.Point(15, 179);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(80, 15);
            this.lblStrength.TabIndex = 12;
            this.lblStrength.Text = "Strength:";
            // 
            // txtStrength
            // 
            this.txtStrength.Location = new System.Drawing.Point(120, 176);
            this.txtStrength.MaxLength = 30;
            this.txtStrength.Name = "txtStrength";
            this.txtStrength.Size = new System.Drawing.Size(225, 23);
            this.txtStrength.TabIndex = 13;
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Location = new System.Drawing.Point(15, 209);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(80, 15);
            this.lblUnitPrice.TabIndex = 14;
            this.lblUnitPrice.Text = "Unit price:";
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.Location = new System.Drawing.Point(120, 206);
            this.txtUnitPrice.MaxLength = 12;
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.Size = new System.Drawing.Size(225, 23);
            this.txtUnitPrice.TabIndex = 15;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(15, 239);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(80, 15);
            this.lblQuantity.TabIndex = 16;
            this.lblQuantity.Text = "Quantity in stock:";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(120, 236);
            this.nudQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(110, 23);
            this.nudQuantity.TabIndex = 17;
            // 
            // lblReorderLevel
            // 
            this.lblReorderLevel.AutoSize = true;
            this.lblReorderLevel.Location = new System.Drawing.Point(15, 269);
            this.lblReorderLevel.Name = "lblReorderLevel";
            this.lblReorderLevel.Size = new System.Drawing.Size(80, 15);
            this.lblReorderLevel.TabIndex = 18;
            this.lblReorderLevel.Text = "Reorder level:";
            // 
            // nudReorderLevel
            // 
            this.nudReorderLevel.Location = new System.Drawing.Point(120, 266);
            this.nudReorderLevel.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudReorderLevel.Name = "nudReorderLevel";
            this.nudReorderLevel.Size = new System.Drawing.Size(110, 23);
            this.nudReorderLevel.TabIndex = 19;
            this.nudReorderLevel.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblExpiry
            // 
            this.lblExpiry.AutoSize = true;
            this.lblExpiry.Location = new System.Drawing.Point(15, 299);
            this.lblExpiry.Name = "lblExpiry";
            this.lblExpiry.Size = new System.Drawing.Size(80, 15);
            this.lblExpiry.TabIndex = 20;
            this.lblExpiry.Text = "Expiry date:";
            // 
            // dtpExpiry
            // 
            this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiry.Location = new System.Drawing.Point(120, 296);
            this.dtpExpiry.Name = "dtpExpiry";
            this.dtpExpiry.Size = new System.Drawing.Size(225, 23);
            this.dtpExpiry.TabIndex = 21;
            // 
            // chkRequiresPrescription
            // 
            this.chkRequiresPrescription.AutoSize = true;
            this.chkRequiresPrescription.Location = new System.Drawing.Point(120, 328);
            this.chkRequiresPrescription.Name = "chkRequiresPrescription";
            this.chkRequiresPrescription.Size = new System.Drawing.Size(137, 19);
            this.chkRequiresPrescription.TabIndex = 22;
            this.chkRequiresPrescription.Text = "Requires prescription";
            this.chkRequiresPrescription.UseVisualStyleBackColor = true;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Checked = true;
            this.chkActive.Location = new System.Drawing.Point(280, 328);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(59, 19);
            this.chkActive.TabIndex = 23;
            this.chkActive.Text = "Active";
            this.chkActive.UseVisualStyleBackColor = true;
            // 
            // grpPicture
            // 
            this.grpPicture.Controls.Add(this.picMedicine);
            this.grpPicture.Controls.Add(this.btnBrowse);
            this.grpPicture.Controls.Add(this.btnRemoveImage);
            this.grpPicture.Controls.Add(this.lblImageHint);
            this.grpPicture.Location = new System.Drawing.Point(12, 422);
            this.grpPicture.Name = "grpPicture";
            this.grpPicture.Size = new System.Drawing.Size(360, 150);
            this.grpPicture.TabIndex = 24;
            this.grpPicture.TabStop = false;
            this.grpPicture.Text = "Picture";
            // 
            // picMedicine
            // 
            this.picMedicine.BackColor = System.Drawing.Color.White;
            this.picMedicine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMedicine.Location = new System.Drawing.Point(15, 22);
            this.picMedicine.Name = "picMedicine";
            this.picMedicine.Size = new System.Drawing.Size(118, 118);
            this.picMedicine.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMedicine.TabIndex = 25;
            this.picMedicine.TabStop = false;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(150, 22);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(130, 28);
            this.btnBrowse.TabIndex = 26;
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnRemoveImage
            // 
            this.btnRemoveImage.Location = new System.Drawing.Point(150, 56);
            this.btnRemoveImage.Name = "btnRemoveImage";
            this.btnRemoveImage.Size = new System.Drawing.Size(130, 28);
            this.btnRemoveImage.TabIndex = 27;
            this.btnRemoveImage.Text = "Remove image";
            this.btnRemoveImage.UseVisualStyleBackColor = true;
            this.btnRemoveImage.Click += new System.EventHandler(this.btnRemoveImage_Click);
            // 
            // lblImageHint
            // 
            this.lblImageHint.AutoSize = false;
            this.lblImageHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblImageHint.Location = new System.Drawing.Point(150, 92);
            this.lblImageHint.Name = "lblImageHint";
            this.lblImageHint.Size = new System.Drawing.Size(195, 48);
            this.lblImageHint.TabIndex = 28;
            this.lblImageHint.Text = "JPG, PNG, BMP or GIF, at most 5 MB.\r\nThe picture is saved with Add / Update.";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 582);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(84, 32);
            this.btnAdd.TabIndex = 29;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(104, 582);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(84, 32);
            this.btnUpdate.TabIndex = 30;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(196, 582);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(84, 32);
            this.btnDelete.TabIndex = 31;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(288, 582);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(84, 32);
            this.btnClear.TabIndex = 32;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.lblSearch);
            this.grpSearch.Controls.Add(this.txtSearch);
            this.grpSearch.Controls.Add(this.lblFilter);
            this.grpSearch.Controls.Add(this.cboCategoryFilter);
            this.grpSearch.Controls.Add(this.chkActiveOnly);
            this.grpSearch.Controls.Add(this.lblStock);
            this.grpSearch.Controls.Add(this.rbStockAll);
            this.grpSearch.Controls.Add(this.rbLowStock);
            this.grpSearch.Controls.Add(this.rbOutOfStock);
            this.grpSearch.Controls.Add(this.chkExpiringSoon);
            this.grpSearch.Controls.Add(this.chkPrescriptionOnly);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            this.grpSearch.Controls.Add(this.lblCount);
            this.grpSearch.Controls.Add(this.lblLegendExpired);
            this.grpSearch.Controls.Add(this.lblLegendLowStock);
            this.grpSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSearch.Location = new System.Drawing.Point(384, 50);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(804, 122);
            this.grpSearch.TabIndex = 33;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Search";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(15, 28);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(45, 15);
            this.lblSearch.TabIndex = 34;
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(70, 25);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(190, 23);
            this.txtSearch.TabIndex = 35;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(275, 28);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(58, 15);
            this.lblFilter.TabIndex = 36;
            this.lblFilter.Text = "Category:";
            // 
            // cboCategoryFilter
            // 
            this.cboCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoryFilter.FormattingEnabled = true;
            this.cboCategoryFilter.Location = new System.Drawing.Point(340, 25);
            this.cboCategoryFilter.Name = "cboCategoryFilter";
            this.cboCategoryFilter.Size = new System.Drawing.Size(165, 23);
            this.cboCategoryFilter.TabIndex = 37;
            // 
            // chkActiveOnly
            // 
            this.chkActiveOnly.AutoSize = true;
            this.chkActiveOnly.Location = new System.Drawing.Point(525, 27);
            this.chkActiveOnly.Name = "chkActiveOnly";
            this.chkActiveOnly.Size = new System.Drawing.Size(86, 19);
            this.chkActiveOnly.TabIndex = 38;
            this.chkActiveOnly.Text = "Active only";
            this.chkActiveOnly.UseVisualStyleBackColor = true;
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(15, 59);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(39, 15);
            this.lblStock.TabIndex = 39;
            this.lblStock.Text = "Stock:";
            // 
            // rbStockAll
            // 
            this.rbStockAll.AutoSize = true;
            this.rbStockAll.Checked = true;
            this.rbStockAll.Location = new System.Drawing.Point(70, 57);
            this.rbStockAll.Name = "rbStockAll";
            this.rbStockAll.Size = new System.Drawing.Size(39, 19);
            this.rbStockAll.TabIndex = 40;
            this.rbStockAll.TabStop = true;
            this.rbStockAll.Text = "All";
            this.rbStockAll.UseVisualStyleBackColor = true;
            // 
            // rbLowStock
            // 
            this.rbLowStock.AutoSize = true;
            this.rbLowStock.Location = new System.Drawing.Point(120, 57);
            this.rbLowStock.Name = "rbLowStock";
            this.rbLowStock.Size = new System.Drawing.Size(77, 19);
            this.rbLowStock.TabIndex = 41;
            this.rbLowStock.Text = "Low stock";
            this.rbLowStock.UseVisualStyleBackColor = true;
            // 
            // rbOutOfStock
            // 
            this.rbOutOfStock.AutoSize = true;
            this.rbOutOfStock.Location = new System.Drawing.Point(210, 57);
            this.rbOutOfStock.Name = "rbOutOfStock";
            this.rbOutOfStock.Size = new System.Drawing.Size(91, 19);
            this.rbOutOfStock.TabIndex = 42;
            this.rbOutOfStock.Text = "Out of stock";
            this.rbOutOfStock.UseVisualStyleBackColor = true;
            // 
            // chkExpiringSoon
            // 
            this.chkExpiringSoon.AutoSize = true;
            this.chkExpiringSoon.Location = new System.Drawing.Point(340, 58);
            this.chkExpiringSoon.Name = "chkExpiringSoon";
            this.chkExpiringSoon.Size = new System.Drawing.Size(150, 19);
            this.chkExpiringSoon.TabIndex = 43;
            this.chkExpiringSoon.Text = "Expiring within 60 days";
            this.chkExpiringSoon.UseVisualStyleBackColor = true;
            // 
            // chkPrescriptionOnly
            // 
            this.chkPrescriptionOnly.AutoSize = true;
            this.chkPrescriptionOnly.Location = new System.Drawing.Point(525, 58);
            this.chkPrescriptionOnly.Name = "chkPrescriptionOnly";
            this.chkPrescriptionOnly.Size = new System.Drawing.Size(115, 19);
            this.chkPrescriptionOnly.TabIndex = 44;
            this.chkPrescriptionOnly.Text = "Prescription only";
            this.chkPrescriptionOnly.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(70, 86);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 28);
            this.btnSearch.TabIndex = 45;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(166, 86);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 28);
            this.btnReset.TabIndex = 46;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.DimGray;
            this.lblCount.Location = new System.Drawing.Point(275, 93);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(60, 15);
            this.lblCount.TabIndex = 47;
            this.lblCount.Text = "0 records";
            // 
            // lblLegendExpired
            // 
            this.lblLegendExpired.AutoSize = false;
            this.lblLegendExpired.BackColor = System.Drawing.Color.FromArgb(255, 205, 210);
            this.lblLegendExpired.Location = new System.Drawing.Point(525, 91);
            this.lblLegendExpired.Name = "lblLegendExpired";
            this.lblLegendExpired.Size = new System.Drawing.Size(70, 19);
            this.lblLegendExpired.TabIndex = 48;
            this.lblLegendExpired.Text = "Expired";
            this.lblLegendExpired.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLegendLowStock
            // 
            this.lblLegendLowStock.AutoSize = false;
            this.lblLegendLowStock.BackColor = System.Drawing.Color.FromArgb(255, 249, 196);
            this.lblLegendLowStock.Location = new System.Drawing.Point(601, 91);
            this.lblLegendLowStock.Name = "lblLegendLowStock";
            this.lblLegendLowStock.Size = new System.Drawing.Size(70, 19);
            this.lblLegendLowStock.TabIndex = 49;
            this.lblLegendLowStock.Text = "Low stock";
            this.lblLegendLowStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvMedicines
            // 
            this.dgvMedicines.AllowUserToAddRows = false;
            this.dgvMedicines.AllowUserToDeleteRows = false;
            this.dgvMedicines.AllowUserToResizeRows = false;
            this.dgvMedicines.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMedicines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicines.BackgroundColor = System.Drawing.Color.White;
            this.dgvMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicines.Location = new System.Drawing.Point(384, 180);
            this.dgvMedicines.MultiSelect = false;
            this.dgvMedicines.Name = "dgvMedicines";
            this.dgvMedicines.ReadOnly = true;
            this.dgvMedicines.RowHeadersVisible = false;
            this.dgvMedicines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicines.Size = new System.Drawing.Size(804, 488);
            this.dgvMedicines.TabIndex = 50;
            this.dgvMedicines.SelectionChanged += new System.EventHandler(this.dgvMedicines_SelectionChanged);
            this.dgvMedicines.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvMedicines_DataBindingComplete);
            // 
            // MedicinesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 680);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.grpPicture);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.dgvMedicines);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "MedicinesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Medicines";
            this.Load += new System.EventHandler(this.MedicinesForm_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MedicinesForm_FormClosed);
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.grpPicture.ResumeLayout(false);
            this.grpPicture.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReorderLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMedicine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblMedicineName;
        private System.Windows.Forms.TextBox txtMedicineName;
        private System.Windows.Forms.Label lblGenericName;
        private System.Windows.Forms.TextBox txtGenericName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cboSupplier;
        private System.Windows.Forms.Label lblDosageForm;
        private System.Windows.Forms.ComboBox cboDosageForm;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.TextBox txtStrength;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Label lblReorderLevel;
        private System.Windows.Forms.NumericUpDown nudReorderLevel;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.CheckBox chkRequiresPrescription;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.GroupBox grpPicture;
        private System.Windows.Forms.PictureBox picMedicine;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnRemoveImage;
        private System.Windows.Forms.Label lblImageHint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cboCategoryFilter;
        private System.Windows.Forms.CheckBox chkActiveOnly;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.RadioButton rbStockAll;
        private System.Windows.Forms.RadioButton rbLowStock;
        private System.Windows.Forms.RadioButton rbOutOfStock;
        private System.Windows.Forms.CheckBox chkExpiringSoon;
        private System.Windows.Forms.CheckBox chkPrescriptionOnly;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblLegendExpired;
        private System.Windows.Forms.Label lblLegendLowStock;
        private System.Windows.Forms.DataGridView dgvMedicines;
    }
}
