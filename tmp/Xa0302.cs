using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;
namespace ErpToXml
{
    class Xa0302
    {
        string ver = "B0002";
        static string[,] dbfield1 = {
            {"Remark","備註","200","@"}
            };
        static string[,] dbfield2 = {
            {"RejectInvoiceNumber","作廢發票號碼","10","@"},
            {"InvoiceDate","發票日期","10","@"},
            {"BuyerId","買方統一編號","10","@"},
            {"SellerId","賣方統一編號","10","@"},
            {"RejectDate","發票作廢日期","10","@"},
            {"RejectTime","發票作廢時間","8","@"}
            };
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


        public string CheckDbField(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder(HasDbField(dt));
            if (errormsg.ToString() == "")
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["RejectInvoiceNumber"].ToString().Trim();
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName;
                    string errorstring = "";
                    switch (tmp)
                    {
                        case "RejectInvoiceNumber":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢發票號碼不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->作廢發票號碼長度錯誤,";
                                if (!MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString())) msg += tmp + "->退回(拒收)發票號碼格式錯誤,";
                            }
                            break;
                        case "InvoiceDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                            else
                            {
                                errorstring=MigInfo.datainfo.CkIsDate(dr[tmp].ToString());
                                if (errorstring != "") msg += tmp + errorstring;
                             }
                            break;
                        case "BuyerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->買方統一編號長度錯誤,";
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
                        case "RejectDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢發票日期不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->作廢發票日期長度錯誤,";
                                if (!MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim())) msg += tmp + "->作廢發票日期格式錯誤,";
                            }
                            break;
                        case "RejectTime":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢發票時間不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->作廢發票時間長度錯誤,";
                                if (!MigInfo.datainfo.CkIsTime(dr[tmp].ToString())) msg += tmp + "->作廢發票時間期格式錯誤,";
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
            XmlElement Invoice = xdoc.CreateElement("RejectInvoiceConfirm");

            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:"+ver+":3.1");

            XmlElement RejectInvoiceNumber = xdoc.CreateElement("RejectInvoiceNumber");
            XmlElement InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement RejectDate = xdoc.CreateElement("RejectDate");
            XmlElement RejectTime = xdoc.CreateElement("RejectTime");
            XmlElement Remark = xdoc.CreateElement("Remark");
            Invoice.AppendChild(RejectInvoiceNumber);
            Invoice.AppendChild(InvoiceDate);
            Invoice.AppendChild(BuyerId);
            Invoice.AppendChild(SellerId);
            Invoice.AppendChild(RejectDate);
            Invoice.AppendChild(RejectTime);
            Invoice.AppendChild(Remark);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string invtemp = dr["RejectInvoiceNumber"].ToString().Trim();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        switch (dt.Columns[i].ColumnName)
                        {
                            case "RejectInvoiceNumber":
                                RejectInvoiceNumber.InnerText = dr[i].ToString().Trim();
                                break;
                            case "InvoiceDate":
                                InvoiceDate.InnerText = MigInfo.datainfo.ToXmlDate(dr[i].ToString());
                                break;
                            case "BuyerId":
                                BuyerId.InnerText = dr[i].ToString().Trim();
                                break;
                            case "SellerId":
                                SellerId.InnerText = dr[i].ToString().Trim();
                                break;
                            case "CancelDate":
                                RejectDate.InnerText = MigInfo.datainfo.ToXmlDate(dr[i].ToString());
                                break;
                            case "ReceiveTime":
                                RejectTime.InnerText = dr[i].ToString().Trim();
                                break;
                            case "Remark":
                                if (dr[i].ToString().Trim() != "") Remark.InnerText = dr["i"].ToString().Trim();
                                break;
                        }
                    }
                    ///結束存檔
                    Deces(Invoice);
                    Li.Add(invtemp);
                    //寫入檔案  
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

        public static System.Data.DataColumn CreateDataColumn(string tmp)
        {
            System.Data.DataColumn dc = new System.Data.DataColumn();
            switch (tmp)
            {
                case "RejectInvoiceNumber":
                    dc = new System.Data.DataColumn("RejectInvoiceNumber", System.Type.GetType("System.String"));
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
                case "RejectDate":
                    dc = new System.Data.DataColumn("RejectDate", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;

                    break;
                case "RejectTime":
                    dc = new System.Data.DataColumn("RejectTime", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 8;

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
       
    }
}
