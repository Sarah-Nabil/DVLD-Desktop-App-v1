namespace DVLD_Project_V1.Questions
{
    partial class frmManageQuestions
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.ActionsMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.DeleteQuestion = new System.Windows.Forms.ToolStripMenuItem();
            this.cbLicenseClassList = new System.Windows.Forms.ComboBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.dgvQuestions = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAddEditQuestions = new System.Windows.Forms.Button();
            this.ShowQuestionDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.AddQuestion = new System.Windows.Forms.ToolStripMenuItem();
            this.EditQuestion = new System.Windows.Forms.ToolStripMenuItem();
            this.ActionsMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 212);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "FilterBy:";
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Location = new System.Drawing.Point(312, 212);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(100, 24);
            this.txtFilterValue.TabIndex = 1;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // ActionsMenu
            // 
            this.ActionsMenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActionsMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ActionsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ShowQuestionDetails,
            this.toolStripSeparator1,
            this.AddQuestion,
            this.EditQuestion,
            this.DeleteQuestion});
            this.ActionsMenu.Name = "ActionsMenu";
            this.ActionsMenu.Size = new System.Drawing.Size(315, 162);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(311, 6);
            // 
            // DeleteQuestion
            // 
            this.DeleteQuestion.Image = global::DVLD_Project_V1.Properties.Resources.Remove_321;
            this.DeleteQuestion.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.DeleteQuestion.Name = "DeleteQuestion";
            this.DeleteQuestion.Size = new System.Drawing.Size(314, 38);
            this.DeleteQuestion.Text = "Delete Question";
            this.DeleteQuestion.Click += new System.EventHandler(this.DeleteQuestion_Click);
            // 
            // cbLicenseClassList
            // 
            this.cbLicenseClassList.FormattingEnabled = true;
            this.cbLicenseClassList.Items.AddRange(new object[] {
            "All",
            "Class 1 - Small Motorcycle",
            "Class 2 - Heavy Motorcycle License",
            "Class 3 - Ordinary driving license",
            "Class 4 - Commercial",
            "Class 5 - Agricultural",
            "Class 6 - Small and medium bus",
            "Class 7 - Truck and heavy vehicle"});
            this.cbLicenseClassList.Location = new System.Drawing.Point(266, 212);
            this.cbLicenseClassList.Name = "cbLicenseClassList";
            this.cbLicenseClassList.Size = new System.Drawing.Size(175, 24);
            this.cbLicenseClassList.TabIndex = 3;
            this.cbLicenseClassList.SelectedIndexChanged += new System.EventHandler(this.cbLicenseClassList_SelectedIndexChanged);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "QuestionID",
            "LicenseClassType",
            "CreatedByUserID"});
            this.cbFilterBy.Location = new System.Drawing.Point(127, 212);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(121, 24);
            this.cbFilterBy.TabIndex = 4;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // dgvQuestions
            // 
            this.dgvQuestions.AllowUserToAddRows = false;
            this.dgvQuestions.AllowUserToDeleteRows = false;
            this.dgvQuestions.BackgroundColor = System.Drawing.Color.White;
            this.dgvQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuestions.ContextMenuStrip = this.ActionsMenu;
            this.dgvQuestions.Location = new System.Drawing.Point(12, 259);
            this.dgvQuestions.Name = "dgvQuestions";
            this.dgvQuestions.ReadOnly = true;
            this.dgvQuestions.RowHeadersWidth = 51;
            this.dgvQuestions.RowTemplate.Height = 26;
            this.dgvQuestions.Size = new System.Drawing.Size(1530, 320);
            this.dgvQuestions.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(579, 161);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(354, 46);
            this.label2.TabIndex = 37;
            this.label2.Text = "Manage Questions";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 585);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 24);
            this.label3.TabIndex = 38;
            this.label3.Text = "# Records :";
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordCount.Location = new System.Drawing.Point(147, 585);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(34, 25);
            this.lblRecordCount.TabIndex = 39;
            this.lblRecordCount.Text = "??";
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD_Project_V1.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1367, 585);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(161, 44);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::DVLD_Project_V1.Properties.Resources.QuMark;
            this.pictureBox1.Location = new System.Drawing.Point(638, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(233, 141);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 40;
            this.pictureBox1.TabStop = false;
            // 
            // btnAddEditQuestions
            // 
            this.btnAddEditQuestions.BackColor = System.Drawing.Color.Black;
            this.btnAddEditQuestions.Image = global::DVLD_Project_V1.Properties.Resources.Add;
            this.btnAddEditQuestions.Location = new System.Drawing.Point(1470, 170);
            this.btnAddEditQuestions.Name = "btnAddEditQuestions";
            this.btnAddEditQuestions.Size = new System.Drawing.Size(67, 47);
            this.btnAddEditQuestions.TabIndex = 7;
            this.btnAddEditQuestions.UseVisualStyleBackColor = false;
            this.btnAddEditQuestions.Click += new System.EventHandler(this.btnAddEditQuestions_Click);
            // 
            // ShowQuestionDetails
            // 
            this.ShowQuestionDetails.Image = global::DVLD_Project_V1.Properties.Resources.Show_321;
            this.ShowQuestionDetails.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ShowQuestionDetails.Name = "ShowQuestionDetails";
            this.ShowQuestionDetails.Size = new System.Drawing.Size(314, 38);
            this.ShowQuestionDetails.Text = "Show Question Details";
            this.ShowQuestionDetails.Click += new System.EventHandler(this.ShowQuestionDetails_Click);
            // 
            // AddQuestion
            // 
            this.AddQuestion.Image = global::DVLD_Project_V1.Properties.Resources.Add_301;
            this.AddQuestion.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.AddQuestion.Name = "AddQuestion";
            this.AddQuestion.Size = new System.Drawing.Size(314, 38);
            this.AddQuestion.Text = "Add Question";
            this.AddQuestion.Click += new System.EventHandler(this.AddQuestion_Click);
            // 
            // EditQuestion
            // 
            this.EditQuestion.Image = global::DVLD_Project_V1.Properties.Resources.Edit_property_321;
            this.EditQuestion.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.EditQuestion.Name = "EditQuestion";
            this.EditQuestion.Size = new System.Drawing.Size(314, 38);
            this.EditQuestion.Text = "Edit Question";
            this.EditQuestion.Click += new System.EventHandler(this.EditQuestion_Click);
            // 
            // frmManageQuestions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1547, 632);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblRecordCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnAddEditQuestions);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvQuestions);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.cbLicenseClassList);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmManageQuestions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ManageQuestions";
            this.Load += new System.EventHandler(this.ManageQuestions_Load);
            this.ActionsMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ContextMenuStrip ActionsMenu;
        private System.Windows.Forms.ToolStripMenuItem ShowQuestionDetails;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem AddQuestion;
        private System.Windows.Forms.ToolStripMenuItem EditQuestion;
        private System.Windows.Forms.ToolStripMenuItem DeleteQuestion;
        private System.Windows.Forms.ComboBox cbLicenseClassList;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.DataGridView dgvQuestions;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAddEditQuestions;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}