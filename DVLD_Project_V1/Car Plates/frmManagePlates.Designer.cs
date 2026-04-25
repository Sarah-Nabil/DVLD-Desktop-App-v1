namespace DVLD_Project_V1.Car_Plates
{
    partial class frmManagePlates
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
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvAllCarPlates = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.UnassigntoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.assignPlateToVehicleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reservePlateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.canceleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.makeActiveReverseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddPlate = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllCarPlates)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(291, 260);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(191, 24);
            this.txtSearch.TabIndex = 27;
            this.txtSearch.Visible = false;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(129, 670);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(34, 25);
            this.lblRecordsCount.TabIndex = 26;
            this.lblRecordsCount.Text = "??";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(15, 670);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 25);
            this.label3.TabIndex = 25;
            this.label3.Text = "# Records:";
            // 
            // dgvAllCarPlates
            // 
            this.dgvAllCarPlates.AllowUserToAddRows = false;
            this.dgvAllCarPlates.AllowUserToDeleteRows = false;
            this.dgvAllCarPlates.AllowUserToResizeRows = false;
            this.dgvAllCarPlates.BackgroundColor = System.Drawing.Color.White;
            this.dgvAllCarPlates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllCarPlates.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvAllCarPlates.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvAllCarPlates.Location = new System.Drawing.Point(17, 293);
            this.dgvAllCarPlates.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgvAllCarPlates.MultiSelect = false;
            this.dgvAllCarPlates.Name = "dgvAllCarPlates";
            this.dgvAllCarPlates.ReadOnly = true;
            this.dgvAllCarPlates.RowHeadersWidth = 51;
            this.dgvAllCarPlates.RowTemplate.Height = 26;
            this.dgvAllCarPlates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAllCarPlates.Size = new System.Drawing.Size(1220, 371);
            this.dgvAllCarPlates.TabIndex = 23;
            this.dgvAllCarPlates.TabStop = false;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.assignPlateToVehicleToolStripMenuItem,
            this.UnassigntoolStripMenuItem1,
            this.reservePlateToolStripMenuItem,
            this.canceleToolStripMenuItem,
            this.makeActiveReverseToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(319, 260);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // UnassigntoolStripMenuItem1
            // 
            this.UnassigntoolStripMenuItem1.Name = "UnassigntoolStripMenuItem1";
            this.UnassigntoolStripMenuItem1.Size = new System.Drawing.Size(318, 38);
            this.UnassigntoolStripMenuItem1.Text = "Unassign Plate to vehicle";
            this.UnassigntoolStripMenuItem1.Click += new System.EventHandler(this.UnassigntoolStripMenuItem1_Click);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.DropDownWidth = 210;
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.ItemHeight = 16;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "Plate ID",
            "Plate Number"});
            this.cbFilterBy.Location = new System.Drawing.Point(110, 260);
            this.cbFilterBy.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(174, 24);
            this.cbFilterBy.TabIndex = 21;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(15, 266);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 25);
            this.label2.TabIndex = 20;
            this.label2.Text = "Filter By:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(458, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 46);
            this.label1.TabIndex = 38;
            this.label1.Text = "Manage Plates";
            // 
            // assignPlateToVehicleToolStripMenuItem
            // 
            this.assignPlateToVehicleToolStripMenuItem.Image = global::DVLD_Project_V1.Properties.Resources.assign;
            this.assignPlateToVehicleToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.assignPlateToVehicleToolStripMenuItem.Name = "assignPlateToVehicleToolStripMenuItem";
            this.assignPlateToVehicleToolStripMenuItem.Size = new System.Drawing.Size(318, 38);
            this.assignPlateToVehicleToolStripMenuItem.Text = "Assign Plate to Vehicle";
            this.assignPlateToVehicleToolStripMenuItem.Click += new System.EventHandler(this.assignPlateToVehicleToolStripMenuItem_Click);
            // 
            // reservePlateToolStripMenuItem
            // 
            this.reservePlateToolStripMenuItem.Image = global::DVLD_Project_V1.Properties.Resources.reserve;
            this.reservePlateToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.reservePlateToolStripMenuItem.Name = "reservePlateToolStripMenuItem";
            this.reservePlateToolStripMenuItem.Size = new System.Drawing.Size(318, 38);
            this.reservePlateToolStripMenuItem.Text = "Reserve Plate";
            this.reservePlateToolStripMenuItem.Click += new System.EventHandler(this.reservePlateToolStripMenuItem_Click);
            // 
            // canceleToolStripMenuItem
            // 
            this.canceleToolStripMenuItem.Image = global::DVLD_Project_V1.Properties.Resources.cancel;
            this.canceleToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.canceleToolStripMenuItem.Name = "canceleToolStripMenuItem";
            this.canceleToolStripMenuItem.Size = new System.Drawing.Size(318, 38);
            this.canceleToolStripMenuItem.Text = "Cancel";
            this.canceleToolStripMenuItem.Click += new System.EventHandler(this.canceleToolStripMenuItem_Click);
            // 
            // makeActiveReverseToolStripMenuItem
            // 
            this.makeActiveReverseToolStripMenuItem.Image = global::DVLD_Project_V1.Properties.Resources.Reverse;
            this.makeActiveReverseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.makeActiveReverseToolStripMenuItem.Name = "makeActiveReverseToolStripMenuItem";
            this.makeActiveReverseToolStripMenuItem.Size = new System.Drawing.Size(318, 38);
            this.makeActiveReverseToolStripMenuItem.Text = "Make Active (Reverse)";
            this.makeActiveReverseToolStripMenuItem.Click += new System.EventHandler(this.makeActiveReverseToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = global::DVLD_Project_V1.Properties.Resources.bin;
            this.deleteToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(318, 38);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::DVLD_Project_V1.Properties.Resources.Plate_64;
            this.pictureBox2.Location = new System.Drawing.Point(733, 72);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(96, 77);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 28;
            this.pictureBox2.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD_Project_V1.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1098, 670);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(139, 37);
            this.btnClose.TabIndex = 24;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddPlate
            // 
            this.btnAddPlate.AutoSize = true;
            this.btnAddPlate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPlate.Image = global::DVLD_Project_V1.Properties.Resources.Plate_64;
            this.btnAddPlate.Location = new System.Drawing.Point(1139, 212);
            this.btnAddPlate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAddPlate.Name = "btnAddPlate";
            this.btnAddPlate.Size = new System.Drawing.Size(83, 72);
            this.btnAddPlate.TabIndex = 22;
            this.btnAddPlate.UseVisualStyleBackColor = true;
            this.btnAddPlate.Click += new System.EventHandler(this.btnAddPlate_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLD_Project_V1.Properties.Resources.car;
            this.pictureBox1.Location = new System.Drawing.Point(448, 2);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(346, 163);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // frmManagePlates
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1254, 715);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvAllCarPlates);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddPlate);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmManagePlates";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmManagePlates";
            this.Load += new System.EventHandler(this.frmManagePlates_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllCarPlates)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvAllCarPlates;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem assignPlateToVehicleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reservePlateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem canceleToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAddPlate;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem makeActiveReverseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem UnassigntoolStripMenuItem1;
    }
}