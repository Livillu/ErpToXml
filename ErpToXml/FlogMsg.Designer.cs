namespace ErpToXml
{
    partial class FlogMsg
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
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.laallcount = new System.Windows.Forms.Label();
            this.laokcount = new System.Windows.Forms.Label();
            this.laerrorcount = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 15;
            this.listBox1.Location = new System.Drawing.Point(13, 73);
            this.listBox1.Margin = new System.Windows.Forms.Padding(4);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(814, 454);
            this.listBox1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "檢測筆數：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(210, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "成功筆數：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(460, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "異常筆數：";
            // 
            // laallcount
            // 
            this.laallcount.AutoSize = true;
            this.laallcount.Location = new System.Drawing.Point(87, 9);
            this.laallcount.Name = "laallcount";
            this.laallcount.Size = new System.Drawing.Size(14, 15);
            this.laallcount.TabIndex = 4;
            this.laallcount.Text = "0";
            // 
            // laokcount
            // 
            this.laokcount.AutoSize = true;
            this.laokcount.Location = new System.Drawing.Point(288, 9);
            this.laokcount.Name = "laokcount";
            this.laokcount.Size = new System.Drawing.Size(14, 15);
            this.laokcount.TabIndex = 5;
            this.laokcount.Text = "0";
            // 
            // laerrorcount
            // 
            this.laerrorcount.AutoSize = true;
            this.laerrorcount.ForeColor = System.Drawing.Color.Red;
            this.laerrorcount.Location = new System.Drawing.Point(537, 9);
            this.laerrorcount.Name = "laerrorcount";
            this.laerrorcount.Size = new System.Drawing.Size(14, 15);
            this.laerrorcount.TabIndex = 6;
            this.laerrorcount.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(12, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(311, 19);
            this.label4.TabIndex = 7;
            this.label4.Text = "請將異常發票修正後重新匯入!!!!!!";
            // 
            // FlogMsg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(858, 591);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.laerrorcount);
            this.Controls.Add(this.laokcount);
            this.Controls.Add(this.laallcount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox1);
            this.Font = new System.Drawing.Font("新細明體", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FlogMsg";
            this.Text = "電子發票檢測報告";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label laallcount;
        public System.Windows.Forms.Label laokcount;
        public System.Windows.Forms.Label laerrorcount;
        public System.Windows.Forms.Label label4;


    }
}