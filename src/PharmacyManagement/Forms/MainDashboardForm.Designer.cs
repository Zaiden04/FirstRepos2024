namespace PharmacyManagement.Forms
{
    partial class MainDashboardForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.grpNavigation = new System.Windows.Forms.GroupBox();
            this.btnMedicines = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnSuppliers = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnPrescriptions = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.grpAdmin = new System.Windows.Forms.GroupBox();
            this.btnEmployees = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.grpAccount = new System.Windows.Forms.GroupBox();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblMedicinesCaption = new System.Windows.Forms.Label();
            this.lblMedicinesCount = new System.Windows.Forms.Label();
            this.lblCustomersCaption = new System.Windows.Forms.Label();
            this.lblCustomersCount = new System.Windows.Forms.Label();
            this.lblSalesTodayCaption = new System.Windows.Forms.Label();
            this.lblSalesToday = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.lstLowStock = new System.Windows.Forms.ListBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblLastRefresh = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.grpNavigation.SuspendLayout();
            this.grpAdmin.SuspendLayout();
            this.grpAccount.SuspendLayout();
            this.grpSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Controls.Add(this.lblEmployee);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 90);
            this.pnlHeader.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.White;
            this.picLogo.Location = new System.Drawing.Point(14, 13);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(64, 64);
            this.picLogo.TabIndex = 1;
            this.picLogo.TabStop = false;
            this.picLogo.Paint += new System.Windows.Forms.PaintEventHandler(this.picLogo_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(90, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(380, 32);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Pharmacy Management System";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Location = new System.Drawing.Point(94, 44);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(120, 15);
            this.lblUser.TabIndex = 3;
            this.lblUser.Text = "Logged in as -";
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.ForeColor = System.Drawing.Color.White;
            this.lblEmployee.Location = new System.Drawing.Point(94, 64);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(120, 15);
            this.lblEmployee.TabIndex = 4;
            this.lblEmployee.Text = "Employee: -";
            // 
            // grpNavigation
            // 
            this.grpNavigation.Controls.Add(this.btnMedicines);
            this.grpNavigation.Controls.Add(this.btnCategories);
            this.grpNavigation.Controls.Add(this.btnSuppliers);
            this.grpNavigation.Controls.Add(this.btnCustomers);
            this.grpNavigation.Controls.Add(this.btnPrescriptions);
            this.grpNavigation.Controls.Add(this.btnSales);
            this.grpNavigation.Controls.Add(this.btnReports);
            this.grpNavigation.Location = new System.Drawing.Point(12, 100);
            this.grpNavigation.Name = "grpNavigation";
            this.grpNavigation.Size = new System.Drawing.Size(470, 262);
            this.grpNavigation.TabIndex = 5;
            this.grpNavigation.TabStop = false;
            this.grpNavigation.Text = "Modules";
            // 
            // btnMedicines
            // 
            this.btnMedicines.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnMedicines.Location = new System.Drawing.Point(15, 28);
            this.btnMedicines.Name = "btnMedicines";
            this.btnMedicines.Size = new System.Drawing.Size(215, 48);
            this.btnMedicines.TabIndex = 6;
            this.btnMedicines.Text = "Medicines";
            this.btnMedicines.UseVisualStyleBackColor = true;
            this.btnMedicines.Click += new System.EventHandler(this.btnMedicines_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCategories.Location = new System.Drawing.Point(240, 28);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(215, 48);
            this.btnCategories.TabIndex = 7;
            this.btnCategories.Text = "Categories";
            this.btnCategories.UseVisualStyleBackColor = true;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnSuppliers
            // 
            this.btnSuppliers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSuppliers.Location = new System.Drawing.Point(15, 84);
            this.btnSuppliers.Name = "btnSuppliers";
            this.btnSuppliers.Size = new System.Drawing.Size(215, 48);
            this.btnSuppliers.TabIndex = 8;
            this.btnSuppliers.Text = "Suppliers";
            this.btnSuppliers.UseVisualStyleBackColor = true;
            this.btnSuppliers.Click += new System.EventHandler(this.btnSuppliers_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCustomers.Location = new System.Drawing.Point(240, 84);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(215, 48);
            this.btnCustomers.TabIndex = 9;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.UseVisualStyleBackColor = true;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnPrescriptions
            // 
            this.btnPrescriptions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnPrescriptions.Location = new System.Drawing.Point(15, 140);
            this.btnPrescriptions.Name = "btnPrescriptions";
            this.btnPrescriptions.Size = new System.Drawing.Size(215, 48);
            this.btnPrescriptions.TabIndex = 10;
            this.btnPrescriptions.Text = "Prescriptions";
            this.btnPrescriptions.UseVisualStyleBackColor = true;
            this.btnPrescriptions.Click += new System.EventHandler(this.btnPrescriptions_Click);
            // 
            // btnSales
            // 
            this.btnSales.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSales.Location = new System.Drawing.Point(240, 140);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(215, 48);
            this.btnSales.TabIndex = 11;
            this.btnSales.Text = "Sales";
            this.btnSales.UseVisualStyleBackColor = true;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // btnReports
            // 
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnReports.Location = new System.Drawing.Point(15, 196);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(215, 48);
            this.btnReports.TabIndex = 12;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // grpAdmin
            // 
            this.grpAdmin.Controls.Add(this.btnEmployees);
            this.grpAdmin.Controls.Add(this.btnUsers);
            this.grpAdmin.Location = new System.Drawing.Point(12, 372);
            this.grpAdmin.Name = "grpAdmin";
            this.grpAdmin.Size = new System.Drawing.Size(470, 86);
            this.grpAdmin.TabIndex = 13;
            this.grpAdmin.TabStop = false;
            this.grpAdmin.Text = "Administration (Admin only)";
            // 
            // btnEmployees
            // 
            this.btnEmployees.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnEmployees.Location = new System.Drawing.Point(15, 26);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Size = new System.Drawing.Size(215, 48);
            this.btnEmployees.TabIndex = 14;
            this.btnEmployees.Text = "Employees";
            this.btnEmployees.UseVisualStyleBackColor = true;
            this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnUsers.Location = new System.Drawing.Point(240, 26);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(215, 48);
            this.btnUsers.TabIndex = 15;
            this.btnUsers.Text = "User Accounts";
            this.btnUsers.UseVisualStyleBackColor = true;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // grpAccount
            // 
            this.grpAccount.Controls.Add(this.btnChangePassword);
            this.grpAccount.Controls.Add(this.btnLogout);
            this.grpAccount.Location = new System.Drawing.Point(12, 468);
            this.grpAccount.Name = "grpAccount";
            this.grpAccount.Size = new System.Drawing.Size(470, 86);
            this.grpAccount.TabIndex = 16;
            this.grpAccount.TabStop = false;
            this.grpAccount.Text = "My account";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnChangePassword.Location = new System.Drawing.Point(15, 26);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(215, 48);
            this.btnChangePassword.TabIndex = 17;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnLogout.Location = new System.Drawing.Point(240, 26);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(215, 48);
            this.btnLogout.TabIndex = 18;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // grpSummary
            // 
            this.grpSummary.Controls.Add(this.lblMedicinesCaption);
            this.grpSummary.Controls.Add(this.lblMedicinesCount);
            this.grpSummary.Controls.Add(this.lblCustomersCaption);
            this.grpSummary.Controls.Add(this.lblCustomersCount);
            this.grpSummary.Controls.Add(this.lblSalesTodayCaption);
            this.grpSummary.Controls.Add(this.lblSalesToday);
            this.grpSummary.Controls.Add(this.lblLowStock);
            this.grpSummary.Controls.Add(this.lstLowStock);
            this.grpSummary.Controls.Add(this.btnRefresh);
            this.grpSummary.Controls.Add(this.lblLastRefresh);
            this.grpSummary.Location = new System.Drawing.Point(494, 100);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new System.Drawing.Size(494, 454);
            this.grpSummary.TabIndex = 19;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Today at a glance";
            // 
            // lblMedicinesCaption
            // 
            this.lblMedicinesCaption.AutoSize = true;
            this.lblMedicinesCaption.Location = new System.Drawing.Point(15, 30);
            this.lblMedicinesCaption.Name = "lblMedicinesCaption";
            this.lblMedicinesCaption.Size = new System.Drawing.Size(110, 15);
            this.lblMedicinesCaption.TabIndex = 20;
            this.lblMedicinesCaption.Text = "Active medicines:";
            // 
            // lblMedicinesCount
            // 
            this.lblMedicinesCount.AutoSize = true;
            this.lblMedicinesCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMedicinesCount.Location = new System.Drawing.Point(150, 28);
            this.lblMedicinesCount.Name = "lblMedicinesCount";
            this.lblMedicinesCount.Size = new System.Drawing.Size(20, 19);
            this.lblMedicinesCount.TabIndex = 21;
            this.lblMedicinesCount.Text = "0";
            // 
            // lblCustomersCaption
            // 
            this.lblCustomersCaption.AutoSize = true;
            this.lblCustomersCaption.Location = new System.Drawing.Point(15, 58);
            this.lblCustomersCaption.Name = "lblCustomersCaption";
            this.lblCustomersCaption.Size = new System.Drawing.Size(110, 15);
            this.lblCustomersCaption.TabIndex = 22;
            this.lblCustomersCaption.Text = "Active customers:";
            // 
            // lblCustomersCount
            // 
            this.lblCustomersCount.AutoSize = true;
            this.lblCustomersCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCustomersCount.Location = new System.Drawing.Point(150, 56);
            this.lblCustomersCount.Name = "lblCustomersCount";
            this.lblCustomersCount.Size = new System.Drawing.Size(20, 19);
            this.lblCustomersCount.TabIndex = 23;
            this.lblCustomersCount.Text = "0";
            // 
            // lblSalesTodayCaption
            // 
            this.lblSalesTodayCaption.AutoSize = true;
            this.lblSalesTodayCaption.Location = new System.Drawing.Point(15, 86);
            this.lblSalesTodayCaption.Name = "lblSalesTodayCaption";
            this.lblSalesTodayCaption.Size = new System.Drawing.Size(110, 15);
            this.lblSalesTodayCaption.TabIndex = 24;
            this.lblSalesTodayCaption.Text = "Sales today:";
            // 
            // lblSalesToday
            // 
            this.lblSalesToday.AutoSize = true;
            this.lblSalesToday.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSalesToday.Location = new System.Drawing.Point(150, 84);
            this.lblSalesToday.Name = "lblSalesToday";
            this.lblSalesToday.Size = new System.Drawing.Size(20, 19);
            this.lblSalesToday.TabIndex = 25;
            this.lblSalesToday.Text = "0";
            // 
            // lblLowStock
            // 
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Location = new System.Drawing.Point(15, 122);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(300, 15);
            this.lblLowStock.TabIndex = 26;
            this.lblLowStock.Text = "Low stock medicines (quantity in stock / reorder level):";
            // 
            // lstLowStock
            // 
            this.lstLowStock.FormattingEnabled = true;
            this.lstLowStock.ItemHeight = 15;
            this.lstLowStock.Location = new System.Drawing.Point(15, 144);
            this.lstLowStock.Name = "lstLowStock";
            this.lstLowStock.Size = new System.Drawing.Size(464, 259);
            this.lstLowStock.TabIndex = 27;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(15, 412);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 30);
            this.btnRefresh.TabIndex = 28;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblLastRefresh
            // 
            this.lblLastRefresh.AutoSize = true;
            this.lblLastRefresh.ForeColor = System.Drawing.Color.DimGray;
            this.lblLastRefresh.Location = new System.Drawing.Point(150, 420);
            this.lblLastRefresh.Name = "lblLastRefresh";
            this.lblLastRefresh.Size = new System.Drawing.Size(100, 15);
            this.lblLastRefresh.TabIndex = 29;
            this.lblLastRefresh.Text = "";
            // 
            // MainDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 570);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpNavigation);
            this.Controls.Add(this.grpAdmin);
            this.Controls.Add(this.grpAccount);
            this.Controls.Add(this.grpSummary);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pharmacy Management System";
            this.Load += new System.EventHandler(this.MainDashboardForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpNavigation.ResumeLayout(false);
            this.grpNavigation.PerformLayout();
            this.grpAdmin.ResumeLayout(false);
            this.grpAdmin.PerformLayout();
            this.grpAccount.ResumeLayout(false);
            this.grpAccount.PerformLayout();
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.GroupBox grpNavigation;
        private System.Windows.Forms.Button btnMedicines;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnPrescriptions;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.GroupBox grpAdmin;
        private System.Windows.Forms.Button btnEmployees;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.GroupBox grpAccount;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.Label lblMedicinesCaption;
        private System.Windows.Forms.Label lblMedicinesCount;
        private System.Windows.Forms.Label lblCustomersCaption;
        private System.Windows.Forms.Label lblCustomersCount;
        private System.Windows.Forms.Label lblSalesTodayCaption;
        private System.Windows.Forms.Label lblSalesToday;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.ListBox lstLowStock;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblLastRefresh;
    }
}
