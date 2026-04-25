namespace DVLD_Project_V1.Permissions
{
    partial class frmAddUpdatePermissions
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
            this.tcPermissions = new System.Windows.Forms.TabControl();
            this.tbPersonInfo = new System.Windows.Forms.TabPage();
            this.ctrlUserCardWithFilter1 = new DVLD_Project_V1.Users.Controls.ctrlUserCardWithFilter();
            this.btnNext = new System.Windows.Forms.Button();
            this.tbPermission = new System.Windows.Forms.TabPage();
            this.pnlPermissions = new System.Windows.Forms.Panel();
            this.chkManageQuestions = new System.Windows.Forms.CheckBox();
            this.chkManagePermissions = new System.Windows.Forms.CheckBox();
            this.chkVehiclePlates = new System.Windows.Forms.CheckBox();
            this.chkManageVehicles = new System.Windows.Forms.CheckBox();
            this.chkManageUsers = new System.Windows.Forms.CheckBox();
            this.chkAccountSettings = new System.Windows.Forms.CheckBox();
            this.chkManageDrivers = new System.Windows.Forms.CheckBox();
            this.chkManagePeople = new System.Windows.Forms.CheckBox();
            this.chkManageTestTypes = new System.Windows.Forms.CheckBox();
            this.chkManageApplicationTypes = new System.Windows.Forms.CheckBox();
            this.chkManageApplications = new System.Windows.Forms.CheckBox();
            this.chkDetainLicenses = new System.Windows.Forms.CheckBox();
            this.chkDrivingLicenseServices = new System.Windows.Forms.CheckBox();
            this.rbNo = new System.Windows.Forms.RadioButton();
            this.rbYes = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tcPermissions.SuspendLayout();
            this.tbPersonInfo.SuspendLayout();
            this.tbPermission.SuspendLayout();
            this.pnlPermissions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tcPermissions
            // 
            this.tcPermissions.Controls.Add(this.tbPersonInfo);
            this.tcPermissions.Controls.Add(this.tbPermission);
            this.tcPermissions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcPermissions.Location = new System.Drawing.Point(22, 51);
            this.tcPermissions.Name = "tcPermissions";
            this.tcPermissions.SelectedIndex = 0;
            this.tcPermissions.Size = new System.Drawing.Size(921, 526);
            this.tcPermissions.TabIndex = 0;
            // 
            // tbPersonInfo
            // 
            this.tbPersonInfo.Controls.Add(this.ctrlUserCardWithFilter1);
            this.tbPersonInfo.Controls.Add(this.btnNext);
            this.tbPersonInfo.Location = new System.Drawing.Point(4, 34);
            this.tbPersonInfo.Name = "tbPersonInfo";
            this.tbPersonInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tbPersonInfo.Size = new System.Drawing.Size(913, 488);
            this.tbPersonInfo.TabIndex = 0;
            this.tbPersonInfo.Text = "Person Info";
            this.tbPersonInfo.UseVisualStyleBackColor = true;
            // 
            // ctrlUserCardWithFilter1
            // 
            this.ctrlUserCardWithFilter1.FilterEbabled = false;
            this.ctrlUserCardWithFilter1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlUserCardWithFilter1.Location = new System.Drawing.Point(0, 0);
            this.ctrlUserCardWithFilter1.Margin = new System.Windows.Forms.Padding(5);
            this.ctrlUserCardWithFilter1.Name = "ctrlUserCardWithFilter1";
            this.ctrlUserCardWithFilter1.Size = new System.Drawing.Size(894, 403);
            this.ctrlUserCardWithFilter1.TabIndex = 3;
            // 
            // btnNext
            // 
            this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Image = global::DVLD_Project_V1.Properties.Resources.NEXT;
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNext.Location = new System.Drawing.Point(758, 422);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(136, 45);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tbPermission
            // 
            this.tbPermission.Controls.Add(this.pnlPermissions);
            this.tbPermission.Controls.Add(this.rbNo);
            this.tbPermission.Controls.Add(this.rbYes);
            this.tbPermission.Controls.Add(this.label2);
            this.tbPermission.Location = new System.Drawing.Point(4, 34);
            this.tbPermission.Name = "tbPermission";
            this.tbPermission.Padding = new System.Windows.Forms.Padding(3);
            this.tbPermission.Size = new System.Drawing.Size(913, 488);
            this.tbPermission.TabIndex = 1;
            this.tbPermission.Text = "Permissions";
            this.tbPermission.UseVisualStyleBackColor = true;
            // 
            // pnlPermissions
            // 
            this.pnlPermissions.Controls.Add(this.chkManageQuestions);
            this.pnlPermissions.Controls.Add(this.chkManagePermissions);
            this.pnlPermissions.Controls.Add(this.chkVehiclePlates);
            this.pnlPermissions.Controls.Add(this.chkManageVehicles);
            this.pnlPermissions.Controls.Add(this.chkManageUsers);
            this.pnlPermissions.Controls.Add(this.chkAccountSettings);
            this.pnlPermissions.Controls.Add(this.chkManageDrivers);
            this.pnlPermissions.Controls.Add(this.chkManagePeople);
            this.pnlPermissions.Controls.Add(this.chkManageTestTypes);
            this.pnlPermissions.Controls.Add(this.chkManageApplicationTypes);
            this.pnlPermissions.Controls.Add(this.chkManageApplications);
            this.pnlPermissions.Controls.Add(this.chkDetainLicenses);
            this.pnlPermissions.Controls.Add(this.chkDrivingLicenseServices);
            this.pnlPermissions.Enabled = false;
            this.pnlPermissions.Location = new System.Drawing.Point(101, 118);
            this.pnlPermissions.Name = "pnlPermissions";
            this.pnlPermissions.Size = new System.Drawing.Size(711, 272);
            this.pnlPermissions.TabIndex = 14;
            // 
            // chkManageQuestions
            // 
            this.chkManageQuestions.AutoSize = true;
            this.chkManageQuestions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManageQuestions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManageQuestions.Location = new System.Drawing.Point(402, 218);
            this.chkManageQuestions.Name = "chkManageQuestions";
            this.chkManageQuestions.Size = new System.Drawing.Size(216, 29);
            this.chkManageQuestions.TabIndex = 32;
            this.chkManageQuestions.Text = "Manage Questions";
            this.chkManageQuestions.UseVisualStyleBackColor = true;
            // 
            // chkManagePermissions
            // 
            this.chkManagePermissions.AutoSize = true;
            this.chkManagePermissions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManagePermissions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManagePermissions.Location = new System.Drawing.Point(402, 166);
            this.chkManagePermissions.Name = "chkManagePermissions";
            this.chkManagePermissions.Size = new System.Drawing.Size(235, 29);
            this.chkManagePermissions.TabIndex = 31;
            this.chkManagePermissions.Text = "Manage Permissions";
            this.chkManagePermissions.UseVisualStyleBackColor = true;
            // 
            // chkVehiclePlates
            // 
            this.chkVehiclePlates.AutoSize = true;
            this.chkVehiclePlates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkVehiclePlates.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkVehiclePlates.Location = new System.Drawing.Point(402, 85);
            this.chkVehiclePlates.Name = "chkVehiclePlates";
            this.chkVehiclePlates.Size = new System.Drawing.Size(256, 29);
            this.chkVehiclePlates.TabIndex = 28;
            this.chkVehiclePlates.Text = "Manage Vehicle Plates";
            this.chkVehiclePlates.UseVisualStyleBackColor = true;
            // 
            // chkManageVehicles
            // 
            this.chkManageVehicles.AutoSize = true;
            this.chkManageVehicles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManageVehicles.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManageVehicles.Location = new System.Drawing.Point(402, 122);
            this.chkManageVehicles.Name = "chkManageVehicles";
            this.chkManageVehicles.Size = new System.Drawing.Size(201, 29);
            this.chkManageVehicles.TabIndex = 29;
            this.chkManageVehicles.Text = "Manage Vehicles";
            this.chkManageVehicles.UseVisualStyleBackColor = true;
            // 
            // chkManageUsers
            // 
            this.chkManageUsers.AutoSize = true;
            this.chkManageUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManageUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManageUsers.Location = new System.Drawing.Point(402, 15);
            this.chkManageUsers.Name = "chkManageUsers";
            this.chkManageUsers.Size = new System.Drawing.Size(174, 29);
            this.chkManageUsers.TabIndex = 30;
            this.chkManageUsers.Text = "Manage Users";
            this.chkManageUsers.UseVisualStyleBackColor = true;
            // 
            // chkAccountSettings
            // 
            this.chkAccountSettings.AutoSize = true;
            this.chkAccountSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkAccountSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAccountSettings.Location = new System.Drawing.Point(402, 50);
            this.chkAccountSettings.Name = "chkAccountSettings";
            this.chkAccountSettings.Size = new System.Drawing.Size(198, 29);
            this.chkAccountSettings.TabIndex = 27;
            this.chkAccountSettings.Text = "Account Settings";
            this.chkAccountSettings.UseVisualStyleBackColor = true;
            // 
            // chkManageDrivers
            // 
            this.chkManageDrivers.AutoSize = true;
            this.chkManageDrivers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManageDrivers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManageDrivers.Location = new System.Drawing.Point(54, 227);
            this.chkManageDrivers.Name = "chkManageDrivers";
            this.chkManageDrivers.Size = new System.Drawing.Size(186, 29);
            this.chkManageDrivers.TabIndex = 26;
            this.chkManageDrivers.Text = "Manage Drivers";
            this.chkManageDrivers.UseVisualStyleBackColor = true;
            // 
            // chkManagePeople
            // 
            this.chkManagePeople.AutoSize = true;
            this.chkManagePeople.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManagePeople.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManagePeople.Location = new System.Drawing.Point(54, 192);
            this.chkManagePeople.Name = "chkManagePeople";
            this.chkManagePeople.Size = new System.Drawing.Size(185, 29);
            this.chkManagePeople.TabIndex = 25;
            this.chkManagePeople.Text = "Manage People";
            this.chkManagePeople.UseVisualStyleBackColor = true;
            // 
            // chkManageTestTypes
            // 
            this.chkManageTestTypes.AutoSize = true;
            this.chkManageTestTypes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManageTestTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManageTestTypes.Location = new System.Drawing.Point(54, 157);
            this.chkManageTestTypes.Name = "chkManageTestTypes";
            this.chkManageTestTypes.Size = new System.Drawing.Size(227, 29);
            this.chkManageTestTypes.TabIndex = 24;
            this.chkManageTestTypes.Text = "Manage Test Types";
            this.chkManageTestTypes.UseVisualStyleBackColor = true;
            // 
            // chkManageApplicationTypes
            // 
            this.chkManageApplicationTypes.AutoSize = true;
            this.chkManageApplicationTypes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManageApplicationTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManageApplicationTypes.Location = new System.Drawing.Point(54, 122);
            this.chkManageApplicationTypes.Name = "chkManageApplicationTypes";
            this.chkManageApplicationTypes.Size = new System.Drawing.Size(291, 29);
            this.chkManageApplicationTypes.TabIndex = 23;
            this.chkManageApplicationTypes.Text = "Manage Application Types";
            this.chkManageApplicationTypes.UseVisualStyleBackColor = true;
            // 
            // chkManageApplications
            // 
            this.chkManageApplications.AutoSize = true;
            this.chkManageApplications.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkManageApplications.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManageApplications.Location = new System.Drawing.Point(54, 50);
            this.chkManageApplications.Name = "chkManageApplications";
            this.chkManageApplications.Size = new System.Drawing.Size(236, 29);
            this.chkManageApplications.TabIndex = 22;
            this.chkManageApplications.Text = "Manage Applications";
            this.chkManageApplications.UseVisualStyleBackColor = true;
            // 
            // chkDetainLicenses
            // 
            this.chkDetainLicenses.AutoSize = true;
            this.chkDetainLicenses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDetainLicenses.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDetainLicenses.Location = new System.Drawing.Point(54, 85);
            this.chkDetainLicenses.Name = "chkDetainLicenses";
            this.chkDetainLicenses.Size = new System.Drawing.Size(188, 29);
            this.chkDetainLicenses.TabIndex = 21;
            this.chkDetainLicenses.Text = "Detain Licenses";
            this.chkDetainLicenses.UseVisualStyleBackColor = true;
            // 
            // chkDrivingLicenseServices
            // 
            this.chkDrivingLicenseServices.AutoSize = true;
            this.chkDrivingLicenseServices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDrivingLicenseServices.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDrivingLicenseServices.Location = new System.Drawing.Point(54, 15);
            this.chkDrivingLicenseServices.Name = "chkDrivingLicenseServices";
            this.chkDrivingLicenseServices.Size = new System.Drawing.Size(272, 29);
            this.chkDrivingLicenseServices.TabIndex = 20;
            this.chkDrivingLicenseServices.Text = "Driving License Services";
            this.chkDrivingLicenseServices.UseVisualStyleBackColor = true;
            // 
            // rbNo
            // 
            this.rbNo.AutoSize = true;
            this.rbNo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.rbNo.Location = new System.Drawing.Point(434, 83);
            this.rbNo.Name = "rbNo";
            this.rbNo.Size = new System.Drawing.Size(60, 29);
            this.rbNo.TabIndex = 13;
            this.rbNo.Text = "No";
            this.rbNo.UseVisualStyleBackColor = true;
            this.rbNo.CheckedChanged += new System.EventHandler(this.rbNo_CheckedChanged);
            // 
            // rbYes
            // 
            this.rbYes.AutoSize = true;
            this.rbYes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbYes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.rbYes.Location = new System.Drawing.Point(324, 83);
            this.rbYes.Name = "rbYes";
            this.rbYes.Size = new System.Drawing.Size(70, 29);
            this.rbYes.TabIndex = 12;
            this.rbYes.Text = "Yes";
            this.rbYes.UseVisualStyleBackColor = true;
            this.rbYes.CheckedChanged += new System.EventHandler(this.rbYes_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(319, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(209, 29);
            this.label2.TabIndex = 11;
            this.label2.Text = "Give full access?";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD_Project_V1.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(668, 583);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(125, 45);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::DVLD_Project_V1.Properties.Resources.Save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(810, 583);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(125, 45);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Blue;
            this.lblTitle.Location = new System.Drawing.Point(-8, -2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(928, 50);
            this.lblTitle.TabIndex = 117;
            this.lblTitle.Text = " Manage Permissions";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmAddUpdatePermissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(947, 634);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tcPermissions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddUpdatePermissions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Permissions";
            this.Load += new System.EventHandler(this.frmAddUpdatePermissions_Load);
            this.tcPermissions.ResumeLayout(false);
            this.tbPersonInfo.ResumeLayout(false);
            this.tbPermission.ResumeLayout(false);
            this.tbPermission.PerformLayout();
            this.pnlPermissions.ResumeLayout(false);
            this.pnlPermissions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tcPermissions;
        private System.Windows.Forms.TabPage tbPersonInfo;
        private System.Windows.Forms.TabPage tbPermission;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlPermissions;
        private System.Windows.Forms.CheckBox chkManageVehicles;
        private System.Windows.Forms.CheckBox chkVehiclePlates;
        private System.Windows.Forms.CheckBox chkAccountSettings;
        private System.Windows.Forms.CheckBox chkManageDrivers;
        private System.Windows.Forms.CheckBox chkManagePeople;
        private System.Windows.Forms.CheckBox chkManageTestTypes;
        private System.Windows.Forms.CheckBox chkManageApplicationTypes;
        private System.Windows.Forms.CheckBox chkManageApplications;
        private System.Windows.Forms.CheckBox chkDetainLicenses;
        private System.Windows.Forms.CheckBox chkDrivingLicenseServices;
        private System.Windows.Forms.RadioButton rbNo;
        private System.Windows.Forms.RadioButton rbYes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.CheckBox chkManageUsers;
        private System.Windows.Forms.CheckBox chkManageQuestions;
        private System.Windows.Forms.CheckBox chkManagePermissions;
        private Users.Controls.ctrlUserCardWithFilter ctrlUserCardWithFilter1;
    }
}