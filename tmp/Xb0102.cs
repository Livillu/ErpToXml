using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;
namespace ErpToXml
{
    class Xb0102
    {
        string ver = "B0102";
        static string[,] dbfield1 = {
            {"Remark","備註","200","@"}
            };
        static string[,] dbfield2 = {
            {"AllowanceNumber","折讓證明單號碼","16","@"},
            {"AllowanceDate","折讓證明單日期","10","@"},
            {"BuyerId","買方統一編號","10","@"},
            {"SellerId","賣方統一編號","10","@"},
            {"ReceiveDate","折讓證明單接收日","10","@"},
            {"ReceiveTime","折讓證明單接收時間)","8","@"},
            {"AllowanceType","折讓種類","1","0"}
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

        public string CheckDbField(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder(HasDbField(dt));
            if (errormsg.ToString() == "")
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["AllowanceNumber"].ToString().Trim();
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName;
                    switch (tmp)
                    {
                        case "AllowanceNumber":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單號碼不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length > 16) msg += tmp + "->折讓證明單號碼長度錯誤,";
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
                        case "ReceiveDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單接收日期不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->折讓證明單接收日期長度錯誤,";
                                if (!MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim())) msg += tmp + "->折讓證明單接收日期格式錯誤,";
                            }
                            break;
                        case "ReceiveTime":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單接收時間不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->折讓證明單接收時間長度錯誤,";
                                if (!MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim())) msg += tmp + "->折讓證明單接收時間期格式錯誤,";
                            }
                            break;
                        case "AllowanceType":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓種類不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 1) msg += tmp + "->折讓種類長度錯誤,";
                                if (!MigInfo.datainfo.CkAllowanceType(dr[tmp].ToString().Trim())) msg += tmp + "->折讓種類格式錯誤,";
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
            XmlElement Invoice = xdoc.CreateElement("AllowanceConfirm");
          
            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:"+ver+":3.1");

            XmlElement AllowanceNumber = xdoc.CreateElement("AllowanceNumber");
            XmlElement AllowanceDate = xdoc.CreateElement("AllowanceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement ReceiveDate = xdoc.CreateElement("ReceiveDate");
            XmlElement ReceiveTime = xdoc.CreateElement("ReceiveTime");
            XmlElement AllowanceType = xdoc.CreateElement("AllowanceType");
            XmlElement Remark = xdoc.CreateElement("Remark");
            Invoice.AppendChild(AllowanceNumber);
            Invoice.AppendChild(AllowanceDate);
            Invoice.AppendChild(BuyerId);
            Invoice.AppendChild(SellerId);
            Invoice.AppendChild(ReceiveDate);
            Invoice.AppendChild(ReceiveTime);
            Invoice.AppendChild(AllowanceType);
            Invoice.AppendChild(Remark);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string invtemp = dr["AllowanceNumber"].ToString().Trim();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        switch (dt.Columns[i].ColumnName)
                        {
                            case "AllowanceNumber":
                                AllowanceNumber.InnerText = dr[i].ToString().Trim();
                                break;
                            case "AllowanceDate":
                                AllowanceDate.InnerText = MigInfo.datainfo.ToXmlDate(dr[i].ToString());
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
                            case "AllowanceType":
                                AllowanceType.InnerText = dr[i].ToString().Trim();
                                break;
                            case "Remark":
                                if (dr[i].ToString().Trim() != "") Remark.InnerText = dr[i].ToString().Trim();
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
                    dc = new System.Data.DataColumn("AllowanceNumber", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 16;
                    break;
                case "AllowanceDate":
                    dc = new System.Data.DataColumn("AllowanceDate", System.Type.GetType("System.String"));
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
                case "AllowanceType":
                    dc = new System.Data.DataColumn("AllowanceType", System.Type.GetType("System.Int16"));
                    dc.AllowDBNull = false;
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
