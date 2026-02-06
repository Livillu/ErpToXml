using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;

namespace ErpToXml
{
    class Xb0101
    {
        string ver = "B0101";
        static string[,] dbfield1 = {
            {"Attachment","證明附件","50","@"},
            {"S_Address","賣方地址","100","@"},
            {"S_PersonInCharge","賣方負責人姓名","30","@"},
            {"S_TelephoneNumber","賣方電話號碼","26","@"},
            {"S_FacsimileNumber","賣方傳真號碼","26","@"},
            {"S_EmailAddress","賣方電子郵件地址","80","@"},
            {"S_CustomerNumber","賣方客戶編號","20","@"},
            {"B_Address","買方地址","100","@"},
            {"B_PersonInCharge","買方負責人姓名","30","@"},
            {"B_TelephoneNumber","買方電話號碼","26","@"},
            {"B_FacsimileNumber","買方傳真號碼","26","@"},
            {"B_EmailAddress","買方電子郵件地址","80","@"},
            {"B_CustomerNumber","買方客戶編號","20","@"},
            {"OriginalSequenceNumber","原明細排列序號","3","0"},
            {"Unit","數量","6","@"}
            };
        static string[,] dbfield2 = {
            {"AllowanceNumber","折讓證明單號碼","16","@"},
            {"AllowanceDate","折讓證明單日期","10","@"},
            {"AllowanceType", "折讓種類","1","0"},          
            {"S_Identifier","賣方統編","10","@"},
            {"S_Name","賣方名稱","60","@"},
            {"B_Identifier","買方統編","10","@"},
            {"B_Name","買方名稱","60","@"},          
            {"OriginalInvoiceDate","原發票日期","8","@"},
            {"OriginalInvoiceNumber","原發票號碼","10","@"},
            {"OriginalDescription","原品名","256","@"},
            {"Quantity","數量","10","0.00"},
            {"UnitPrice","單價","10","0.00"},
            {"Amount","金額","10","0.00"},
            {"Tax","營業稅額","10","0"},
            {"AllowanceSequenceNumber","折讓證明單明細排列序號","3","0"},
            {"TaxType","課稅別","1","0"},
            {"TaxAmount","營業稅額合計","10","0"},
            {"TotalAmount","金額(不含稅之進貨額)合計","10","0"}
            };
        public List<string> CreateXmlDoc(DataTable dt)
        {
            List<string> Li = new List<string>();
            XmlDocument xdoc = new System.Xml.XmlDocument();
            XmlDeclaration xmldecl;
            xmldecl = xdoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement Invoice = xdoc.CreateElement("Allowance");
            XmlElement Main = xdoc.CreateElement("Main");
            XmlElement Seller = xdoc.CreateElement("Seller");
            XmlElement Buyer = xdoc.CreateElement("Buyer");
            XmlElement Details = xdoc.CreateElement("Details");
            XmlElement Amount = xdoc.CreateElement("Amount");
            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

            XmlElement Seller_Identifier = xdoc.CreateElement("Identifier");
            XmlElement Seller_Name = xdoc.CreateElement("Name");
            XmlElement Seller_Address = xdoc.CreateElement("Address");
            XmlElement Seller_PersonInCharge = xdoc.CreateElement("PersonInCharge");
            XmlElement Seller_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
            XmlElement Seller_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
            XmlElement Seller_EmailAddress = xdoc.CreateElement("EmailAddress");
            XmlElement Seller_CustomerNumber = xdoc.CreateElement("CustomerNumber");
            Seller.AppendChild(Seller_Identifier);
            Seller.AppendChild(Seller_Name);
            Seller.AppendChild(Seller_Address);
            Seller.AppendChild(Seller_PersonInCharge);
            Seller.AppendChild(Seller_TelephoneNumber);
            Seller.AppendChild(Seller_FacsimileNumber);
            Seller.AppendChild(Seller_EmailAddress);
            Seller.AppendChild(Seller_CustomerNumber);

            XmlElement Buyer_Identifier = xdoc.CreateElement("Identifier");
            XmlElement Buyer_Name = xdoc.CreateElement("Name");
            XmlElement Buyer_Address = xdoc.CreateElement("Address");
            XmlElement Buyer_PersonInCharge = xdoc.CreateElement("PersonInCharge");
            XmlElement Buyer_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
            XmlElement Buyer_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
            XmlElement Buyer_EmailAddress = xdoc.CreateElement("EmailAddress");
            XmlElement Buyer_CustomerNumber = xdoc.CreateElement("CustomerNumber");
            Buyer.AppendChild(Buyer_Identifier);
            Buyer.AppendChild(Buyer_Name);
            Buyer.AppendChild(Buyer_Address);
            Buyer.AppendChild(Buyer_PersonInCharge);
            Buyer.AppendChild(Buyer_TelephoneNumber);
            Buyer.AppendChild(Buyer_FacsimileNumber);
            Buyer.AppendChild(Buyer_EmailAddress);
            Buyer.AppendChild(Buyer_CustomerNumber);

            XmlElement Main_AllowanceNumber = xdoc.CreateElement("AllowanceNumber");
            XmlElement Main_AllowanceDate = xdoc.CreateElement("AllowanceDate");
            XmlElement Main_AllowanceType = xdoc.CreateElement("AllowanceType");
            XmlElement Main_Attachment = xdoc.CreateElement("Attachment");

            Main.AppendChild(Main_AllowanceNumber);
            Main.AppendChild(Main_AllowanceDate);
            Main.AppendChild(Seller);
            Main.AppendChild(Buyer);
            Main.AppendChild(Main_AllowanceType);
            Main.AppendChild(Main_Attachment);

            XmlElement Amount_TaxAmount = xdoc.CreateElement("TaxAmount");
            XmlElement Amount_TotalAmount = xdoc.CreateElement("TotalAmount");
            
            Amount.AppendChild(Amount_TaxAmount);
            Amount.AppendChild(Amount_TotalAmount);

            Invoice.AppendChild(Main);
            Invoice.AppendChild(Details);
            Invoice.AppendChild(Amount);

            if (dt != null && dt.Rows.Count > 0)
            {
                int index = 1;
                int items = 0;
                string invtemp = "";
                List<XmlElement> ProductItems = new List<XmlElement>();
                foreach (DataRow dr in dt.Rows)
                {
                    if (invtemp != dr["AllowanceNumber"].ToString().Trim())
                    {
                        if (invtemp != "")
                        {
                            foreach (XmlElement LProductItem in ProductItems) Details.AppendChild(LProductItem);
                            ProductItems = new List<XmlElement>();
                            Deces(Invoice);
                            //寫入檔案
                            xdoc.Save(ver + "_" + invtemp + ".xml");
                            Li.Add(invtemp);
                            index++;
                            items = 0;
                            Details.RemoveAll();
                        }
                        invtemp = dr["AllowanceNumber"].ToString().Trim();
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            switch (dt.Columns[i].ColumnName)
                            {
                                case "AllowanceNumber":
                                    Main_AllowanceNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "AllowanceDate":
                                    Main_AllowanceDate.InnerText = MigInfo.datainfo.ToXmlDate(dr[i].ToString());
                                    break;
                                case "AllowanceType":
                                    Main_AllowanceType.InnerText =dr[i].ToString().Trim();
                                    break;
                                case "Attachment":
                                    if (dr[i].ToString().Trim() != "") Main_Attachment.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "S_Identifier":
                                    Seller_Identifier.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "S_Name":
                                    Seller_Name.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "S_Address":
                                    if (dr[i].ToString().Trim() != "") Seller_Address.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "S_PersonInCharge":
                                    if (dr[i].ToString().Trim() != "") Seller_PersonInCharge.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "S_TelephoneNumber":
                                    if (dr[i].ToString().Trim() != "") Seller_TelephoneNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "S_FacsimileNumber":
                                    if (dr[i].ToString().Trim() != "") Seller_FacsimileNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "S_EmailAddress":
                                    if (dr[i].ToString().Trim() != "") Seller_EmailAddress.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "S_CustomerNumber":
                                    if (dr[i].ToString().Trim() != "") Seller_CustomerNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "B_Identifier":
                                    Buyer_Identifier.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "B_Name":
                                    Buyer_Name.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "B_Address":
                                    if (dr[i].ToString().Trim() != "") Buyer_Address.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "B_PersonInCharge":
                                    if (dr[i].ToString().Trim() != "") Buyer_PersonInCharge.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "B_TelephoneNumber":
                                    if (dr[i].ToString().Trim() != "") Buyer_TelephoneNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "B_FacsimileNumber":
                                    if (dr[i].ToString().Trim() != "") Buyer_FacsimileNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "B_EmailAddress":
                                    if (dr[i].ToString().Trim() != "") Buyer_EmailAddress.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "B_CustomerNumber":
                                    if (dr[i].ToString().Trim() != "") Buyer_CustomerNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "TaxAmount":
                                    Amount_TaxAmount.InnerText = Convert.ToInt64(dr[i]).ToString();
                                    break;
                                case "TotalAmount":
                                    Amount_TotalAmount.InnerText = Convert.ToInt64(dr[i]).ToString();
                                    break;
                            }
                        }
                    }
                    items++;
                    XmlElement ProductItem = xdoc.CreateElement("ProductItem");
                    XmlElement ProductItem_OriginalInvoiceDate = xdoc.CreateElement("OriginalInvoiceDate");
                    XmlElement ProductItem_OriginalInvoiceNumber = xdoc.CreateElement("OriginalInvoiceNumber");
                    XmlElement ProductItem_OriginalSequenceNumber = xdoc.CreateElement("OriginalSequenceNumber");
                    XmlElement ProductItem_OriginalDescription = xdoc.CreateElement("OriginalDescription");
                    XmlElement ProductItem_Quantity = xdoc.CreateElement("Quantity");
                    XmlElement ProductItem_Unit = xdoc.CreateElement("Unit");
                    XmlElement ProductItem_UnitPrice = xdoc.CreateElement("UnitPrice");
                    XmlElement ProductItem_Amount = xdoc.CreateElement("Amount");
                    XmlElement ProductItem_Tax = xdoc.CreateElement("Tax");
                    XmlElement ProductItem_AllowanceSequenceNumber = xdoc.CreateElement("AllowanceSequenceNumber");
                    XmlElement ProductItem_TaxType = xdoc.CreateElement("TaxType");
                    ProductItem.AppendChild(ProductItem_OriginalInvoiceDate);
                    ProductItem.AppendChild(ProductItem_OriginalInvoiceNumber);
                    ProductItem.AppendChild(ProductItem_OriginalSequenceNumber);
                    ProductItem.AppendChild(ProductItem_OriginalDescription);
                    ProductItem.AppendChild(ProductItem_Quantity);
                    ProductItem.AppendChild(ProductItem_Unit);
                    ProductItem.AppendChild(ProductItem_UnitPrice);
                    ProductItem.AppendChild(ProductItem_Amount);
                    ProductItem.AppendChild(ProductItem_Tax);
                    ProductItem.AppendChild(ProductItem_AllowanceSequenceNumber);
                    ProductItem.AppendChild(ProductItem_TaxType);

                    ProductItem_OriginalInvoiceDate.InnerText =Convert.ToDateTime(dr["OriginalInvoiceDate"]).ToString("yyyyMMdd");
                    ProductItem_OriginalInvoiceNumber.InnerText = dr["OriginalInvoiceNumber"].ToString().Trim();
                    ProductItem_OriginalDescription.InnerText = dr["OriginalDescription"].ToString().Trim();
                    ProductItem_Quantity.InnerText = Convert.ToDecimal(dr["Quantity"]).ToString();
                    ProductItem_UnitPrice.InnerText = Convert.ToDecimal(dr["UnitPrice"]).ToString();
                    ProductItem_Amount.InnerText = Convert.ToDecimal(dr["Amount"]).ToString();
                    ProductItem_Tax.InnerText = Convert.ToInt64(dr["Tax"]).ToString();
                    //ProductItem_AllowanceSequenceNumber.InnerText = items.ToString();
                    ProductItem_AllowanceSequenceNumber.InnerText = Convert.ToInt16(dr["AllowanceSequenceNumber"]).ToString();
                    ProductItem_TaxType.InnerText = dr["TaxType"].ToString();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        switch (dt.Columns[i].ColumnName)
                        {
                            case "Unit":
                                if (dr[i].ToString().Trim() != "") ProductItem_Unit.InnerText = dr[i].ToString().Trim();
                                break;
                            case "OriginalSequenceNumber":
                                if (dr[i].ToString().Trim() != "") ProductItem_OriginalSequenceNumber.InnerText = dr[i].ToString().Trim();
                                break;
                        }
                    }
                    ProductItems.Add(ProductItem);
                }
                ///
                ///結束存檔
                bool isexit = false;
                foreach (string li in Li)
                {
                    if (invtemp == li)
                    {
                        isexit = true;
                        break;
                    }
                }
                if (!isexit)
                {
                    foreach (XmlElement LProductItem in ProductItems) Details.AppendChild(LProductItem);
                    Deces(Invoice);
                    //寫入檔案  
                    xdoc.Save(ver + "_" + invtemp + ".xml");
                }
            }
            return Li;
        }

        public void Deces(XmlElement mxel)
        {
            System.Collections.IEnumerator itep = mxel.GetEnumerator();
            List<XmlElement> lx = new List<XmlElement>();
            while (itep.MoveNext())
            {
                if (itep.Current.ToString() == "System.Xml.XmlElement")
                {
                    XmlElement tmpx = (XmlElement)itep.Current;
                    Deces(tmpx);
                    string tmpn = tmpx.Name;
                    string tmpi = tmpx.InnerText;
                    if (tmpi == "") lx.Add(tmpx);
                }
            }
            foreach (XmlElement sy in lx)
            {
                mxel.RemoveChild(sy);
            }
        }

        /// <summary>
        /// ToExcel 欄位屬性
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static MigInfo.datainfo.dbfield GetFieldAtrr(string value)
        {
            bool hasok = false;
            MigInfo.datainfo.dbfield df = new MigInfo.datainfo.dbfield();
            for (int i = 0; i < dbfield2.Length / 4; i++)
            {
                if (value == dbfield2[i, 0])
                {
                    df.name = dbfield2[i, 0];
                    df.cname = dbfield2[i, 1];
                    df.len = Convert.ToInt16(dbfield2[i, 2]);
                    df.formate = dbfield2[i, 3];
                    hasok = true;
                    break;
                }
            }

            if (!hasok)
            {
                for (int i = 0; i < dbfield1.Length / 4; i++)
                {
                    if (value == dbfield1[i, 0])
                    {
                        df.name = dbfield1[i, 0];
                        df.cname = dbfield1[i, 1];
                        df.len = Convert.ToInt16(dbfield1[i, 2]);
                        df.formate = dbfield1[i, 3];
                        hasok = true;
                        break;
                    }
                }
            }
            if (hasok) return df;
            else return null;
        }


        public static System.Data.DataColumn CreateDataColumn(string tmp)
        {
            System.Data.DataColumn dc = new System.Data.DataColumn();
                switch (tmp)
                {
                    case "AllowanceNumber":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 16;
                        break;
                    case "AllowanceDate":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 10;
                        break;
                    case "AllowanceType":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int16"));
                        dc.AllowDBNull = false;
                        break;
                    case "Attachment":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 100;
                        break;
                    case "S_Identifier":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 10;
                        break;
                    case "S_Name":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 60;
                        break;
                    case "S_Address":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 100;
                        break;
                    case "S_PersonInCharge":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 30;
                        break;
                    case "S_TelephoneNumber":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 26;
                        break;
                    case "S_FacsimileNumber":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 26;
                        break;
                    case "S_EmailAddress":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 80;
                        break;
                    case "S_CustomerNumber":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 20;
                        break;
                    case "B_Identifier":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 10;
                        break;
                    case "B_Name":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 60;
                        break;
                    case "B_Address":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 100;
                        break;
                    case "B_PersonInCharge":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 30;
                        break;
                    case "B_TelephoneNumber":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 26;
                        break;
                    case "B_FacsimileNumber":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 26;
                        
                        break;
                    case "B_EmailAddress":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 80;
                        
                        break;
                    case "B_CustomerNumber":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 20;
                        
                        break;
                    case "OriginalInvoiceDate":
                        dc = new System.Data.DataColumn("OriginalInvoiceDate", System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 10;
                        
                        break;
                    case "OriginalInvoiceNumber":
                        dc = new System.Data.DataColumn("OriginalInvoiceNumber", System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 10;
                        
                        break;
                    case "OriginalSequenceNumber":
                        dc = new System.Data.DataColumn("OriginalSequenceNumber", System.Type.GetType("System.Int16"));
                        dc.AllowDBNull = true;
                        break;
                    case "OriginalDescription":
                        dc = new System.Data.DataColumn("OriginalDescription", System.Type.GetType("System.String"));
                        dc.AllowDBNull = false;
                        dc.MaxLength = 256;
                        break;
                    case "Quantity":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                        dc.AllowDBNull = false;
                        break;
                    case "Unit":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                        dc.AllowDBNull = true;
                        dc.MaxLength = 6;
                        break;
                    case "UnitPrice":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                        dc.AllowDBNull = false;                    
                        break;
                    case "Amount":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                        dc.AllowDBNull = false;
                        break;
                    case "Tax":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int64"));
                        dc.AllowDBNull = false;
                        break;
                    case "AllowanceSequenceNumber":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int16"));
                        dc.AllowDBNull = false;
                        break;
                    case "TaxType":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int16"));
                        dc.AllowDBNull = false;
                        break;                    
                    case "TaxAmount":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int64"));
                        dc.AllowDBNull = false;
                        break;
                    case "TotalAmount":
                        dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int64"));
                        dc.AllowDBNull = false;
                        break;
                    default:
                        dc = null;
                        break;
                }
            return dc;
        }

        private string HasDbField(System.Data.DataTable dt)
        {
            string msg = "";
            int tmpint = dbfield2.Length / 4;
            for (int i = 0; i < tmpint; i++)
            {
                bool hascolumn = false;
                foreach (System.Data.DataColumn dc in dt.Columns)
                {
                    if (dbfield2[i, 0] == dc.ColumnName)
                    {
                        hascolumn = true;
                        break;
                    }
                }
                if (!hascolumn)
                {
                    msg += dbfield2[i, 0] + "->" + dbfield2[i, 1] + "欄位不存在,";
                }

            }
            return msg;
        }

        public string CheckDbField(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder(HasDbField(dt));
            if (errormsg.ToString() == "")
            {
                foreach(DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", SequenceNumber = "",msg="";
                    InvoiceNumber = dr["AllowanceNumber"].ToString().Trim();
                    SequenceNumber = dr["AllowanceSequenceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName;
                        switch (tmp)
                        {
                            case "AllowanceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明號碼不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length > 16) msg += tmp + "->折讓證明長度錯誤,";
                                }
                                break;
                            case "AllowanceDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單日期不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->折讓證明單日期長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim())) msg += tmp + "->折讓證明單日期格式錯誤,";
                                }
                                break;
                            case "AllowanceType":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓種類不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 1) msg += tmp + "->折讓種類長度錯誤,";
                                    if (!MigInfo.datainfo.CkAllowanceType(dr[tmp].ToString().Trim())) msg += tmp + "-折讓種類格式錯誤,";
                                }
                                break;
                            case "Attachment":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    //if(Convert.ToBase64CharArray(dr["Attachment"]). >1) msg +="BondedAreaConfirm->買受人簽署適用稅率長度錯誤,";
                                    //if(!BondedAreaConfirm.Contains(dr["BondedAreaConfirm"].ToString().Trim())) msg +="BondedAreaConfirm->買受人簽署適用稅率格式錯誤,";
                                }
                                break;
                            case "OriginalInvoiceDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->原發票日期不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->原發票日期長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim())) msg += tmp + "->原發票日期格式錯誤,";
                                }
                                break;
                            case "OriginalInvoiceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->原發票號碼不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->原發票長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsString(dr[tmp].ToString().Trim().Substring(0, 2)) || !MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim().Substring(2, 8))) msg += tmp + "->原發票號碼格式錯誤,";
                                }
                                break;
                            case "OriginalSequenceNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 3) msg += tmp + "->原明細排列序號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->原明細排列序號格式錯誤,";
                                }
                                break;
                            case "OriginalDescription":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->原品名不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length > 256) msg += tmp + "->原品名長度錯誤,";
                                }
                                break;
                            case "Quantity":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->數量不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->數量格式錯誤,";
                                }
                                break;
                            case "Unit":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 6) msg += tmp + "單位->長度錯誤,";
                                }
                                break;
                            case "UnitPrice":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->單價不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->單價格式錯誤,";
                                }
                                break;
                            case "Amount":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->金額(不含稅之進貨額)不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->金額格式錯誤,";
                                }
                                break;
                            case "Tax":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->營業稅額不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->營業稅額格式錯誤,";
                                }
                                break;
                            case "AllowanceSequenceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單明細排列序號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length > 3) msg += tmp + "->折讓證明單明細排列序號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->折讓證明單明細排列序號格式錯誤,";
                                }
                                break;
                            case "TaxType":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->課稅別不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkTaxType(dr[tmp].ToString().Trim())) msg += tmp + "->課稅別格式錯誤,";
                                }
                                break;
                            case "S_Identifier":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統編不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->賣方統編長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統編格式錯誤,";
                                }
                                break;
                            case "S_Name":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方名稱不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length < 2 || dr[tmp].ToString().Trim().Length > 60) msg += tmp + "->賣方名稱錯誤,";
                                }
                                break;
                            case "S_Address":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 100) msg += tmp + "->賣方地址長度錯誤,";
                                }
                                break;
                            case "S_PersonInCharge":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 30) msg += tmp + "->賣方負責人長度錯誤,";
                                }
                                break;
                            case "S_TelephoneNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 26) msg += tmp + "->賣方電話號碼長度錯誤,";
                                }
                                break;
                            case "S_FacsimileNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 26) msg += tmp + "->賣方傳真號碼長度錯誤,";
                                }
                                break;
                            case "S_EmailAddress":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 80) msg += tmp + "->賣方Email長度錯誤,";
                                    if (MigInfo.datainfo.CkIsEmail(dr[tmp].ToString().Trim())) msg += tmp + "->買受人Email長度錯誤,";
                                }
                                break;
                            case "S_CustomerNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->賣方客戶碼長度錯誤,";
                                }
                                break;
                            case "S_RoleRemark":
                                if (dr[tmp] != null && dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->賣方角色註記長度錯誤,";
                                }
                                break;
                            case "B_dentifier":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買受人統編不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->買受人統編長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買受人統編格式錯誤,";
                                }
                                break;
                            case "B_Name":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買受人名稱不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length < 2 || dr[tmp].ToString().Trim().Length > 60) msg += tmp + "->買受人名稱錯誤,";
                                }
                                break;
                            case "B_Address":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 100) msg += tmp + "->買受人地址長度錯誤,";
                                }
                                break;
                            case "B_PersonInCharge":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 30) msg += tmp + "->買受人負責人長度錯誤,";
                                }
                                break;
                            case "B_TelephoneNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 26) msg += tmp + "->買受人電話號碼長度錯誤,";
                                }
                                break;
                            case "B_FacsimileNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 26) msg += tmp + "->買受人傳真號碼長度錯誤,";
                                }
                                break;
                            case "B_EmailAddress":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 80) msg += tmp + "->買受人Email長度錯誤,";
                                    if (MigInfo.datainfo.CkIsEmail(dr[tmp].ToString().Trim())) msg += tmp + "->買受人Email長度錯誤,";
                                }
                                break;
                            case "B_CustomerNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->買受人客戶碼長度錯誤,";
                                }
                                break;
                            case "B_RoleRemark":
                                if (dr[tmp] != null && dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->買受人角色註記長度錯誤,";
                                }
                                break;
                            case "TaxAmount":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->營業稅額合計不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->營業稅額格式錯誤,";
                                }
                                break;
                            case "TotalAmount":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->金額(不含稅之進貨額)合計,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->進貨額總計格式錯誤,";
                                    if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->進貨額總計不得為負數,";
                                }
                                break;
                        }

                    }
                    if (msg != "") errormsg.AppendLine(InvoiceNumber + "[" + SequenceNumber + "] : " + msg);
                }
            }
            return errormsg.ToString();
        }

    }
}
