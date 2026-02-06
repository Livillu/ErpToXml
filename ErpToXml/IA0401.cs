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
    public partial class IA0401 : Form
    {
        public IA0401()
        {
            InitializeComponent();
        }
        const string SortInvoiceNumber = "InvoiceNumber";
        const string MigName = "A0401";

        private void button5_Click(object sender, EventArgs e)
        {
            dataSet1 = new DataSet();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            dt1 = ErpData.A0101_Master(dateTimePicker1.Value.ToString("yyyyMM"));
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

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int cell = e.ColumnIndex;
            if (cell == 0)
            {
                string InvoiceNumber = dataSet1.Tables[0].Rows[e.RowIndex][cell].ToString();
                DataTable dt = ErpData.A0101_Taital(InvoiceNumber);
                dataGridView1.DataSource = dt;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sqlwhere = "";
            ErpToXml.msgIfo msg = new msgIfo();
            DataTable dts = new DataTable();
            try
            {
                if (dataSet1.Tables[1] != null && dataSet1.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in dataSet1.Tables[1].Rows) sqlwhere += "'" + dr[SortInvoiceNumber].ToString().Trim() + "',";
                    if (sqlwhere != "")
                    {
                        sqlwhere = sqlwhere.Remove(sqlwhere.LastIndexOf(","), 1);
                        DataTable dt = ErpData.A0101(sqlwhere);

                        dts = XmlMigOperation.XmlMigOperation.CheckMustFields(dt, MigName);
                        if (dts != null)
                        {
                            msg = XmlMigOperation.XmlMigOperation.CheckDbFields(dts, MigName);
                            if (msg.errorCount == 0)
                            {
                                string tmpmsg = XmlMigOperation.XmlMigOperation.DataTableToJson(dts, "A0401");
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
                XmlMigOperation.XmlMigOperation.JsonToXml(json, "A0401");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ExcelsaveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ErpToXml.msgIfo msg = new msgIfo();

                if (dataSet1 != null && dataSet1.Tables.Count > 1 && dataSet1.Tables[1].Rows.Count > 0)
                {
                    if (ExcelsaveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string sqlwhere = "";
                        DataTable dts = new DataTable();
                        foreach (DataRow dr in dataSet1.Tables[1].Rows) sqlwhere += "'" + dr["InvoiceNumber"].ToString().Trim() + "',";
                        if (sqlwhere != "")
                        {
                            sqlwhere = sqlwhere.Remove(sqlwhere.LastIndexOf(","), 1);
                            DataTable dt = ErpData.A0101(sqlwhere);
                            string x = XmlMigOperation.XmlMigOperation.CreateExcelSample(ExcelsaveFileDialog.FileName, MigName);
                            if (x != "") msg.msg.Add(x);
                            else
                            {
                                x = XmlMigOperation.XmlMigOperation.DataTableToExcel(dt, ExcelsaveFileDialog.FileName, MigName);
                                if (x != "") msg.msg.Add(x);
                            }
                        }
                    }
                }
                else msg.msg.Add("無選擇資料 !!!!");
                if (msg.msg.Count > 0) MessageBox.Show(msg.messageBody());             
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (openExcelFileDialog.ShowDialog() == DialogResult.OK)
            {
                ErpToXml.msgIfo msginfo = new msgIfo();
                msginfo = XmlMigOperation.XmlMigOperation.ExcelToDatatable(openExcelFileDialog.FileName, MigName);

                if (msginfo.msg.Count > 0)
                {
                    XmlMigOperation.XmlMigOperation.WriteErrorLog(msginfo.messageBody());
                    ErpToXml.SendMail.Mail_threading(msginfo.htmlBody());
                    ErpToXml.FmsgShow fs = new ErpToXml.FmsgShow();
                    fs.ShowMsg(msginfo);
                }
                else MessageBox.Show("發票成功匯入:" + msginfo.allCount + "筆數........");
            }
        }

        private void ChkBoxList(Control cls, List<CheckBox> cbs)
        {
            foreach (Control cl in cls.Controls)
            {
                ChkBoxList(cl, cbs);
                if (cl.GetType().ToString() == "System.Windows.Forms.CheckBox")
                {
                    CheckBox tmpcl = (CheckBox)cl;
                    cbs.Add(tmpcl);
                }
            }
        }
        private void GetList()
        {
            System.Data.SQLite.SQLiteConnection scn = new System.Data.SQLite.SQLiteConnection("Data source=companyconfig.db");
            System.Data.SQLite.SQLiteCommand scmd = new System.Data.SQLite.SQLiteCommand("select * from mig301 where mi_id='" + MigName + "'", scn);
            scmd.Connection.Open();
            System.Data.SQLite.SQLiteDataReader adr = scmd.ExecuteReader();

            if (adr.HasRows)
            {
                while (adr.Read())
                {
                    string cname = adr["mi_name"].ToString().Trim();
                    bool mi_check = Convert.ToBoolean(adr["mi_check"]);
                    Control[] listcname = tabPage1.Controls.Find(cname, true);
                    foreach (Control cl in listcname)
                    {
                        if (cl.GetType().ToString() == "System.Windows.Forms.CheckBox")
                        {
                            CheckBox cb = (CheckBox)cl;
                            if (cb.Enabled) cb.Checked = mi_check;
                            break;
                        }
                    }
                }
            }
            scmd.Connection.Clone();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            List<CheckBox> cbs = new List<CheckBox>();
            ChkBoxList(tabPage1, cbs);
            if (cbs.Count > 0) XmlMigOperation.XmlMigOperation.SetSample(cbs, MigName);

        }

        private void IA0401_Load(object sender, EventArgs e)
        {
            GetList();
        }
    }
}
