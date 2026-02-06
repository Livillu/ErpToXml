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
    public partial class IA0102 : Form
    {
        public IA0102()
        {
            InitializeComponent();
        }
        string MigName = "A0102";
        private void AtoB()
        {
            List<int> li = new List<int>();
            for (int j = dataGridView3.SelectedRows.Count - 1; j >= 0; j--)
            {
                bool norows = true;
                foreach (DataGridViewRow dgr4 in dataGridView4.Rows)
                {
                    if (dataGridView3.SelectedRows[j].Cells[0].Value.ToString().Trim() == dgr4.Cells[0].Value.ToString().Trim())
                    {
                        norows = false;
                        break;
                    }
                }
                if (norows)
                {
                    int tmp2 = dataGridView3.SelectedRows[j].Index;
                    li.Add(dataGridView3.SelectedRows[j].Index);
                    dataSet1.Tables[1].ImportRow(dataSet1.Tables[0].Rows[tmp2]);
                    // dataGridView4.Rows.Add(dataGridView3.SelectedRows[j].Cells[0].Value.ToString().Trim(), dataGridView3.SelectedRows[j].Cells[1].Value.ToString().Trim());
                }
            }

            if (li.Count > 0)
            {
                for (int i = li.Count - 1; i >= 0; i--)
                {
                    int tmp = li[i];
                    dataSet1.Tables[0].Rows.RemoveAt(tmp);
                }
            }
            label16.Text = dataGridView4.Rows.Count.ToString();
        }

        private void BtoA()
        {
            List<int> li = new List<int>();
            for (int j = 0; j < dataGridView4.SelectedRows.Count; j++)
            {
                int tmp2 = dataGridView4.SelectedRows[j].Index;
                li.Add(dataGridView4.SelectedRows[j].Index);
                dataSet1.Tables[0].ImportRow(dataSet1.Tables[1].Rows[tmp2]);
            }
            if (li.Count > 0)
            {
                for (int i = 0; i < li.Count; i++)
                {
                    int tmp = li[i];
                    dataGridView4.Rows.RemoveAt(tmp);
                }
            }
            label16.Text = dataGridView4.Rows.Count.ToString();
        }

        private void allBtoA()
        {
            for (int j = 0; j < dataSet1.Tables[1].Rows.Count; j++)
            {
                dataSet1.Tables[0].ImportRow(dataSet1.Tables[1].Rows[j]);
            }
            dataSet1.Tables[1].Rows.Clear();
            label16.Text = dataSet1.Tables[0].Rows.Count.ToString();
        }

        private void allAtoB()
        {
            for (int j = 0; j < dataSet1.Tables[0].Rows.Count; j++)
            {
                dataSet1.Tables[1].ImportRow(dataSet1.Tables[0].Rows[j]);
            }
            dataSet1.Tables[0].Rows.Clear();
            label16.Text = dataSet1.Tables[1].Rows.Count.ToString();

        }
        
        private void button5_Click(object sender, EventArgs e)
        {
            dataSet1 = new DataSet();
            DataTable dt1 = new DataTable("T1");
            DataTable dt11 = new DataTable("T11");
            DataTable dt2 = new DataTable();
            dt1 = ErpData.A0101_Master(dateTimePicker1.Value.ToString("yyyyMM"));
            dataSet1.Tables.Add(dt1);
            dt2 = dt1.Clone();
            dt2.TableName = "T2";
            dataSet1.Tables.Add(dt2);
            dataGridView3.DataSource = dataSet1.Tables[0];
            dataGridView4.DataSource = dataSet1.Tables[1];
        }


        private void label4_Click(object sender, EventArgs e)
        {
            AtoB();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            allAtoB();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            BtoA();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            allBtoA();
        }


        private void button6_Click(object sender, EventArgs e)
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
                        DataTable dt = ErpData.A0102(sqlwhere);

                        dts = XmlMigOperation.XmlMigOperation.CheckMustFields(dt, MigName);
                        if (dts != null)
                        {
                            msg = XmlMigOperation.XmlMigOperation.CheckDbFields(dts, MigName);
                            if (msg.errorCount == 0)
                            {
                                string tmpmsg = XmlMigOperation.XmlMigOperation.DataTableToJson(dts, MigName);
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
            //}
            //catch { }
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

        private void button7_Click(object sender, EventArgs e)
        {
            List<CheckBox> cbs = new List<CheckBox>();
            ChkBoxList(groupBox1, cbs);
            if (cbs.Count > 0) XmlMigOperation.XmlMigOperation.SetSample(cbs, MigName);

        }

        private void button8_Click(object sender, EventArgs e)
        {
            ExcelsaveFileDialog.ShowDialog();
            if (ExcelsaveFileDialog.FileName != "")
            {
                XmlMigOperation.XmlMigOperation.CreateExcelSample(ExcelsaveFileDialog.FileName, "A0101");
            }
        }

        private void IA0102_Load(object sender, EventArgs e)
        {
            GetList();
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
                    Control[] listcname = groupBox1.Controls.Find(cname, true);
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
 
    }
}
