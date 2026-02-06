using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;

namespace ErpToXml
{
    class Xe0401
    {
        string ver = "E0401";
        public static string[,] dbfield2 = {
            {"HeadBan","總公司統一編號","10","@"},
            {"BranchBan","分支機構統一編號","10","@"},
            {"InvoiceType","發票類別","2","0"},
            {"YearMonth","發票期別","5","@"},
            {"InvoiceTrack","發票字軌","2","@"},
            {"InvoiceBeginNo","發票起號","8","0"},
            {"InvoiceEndNo","發票迄號","8","0"},
            {"I_InvoiceBeginNo","發票起號","8","0"},
            {"I_InvoiceEndNo","發票迄號","8","0"},
            {"InvoiceBooklet","本組數","3","@"}
            };

        public static System.Data.DataColumn CreateDataColumn(string tmp)
        {
            System.Data.DataColumn dc = new System.Data.DataColumn();
            switch (tmp)
            {
                case "HeadBan":
                    dc = new System.Data.DataColumn("HeadBan", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;                    
                    break;
                case "BranchBan":
                    dc = new System.Data.DataColumn("BranchBan", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;                   
                    break;
                case "InvoiceType":
                    dc = new System.Data.DataColumn("InvoiceType", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 2;                    
                    break;
                case "YearMonth":
                    dc = new System.Data.DataColumn("YearMonth", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 5;                  
                    break;
                case "InvoiceTrack":
                    dc = new System.Data.DataColumn("InvoiceTrack", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 2;                   
                    break;
                case "InvoiceBeginNo":
                    dc = new System.Data.DataColumn("InvoiceBeginNo", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 8;                   
                    break;
                case "InvoiceEndNo":
                    dc = new System.Data.DataColumn("InvoiceEndNo", System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 8;
                    break;
                case "I_InvoiceBeginNo":
                    dc = new System.Data.DataColumn("I_InvoiceBeginNo", System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 8;                    
                    break;
                case "I_InvoiceEndNo":
                    dc = new System.Data.DataColumn("I_InvoiceEndNo", System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 8;                    
                    break;
                case "InvoiceBooklet":
                    dc = new System.Data.DataColumn("InvoiceBooklet", System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 10;                    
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
                    string InvoiceNumber = "", SequenceNumber = "", msg = "", SInvoiceNumber="";
                    InvoiceNumber = dr["HeadBan"].ToString().Trim();
                    SequenceNumber = dr["BranchBan"].ToString().Trim();
                    SInvoiceNumber = dr["I_InvoiceBeginNo"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName;
                        switch (tmp)
                        {
                            case "HeadBan":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->總公司統一編號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->總公司統一編號長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsString(dr[tmp].ToString().Trim().Substring(0, 2)) || !ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim().Substring(2, 8))) msg += tmp + "->總公司統一編號格式錯誤,";
                                }
                                break;
                            case "BranchBan":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->分支機構統一編號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->分支機構統一編號長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsString(dr[tmp].ToString().Trim().Substring(0, 2)) || !ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim().Substring(2, 8))) msg += tmp + "->分支機構統一編號格式錯誤,";
                                }
                                break;
                            case "InvoiceType":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票類別不得空白,";
                                else
                                {
                                    if (!ErpToXml.datatools.InvoiceType.Contains(dr["InvoiceType"].ToString().Trim())) msg += "InvoiceType->發票類別格式錯誤,";
                                }
                                break;
                            case "YearMonth":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票期別不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 5) msg += tmp + "->發票期別長度錯誤,";
                                    if (!ErpToXml.datatools.CkYearMonth(dr[tmp].ToString().Trim())) msg += tmp + "->發票期別格式錯誤,";
                                }
                                break;
                            case "InvoiceTrack":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票字軌不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 2) msg += tmp + "->發票字軌長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsString(dr[tmp].ToString().Trim())) msg += tmp + "->發票字軌格式錯誤,";
                                }
                                break;
                            case "InvoiceBeginNo":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票起號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票起號長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票起號期格式錯誤,";
                                }
                                break;
                            case "InvoiceEndNo":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票迄號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票迄號長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票迄號期格式錯誤,";
                                }
                                break;

                            case "I_InvoiceBeginNo":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票起號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票起號長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票起號期格式錯誤,";
                                }
                                break;
                            case "I_InvoiceEndNo":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票迄號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票迄號長度錯誤,";
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票迄號格式錯誤,";
                                }
                                break;
                            case "InvoiceBooklet":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->本組數不得空白,";
                                else
                                {
                                    if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->本組數格式錯誤,";
                                }
                                break;
                        }

                    }
                    if (msg != "") errormsg.AppendLine(InvoiceNumber + "[" + SequenceNumber + "] : [" + SInvoiceNumber + "] : " + msg);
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
            XmlElement Invoice = xdoc.CreateElement("BranchTrack");
            XmlElement Main = xdoc.CreateElement("Main");
            XmlElement Details = xdoc.CreateElement("Details");
            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

            XmlElement Main_HeadBan = xdoc.CreateElement("HeadBan");
            XmlElement Main_BranchBan = xdoc.CreateElement("BranchBan");
            XmlElement Main_YearMonth = xdoc.CreateElement("YearMonth");
            XmlElement Main_InvoiceTrack = xdoc.CreateElement("InvoiceTrack");
            XmlElement Main_InvoiceBeginNo = xdoc.CreateElement("InvoiceBeginNo");
            XmlElement Main_InvoiceEndNo = xdoc.CreateElement("InvoiceEndNo");
            XmlElement Main_InvoiceType = xdoc.CreateElement("InvoiceType");

            Main.AppendChild(Main_HeadBan);
            Main.AppendChild(Main_BranchBan);
            Main.AppendChild(Main_YearMonth);
            Main.AppendChild(Main_InvoiceTrack);
            Main.AppendChild(Main_InvoiceBeginNo);
            Main.AppendChild(Main_InvoiceEndNo);
            Main.AppendChild(Main_InvoiceType);
           
            Invoice.AppendChild(Main);
            Invoice.AppendChild(Details);

            if (dt != null && dt.Rows.Count > 0)
            {
                int index = 1;
                string invtemp = "";
                List<XmlElement> ProductItems = new List<XmlElement>();
                foreach (DataRow dr in dt.Rows)
                {
                    if (invtemp != dr["BranchBan"].ToString().Trim())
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
                            Details.RemoveAll();
                        }
                        invtemp = dr["BranchBan"].ToString().Trim();

                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            switch (dt.Columns[i].ColumnName)
                            {
                                case "HeadBan":
                                    Main_HeadBan.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "BranchBan":
                                    Main_BranchBan.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "YearMonth":
                                    Main_YearMonth.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "InvoiceTrack":
                                    Main_InvoiceTrack.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "InvoiceBeginNo":
                                    Main_InvoiceBeginNo.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "InvoiceEndNo":
                                    Main_InvoiceEndNo.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "InvoiceType":
                                    Main_InvoiceType.InnerText = dr[i].ToString().Trim();
                                    break;                               
                            }
                        }
                    }
                    XmlElement BranchTrackItem = xdoc.CreateElement("BranchTrackItem");
                    XmlElement BranchTrackItem_InvoiceBeginNo = xdoc.CreateElement("InvoiceBeginNo");
                    XmlElement BranchTrackItem_InvoiceEndNo = xdoc.CreateElement("InvoiceEndNo");
                    XmlElement BranchTrackItem_InvoiceBooklet = xdoc.CreateElement("InvoiceBooklet");

                    BranchTrackItem.AppendChild(BranchTrackItem_InvoiceBeginNo);
                    BranchTrackItem.AppendChild(BranchTrackItem_InvoiceEndNo);
                    BranchTrackItem.AppendChild(BranchTrackItem_InvoiceBooklet);
                    ProductItems.Add(BranchTrackItem);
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
  
    }
}
