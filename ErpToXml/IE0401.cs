using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ErpToXml
{
    public partial class IE0401 : Form
    {
        public IE0401()
        {
            InitializeComponent();
        }
        const string SortInvoiceNumber = "InvoiceBeginNo";
        string MigName = "E0401";
        private void button8_Click(object sender, EventArgs e)
        {
            ExcelsaveFileDialog.ShowDialog();
            if (ExcelsaveFileDialog.FileName != "")
            {
                XmlMigOperation.XmlMigOperation.CreateExcelSample(ExcelsaveFileDialog.FileName, MigName);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM User_E401MAIN WHERE YearMonth='" + tYearMonth.Text + "' AND InvoiceTrack='" + tInvoiceTrack.Text + "' AND InvoiceBeginNo='" + tInvoiceBeginNo.Text + "'";

            SqlConnection con = new SqlConnection(datatools.con1);
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Connection.Open();
            int tmp = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT COUNT(*) FROM User_E401MAIN WHERE YearMonth='" + tYearMonth.Text + "' AND InvoiceTrack='" + tInvoiceTrack.Text + "' AND InvoiceBeginNo='" + tInvoiceBeginNo.Text + "'";
            SqlConnection con = new SqlConnection(datatools.con1);
            SqlCommand cmd = new SqlCommand(sql,con);
            cmd.Connection.Open();
            int tmp=Convert.ToInt32(cmd.ExecuteScalar());
            string[] branch = cBranchBan.Text.Split('-');
            //新增發票主檔
            if (tmp < 1)
            {
                try
                {
                    if (cmd.Connection.State == ConnectionState.Closed) cmd.Connection.Open();
                    sql = "INSERT INTO User_E401MAIN(HeadBan,BranchBan,InvoiceType,YearMonth,InvoiceTrack,InvoiceBeginNo,InvoiceEndNo) VALUES('";
                    sql += tHeadBan.Text + "','";
                    sql += branch[1] + "','";
                    sql += tInvoiceType.Text + "','";
                    sql += tYearMonth.Text + "','";
                    sql += tInvoiceTrack.Text + "','";
                    sql += tInvoiceBeginNo.Text + "','";
                    sql += tInvoiceEndNo.Text + "');";
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();

                    sql = "SELECT HB_id FROM User_E401MAIN WHERE YearMonth='" + tYearMonth.Text + "' AND InvoiceTrack='" + tInvoiceTrack.Text + "' AND InvoiceBeginNo='" + tInvoiceBeginNo.Text + "'";
                    cmd.CommandText = sql;
                    tmp = Convert.ToInt32(cmd.ExecuteScalar());
                
                    //新增發票明細檔
                    sql = "INSERT INTO User_E401DETAILS(HB_id,InvoiceBeginNo,InvoiceEndNo,InvoiceBooklet,BranchTrackItem) VALUES(";
                    sql += tmp.ToString() + ",'";
                    sql += sInvoiceBeginNo.Text + "','";
                    sql += eInvoiceEndNo.Text + "','";
                    sql += tInvoiceBooklet.Text + "','";
                    sql += branch[1]+"')";
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();                                   
                    cmd.Connection.Close();
                    MessageBox.Show("匯入完成.....");
                }
                catch (Exception emsg) { MessageBox.Show(emsg.Message); }
            }
            //更新發票明細檔
            else
            {
                if (cmd.Connection.State == ConnectionState.Closed) cmd.Connection.Open();
                sql = "SELECT HB_id FROM User_E401MAIN WHERE YearMonth='" + tYearMonth.Text + "' AND InvoiceTrack='" + tInvoiceTrack.Text + "' AND InvoiceBeginNo='" + tInvoiceBeginNo.Text + "'";
                cmd.CommandText = sql;
                tmp = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Connection.Close();

                sql = "SELECT InvoiceBeginNo,InvoiceEndNo FROM User_E401DETAILS WHERE HB_id=" + tmp.ToString();
                if (cmd.Connection.State == ConnectionState.Closed) cmd.Connection.Open();
                cmd.CommandText = sql;
                SqlDataReader sr = cmd.ExecuteReader();
                bool isok = true;
                if (sr.HasRows)
                {
                    while (sr.Read())
                    {
                        int BeginNo = Convert.ToInt32(sInvoiceBeginNo.Text);
                        int EndNo = Convert.ToInt32(eInvoiceEndNo.Text);
                        if ((BeginNo >= Convert.ToInt32(sr["InvoiceBeginNo"]) && BeginNo <= Convert.ToInt32(sr["InvoiceEndNo"])) || (EndNo >= Convert.ToInt32(sr["InvoiceBeginNo"]) && EndNo <= Convert.ToInt32(sr["InvoiceEndNo"])))
                        {
                            isok = false;
                            MessageBox.Show(BeginNo.ToString() + "-" + EndNo.ToString() + " 發票號碼重複配置 !!!");
                            break;
                        }
                    }
                }
                sr.Close();
                cmd.Connection.Close();

                if (isok)
                {
                    sql = "INSERT INTO User_E401DETAILS(HB_id,InvoiceBeginNo,InvoiceEndNo,InvoiceBooklet,BranchTrackItem) VALUES(";
                    sql += tmp.ToString() + ",'";
                    sql += sInvoiceBeginNo.Text + "','";
                    sql += eInvoiceEndNo.Text + "','";
                    sql += tInvoiceBooklet.Text + "','";
                    sql += branch[1] + "')";
                    SqlConnection con1 = new SqlConnection(datatools.con1);
                    SqlCommand cmd1 = new SqlCommand(sql, con1);
                    cmd1.Connection.Open();
                    cmd1.ExecuteNonQuery();
                    cmd1.Connection.Close();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dataSet1 = new DataSet();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            dt1 = ErpData.E0401_Master(maskedTextBox1.Text);
            if (dt1 != null && dt1.Rows.Count > 0)
            {
                dataSet1.Tables.Add(winformlib.DatatableSort(dt1, SortInvoiceNumber));

                dt2 = dt1.Clone();
                dataSet1.Tables.Add(dt2);
                dataGridView3.DataSource = dataSet1.Tables[0];
                dataGridView4.DataSource = dataSet1.Tables[1];
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sqlwhere = "";
            ErpToXml.msgIfo msg = new msgIfo();
            DataTable dts = new DataTable();
            //發票清單
            DataTable ordt = (DataTable)dataGridView4.DataSource;
            if (ordt != null && ordt.Rows.Count > 0)
            {
                foreach (DataRow dr in ordt.Rows) sqlwhere += "'" + dr["Invoice_Id"].ToString().Trim() + "',";
                if (sqlwhere != "")
                {
                    sqlwhere = sqlwhere.Remove(sqlwhere.LastIndexOf(","), 1);
                    //實際處理發票
                    DataTable dt = ErpData.E0401Tmp(sqlwhere);
                    //檢查必要欄位資料表正規化
                    dts = XmlMigOperation.XmlMigOperation.CheckMustFields(dt, MigName);
                    if (dts != null)
                    {
                        //檢查資料內容
                        msg = XmlMigOperation.XmlMigOperation.CheckDbFields(dts, MigName);
                        if (msg.errorCount == 0)
                        {
                            //TABLE轉換JSON
                            string tmpmsg = XmlMigOperation.XmlMigOperation.DataTableToJson(dts, MigName);
                            if (tmpmsg != "")
                            {
                                JsonsaveFileDialog.ShowDialog();
                                if (JsonsaveFileDialog.FileName != "")
                                {
                                    System.IO.File.WriteAllText(JsonsaveFileDialog.FileName, tmpmsg, Encoding.UTF8);
                                }
                            }
                        }
                    }

                }

            }
                        if (msg.errorCount > 0) MessageBox.Show(msg.messageBody());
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

       
    }
}
