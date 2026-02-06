namespace ErpToXml
{
    partial class IA0201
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataSet1 = new System.Data.DataSet();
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
            this.VInvoiceNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VB_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Vqutys = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VSalesAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VTaxAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VInvoiceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button5 = new System.Windows.Forms.Button();
            this.JsonopenFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.ExcelsaveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.JsonsaveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.openExcelFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.CancelInvoiceNumber = new System.Windows.Forms.CheckBox();
            this.BuyerId = new System.Windows.Forms.CheckBox();
            this.InvoiceDate = new System.Windows.Forms.CheckBox();
            this.ReturnTaxDocumentNumber = new System.Windows.Forms.CheckBox();
            this.Remark = new System.Windows.Forms.CheckBox();
            this.SellerId = new System.Windows.Forms.CheckBox();
            this.CancelReason = new System.Windows.Forms.CheckBox();
            this.CancelDate = new System.Windows.Forms.CheckBox();
            this.CancelTime = new System.Windows.Forms.CheckBox();
            this.button8 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1210, 488);
            this.tabControl1.TabIndex = 2;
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
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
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
            this.dataGridViewTextBoxColumn1.DataPropertyName = "InvoiceNumber";
            this.dataGridViewTextBoxColumn1.HeaderText = "發票號碼";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "B_name";
            this.dataGridViewTextBoxColumn2.HeaderText = "客戶名稱";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "qutys";
            this.dataGridViewTextBoxColumn3.HeaderText = "總數量";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "SalesAmount";
            this.dataGridViewTextBoxColumn4.HeaderText = "銷售額合計";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "TaxAmount";
            this.dataGridViewTextBoxColumn5.HeaderText = "營業稅額";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "VInvoiceDate";
            this.dataGridViewTextBoxColumn6.HeaderText = "InvoiceDate";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Visible = false;
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "NewDataSet";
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
            this.VInvoiceNumber,
            this.VB_name,
            this.Vqutys,
            this.VSalesAmount,
            this.VTaxAmount,
            this.VInvoiceDate});
            this.dataGridView3.DataSource = this.dataSet1;
            this.dataGridView3.Location = new System.Drawing.Point(15, 87);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.ReadOnly = true;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(545, 325);
            this.dataGridView3.TabIndex = 2;
            // 
            // VInvoiceNumber
            // 
            this.VInvoiceNumber.DataPropertyName = "InvoiceNumber";
            this.VInvoiceNumber.HeaderText = "發票號碼";
            this.VInvoiceNumber.Name = "VInvoiceNumber";
            this.VInvoiceNumber.ReadOnly = true;
            // 
            // VB_name
            // 
            this.VB_name.DataPropertyName = "B_name";
            this.VB_name.HeaderText = "客戶名稱";
            this.VB_name.Name = "VB_name";
            this.VB_name.ReadOnly = true;
            // 
            // Vqutys
            // 
            this.Vqutys.DataPropertyName = "qutys";
            this.Vqutys.HeaderText = "總數量";
            this.Vqutys.Name = "Vqutys";
            this.Vqutys.ReadOnly = true;
            // 
            // VSalesAmount
            // 
            this.VSalesAmount.DataPropertyName = "SalesAmount";
            this.VSalesAmount.HeaderText = "銷售額合計";
            this.VSalesAmount.Name = "VSalesAmount";
            this.VSalesAmount.ReadOnly = true;
            // 
            // VTaxAmount
            // 
            this.VTaxAmount.DataPropertyName = "TaxAmount";
            this.VTaxAmount.HeaderText = "營業稅額";
            this.VTaxAmount.Name = "VTaxAmount";
            this.VTaxAmount.ReadOnly = true;
            // 
            // VInvoiceDate
            // 
            this.VInvoiceDate.DataPropertyName = "VInvoiceDate";
            this.VInvoiceDate.HeaderText = "InvoiceDate";
            this.VInvoiceDate.Name = "VInvoiceDate";
            this.VInvoiceDate.ReadOnly = true;
            this.VInvoiceDate.Visible = false;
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
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.button8);
            this.tabPage1.Controls.Add(this.button7);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1202, 462);
            this.tabPage1.TabIndex = 4;
            this.tabPage1.Text = "範本設定";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.CancelInvoiceNumber);
            this.panel1.Controls.Add(this.BuyerId);
            this.panel1.Controls.Add(this.InvoiceDate);
            this.panel1.Controls.Add(this.ReturnTaxDocumentNumber);
            this.panel1.Controls.Add(this.Remark);
            this.panel1.Controls.Add(this.SellerId);
            this.panel1.Controls.Add(this.CancelReason);
            this.panel1.Controls.Add(this.CancelDate);
            this.panel1.Controls.Add(this.CancelTime);
            this.panel1.Location = new System.Drawing.Point(40, 17);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 354);
            this.panel1.TabIndex = 21;
            // 
            // CancelInvoiceNumber
            // 
            this.CancelInvoiceNumber.AutoSize = true;
            this.CancelInvoiceNumber.Checked = true;
            this.CancelInvoiceNumber.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CancelInvoiceNumber.Enabled = false;
            this.CancelInvoiceNumber.Location = new System.Drawing.Point(40, 22);
            this.CancelInvoiceNumber.Name = "CancelInvoiceNumber";
            this.CancelInvoiceNumber.Size = new System.Drawing.Size(96, 16);
            this.CancelInvoiceNumber.TabIndex = 8;
            this.CancelInvoiceNumber.Text = "作廢發票號碼";
            this.CancelInvoiceNumber.UseVisualStyleBackColor = true;
            // 
            // BuyerId
            // 
            this.BuyerId.AutoSize = true;
            this.BuyerId.Checked = true;
            this.BuyerId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.BuyerId.Enabled = false;
            this.BuyerId.Location = new System.Drawing.Point(40, 87);
            this.BuyerId.Name = "BuyerId";
            this.BuyerId.Size = new System.Drawing.Size(96, 16);
            this.BuyerId.TabIndex = 6;
            this.BuyerId.Text = "買方統一編號";
            this.BuyerId.UseVisualStyleBackColor = true;
            // 
            // InvoiceDate
            // 
            this.InvoiceDate.AutoSize = true;
            this.InvoiceDate.Checked = true;
            this.InvoiceDate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.InvoiceDate.Enabled = false;
            this.InvoiceDate.Location = new System.Drawing.Point(40, 56);
            this.InvoiceDate.Name = "InvoiceDate";
            this.InvoiceDate.Size = new System.Drawing.Size(96, 16);
            this.InvoiceDate.TabIndex = 7;
            this.InvoiceDate.Text = "發票開立日期";
            this.InvoiceDate.UseVisualStyleBackColor = true;
            // 
            // ReturnTaxDocumentNumber
            // 
            this.ReturnTaxDocumentNumber.AutoSize = true;
            this.ReturnTaxDocumentNumber.Location = new System.Drawing.Point(40, 246);
            this.ReturnTaxDocumentNumber.Name = "ReturnTaxDocumentNumber";
            this.ReturnTaxDocumentNumber.Size = new System.Drawing.Size(120, 16);
            this.ReturnTaxDocumentNumber.TabIndex = 0;
            this.ReturnTaxDocumentNumber.Text = "專案作廢核准文號";
            this.ReturnTaxDocumentNumber.UseVisualStyleBackColor = true;
            // 
            // Remark
            // 
            this.Remark.AutoSize = true;
            this.Remark.Location = new System.Drawing.Point(40, 284);
            this.Remark.Name = "Remark";
            this.Remark.Size = new System.Drawing.Size(48, 16);
            this.Remark.TabIndex = 1;
            this.Remark.Text = "備註";
            this.Remark.UseVisualStyleBackColor = true;
            // 
            // SellerId
            // 
            this.SellerId.AutoSize = true;
            this.SellerId.Checked = true;
            this.SellerId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.SellerId.Enabled = false;
            this.SellerId.Location = new System.Drawing.Point(40, 118);
            this.SellerId.Name = "SellerId";
            this.SellerId.Size = new System.Drawing.Size(96, 16);
            this.SellerId.TabIndex = 5;
            this.SellerId.Text = "賣方統一編號";
            this.SellerId.UseVisualStyleBackColor = true;
            // 
            // CancelReason
            // 
            this.CancelReason.AutoSize = true;
            this.CancelReason.Checked = true;
            this.CancelReason.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CancelReason.Enabled = false;
            this.CancelReason.Location = new System.Drawing.Point(40, 217);
            this.CancelReason.Name = "CancelReason";
            this.CancelReason.Size = new System.Drawing.Size(72, 16);
            this.CancelReason.TabIndex = 2;
            this.CancelReason.Text = "作廢原因";
            this.CancelReason.UseVisualStyleBackColor = true;
            // 
            // CancelDate
            // 
            this.CancelDate.AutoSize = true;
            this.CancelDate.Checked = true;
            this.CancelDate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CancelDate.Enabled = false;
            this.CancelDate.Location = new System.Drawing.Point(40, 151);
            this.CancelDate.Name = "CancelDate";
            this.CancelDate.Size = new System.Drawing.Size(96, 16);
            this.CancelDate.TabIndex = 4;
            this.CancelDate.Text = "發票作廢日期";
            this.CancelDate.UseVisualStyleBackColor = true;
            // 
            // CancelTime
            // 
            this.CancelTime.AutoSize = true;
            this.CancelTime.Checked = true;
            this.CancelTime.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CancelTime.Enabled = false;
            this.CancelTime.Location = new System.Drawing.Point(40, 183);
            this.CancelTime.Name = "CancelTime";
            this.CancelTime.Size = new System.Drawing.Size(96, 16);
            this.CancelTime.TabIndex = 3;
            this.CancelTime.Text = "發票作廢時間";
            this.CancelTime.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(290, 107);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(131, 63);
            this.button8.TabIndex = 23;
            this.button8.Text = "下載EXCEL範本";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(290, 17);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(131, 63);
            this.button7.TabIndex = 22;
            this.button7.Text = "範本設定存檔";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // IA0201
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1251, 629);
            this.Controls.Add(this.tabControl1);
            this.Name = "IA0201";
            this.Text = "IA0201";
            this.Load += new System.EventHandler(this.IA0201_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dataGridView4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn VInvoiceNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn VB_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Vqutys;
        private System.Windows.Forms.DataGridViewTextBoxColumn VSalesAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn VTaxAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn VInvoiceDate;
        private System.Windows.Forms.Button button5;
        private System.Data.DataSet dataSet1;
        private System.Windows.Forms.OpenFileDialog JsonopenFileDialog;
        private System.Windows.Forms.SaveFileDialog ExcelsaveFileDialog;
        private System.Windows.Forms.SaveFileDialog JsonsaveFileDialog;
        private System.Windows.Forms.OpenFileDialog openExcelFileDialog;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox CancelInvoiceNumber;
        private System.Windows.Forms.CheckBox BuyerId;
        private System.Windows.Forms.CheckBox InvoiceDate;
        private System.Windows.Forms.CheckBox ReturnTaxDocumentNumber;
        private System.Windows.Forms.CheckBox Remark;
        private System.Windows.Forms.CheckBox SellerId;
        private System.Windows.Forms.CheckBox CancelReason;
        private System.Windows.Forms.CheckBox CancelDate;
        private System.Windows.Forms.CheckBox CancelTime;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button7;
    }
}