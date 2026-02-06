using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ErpToXml
{
    public partial class ID0401 : Form
    {
        public ID0401()
        {
            InitializeComponent();
        }

        const string SortInvoiceNumber = "AllowanceNumber";
        const string MigName = "B0101";
        private void button5_Click(object sender, EventArgs e)
        {
            dataSet1 = new DataSet();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            dt1 = ErpData.B0101_Master(dateTimePicker1.Value.ToString("yyyyMM"));
            if (dt1 != null && dt1.Rows.Count > 0)
            {
                dataSet1.Tables.Add(winformlib.DatatableSort(dt1, SortInvoiceNumber));

                dt2 = dt1.Clone();
                dataSet1.Tables.Add(dt2);
                dataGridView3.DataSource = dataSet1.Tables[0];
                dataGridView4.DataSource = dataSet1.Tables[1];
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            label16.Text = (winformlib.AtoB(dataGridView3, dataGridView4, SortInvoiceNumber)).ToString();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            label16.Text = (winformlib.allAtoB(dataGridView3, dataGridView4, SortInvoiceNumber)).ToString();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            label16.Text = (winformlib.AtoB(dataGridView4, dataGridView3, SortInvoiceNumber)).ToString();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            label16.Text = (winformlib.allAtoB(dataGridView4, dataGridView3, SortInvoiceNumber)).ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sqlwhere = "";
            ErpToXml.msgIfo msg = new msgIfo();
            //發票清單
            DataTable ordt = (DataTable)dataGridView4.DataSource;
            try
            {
                if (ordt != null && ordt.Rows.Count > 0)
                {
                    foreach (DataRow dr in ordt.Rows) sqlwhere += "'" + dr[SortInvoiceNumber].ToString().Trim() + "',";
                    if (sqlwhere != "")
                    {
                        sqlwhere = sqlwhere.Remove(sqlwhere.LastIndexOf(","), 1);
                        //實際處理發票
                        DataTable dt = ErpData.B0101(sqlwhere,"1");
                        //檢查必要欄位資料表正規化
                        //檢查資料內容
                        if (dt != null)
                        {
                            dt = XmlMigOperation.XmlMigOperation.CheckMustFields(dt, MigName);

                            msg = XmlMigOperation.XmlMigOperation.CheckDbFields(dt, MigName);
                            if (msg.errorCount == 0)
                            {
                                //TABLE轉換JSON
                                string tmpmsg = XmlMigOperation.XmlMigOperation.DataTableToJson(dt, "D0401");
                                //if (tmpmsg != "")
                                //{
                                //    JsonsaveFileDialog.ShowDialog();
                                //    if (JsonsaveFileDialog.FileName != "")
                                //    {
                                //        System.IO.File.WriteAllText(JsonsaveFileDialog.FileName, tmpmsg, Encoding.UTF8);
                                //    }
                                //}
                            }
                        }
                    }
                }
            }
            catch { }
                        if (msg.errorCount > 0) MessageBox.Show(msg.messageBody());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (JsonopenFileDialog.ShowDialog() == DialogResult.OK)
            {
                string json = System.IO.File.ReadAllText(JsonopenFileDialog.FileName);
                XmlMigOperation.XmlMigOperation.JsonToXml(json, "D0401");
            }
        }
    }
}
