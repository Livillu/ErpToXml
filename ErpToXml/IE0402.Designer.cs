namespace ErpToXml
{
    partial class IE0402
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
            this.dataSet1 = new System.Data.DataSet();
            this.JsonopenFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.ExcelsaveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.JsonsaveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.openExcelFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.VInvoiceBeginNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VInvoiceEndNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VYearMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VBranchBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VInvoiceCounts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button5 = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.button8 = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.InvoiceEndNo = new System.Windows.Forms.CheckBox();
            this.HeadBan = new System.Windows.Forms.CheckBox();
            this.BranchBan = new System.Windows.Forms.CheckBox();
            this.InvoiceType = new System.Windows.Forms.CheckBox();
            this.YearMonth = new System.Windows.Forms.CheckBox();
            this.InvoiceTrack = new System.Windows.Forms.CheckBox();
            this.InvoiceBeginNo = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "NewDataSet";
            // 
            // JsonopenFileDialog
            // 
            this.JsonopenFileDialog.FileName = "openFileDialog2";
            // 
            // ExcelsaveFileDialog
            // 
            this.ExcelsaveFileDialog.Filter = "Excel xls|*.xlsx";
            // 
            // JsonsaveFileDialog
            // 
            this.JsonsaveFileDialog.Filter = "JSON|*.json";
            // 
            // openExcelFileDialog
            // 
            this.openExcelFileDialog.FileName = "openFileDialog1";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1210, 488);
            this.tabControl1.TabIndex = 4;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dataGridView4);
            this.tabPage3.Controls.Add(this.button1);
            this.tabPage3.Controls.Add(this.dateTimePicker1);
            this.tabPage3.Controls.Add(this.label16);
            this.tabPage3.Controls.Add(this.label15);
            this.tabPage3.Controls.Add(this.button6);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.dataGridView3);
            this.tabPage3.Controls.Add(this.button5);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1202, 462);
            this.tabPage3.TabIndex = 3;
            this.tabPage3.Text = "電子發票作業";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dataGridView4
            // 
            this.dataGridView4.AllowUserToAddRows = false;
            this.dataGridView4.AllowUserToDeleteRows = false;
            this.dataGridView4.AutoGenerateColumns = false;
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.dataGridView4.DataSource = this.dataSet1;
            this.dataGridView4.Location = new System.Drawing.Point(632, 87);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.ReadOnly = true;
            this.dataGridView4.RowTemplate.Height = 24;
            this.dataGridView4.Size = new System.Drawing.Size(545, 325);
            this.dataGridView4.TabIndex = 20;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "InvoiceBeginNo";
            this.dataGridViewTextBoxColumn1.HeaderText = "起始發票";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "InvoiceEndNo";
            this.dataGridViewTextBoxColumn2.HeaderText = "迄止發票";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "YearMonth";
            this.dataGridViewTextBoxColumn3.HeaderText = "發票期別";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "BranchBan";
            this.dataGridViewTextBoxColumn4.HeaderText = "統一編號";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "InvoiceCounts";
            this.dataGridViewTextBoxColumn5.HeaderText = "空白數量";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(660, 15);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 19;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "yyyy/MM";
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(56, 18);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(90, 22);
            this.dateTimePicker1.TabIndex = 16;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(737, 57);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(11, 12);
            this.label16.TabIndex = 11;
            this.label16.Text = "0";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(658, 57);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(64, 12);
            this.label15.TabIndex = 10;
            this.label15.Text = "Email List：";
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(491, 13);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(81, 27);
            this.button6.TabIndex = 8;
            this.button6.Text = "存檔";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(567, 242);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 12);
            this.label9.TabIndex = 7;
            this.label9.Text = "<<全部移除";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(567, 207);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 12);
            this.label6.TabIndex = 6;
            this.label6.Text = "<選取移除";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(567, 163);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 12);
            this.label5.TabIndex = 5;
            this.label5.Text = "全部加入>>";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(567, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 12);
            this.label4.TabIndex = 4;
            this.label4.Text = "選取加入>";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // dataGridView3
            // 
            this.dataGridView3.AllowUserToAddRows = false;
            this.dataGridView3.AllowUserToDeleteRows = false;
            this.dataGridView3.AutoGenerateColumns = false;
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VInvoiceBeginNo,
            this.VInvoiceEndNo,
            this.VYearMonth,
            this.VBranchBan,
            this.VInvoiceCounts});
            this.dataGridView3.DataSource = this.dataSet1;
            this.dataGridView3.Location = new System.Drawing.Point(15, 87);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.ReadOnly = true;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(545, 325);
            this.dataGridView3.TabIndex = 2;
            // 
            // VInvoiceBeginNo
            // 
            this.VInvoiceBeginNo.DataPropertyName = "InvoiceBeginNo";
            this.VInvoiceBeginNo.HeaderText = "起始發票";
            this.VInvoiceBeginNo.Name = "VInvoiceBeginNo";
            this.VInvoiceBeginNo.ReadOnly = true;
            // 
            // VInvoiceEndNo
            // 
            this.VInvoiceEndNo.DataPropertyName = "InvoiceEndNo";
            this.VInvoiceEndNo.HeaderText = "迄止發票";
            this.VInvoiceEndNo.Name = "VInvoiceEndNo";
            this.VInvoiceEndNo.ReadOnly = true;
            // 
            // VYearMonth
            // 
            this.VYearMonth.DataPropertyName = "YearMonth";
            this.VYearMonth.HeaderText = "發票期別";
            this.VYearMonth.Name = "VYearMonth";
            this.VYearMonth.ReadOnly = true;
            // 
            // VBranchBan
            // 
            this.VBranchBan.DataPropertyName = "BranchBan";
            this.VBranchBan.HeaderText = "統一編號";
            this.VBranchBan.Name = "VBranchBan";
            this.VBranchBan.ReadOnly = true;
            // 
            // VInvoiceCounts
            // 
            this.VInvoiceCounts.DataPropertyName = "InvoiceCounts";
            this.VInvoiceCounts.HeaderText = "空白數量";
            this.VInvoiceCounts.Name = "VInvoiceCounts";
            this.VInvoiceCounts.ReadOnly = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(210, 18);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 23);
            this.button5.TabIndex = 1;
            this.button5.Text = "查詢";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.button8);
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1202, 462);
            this.tabPage1.TabIndex = 4;
            this.tabPage1.Text = "範本設定";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(50, 18);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(148, 37);
            this.button8.TabIndex = 23;
            this.button8.Text = "下載EXCEL範本";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.InvoiceEndNo);
            this.groupBox3.Controls.Add(this.HeadBan);
            this.groupBox3.Controls.Add(this.BranchBan);
            this.groupBox3.Controls.Add(this.InvoiceType);
            this.groupBox3.Controls.Add(this.YearMonth);
            this.groupBox3.Controls.Add(this.InvoiceTrack);
            this.groupBox3.Controls.Add(this.InvoiceBeginNo);
            this.groupBox3.Location = new System.Drawing.Point(50, 71);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(150, 270);
            this.groupBox3.TabIndex = 21;
            this.groupBox3.TabStop = false;
            // 
            // InvoiceEndNo
            // 
            this.InvoiceEndNo.AutoSize = true;
            this.InvoiceEndNo.Checked = true;
            this.InvoiceEndNo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.InvoiceEndNo.Enabled = false;
            this.InvoiceEndNo.Location = new System.Drawing.Point(25, 231);
            this.InvoiceEndNo.Name = "InvoiceEndNo";
            this.InvoiceEndNo.Size = new System.Drawing.Size(72, 16);
            this.InvoiceEndNo.TabIndex = 9;
            this.InvoiceEndNo.Text = "發票迄號";
            this.InvoiceEndNo.UseVisualStyleBackColor = true;
            // 
            // HeadBan
            // 
            this.HeadBan.AutoSize = true;
            this.HeadBan.Checked = true;
            this.HeadBan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.HeadBan.Enabled = false;
            this.HeadBan.Location = new System.Drawing.Point(25, 34);
            this.HeadBan.Name = "HeadBan";
            this.HeadBan.Size = new System.Drawing.Size(108, 16);
            this.HeadBan.TabIndex = 8;
            this.HeadBan.Text = "總公司統一編號";
            this.HeadBan.UseVisualStyleBackColor = true;
            // 
            // BranchBan
            // 
            this.BranchBan.AutoSize = true;
            this.BranchBan.Checked = true;
            this.BranchBan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.BranchBan.Enabled = false;
            this.BranchBan.Location = new System.Drawing.Point(25, 68);
            this.BranchBan.Name = "BranchBan";
            this.BranchBan.Size = new System.Drawing.Size(120, 16);
            this.BranchBan.TabIndex = 7;
            this.BranchBan.Text = "分支機構統一編號";
            this.BranchBan.UseVisualStyleBackColor = true;
            // 
            // InvoiceType
            // 
            this.InvoiceType.AutoSize = true;
            this.InvoiceType.Checked = true;
            this.InvoiceType.CheckState = System.Windows.Forms.CheckState.Checked;
            this.InvoiceType.Enabled = false;
            this.InvoiceType.Location = new System.Drawing.Point(25, 99);
            this.InvoiceType.Name = "InvoiceType";
            this.InvoiceType.Size = new System.Drawing.Size(72, 16);
            this.InvoiceType.TabIndex = 6;
            this.InvoiceType.Text = "發票類別";
            this.InvoiceType.UseVisualStyleBackColor = true;
            // 
            // YearMonth
            // 
            this.YearMonth.AutoSize = true;
            this.YearMonth.Checked = true;
            this.YearMonth.CheckState = System.Windows.Forms.CheckState.Checked;
            this.YearMonth.Enabled = false;
            this.YearMonth.Location = new System.Drawing.Point(25, 130);
            this.YearMonth.Name = "YearMonth";
            this.YearMonth.Size = new System.Drawing.Size(72, 16);
            this.YearMonth.TabIndex = 5;
            this.YearMonth.Text = "發票期別";
            this.YearMonth.UseVisualStyleBackColor = true;
            // 
            // InvoiceTrack
            // 
            this.InvoiceTrack.AutoSize = true;
            this.InvoiceTrack.Checked = true;
            this.InvoiceTrack.CheckState = System.Windows.Forms.CheckState.Checked;
            this.InvoiceTrack.Enabled = false;
            this.InvoiceTrack.Location = new System.Drawing.Point(25, 163);
            this.InvoiceTrack.Name = "InvoiceTrack";
            this.InvoiceTrack.Size = new System.Drawing.Size(72, 16);
            this.InvoiceTrack.TabIndex = 4;
            this.InvoiceTrack.Text = "發票字軌";
            this.InvoiceTrack.UseVisualStyleBackColor = true;
            // 
            // InvoiceBeginNo
            // 
            this.InvoiceBeginNo.AutoSize = true;
            this.InvoiceBeginNo.Checked = true;
            this.InvoiceBeginNo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.InvoiceBeginNo.Enabled = false;
            this.InvoiceBeginNo.Location = new System.Drawing.Point(25, 195);
            this.InvoiceBeginNo.Name = "InvoiceBeginNo";
            this.InvoiceBeginNo.Size = new System.Drawing.Size(72, 16);
            this.InvoiceBeginNo.TabIndex = 3;
            this.InvoiceBeginNo.Text = "發票起號";
            this.InvoiceBeginNo.UseVisualStyleBackColor = true;
            // 
            // IE0402
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1251, 642);
            this.Controls.Add(this.tabControl1);
            this.Name = "IE0402";
            this.Text = "IE0402";
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Data.DataSet dataSet1;
        private System.Windows.Forms.OpenFileDialog JsonopenFileDialog;
        private System.Windows.Forms.SaveFileDialog ExcelsaveFileDialog;
        private System.Windows.Forms.SaveFileDialog JsonsaveFileDialog;
        private System.Windows.Forms.OpenFileDialog openExcelFileDialog;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridView dataGridView4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn VInvoiceBeginNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn VInvoiceEndNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn VYearMonth;
        private System.Windows.Forms.DataGridViewTextBoxColumn VBranchBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn VInvoiceCounts;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox InvoiceEndNo;
        private System.Windows.Forms.CheckBox HeadBan;
        private System.Windows.Forms.CheckBox BranchBan;
        private System.Windows.Forms.CheckBox InvoiceType;
        private System.Windows.Forms.CheckBox YearMonth;
        private System.Windows.Forms.CheckBox InvoiceTrack;
        private System.Windows.Forms.CheckBox InvoiceBeginNo;
    }
}