namespace DVLD_Project_V1.Questions
{
    partial class frmAddEditQuestions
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.CreatedBy = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.CreatedAt = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbCorrectChoice = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtQuestionText = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbLicenseClass = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.ID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.NumberOfChoices = new System.Windows.Forms.Label();
            this.dgvChoicesList = new System.Windows.Forms.DataGridView();
            this.ActionsMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.label9 = new System.Windows.Forms.Label();
            this.lblChoicesCount = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblQuestionID = new System.Windows.Forms.Label();
            this.lblCreatedAt = new System.Windows.Forms.Label();
            this.lblCreatedByUserID = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.Close = new System.Windows.Forms.Button();
            this.btnAddChoices = new System.Windows.Forms.Button();
            this.btnShowChoiceDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAddChoice = new System.Windows.Forms.ToolStripMenuItem();
            this.btnEditChoice = new System.Windows.Forms.ToolStripMenuItem();
            this.btnDeleteChoice = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChoicesList)).BeginInit();
            this.ActionsMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // CreatedBy
            // 
            this.CreatedBy.AutoSize = true;
            this.CreatedBy.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CreatedBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            this.CreatedBy.Location = new System.Drawing.Point(585, 458);
            this.CreatedBy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CreatedBy.Name = "CreatedBy";
            this.CreatedBy.Size = new System.Drawing.Size(0, 31);
            this.CreatedBy.TabIndex = 24;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label8.Location = new System.Drawing.Point(49, 264);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(208, 42);
            this.label8.TabIndex = 23;
            this.label8.Text = "Created By";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CreatedAt
            // 
            this.CreatedAt.AutoSize = true;
            this.CreatedAt.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CreatedAt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            this.CreatedAt.Location = new System.Drawing.Point(235, 321);
            this.CreatedAt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CreatedAt.Name = "CreatedAt";
            this.CreatedAt.Size = new System.Drawing.Size(0, 31);
            this.CreatedAt.TabIndex = 22;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label6.Location = new System.Drawing.Point(49, 222);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(208, 42);
            this.label6.TabIndex = 21;
            this.label6.Text = "Created At";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbCorrectChoice
            // 
            this.cbCorrectChoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCorrectChoice.Enabled = false;
            this.cbCorrectChoice.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCorrectChoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            this.cbCorrectChoice.FormattingEnabled = true;
            this.cbCorrectChoice.Location = new System.Drawing.Point(246, 175);
            this.cbCorrectChoice.Margin = new System.Windows.Forms.Padding(4);
            this.cbCorrectChoice.Name = "cbCorrectChoice";
            this.cbCorrectChoice.Size = new System.Drawing.Size(401, 39);
            this.cbCorrectChoice.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label5.Location = new System.Drawing.Point(49, 175);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(208, 37);
            this.label5.TabIndex = 20;
            this.label5.Text = "Correct Choice";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtQuestionText
            // 
            this.txtQuestionText.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuestionText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            this.txtQuestionText.Location = new System.Drawing.Point(240, 106);
            this.txtQuestionText.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuestionText.Multiline = true;
            this.txtQuestionText.Name = "txtQuestionText";
            this.txtQuestionText.Size = new System.Drawing.Size(551, 57);
            this.txtQuestionText.TabIndex = 14;
            this.txtQuestionText.Validating += new System.ComponentModel.CancelEventHandler(this.QuestionText_Validating);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label4.Location = new System.Drawing.Point(49, 106);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(208, 31);
            this.label4.TabIndex = 19;
            this.label4.Text = "Question";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbLicenseClass
            // 
            this.cbLicenseClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLicenseClass.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLicenseClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            this.cbLicenseClass.FormattingEnabled = true;
            this.cbLicenseClass.Location = new System.Drawing.Point(241, 48);
            this.cbLicenseClass.Margin = new System.Windows.Forms.Padding(4);
            this.cbLicenseClass.Name = "cbLicenseClass";
            this.cbLicenseClass.Size = new System.Drawing.Size(401, 39);
            this.cbLicenseClass.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label3.Location = new System.Drawing.Point(49, 48);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(208, 31);
            this.label3.TabIndex = 18;
            this.label3.Text = "License Class";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ID
            // 
            this.ID.AutoSize = true;
            this.ID.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            this.ID.Location = new System.Drawing.Point(240, 75);
            this.ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(0, 31);
            this.ID.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Location = new System.Drawing.Point(49, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 31);
            this.label1.TabIndex = 15;
            this.label1.Text = "ID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.NumberOfChoices);
            this.groupBox1.Controls.Add(this.dgvChoicesList);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            this.groupBox1.Location = new System.Drawing.Point(32, 321);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(977, 289);
            this.groupBox1.TabIndex = 42;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Choices:";
            // 
            // NumberOfChoices
            // 
            this.NumberOfChoices.AutoSize = true;
            this.NumberOfChoices.Location = new System.Drawing.Point(117, 309);
            this.NumberOfChoices.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.NumberOfChoices.Name = "NumberOfChoices";
            this.NumberOfChoices.Size = new System.Drawing.Size(0, 32);
            this.NumberOfChoices.TabIndex = 25;
            // 
            // dgvChoicesList
            // 
            this.dgvChoicesList.AllowUserToAddRows = false;
            this.dgvChoicesList.AllowUserToDeleteRows = false;
            this.dgvChoicesList.AllowUserToResizeColumns = false;
            this.dgvChoicesList.AllowUserToResizeRows = false;
            this.dgvChoicesList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChoicesList.BackgroundColor = System.Drawing.Color.White;
            this.dgvChoicesList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvChoicesList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvChoicesList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChoicesList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvChoicesList.ColumnHeadersHeight = 50;
            this.dgvChoicesList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChoicesList.ContextMenuStrip = this.ActionsMenu;
            this.dgvChoicesList.EnableHeadersVisualStyles = false;
            this.dgvChoicesList.Location = new System.Drawing.Point(0, 40);
            this.dgvChoicesList.Margin = new System.Windows.Forms.Padding(4);
            this.dgvChoicesList.MultiSelect = false;
            this.dgvChoicesList.Name = "dgvChoicesList";
            this.dgvChoicesList.ReadOnly = true;
            this.dgvChoicesList.RowHeadersVisible = false;
            this.dgvChoicesList.RowHeadersWidth = 25;
            this.dgvChoicesList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvChoicesList.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvChoicesList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvChoicesList.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(97)))));
            this.dgvChoicesList.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvChoicesList.RowTemplate.DividerHeight = 2;
            this.dgvChoicesList.RowTemplate.Height = 40;
            this.dgvChoicesList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChoicesList.Size = new System.Drawing.Size(971, 209);
            this.dgvChoicesList.TabIndex = 23;
            this.dgvChoicesList.SelectionChanged += new System.EventHandler(this.dgvChoicesList_SelectionChanged);
            // 
            // ActionsMenu
            // 
            this.ActionsMenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActionsMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ActionsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnShowChoiceDetails,
            this.toolStripSeparator1,
            this.btnAddChoice,
            this.btnEditChoice,
            this.btnDeleteChoice});
            this.ActionsMenu.Name = "ActionsMenu";
            this.ActionsMenu.Size = new System.Drawing.Size(325, 162);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(321, 6);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(24, 630);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(116, 24);
            this.label9.TabIndex = 24;
            this.label9.Text = "# Choices:";
            // 
            // lblChoicesCount
            // 
            this.lblChoicesCount.AutoSize = true;
            this.lblChoicesCount.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChoicesCount.Location = new System.Drawing.Point(144, 630);
            this.lblChoicesCount.Name = "lblChoicesCount";
            this.lblChoicesCount.Size = new System.Drawing.Size(32, 24);
            this.lblChoicesCount.TabIndex = 46;
            this.lblChoicesCount.Text = "??";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // lblQuestionID
            // 
            this.lblQuestionID.AutoSize = true;
            this.lblQuestionID.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionID.Location = new System.Drawing.Point(310, 9);
            this.lblQuestionID.Name = "lblQuestionID";
            this.lblQuestionID.Size = new System.Drawing.Size(51, 28);
            this.lblQuestionID.TabIndex = 47;
            this.lblQuestionID.Text = "???";
            // 
            // lblCreatedAt
            // 
            this.lblCreatedAt.AutoSize = true;
            this.lblCreatedAt.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedAt.Location = new System.Drawing.Point(310, 236);
            this.lblCreatedAt.Name = "lblCreatedAt";
            this.lblCreatedAt.Size = new System.Drawing.Size(51, 28);
            this.lblCreatedAt.TabIndex = 48;
            this.lblCreatedAt.Text = "???";
            // 
            // lblCreatedByUserID
            // 
            this.lblCreatedByUserID.AutoSize = true;
            this.lblCreatedByUserID.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedByUserID.Location = new System.Drawing.Point(310, 277);
            this.lblCreatedByUserID.Name = "lblCreatedByUserID";
            this.lblCreatedByUserID.Size = new System.Drawing.Size(51, 28);
            this.lblCreatedByUserID.TabIndex = 49;
            this.lblCreatedByUserID.Text = "???";
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::DVLD_Project_V1.Properties.Resources.Save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(845, 630);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(143, 49);
            this.btnSave.TabIndex = 43;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.Save_Click);
            // 
            // Close
            // 
            this.Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Close.Image = global::DVLD_Project_V1.Properties.Resources.Close_32;
            this.Close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Close.Location = new System.Drawing.Point(673, 630);
            this.Close.Margin = new System.Windows.Forms.Padding(4);
            this.Close.Name = "Close";
            this.Close.Size = new System.Drawing.Size(147, 49);
            this.Close.TabIndex = 44;
            this.Close.Text = "Close";
            this.Close.UseVisualStyleBackColor = true;
            this.Close.Click += new System.EventHandler(this.Close_Click);
            // 
            // btnAddChoices
            // 
            this.btnAddChoices.BackColor = System.Drawing.Color.Black;
            this.btnAddChoices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddChoices.Enabled = false;
            this.btnAddChoices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddChoices.Image = global::DVLD_Project_V1.Properties.Resources.Add;
            this.btnAddChoices.Location = new System.Drawing.Point(930, 277);
            this.btnAddChoices.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddChoices.Name = "btnAddChoices";
            this.btnAddChoices.Size = new System.Drawing.Size(58, 47);
            this.btnAddChoices.TabIndex = 45;
            this.btnAddChoices.UseVisualStyleBackColor = false;
            this.btnAddChoices.Click += new System.EventHandler(this.btnAddChoices_Click);
            // 
            // btnShowChoiceDetails
            // 
            this.btnShowChoiceDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowChoiceDetails.Image = global::DVLD_Project_V1.Properties.Resources.Show_32;
            this.btnShowChoiceDetails.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnShowChoiceDetails.Name = "btnShowChoiceDetails";
            this.btnShowChoiceDetails.Size = new System.Drawing.Size(324, 38);
            this.btnShowChoiceDetails.Text = "Show Choice Details";
            this.btnShowChoiceDetails.Click += new System.EventHandler(this.ShowChoiceDetails_Click);
            // 
            // btnAddChoice
            // 
            this.btnAddChoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddChoice.Image = global::DVLD_Project_V1.Properties.Resources.Add_30;
            this.btnAddChoice.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnAddChoice.Name = "btnAddChoice";
            this.btnAddChoice.Size = new System.Drawing.Size(324, 38);
            this.btnAddChoice.Text = "Add Choice";
            this.btnAddChoice.Click += new System.EventHandler(this.AddChoice_Click);
            // 
            // btnEditChoice
            // 
            this.btnEditChoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditChoice.Image = global::DVLD_Project_V1.Properties.Resources.Edit_property_32;
            this.btnEditChoice.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnEditChoice.Name = "btnEditChoice";
            this.btnEditChoice.Size = new System.Drawing.Size(324, 38);
            this.btnEditChoice.Text = "Edit Choice";
            this.btnEditChoice.Click += new System.EventHandler(this.EditChoice_Click);
            // 
            // btnDeleteChoice
            // 
            this.btnDeleteChoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteChoice.Image = global::DVLD_Project_V1.Properties.Resources.Remove_32;
            this.btnDeleteChoice.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnDeleteChoice.Name = "btnDeleteChoice";
            this.btnDeleteChoice.Size = new System.Drawing.Size(324, 38);
            this.btnDeleteChoice.Text = "Delete Choice";
            this.btnDeleteChoice.Click += new System.EventHandler(this.DeleteChoice_Click);
            // 
            // frmAddEditQuestions
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.Close;
            this.ClientSize = new System.Drawing.Size(1033, 692);
            this.Controls.Add(this.lblCreatedByUserID);
            this.Controls.Add(this.lblCreatedAt);
            this.Controls.Add(this.lblQuestionID);
            this.Controls.Add(this.lblChoicesCount);
            this.Controls.Add(this.btnAddChoices);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.Close);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.CreatedBy);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.CreatedAt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cbCorrectChoice);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtQuestionText);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbLicenseClass);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ID);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddEditQuestions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AddEditQuestions";
            this.Load += new System.EventHandler(this.frmAddEditQuestions_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChoicesList)).EndInit();
            this.ActionsMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label CreatedBy;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label CreatedAt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbCorrectChoice;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtQuestionText;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbLicenseClass;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label ID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddChoices;
        private System.Windows.Forms.Button Close;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label NumberOfChoices;
        private System.Windows.Forms.DataGridView dgvChoicesList;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblChoicesCount;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lblCreatedByUserID;
        private System.Windows.Forms.Label lblCreatedAt;
        private System.Windows.Forms.Label lblQuestionID;
        private System.Windows.Forms.ContextMenuStrip ActionsMenu;
        private System.Windows.Forms.ToolStripMenuItem btnShowChoiceDetails;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem btnAddChoice;
        private System.Windows.Forms.ToolStripMenuItem btnEditChoice;
        private System.Windows.Forms.ToolStripMenuItem btnDeleteChoice;
    }
}