using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;
namespace ErpToXml
{
    class Xa0102
    {
        string ver = "A0102";
        static string[,] dbfield1 = {
            {"BuyerRemark","買受人註記欄","1","0"},
            {"Remark","備註","200","@"},
            {"BondedAreaConfirm","買受人簽署適用零稅率註記","1","0"}
            };
        static string[,] dbfield2 = {
            {"InvoiceNumber","發票號碼","10","@"},
            {"InvoiceDate","發票開立日期","10","@"},
            {"BuyerId","買方統一編號","10","@"},
            {"SellerId","賣方統一編號","10","@"},
            {"ReceiveDate","發票接收日期","10","@"},
            {"ReceiveTime","發票接收時間","8","@"}
            };
        public string HasDbField(System.Data.DataTable dt)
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
                foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName;
                        switch (tmp)
                        {
                            case "InvoiceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票號碼不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->發票號碼長度錯誤,";
                                    if (!MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString())) msg += tmp + "->退回(拒收)發票號碼格式錯誤,";
                                }
                                break;
                            case "InvoiceDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->發票日期長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsDate(dr[tmp].ToString())) msg += tmp + "->發票日期格式錯誤,";
                                }
                                break;
                            case "BuyerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length !=8) msg += tmp + "->買方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                                }
                                break;
                            case "SellerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->賣方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                                }
                                break;
                            case "ReceiveDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票接收日期不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->發票接收日期長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim())) msg += tmp + "->發票接收日期格式錯誤,";
                                }
                                break;
                            case "ReceiveTime":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票接收時間不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票接收時間長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim())) msg += tmp + "->發票接收時間期格式錯誤,";
                                }
                                break;
                            case "BuyerRemark":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (!MigInfo.datainfo.CkBuyerRemark(dr[tmp].ToString())) msg += tmp + "->買受人註記欄長度錯誤,";
                                }
                                break;
                            case "Remark":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 200) msg += tmp + "->備註長度錯誤,";
                                }
                                break;
                            case "BondedAreaConfirm":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (!MigInfo.datainfo.CkBondedAreaConfirm(dr[tmp].ToString())) msg += tmp + "->買受人簽署適用零稅率註記長度錯誤,";
                                }
                                break;
                        }
                    }
                if (msg != "") errormsg.AppendLine(InvoiceNumber + " : " + msg);
                }
            }
            return errormsg.ToString();
        }

        public List<string> CreateXmlDoc(DataTable dt)
        {
            List<string> Li = new List<string>();
            XmlDocument xdoc = new System.Xml.XmlDocument();
            XmlDeclaration xmldecl;
            xmldecl = xdoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement Invoice = xdoc.CreateElement("InvoiceConfirm");
          
            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

            XmlElement InvoiceNumber = xdoc.CreateElement("InvoiceNumber");
            XmlElement InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement ReceiveDate = xdoc.CreateElement("ReceiveDate");
            XmlElement ReceiveTime = xdoc.CreateElement("ReceiveTime");
            XmlElement BuyerRemark = xdoc.CreateElement("BuyerRemark");
            XmlElement Remark = xdoc.CreateElement("Remark");
            XmlElement BondedAreaConfirm = xdoc.CreateElement("BondedAreaConfirm");
            Invoice.AppendChild(InvoiceNumber);
            Invoice.AppendChild(InvoiceDate);
            Invoice.AppendChild(BuyerId);
            Invoice.AppendChild(SellerId);
            Invoice.AppendChild(ReceiveDate);
            Invoice.AppendChild(ReceiveTime);
            Invoice.AppendChild(BuyerRemark);
            Invoice.AppendChild(Remark);
            Invoice.AppendChild(BondedAreaConfirm);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string invtemp = dr["InvoiceNumber"].ToString().Trim();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        switch (dt.Columns[i].ColumnName)
                        {
                            case "InvoiceNumber":
                                InvoiceNumber.InnerText = dr[i].ToString().Trim();
                                break;
                            case "InvoiceDate":
                                InvoiceDate.InnerText =MigInfo.datainfo.ToXmlDate(dr[i].ToString());
                                break;
                            case "BuyerId":
                                BuyerId.InnerText = dr[i].ToString().Trim();
                                break;
                            case "SellerId":
                                SellerId.InnerText = dr[i].ToString().Trim();
                                break;
                            case "ReceiveDate":
                                ReceiveDate.InnerText = MigInfo.datainfo.ToXmlDate(dr[i].ToString());
                                break;
                            case "ReceiveTime":
                                ReceiveTime.InnerText = dr[i].ToString().Trim();
                                break;
                            case "BuyerRemark":
                                if (dr[i].ToString().Trim() != "") BuyerRemark.InnerText = dr[i].ToString().Trim();
                                break;
                            case "Remark":
                                if (dr[i].ToString().Trim() != "") Remark.InnerText = dr[i].ToString().Trim();
                                break;
                            case "BondedAreaConfirm":
                                if (dr[i].ToString().Trim() != "") BondedAreaConfirm.InnerText = dr[i].ToString().Trim();
                                break;
                        }
                    }
                    ///結束存檔
                    Deces(Invoice);
                    //寫入檔案 
                    Li.Add(invtemp);
                    xdoc.Save(ver +"_"+ invtemp + ".xml");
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
                case "InvoiceNumber":
                    dc = new System.Data.DataColumn("InvoiceNumber", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;
                    break;
                case "InvoiceDate":
                    dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;
                    break;
                case "BuyerId":
                    dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;
                    break;
                case "SellerId":
                    dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;
                    break;
                case "ReceiveDate":
                    dc = new System.Data.DataColumn("ReceiveDate", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;
                    break;
                case "ReceiveTime":
                    dc = new System.Data.DataColumn("ReceiveTime", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 8;
                    break;
                case "BuyerRemark":
                    dc = new System.Data.DataColumn("BuyerRemark", System.Type.GetType("System.Int16"));
                    dc.AllowDBNull = true;
                    break;
                case "Remark":
                    dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 200;
                    break;
                case "BondedAreaConfirm":
                    dc = new System.Data.DataColumn("BondedAreaConfirm", System.Type.GetType("System.Int16"));
                    dc.AllowDBNull = true;
                    break;
                default:
                    dc = null;
                    break;
            }
            return dc;
        }
        
    }
}
