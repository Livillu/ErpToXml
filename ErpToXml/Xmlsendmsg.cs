using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
using System.IO;
namespace ErpToXml
{
    public partial class Xmlsendmsg : Form
    {
        public partial class sqltol
        {
            //發票傳送狀態
            public static string sql1 = "SELECT UUID,SEQNO,SUBSEQNO,MESSAGE_TYPE,CATEGORY_TYPE,PROCESS_TYPE,FROM_PARTY_ID,TO_PARTY_ID,MESSAGE_DTS,CHARACTER_COUNT,STATUS,IN_OUT_BOUND,FROM_ROUTING_ID,TO_ROUTING_ID,INVOICE_IDENTIFIER FROM dbo.TURNKEY_MESSAGE_LOG";
            //發票明細狀態
            string sql2 = "SELECT SEQNO,SUBSEQNO,UUID,PROCESS_DTS,STATUS,TASK,FILENAME FROM TURNKEY_MESSAGE_LOG_DETAIL WHERE SEQNO=TURNKEY_MESSAGE_LOG.SEQNO AND SUBSEQNO=TURNKEY_MESSAGE_LOG.SUBSEQNO";
            //發票異常訊息
            string sql3 = "SELECT EVENTDTS,PARTY_ID,SEQNO,SUBSEQNO,ERRORCODE,UUID,INFORMATION1,INFORMATION2,INFORMATION3,MESSAGE1,MESSAGE2,MESSAGE3,MESSAGE4,MESSAGE5,MESSAGE6 FROM dbo.TURNKEY_SYSEVENT_LOG WHERE (SEQNO=TURNKEY_MESSAGE_LOG.SEQNO AND SUBSEQNO=TURNKEY_MESSAGE_LOG.SUBSEQNO) OR UUID=TURNKEY_MESSAGE_LOG.UUID";
        
        }
        
        public Xmlsendmsg()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //NpgsqlConnection conn = new NpgsqlConnection("Server=127.0.0.1;Port=5432;User Id=turnkey;Password=livillu;Database=einvTurnkey;");
            //NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM turnkey_user_profile;", conn);
            //cmd.Connection.Open();
            //NpgsqlDataReader nd= cmd.ExecuteReader();
            string sql = "SELECT * FROM TURNKEY_USER_PROFILE;";
            DataTable dt = new DataTable();
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            dataGridView1.DataSource = dt;
        }

        static void T1_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //Console.WriteLine("Timer檔案轉檔完成........");
            List<string[]> slist = GetlocalFields("./JsonFile");
            if (slist.Count > 0 && golbalValue.unlockkey)
            {
                golbalValue.unlockkey = false;
                foreach (string[] tmps in slist)
                {
                    Console.WriteLine(tmps[1] + "檔案自動轉檔中........");
                    string json = System.IO.File.ReadAllText(tmps[1]);
                    string msg = XmlMigOperation.XmlMigOperation.JsonToXml(json, tmps[0]);
                    if (msg == "")
                    {
                        System.IO.File.Delete(tmps[1]);
                        Console.WriteLine(tmps[1] + "檔案轉檔完成........");
                    }
                    else Console.WriteLine(msg);
                }
                golbalValue.unlockkey = true;
            }
            //throw new global::System.NotImplementedException();
        }

        public static List<string[]> GetlocalFields(string localDir)
        {
            const string migname = "A0101,A0102,B0101,B0102,A0201,A0202,B0201,B0202,A0301,A0302,A0401,B0401,A0501,B0501,A0601,C0401,C0501,C0701,D0401,D0501,E0401,E0402,E0501";
            List<string[]> fildslist = new List<string[]>();
            DirectoryInfo di = new DirectoryInfo(localDir);
            if (di.Exists)
            {
                foreach (var file in di.GetFiles("*.json"))
                {
                    if (file.Name.Length > 0 && migname.Contains(file.Name.Substring(0, 5)))
                    {
                        string[] tmp = { file.Name.Substring(0, 5), file.FullName };
                        fildslist.Add(tmp);
                    }
                }
            }
            return fildslist;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(JsonopenFileDialog.ShowDialog()==DialogResult.OK)
            {
                string json = System.IO.File.ReadAllText(JsonopenFileDialog.FileName);
                string msg = XmlMigOperation.XmlMigOperation.JsonToXml(json,comboBox2.Text.Trim());
                if (msg == "")
                {
                    //System.IO.File.Delete(JsonopenFileDialog.FileName);
                    MessageBox.Show(JsonopenFileDialog.FileName + "檔案轉檔完成........");
                }
                else MessageBox.Show(msg);
            }
        }

    }
    class golbalValue
    {
        public static bool unlockkey = true;
    }
}
