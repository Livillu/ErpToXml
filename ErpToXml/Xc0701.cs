using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;

namespace ErpToXml
{
    class Xc0701
    {
        string ver = "C0701";
        public static string[,] dbfield1 = {
            {"Remark","備註","200","@"}
            };
        public static string[,] dbfield2 = {
            {"VoidInvoiceNumber","註銷發票號碼","10","@"},
            {"InvoiceDate","發票日期","10","@"},
            {"BuyerId","買方統一編號","10","@"},
            {"SellerId","賣方統一編號","10","@"},
            {"VoidDate","註銷日期","10","@"},
            {"VoidTime","註銷時間","8","@"},
            {"VoidReason","註銷原因","20","@"}
            };

        public static System.Data.DataColumn CreateDataColumn(string tmp)
        {
            System.Data.DataColumn dc = new System.Data.DataColumn();
            switch (tmp)
            {
                case "VoidInvoiceNumber":
                    dc = new System.Data.DataColumn("VoidInvoiceNumber", System.Type.GetType("System.String"));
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
                case "VoidDate":
                    dc = new System.Data.DataColumn("VoidDate", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;                   
                    break;
                case "VoidTime":
                    dc = new System.Data.DataColumn("VoidTime", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 8;                   
                    break;
                case "VoidReason":
                    dc = new System.Data.DataColumn("VoidReason", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 20;                   
                    break;
                case "Remark":
                    dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 200;                    
                    break;
                default:
                    dc = null;
                    break;
            }
            return dc;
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
                foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["VoidInvoiceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName;
                        switch (tmp)
                        {
                            case "VoidInvoiceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->註銷發票號碼不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->註銷發票號碼長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsString(dr[tmp].ToString().Trim().Substring(0, 2)) || !ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim().Substring(2, 8))) msg += tmp + "->退回(拒收)發票號碼格式錯誤,";
                                }
                                break;
                            case "InvoiceDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票日期長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票日期格式錯誤,";
                                }
                                break;
                            case "BuyerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->買方統一編號長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                                }
                                break;
                            case "SellerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->賣方統一編號長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                                }
                                break;
                            case "VoidDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->註銷日期不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->註銷日期長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->註銷日期格式錯誤,";
                                }
                                break;
                            case "VoidTime":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->註銷時間不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->註銷時間長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->註銷時間期格式錯誤,";
                                }
                                break;
                            case "VoidReason":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->註銷原因不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->註銷原因長度錯誤,";
                                }
                                break;
                            case "Remark":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 200) msg += tmp + "->備註長度錯誤,";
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
            XmlElement Invoice = xdoc.CreateElement("VoidInvoice");

            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

            XmlElement VoidInvoiceNumber = xdoc.CreateElement("VoidInvoiceNumber");
            XmlElement InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement VoidDate = xdoc.CreateElement("VoidDate");
            XmlElement VoidTime = xdoc.CreateElement("VoidTime");
            XmlElement VoidReason = xdoc.CreateElement("VoidReason");
            XmlElement Remark = xdoc.CreateElement("Remark");
            Invoice.AppendChild(VoidInvoiceNumber);
            Invoice.AppendChild(InvoiceDate);
            Invoice.AppendChild(BuyerId);
            Invoice.AppendChild(SellerId);
            Invoice.AppendChild(VoidDate);
            Invoice.AppendChild(VoidTime);
            Invoice.AppendChild(VoidReason);
            Invoice.AppendChild(Remark);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string invtemp = dr["CancelInvoiceNumber"].ToString().Trim();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        switch (dt.Columns[i].ColumnName)
                        {
                            case "VoidInvoiceNumber":
                                VoidInvoiceNumber.InnerText = dr[i].ToString().Trim();
                                break;
                            case "InvoiceDate":
                                InvoiceDate.InnerText = dr[i].ToString().Trim();
                                break;
                            case "BuyerId":
                                BuyerId.InnerText = dr[i].ToString().Trim();
                                break;
                            case "SellerId":
                                SellerId.InnerText = dr[i].ToString().Trim();
                                break;
                            case "VoidDate":
                                VoidDate.InnerText = dr[i].ToString().Trim();
                                break;
                            case "VoidTime":
                                VoidTime.InnerText = dr[i].ToString().Trim();
                                break;
                            case "VoidReason":
                                VoidReason.InnerText = dr[i].ToString().Trim();
                                break;
                            case "Remark":
                                if (dr[i].ToString().Trim() != "") Remark.InnerText = dr[i].ToString().Trim();
                                break;
                        }
                    }
                    ///結束存檔
                    Deces(Invoice);
                    //寫入檔案 
                    Li.Add(invtemp);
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
    }
}
