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
    public partial class FA0101 : Form
    {
        public FA0101()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //this.dataGridView1.Rows.Add("five", "six", "seven","eight");
            //this.dataGridView1.Rows.Insert(0, "one", "two", "three", "four");
            string msg=CheckItems();
            if (msg.Trim() == "")
            {
                int index = dataGridView1.Rows.Add();
                dataGridView1.Rows[index].Cells[0].Value =(index + 1).ToString();
                dataGridView1.Rows[index].Cells[1].Value = Description.Text.Trim();
                dataGridView1.Rows[index].Cells[2].Value = Quantity.Text.Trim();
                dataGridView1.Rows[index].Cells[3].Value = Amount.Text.Trim();
                dataGridView1.Rows[index].Cells[4].Value = UnitPrice.Text.Trim();
                dataGridView1.Rows[index].Cells[5].Value = Unit.Text.Trim();
                dataGridView1.Rows[index].Cells[6].Value = I_RelateNumber.Text.Trim();
                dataGridView1.Rows[index].Cells[7].Value = Remark.Text.Trim();
            }
            else MessageBox.Show(msg);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex==4)
            {
                dataGridView1.Rows.RemoveAt(e.RowIndex);
                resort();
            }
        }
        
        private void resort()
        {
            for (int i = 0; i < dataGridView1.Rows.Count;i++ )
            {
                dataGridView1.Rows[i].Cells[0].Value = (i + 1).ToString(); 
            }
        }

        private string CheckMaster()
        {
            System.Text.StringBuilder sb = new StringBuilder();
            if (InvoiceNumber.Text.Trim() == "") sb.AppendLine("發票號碼不得空白!!!");
            if (InvoiceDate.Text.Trim() == "") sb.AppendLine("發票開立日期不得空白!!!");
            if (InvoiceTime.Text.Trim() == "") sb.AppendLine("發票開立時間不得空白!!!");
            if (S_Name.Text.Trim() == "") sb.AppendLine("名稱不得空白!!!");
            if (S_Identifier.Text.Trim() == "") sb.AppendLine("賣方統一編號不得空白!!!");
            if (B_Identifier.Text.Trim() == "") sb.AppendLine("買方統一編號不得空白!!!");
            if (B_Name.Text.Trim() == "") sb.AppendLine("名稱不得空白!!!");
            if (SalesAmount.Text.Trim() == "") sb.AppendLine("銷售額合計不得空白!!!");
            if (TaxRate.Text.Trim() == "") sb.AppendLine("稅率不得空白!!!");
            if (TaxAmount.Text.Trim() == "") sb.AppendLine("營業稅額不得空白!!!");
            if (TotalAmount.Text.Trim() == "") sb.AppendLine("總計不得空白!!!");
            if (InvoiceType.SelectedIndex < 0) sb.AppendLine("發票類別不得空白!!!");
            if (TaxType.SelectedIndex < 0) sb.AppendLine("課稅別不得空白!!!");
            return sb.ToString();
        }

        private string CheckItems()
        {
            System.Text.StringBuilder sb = new StringBuilder();
            if (Description.Text.Trim() == "") sb.AppendLine("品名不得空白!!!");
            if (Quantity.Text.Trim() == "") sb.AppendLine("數量不得空白!!!");
            if (UnitPrice.Text.Trim() == "") sb.AppendLine("單價不得空白!!!");
            if (Amount.Text.Trim() == "") sb.AppendLine("金額不得空白!!!");
            return sb.ToString();
        }
        
        private List<string> FromToDataColoum()
        {
            List<string> coloum = new List<string>();
            if (InvoiceNumber.Text.Trim() != "") coloum.Add(InvoiceNumber.Name);
            if (InvoiceDate.Text.Trim() != "") coloum.Add(InvoiceDate.Name);
            if (InvoiceType.SelectedIndex > -1) coloum.Add(InvoiceType.Name);
            coloum.Add(DonateMark.Name);
            if (CheckNumber.Text.Trim() != "") coloum.Add(CheckNumber.Name);
            if (BuyerRemark.SelectedIndex > -1) coloum.Add(BuyerRemark.Name);
            if (MainRemark.Text.Trim() != "") coloum.Add(MainRemark.Name);
            if (Category.Text.Trim() != "") coloum.Add(Category.Name);
            if (CustomsClearanceMark.Checked) coloum.Add(CustomsClearanceMark.Name);

            if (RelateNumber.Text.Trim() != "") coloum.Add(RelateNumber.Name);
            if (GroupMark.Checked) coloum.Add(GroupMark.Name);
            if (S_Identifier.Text.Trim() != "") coloum.Add(S_Identifier.Name);
            if (S_Name.Text.Trim() != "") coloum.Add(S_Name.Name);
            if (S_Address.Text.Trim() != "") coloum.Add(S_Address.Name);
            if (S_PersonInCharge.Text.Trim() != "") coloum.Add(S_PersonInCharge.Name);
            if (S_TelephoneNumber.Text.Trim() != "") coloum.Add(S_TelephoneNumber.Name);
            if (S_FacsimileNumber.Text.Trim() != "") coloum.Add(S_FacsimileNumber.Name);
            if (S_EmailAddress.Text.Trim() != "") coloum.Add(S_EmailAddress.Name);
            if (S_RoleRemark.Text.Trim() != "") coloum.Add(S_RoleRemark.Name);
            if (B_Identifier.Text.Trim() != "") coloum.Add(B_Identifier.Name);
            if (B_Name.Text.Trim() != "") coloum.Add(B_Name.Name);
            if (B_Address.Text.Trim() != "") coloum.Add(B_Address.Name);
            if (B_PersonInCharge.Text.Trim() != "") coloum.Add(B_PersonInCharge.Name);
            if (B_TelephoneNumber.Text.Trim() != "") coloum.Add(B_TelephoneNumber.Name);
            if (B_FacsimileNumber.Text.Trim() != "") coloum.Add(B_FacsimileNumber.Name);
            if (B_EmailAddress.Text.Trim() != "") coloum.Add(B_EmailAddress.Name);
            if (B_RoleRemark.Text.Trim() != "") coloum.Add(B_RoleRemark.Name);
            if (B_CustomerNumber.Text.Trim() != "") coloum.Add(B_CustomerNumber.Name);
         
            foreach (DataGridViewColumn dgr in dataGridView1.Columns)
            {
                if(dgr !=dataGridView1.Columns[4])
                {
                    coloum.Add(dgr.Name.Remove(0,1));
                }
            }
            if (SalesAmount.Text.Trim() != "") coloum.Add(SalesAmount.Name);
            if (TaxType.SelectedIndex > -1) coloum.Add(TaxType.Name);
            if (TaxRate.Text.Trim() != "") coloum.Add(TaxRate.Name);
            if (TaxAmount.Text.Trim() != "") coloum.Add(TaxAmount.Name);
            if (TotalAmount.Text.Trim() != "") coloum.Add(TotalAmount.Name);
            if (DiscountAmount.Text.Trim() != "") coloum.Add(DiscountAmount.Name);
            if (OriginalCurrencyAmount.Text.Trim() != "") coloum.Add(OriginalCurrencyAmount.Name);
            if (ExchangeRate.Text.Trim() != "") coloum.Add(ExchangeRate.Name);
            if (Currency.SelectedIndex > -1) coloum.Add(Currency.Name);
            return coloum;
        }

        private DataTable FromToDataRow(DataTable dt)
        {          
            foreach (DataGridViewRow dgr in dataGridView1.Rows)
            {
                DataRow dr = dt.NewRow();
                if (dgr.Cells[0].Value.ToString() != "") dr["SequenceNumber"] = String.Format("{0:000}", Convert.ToInt16(dgr.Cells[0].Value));
                if (dgr.Cells[1].Value.ToString() != "") dr["Description"] = dgr.Cells[1].Value;
                if (dgr.Cells[2].Value.ToString() != "") dr["Quantity"] = dgr.Cells[2].Value;
                if (dgr.Cells[3].Value.ToString() != "") dr["Amount"] = dgr.Cells[3].Value;
                if (dgr.Cells[4].Value.ToString() != "") dr["UnitPrice"] = dgr.Cells[4].Value;
                if (dgr.Cells[5].Value.ToString() != "") dr["Unit"] = dgr.Cells[5].Value;
                if (dgr.Cells[6].Value.ToString() != "") dr["I_RelateNumber"] = dgr.Cells[6].Value;
                if (dgr.Cells[7].Value.ToString() != "") dr["Remark"] = dgr.Cells[7].Value;

                if (InvoiceNumber.Text.Trim() != "") dr["InvoiceNumber"] = InvoiceNumber.Text.Trim();
                if (InvoiceDate.Text.Trim() != "") dr["InvoiceDate"]=Convert.ToDateTime(InvoiceDate.Text).ToString("yyyyMMdd");
                if (InvoiceTime.Text.Trim() != "") dr["InvoiceTime"] = InvoiceTime.Text.Trim();
                if (InvoiceType.SelectedIndex > -1) dr["InvoiceType"] = InvoiceType.Text.Substring(0, 2);
                dr["DonateMark"] = DonateMark.Checked ? "1" : "0";
                if (CheckNumber.Text.Trim() != "") dr["CheckNumber"] = CheckNumber.Text.Trim();
                if (BuyerRemark.SelectedIndex > -1) dr["BuyerRemark"] = BuyerRemark.Text.Substring(0, 1);
                if (MainRemark.Text.Trim() != "") dr["MainRemark"] = MainRemark.Text.Trim();
                if (CustomsClearanceMark.Checked) dr["CustomsClearanceMark"] = "1";
                if (Category.Text.Trim() != "") dr["Category"] = Category.Text.Trim();
                if (RelateNumber.Text.Trim() != "") dr["RelateNumber"] = RelateNumber.Text.Trim();
                if (GroupMark.Checked) dr["GroupMark"] = "*";
                if (Attachment.Text.Trim() != "") dr["Attachment"] = Attachment.Text.Trim();

                if (S_Identifier.Text.Trim() != "") dr["S_Identifier"] = S_Identifier.Text.Trim();
                if (S_Name.Text.Trim() != "") dr["S_Name"] = S_Name.Text.Trim();
                if (S_Address.Text.Trim() != "") dr["S_Address"] = S_Address.Text.Trim();
                if (S_PersonInCharge.Text.Trim() != "") dr["S_PersonInCharge"] = S_PersonInCharge.Text.Trim();
                if (S_TelephoneNumber.Text.Trim() != "") dr["S_TelephoneNumber"] = S_TelephoneNumber.Text.Trim();
                if (S_FacsimileNumber.Text.Trim() != "") dr["S_FacsimileNumber"] = S_FacsimileNumber.Text.Trim();
                if (S_EmailAddress.Text.Trim() != "") dr["S_EmailAddress"] = S_EmailAddress.Text.Trim();
                if (S_RoleRemark.Text.Trim() != "") dr["S_RoleRemark"] = S_RoleRemark.Text.Trim();
                if (B_Identifier.Text.Trim() != "") dr["B_Identifier"] = B_Identifier.Text.Trim();
                if (B_Name.Text.Trim() != "") dr["B_Name"] = B_Name.Text.Trim();
                if (B_Address.Text.Trim() != "") dr["B_Address"] = B_Address.Text.Trim();
                if (B_PersonInCharge.Text.Trim() != "") dr["B_PersonInCharge"] = B_PersonInCharge.Text.Trim();
                if (B_TelephoneNumber.Text.Trim() != "") dr["B_TelephoneNumber"] = B_FacsimileNumber.Text.Trim();
                if (B_FacsimileNumber.Text.Trim() != "") dr["B_FacsimileNumber"] = B_FacsimileNumber.Text.Trim();
                if (B_EmailAddress.Text.Trim() != "") dr["B_EmailAddress"] = B_EmailAddress.Text.Trim();
                if (B_RoleRemark.Text.Trim() != "") dr["B_RoleRemark"] = B_RoleRemark.Text.Trim();
                if (B_CustomerNumber.Text.Trim() != "") dr["B_CustomerNumber"] = B_CustomerNumber.Text.Trim();
                if (SalesAmount.Text.Trim() != "") dr["SalesAmount"] = SalesAmount.Text.Trim();
                if (TaxType.SelectedIndex > -1) dr["TaxType"] = TaxType.Text.Substring(0, 1);
                if (TaxRate.Text.Trim() != "") dr["TaxRate"] = TaxRate.Text.Trim();
                if (TaxAmount.Text.Trim() != "") dr["TaxAmount"] = TaxAmount.Text.Trim();
                if (TotalAmount.Text.Trim() != "") dr["TotalAmount"] = TotalAmount.Text.Trim();

                if (DiscountAmount.Text.Trim() != "") dr["DiscountAmount"] = DiscountAmount.Text.Trim();
                if (OriginalCurrencyAmount.Text.Trim() != "") dr["OriginalCurrencyAmount"] = OriginalCurrencyAmount.Text.Trim();
                if (ExchangeRate.Text.Trim() != "") dr["ExchangeRate"] = ExchangeRate.Text.Trim();
                if (Currency.SelectedIndex > -1) dr["Currency"] = Currency.Text.Substring(0, 3);
                dt.Rows.Add(dr);
            }            
            return dt;
        }

        //private void FromToXml()
        //{
        //    A0101.Invoice ai = new A0101.Invoice();
        //    A0101.Main am = new A0101.Main();
        //    A0101.MainSeller ams = new A0101.MainSeller();
        //    A0101.MainBuyer amb = new A0101.MainBuyer();
        //    List<A0101.DetailsProductItem> dps = new List<A0101.DetailsProductItem>();
        //    A0101.Amount aa = new A0101.Amount();

        //    am.InvoiceNumber = InvoiceNumber.Text.Trim();
        //    am.InvoiceDate = InvoiceDate.Text.Trim();
        //    am.DonateMark= DonateMark.Checked ? "1":"0";
        //    am.InvoiceType = InvoiceType.Text.Trim().Substring(0, 2);
        //    am.CheckNumber = CheckNumber.Text.Trim();
        //    if (BuyerRemark.SelectedIndex > -1) am.BuyerRemark = BuyerRemark.Text.Trim().Substring(0, 1);
        //    am.MainRemark = MainRemark.Text.Trim();
        //    if (CustomsClearanceMark.Checked) am.CustomsClearanceMark = "1";
        //    am.Category = Category.Text.Trim();
        //    am.RelateNumber = RelateNumber.Text.Trim();
        //    if (GroupMark.Checked) am.GroupMark = "*";
        //    //am.Attachment = Attachment.Text.Trim();
        //    ams.Identifier = S_Identifier.Text.Trim();
        //    ams.Name = S_Name.Text.Trim();
        //    ams.Address = S_Address.Text.Trim();
        //    ams.PersonInCharge = S_PersonInCharge.Text.Trim();
        //    ams.TelephoneNumber = S_TelephoneNumber.Text.Trim();
        //    ams.FacsimileNumber = S_FacsimileNumber.Text.Trim();
        //    if (ErpToXml.datatools.CkIsEmail(S_EmailAddress.Text.Trim())) ams.EmailAddress = S_EmailAddress.Text.Trim();
        //    ams.RoleRemark = S_RoleRemark.Text.Trim();

        //    amb.Identifier = B_Identifier.Text.Trim();
        //    amb.Name = B_Name.Text.Trim();
        //    amb.Address = B_Address.Text.Trim();
        //    amb.PersonInCharge = B_PersonInCharge.Text.Trim();
        //    amb.TelephoneNumber = B_TelephoneNumber.Text.Trim();
        //    amb.FacsimileNumber = B_FacsimileNumber.Text.Trim();
        //    if (ErpToXml.datatools.CkIsEmail(B_EmailAddress.Text.Trim())) amb.EmailAddress = B_EmailAddress.Text.Trim();
        //    amb.RoleRemark = B_RoleRemark.Text.Trim();
        //    amb.CustomerNumber = B_CustomerNumber.Text.Trim();

        //    foreach (DataGridViewRow dgr in dataGridView1.Rows)
        //    {
        //        A0101.DetailsProductItem adp = new A0101.DetailsProductItem();
        //        adp.SequenceNumber = dgr.Cells[0].Value.ToString();
        //        adp.Description = dgr.Cells[1].Value.ToString();
        //        adp.Quantity = Convert.ToDecimal(dgr.Cells[2].Value);
        //        adp.UnitPrice = Convert.ToDecimal(dgr.Cells[3].Value);
        //        adp.Unit = dgr.Cells[5].Value.ToString();
        //        adp.Amount = Convert.ToDecimal(dgr.Cells[6].Value);
        //        adp.RelateNumber = dgr.Cells[7].Value.ToString();
        //        adp.Remark = dgr.Cells[8].Value.ToString();
        //        dps.Add(adp);
        //    }

        //    aa.SalesAmount = Convert.ToInt64(SalesAmount.Text.Trim());
        //    aa.TaxType = TaxType.Text.Substring(0, 1);
        //    aa.TaxRate = Convert.ToDecimal(TaxRate.Text.Trim());
        //    aa.TaxAmount = Convert.ToInt64(TaxAmount.Text.Trim());
        //    aa.TotalAmount = Convert.ToInt64(TotalAmount.Text.Trim());
        //    aa.DiscountAmount = Convert.ToInt64(DiscountAmount.Text.Trim());
        //    aa.OriginalCurrencyAmount = Convert.ToDecimal(OriginalCurrencyAmount.Text.Trim());
        //    aa.ExchangeRate = Convert.ToDecimal(ExchangeRate.Text.Trim());
        //    if( Currency.SelectedIndex>-1) aa.Currency = Currency.Text.Trim().Substring(0, 3);

        //    ai.Main = am;
        //    ai.Main.Seller = ams;
        //    ai.Main.Buyer = amb;
        //    ai.Details = dps.ToArray();
        //    ai.Amount = aa;

        //    System.Xml.XmlWriter xw0 = System.Xml.XmlWriter.Create(InvoiceNumber.Text.Trim() + "_A1010.xml");
        //    System.Xml.Serialization.XmlSerializer x0 = new System.Xml.Serialization.XmlSerializer(ai.GetType());
        //    x0.Serialize(xw0, ai);
        //    xw0.Close();
        //    xw0.Dispose();
        //}

  
        private void button2_Click(object sender, EventArgs e)
        {
            if (CheckMaster() == "" && CheckItems() == "" && dataGridView1.RowCount>0)
            {
               /* System.Text.StringBuilder sb = new StringBuilder();
                A0101.Getdatainfo datainfo = new A0101.Getdatainfo();
                DataTable dt = datainfo.CreateTable();
                CCreateA0101(FromToDataRow(dt));*/
            }
            else MessageBox.Show(CheckMaster() + CheckItems());
            
        }

        private void FA0101_Load(object sender, EventArgs e)
        {
            TaxType.SelectedIndex = 0;
            InvoiceType.SelectedIndex = 0;
            Currency.SelectedIndex = -1;
            BuyerRemark.SelectedIndex = -1;
            DonateMark.Checked = false;
            GroupMark.Checked = false;
            CustomsClearanceMark.Checked = false;
        }
        private DataTable testdata()
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT top 1000 COPTG.COMPANY,COPTG.TG014 InvoiceNumber,COPTG.TG021 InvoiceDate,'08:00:00' as InvoiceTime,");
            sql.AppendLine("ML007 S_Identifier,ML003 S_Name,ML012 S_Address,ML009 S_PersonInCharge,ML005 S_TelephoneNumber,ML006 A_FacsimileNumber,");
            sql.AppendLine("'' S_EmailAddress,COPTG.TG004 S_CustomerNumber,'' as S_RoleRemark,COPTG.TG015 B_Identifier,");
            sql.AppendLine("COPTG.TG007 B_Name,MA025 B_Address,MA004 B_PersonInCharge,MA006 B_TelephoneNumber,MA008 B_FacsimileNumber,");
            sql.AppendLine("MA009 B_EmailAddress,COPTG.TG004 B_CustomerNumber,'' as B_RoleRemark,'' as CheckNumber,'' as BuyerRemark,");
            sql.AppendLine("'' as MainRemark,COPTG.TG031 CustomsClearanceMark,'' as Category,'' as RelateNumber,'0'+COPTG.TG016 InvoiceType,");
            sql.AppendLine("'' as GroupMark,'0' as DonateMark,'' as Attachment,COPTH.TH005 Description,COPTH.TH008 Quantity,");
            sql.AppendLine("COPTH.TH009 Unit,COPTH.TH012 UnitPrice,COPTH.TH013 Amount,SUBSTRING(COPTH.TH003,2,3) SequenceNumber,COPTH.TH006 Remark,");
            sql.AppendLine("'' as I_RelateNumber,CONVERT(bigint,TG045) SalesAmount,TG017 TaxType,TG044 TaxRate,CONVERT(bigint,TG046) TaxAmount,CONVERT(bigint,TG045) TotalAmount,");
            sql.AppendLine("CONVERT(bigint,TG052) DiscountAmount,TG013 OriginalCurrencyAmount,TG012 ExchangeRate,TG011 Currency FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPTH ON COPTG.TG001 = COPTH.TH001 AND COPTG.TG002 = COPTH.TH002 ");
            sql.AppendLine("LEFT JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE LEN(TG014)=10 AND TG014 BETWEEN 'MS45284391' AND 'MS45284398' ");
            sql.AppendLine("ORDER BY TG014,COPTH.TH003");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            cmd.Connection.Close();
            return dt;
        }
        private void Ra0102()
        {
            string msg = "";
            DataTable dt = new DataTable();
            //加入datatable
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TOP 100 TG003 as InvoiceDate,TG014 as InvoiceNumber,COPTG.TG015 BuyerId,ML007 SellerId,'20170210' as ReceiveDate,'08:00:00' as ReceiveTime,"); 
            sql.AppendLine("'1' as BuyerRemark,'備註' as Remark,'2' as BondedAreaConfirm FROM COPTG "); 
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY "); 
            sql.AppendLine("INNER JOIN COPMA ON TG004=MA001 "); 
            sql.AppendLine("WHERE LEN(TG014)=10 AND TG014 BETWEEN 'MS45284391' AND 'MS45284398' ");
            sql.AppendLine("ORDER BY TG014"); 
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            cmd.Connection.Close();
            //驗證必要欄位
            Xa0102 Xa1 = new Xa0102();
            msg = Xa1.HasDbField(dt);
            //驗證欄位內容
            if (msg == "")
            {
                 string tmp = Xa1.CheckDbField(dt);
                 if (tmp != "") msg += tmp;               
            }
            //組成 XML檔
            if (msg == "")
            {
                //建立 XML檔
                Xa1.CreateXmlDoc(dt);
            }
            else MessageBox.Show(msg);
        }
        private void Ra0101()
        {
            string msg = "";
            DataTable dt = new DataTable();
            //加入datatable
            dt = testdata();
            //驗證必要欄位
            Xa0101 Xa1 = new Xa0101();           
                    string tmp = Xa1.CheckDbField(dt);
                    if (tmp != "") msg += tmp;
            //組成 XML檔
            if (msg == "")
            {
                //建立 XML檔
                Xa1.CreateXmlDoc(dt);
            }
            else MessageBox.Show(msg);
        }
        private void Rb0101()
        {
            string msg = "";
            DataTable dt = new DataTable();
            //加入datatable
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT top 1000 COPTG.COMPANY,COPTG.TG014 OriginalInvoiceNumber,COPTG.TG021 OriginalInvoiceDate,");
            sql.AppendLine("ML007 S_Identifier,ML003 S_Name,ML012 S_Address,ML009 S_PersonInCharge,ML005 S_TelephoneNumber,ML006 A_FacsimileNumber,");
            sql.AppendLine("'' S_EmailAddress,COPTG.TG004 S_CustomerNumber,'' as S_RoleRemark,COPTG.TG015 B_Identifier,");
            sql.AppendLine("COPTG.TG007 B_Name,MA025 B_Address,MA004 B_PersonInCharge,MA006 B_TelephoneNumber,MA008 B_FacsimileNumber,");
            sql.AppendLine("MA009 B_EmailAddress,COPTG.TG004 B_CustomerNumber,'0'+COPTG.TG016 InvoiceType,");
            sql.AppendLine("'' as Attachment,COPTH.TH005 OriginalDescription,COPTH.TH008 Quantity,");
            sql.AppendLine("COPTH.TH009 Unit,COPTH.TH012 UnitPrice,COPTH.TH013 Amount,SUBSTRING(COPTH.TH003,2,3) OriginalSequenceNumber,");
            sql.AppendLine("CONVERT(bigint,TG045) SalesAmount,TG017 TaxType,CONVERT(bigint,TG046) TaxAmount,CONVERT(bigint,TG045) TotalAmount,");
            sql.AppendLine("CONVERT(bigint,TG052) DiscountAmount,TG013 OriginalCurrencyAmount FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPTH ON COPTG.TG001 = COPTH.TH001 AND COPTG.TG002 = COPTH.TH002 ");
            sql.AppendLine("LEFT JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE LEN(TG014)=10 AND TG014 BETWEEN 'MS45284391' AND 'MS45284398' ");
            sql.AppendLine("ORDER BY TG014,COPTH.TH003");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            cmd.Connection.Close();
            //驗證必要欄位
            Xa0101 Xa1 = new Xa0101();
            //驗證欄位內容
            
            string tmp = Xa1.CheckDbField(dt);
            if (tmp != "") msg += tmp;
            
            //組成 XML檔
            if (msg == "")
            {
                //建立 XML檔
                Xa1.CreateXmlDoc(dt);
            }
            else MessageBox.Show(msg);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Ra0102();
        }
    }
}
