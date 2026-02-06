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
    public partial class IC0401 : Form
    {
        public IC0401()
        {
            InitializeComponent();
        }
        string MigName = "C0401";
       
        private void button5_Click(object sender, EventArgs e)
        {
            dataSet1 = new DataSet();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            //從ERP取得發票資料
            dt1 = ErpData.A0101_Master(dateTimePicker1.Value.ToString("yyyyMM"));
            if (dt1 != null && dt1.Rows.Count > 0)
            {
                //依照發票編號重新排序
                dataSet1.Tables.Add(winformlib.DatatableSort(dt1, "InvoiceNumber"));
                //複製發票資料表空資料架構做為要處理的資料
                dt2 = dt1.Clone();
                dataSet1.Tables.Add(dt2);
                dataGridView3.DataSource = dataSet1.Tables[0];
                dataGridView4.DataSource = dataSet1.Tables[1];
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            label16.Text = (winformlib.AtoB(dataGridView3, dataGridView4)).ToString();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            label16.Text = (winformlib.allAtoB(dataGridView3, dataGridView4)).ToString();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            label16.Text = (winformlib.AtoB(dataGridView4, dataGridView3)).ToString();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            label16.Text = (winformlib.allAtoB(dataGridView4, dataGridView3)).ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sqlwhere = "";
            //發票ToXml格式
            ErpToXml.msgIfo msg = new msgIfo();
            //發票清單
            DataTable ordt = (DataTable)dataGridView4.DataSource;
            try {

                if (ordt != null && ordt.Rows.Count > 0)
                {
                    foreach (DataRow dr in ordt.Rows) sqlwhere += "'" + dr["InvoiceNumber"].ToString().Trim() + "',";
                    if (sqlwhere != "")
                    {
                        sqlwhere = sqlwhere.Remove(sqlwhere.LastIndexOf(","), 1);
                        //實際處理發票
                        DataTable dt = ErpData.C0401Tmp(sqlwhere);                      
                        if (dt != null)
                        {
                            //檢查必要欄位資料表正規化
                            dt = XmlMigOperation.XmlMigOperation.CheckMustFields(dt, MigName);
                            //檢查資料內容
                            msg = XmlMigOperation.XmlMigOperation.CheckDbFields(dt, MigName);
                            if (msg.errorCount == 0)
                            {
                                //TABLE轉換JSON
                                string tmpmsg = XmlMigOperation.XmlMigOperation.DataTableToJson(dt, MigName);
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
                XmlMigOperation.XmlMigOperation.JsonToXml(json, MigName);
            }
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int cell = e.ColumnIndex;
            if (cell == 0)
            {
                try
                {
                    string InvoiceNumber = dataSet1.Tables[0].Rows[e.RowIndex][cell].ToString();
                    DataTable dt = ErpData.A0101_Taital(InvoiceNumber);
                    dataGridView1.DataSource = dt;
                }
                catch { }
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
            System.Data.SQLite.SQLiteCommand scmd = new System.Data.SQLite.SQLiteCommand("select * from mig301 where mi_id='"+MigName+"'", scn);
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

        private void button8_Click(object sender, EventArgs e)
        {
            ExcelsaveFileDialog.ShowDialog();
            if (ExcelsaveFileDialog.FileName != "")
            {
                XmlMigOperation.XmlMigOperation.CreateExcelSample(ExcelsaveFileDialog.FileName, MigName);
            }
        }

        private void IC0401_Load(object sender, EventArgs e)
        {
            GetList();
        }

        private void RandomNumber_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ExcelsaveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string sqlwhere = "";
                ErpToXml.msgIfo msg = new msgIfo();
                DataTable dts = new DataTable();
                //try
                //{
                if (dataSet1.Tables[1] != null && dataSet1.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in dataSet1.Tables[1].Rows) sqlwhere += "'" + dr["InvoiceNumber"].ToString().Trim() + "',";
                    if (sqlwhere != "")
                    {
                        sqlwhere = sqlwhere.Remove(sqlwhere.LastIndexOf(","), 1);
                        DataTable dt = ErpData.A0101(sqlwhere);
                        XmlMigOperation.XmlMigOperation.CreateExcelSample(ExcelsaveFileDialog.FileName, MigName);
                        XmlMigOperation.XmlMigOperation.DataTableToExcel(dt, ExcelsaveFileDialog.FileName, MigName);
                    }

                }
                //}
                //catch { }
                if (msg.errorCount > 0) MessageBox.Show(msg.messageBody());
            }
        } 
    }
}
