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
    public partial class FMIGMain : Form
    {
        public FMIGMain()
        {
            InitializeComponent();
        }
        //共用介面
        private void GetMigForm(string formnowmig)
        {
            MigInfo.config.formnowmig = formnowmig;
            MigInfo.config.migname = formnowmig;
            switch(formnowmig)
            {
                case "A0101":                    
                case "A0102":
                case "A0201":
                case "A0202":
                case "A0301":
                case "A0302":
                case "A0401":
                case "A0501":
                case "A0601":
                case "C0401":
                case "C0501":
                case "C0701":
                    IA0101 ia0101 = new IA0101();
                    ia0101.Text = formnowmig;                    
                    ia0101.ShowDialog();
                    break;
                case "B0101":
                case "B0201":
                case "B0401":
                case "B0501":
                case "D0401":
                case "D0501":
                    IB0101 ib0101 = new IB0101();
                    ib0101.Text = formnowmig;                    
                    ib0101.ShowDialog();
                    break;                
            }
            //共用資料結構
            switch (formnowmig)
            {
                case "A0401":
                    MigInfo.config.migname = "A0101";
                    break;
                case "B0401":
                case "D0401":
                    MigInfo.config.migname = "B0101";
                    break;
                case "A0501":
                case "C0501":
                    MigInfo.config.migname = "A0201";
                    break;
                case "B0501":
                case "D0501":
                    MigInfo.config.migname = "B0201";
                    break;
                case "A0601":
                    MigInfo.config.migname = "A0301";
                    break;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            IA0101 ia0101 = new IA0101();
            ia0101.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            IB0101 ib0101 = new IB0101();
            ib0101.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            IA0201 ia0201 = new IA0201();
            ia0201.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            IB0201 ib0201 = new IB0201();
            ib0201.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            IA0301 ia0301 = new IA0301();
            ia0301.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //GetMigForm("A0102");
            IA0102 ia0102 = new IA0102();
            ia0102.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            IB0102 ib0102 = new IB0102();
            ib0102.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            IA0202 ia0202 = new IA0202();
            ia0202.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            IB0202 ib0202 = new IB0202();
            ib0202.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            IA0302 ia0302 = new IA0302();
            ia0302.ShowDialog();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            IA0401 ia0401 = new IA0401();
            ia0401.ShowDialog();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            IC0401 ic0401 = new IC0401();
            ic0401.ShowDialog();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            IA0501 ia0501 = new IA0501();
            ia0501.ShowDialog();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            IA0601 ia0601 = new IA0601();
            ia0601.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            IC0701 ic0701 = new IC0701();
            ic0701.ShowDialog();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            IB0401 ib0401 = new IB0401();
            ib0401.ShowDialog();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            IB0501 ib0501 = new IB0501();
            ib0501.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            IC0501 ic0501 = new IC0501();
            ic0501.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            ID0401 id0401 = new ID0401();
            id0401.ShowDialog();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ID0501 id0501 = new ID0501();
            id0501.ShowDialog();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            IE0402 ie0402 = new IE0402();
            ie0402.ShowDialog();
        }

        private void button25_Click(object sender, EventArgs e)
        {
            IE0401 ie0401 = new IE0401();
            ie0401.ShowDialog();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            
        }

        private void button26_Click(object sender, EventArgs e)
        {

        }

        private void button24_Click(object sender, EventArgs e)
        {

        }

        private void button27_Click(object sender, EventArgs e)
        {
            //MigInfo.datainfo.CkInvoiceNumber(textBox1.Text,"2017/11/06","22916864",true,"A0101");         
        }

        private void button28_Click(object sender, EventArgs e)
        {
             DateTime dt=new DateTime();
             DateTime.TryParse(dateTimePicker1.Text, out dt);
             string vkey = dt.ToString("yyyyMMdd");
            //公司統編列表
             string sql = "SELECT Ban,COUNT(Ban) BanCount FROM User_EVERDAY_UPLOAD WHERE UploadDate='" + vkey + "' GROUP BY Ban; ";
             System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(datatools.con1);
             System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, con);
             if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
             System.Data.SqlClient.SqlDataReader sr = cmd.ExecuteReader();
             System.Text.StringBuilder head = new StringBuilder(dt.ToShortDateString()+"漏上傳檢核");
             head.AppendLine("");
            if(sr.HasRows)
            {                
                while (sr.Read())
                {
                    int allItems = 0, iserror = 0;
                    System.Text.StringBuilder errorString = new StringBuilder();
                    string Ban = sr["Ban"].ToString();
                    //各公司統計數據
                    sql = "SELECT * FROM User_EVERDAY_UPLOAD WHERE UploadDate='" + vkey + "' AND Ban='" + Ban + "'";
                    System.Data.SqlClient.SqlConnection con2 = new System.Data.SqlClient.SqlConnection(datatools.con1);
                    System.Data.SqlClient.SqlCommand cmd2 = new System.Data.SqlClient.SqlCommand(sql, con2);
                    if (cmd2.Connection.State == System.Data.ConnectionState.Closed) cmd2.Connection.Open();
                    System.Data.SqlClient.SqlDataReader sr2 = cmd2.ExecuteReader();
                    //                    
                    while (sr2.Read())
                    {
                        allItems++;
                        if (sr2["InvoiceState"].ToString() == "N")
                        {
                            iserror++;
                            errorString.AppendLine("["+iserror.ToString()+"]失敗上傳:"+sr2["InvoiceNumber"].ToString());
                            if (!string.IsNullOrEmpty(sr2["ErrorMsg"].ToString())) head.Append("->"+sr2["ErrorMsg"].ToString());
                        }                       
                    }
                    head.AppendLine(Ban + "實際上傳:" + allItems.ToString() + "\t" + "成功上傳:" + (allItems - iserror).ToString() + "\t" + "失敗上傳:" + iserror.ToString());
                    if(!string.IsNullOrEmpty(errorString.ToString())) head.AppendLine(errorString.ToString());
                    sr2.Close();
                    cmd2.Connection.Close();
                }
            }
            else head.AppendLine(dt.ToShortDateString()+"查無上傳資料????");
            MessageBox.Show(head.ToString());
            sr.Close();
            cmd.Connection.Close();
        }

        private void button29_Click(object sender, EventArgs e)
        {
            Xmlsendmsg xm = new Xmlsendmsg();
            xm.ShowDialog();
        }

        private void button30_Click(object sender, EventArgs e)
        {
            string  migfomate="A0101",TOPReocrd="1000";
            TOPReocrd = textBox1.Text.Trim();
            migfomate = comboBox1.Text.Trim();
            DataSet dataSet1 = new DataSet();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 InvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,'08:00:00' as InvoiceTime,");
            sql.AppendLine("ML007 S_Identifier,ML003 S_Name,ML012 S_Address,ML009 S_PersonInCharge,ML005 S_TelephoneNumber,ML006 S_FacsimileNumber,");
            sql.AppendLine("ML010 S_EmailAddress,COPTG.TG004 S_CustomerNumber,'testS_RoleRemark' as S_RoleRemark,CASE ML007 WHEN '' THEN '0000000000' ELSE ML007 END B_Identifier,");
            sql.AppendLine("ML003 B_Name,ML012 B_Address,ML009 B_PersonInCharge,ML005 B_TelephoneNumber,ML006 B_FacsimileNumber,");
            sql.AppendLine("ML010 B_EmailAddress,COPTG.TG004 B_CustomerNumber,'testB_RoleRemark' as B_RoleRemark,COPTG.TG004 as CheckNumber,'4' as BuyerRemark,");
            sql.AppendLine("'testMainRemark' as MainRemark,COPTG.TG031 CustomsClearanceMark,'01' as Category,'testRelateNumber' as RelateNumber,");
            sql.AppendLine("'07' InvoiceType,");
            sql.AppendLine("'*' as GroupMark,'0' as DonateMark,'' as Attachment,COPTH.TH005 Description,convert(decimal(18,2),COPTH.TH008) Quantity,");
            sql.AppendLine("COPTH.TH009 Unit,SUBSTRING(TH003,2,3) SequenceNumber,convert(decimal(18,2),COPTH.TH012) UnitPrice,convert(decimal(18,2),COPTH.TH013) Amount,");
            sql.AppendLine("COPTH.TH006 Remark,");
            sql.AppendLine("'testI_RelateNumber' as I_RelateNumber,CONVERT(bigint,TG045) SalesAmount,'0.05' TaxRate,CONVERT(bigint,TG046) TaxAmount,CONVERT(bigint,(TG045+TG046)) TotalAmount,");
            sql.AppendLine("CASE COPTG.TG017 WHEN '1' THEN '1' WHEN '2' THEN '1' WHEN '3' THEN '2' WHEN '4' THEN '3' END TaxType,");
            sql.AppendLine("0 DiscountAmount,convert(numeric(18,3),TG013) OriginalCurrencyAmount,convert(decimal(18,3),TG012) ExchangeRate,'TWD' Currency FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPTH ON COPTG.TG001 = COPTH.TH001 AND COPTG.TG002 = COPTH.TH002 ");
            sql.AppendLine("LEFT JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE TG014 IN(SELECT TOP "+TOPReocrd+" TG014 InvoiceNumber ");
            sql.AppendLine("FROM COPTG WHERE TG023='Y' AND TG014<>'' AND LEN(TG015)=8 AND (TG021 BETWEEN '20170101' AND '20171201') )");
            sql.AppendLine("ORDER BY TG014,COPTH.TH003");

            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
                if (ExcelsaveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder msg = new StringBuilder();
                    string x = XmlMigOperation.XmlMigOperation.CreateExcelSample(ExcelsaveFileDialog.FileName, migfomate);
                    if (x != "") msg.AppendLine(x);
                    else
                    {
                        x = XmlMigOperation.XmlMigOperation.DataTableToExcel(dt, ExcelsaveFileDialog.FileName, migfomate, Convert.ToInt32(textBox2.Text.Trim()), dateTimePicker2.Text, textBox4.Text);
                        if (x != "") msg.AppendLine(x);
                    }
                    if (msg.Length > 0) MessageBox.Show(msg.ToString());
                }
            }
            else dt = null;
            cmd.Connection.Close();          
        }

        private void button31_Click(object sender, EventArgs e)
        {
            if (openExcelFileDialog.ShowDialog() == DialogResult.OK)
            {
                ErpToXml.msgIfo msginfo = new msgIfo();
                msginfo = XmlMigOperation.XmlMigOperation.ExcelToDatatable(openExcelFileDialog.FileName, comboBox1.Text.Trim());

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

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button32_Click(object sender, EventArgs e)
        {
            //string msg=MigInfo.datainfo.GetAllowanceNumber();
            int indexNumber=5;
            string NewAllowanceNumber =indexNumber.ToString("0000");

        }
    }
    public class msgIfo
    {
        private int allcount = 0;
        private int errcount = 0;
        private List<string> Msg = new List<string>();
        public int allCount
        {
            get { return allcount; }
            set { allcount = value; }
        }
        public int errorCount
        {
            get { return errcount; }
            set { errcount = value; }
        }
        public List<string> msg
        {
            get { return Msg; }
            set { Msg = value; }
        }
        public string htmlBody()
        {
            System.Text.StringBuilder sb = new StringBuilder("<table>");
            foreach (string tmp in msg) sb.AppendLine("<tr><td>" + tmp + "</td></tr>");
            sb.AppendLine("</table>");
            return sb.ToString();
        }
        public string messageBody()
        {
            System.Text.StringBuilder sb = new StringBuilder();
            foreach (string tmp in msg) sb.AppendLine(tmp);
            return sb.ToString();
        }
    }

    public class FmsgShow
    {

        public void ShowMsg(msgIfo msg)
        {

            FlogMsg fm = new FlogMsg();
            fm.laallcount.Text = msg.allCount.ToString();
            fm.laerrorcount.Text = msg.errorCount.ToString();
            fm.laokcount.Text = (msg.allCount - msg.errorCount).ToString();
            foreach (string t1 in msg.msg) fm.listBox1.Items.Add(t1);
            fm.Show();
        }
        public void ShowMsg(string fmsg)
        {
            string[] msg=fmsg.Split('\n');
            FlogMsg fm = new FlogMsg();
            foreach (string t1 in msg) fm.listBox1.Items.Add(t1);
            fm.Show();
        }
    }
}
