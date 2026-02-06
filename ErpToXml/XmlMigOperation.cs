using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;
namespace XmlMigOperation
{
    public class MigDoSomething
    {
        public XmlDocument GetHeadMig(string RootEmentName, string migstring, string migver)
        {
            XmlDocument xdoc = new System.Xml.XmlDocument();
            XmlDeclaration xmldecl;
            xmldecl = xdoc.CreateXmlDeclaration("1.0", "utf-8", null);
            XmlElement labelname = xdoc.CreateElement(RootEmentName);
            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", "http://www.w3.org/2001/XMLSchema-instance");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + migstring + ":" + migver + " " + migstring + ".xsd"; 
            labelname.Attributes.Append(attr);
            labelname.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + migstring + ":" + migver);
            xdoc.AppendChild(labelname);
            xdoc.InsertBefore(xmldecl, labelname);
            return xdoc;
        }
    }
    class XmlMigOperation
    {
        //共用變數
        public static string jsonDir = @"./jsonfileds/";
        public static string logDir = @"./log/";
        //共用函數
        public static string JsonUpdateFtp(string jsonFiledName,string jsonstring,int kind)
        {
            string msg = "";
            switch(kind)
            {
                case 0: //寫入檔案傳送FTP
                    string newjsonname = jsonDir + jsonFiledName;
                    System.IO.File.WriteAllText(newjsonname, jsonstring, Encoding.UTF8);
                    MigInfo.network.ftp ftp = new MigInfo.network.ftp();
                    msg = ftp.upload(jsonFiledName, newjsonname);
                    break;
                case 1: //使用JsonString傳送FTP
                    byte[] bytes = new byte[jsonstring.Length * sizeof(char)];
                    System.Buffer.BlockCopy(jsonstring.ToCharArray(), 0, bytes, 0, bytes.Length);
                    MigInfo.network.ftp ftp1 = new MigInfo.network.ftp();
                    msg = ftp1.upload(bytes,jsonFiledName);
                    break;
                case 3: //直接寫入目標檔案
                    string jsonPath = jsonDir + jsonFiledName;
                    System.IO.File.WriteAllText(jsonPath, jsonstring, Encoding.UTF8);
                    break;
            }
            return msg;
        }

        public static string GetFieldPath(string migstring)
        {
            string dir = @".\UpCast\B2BEXCHANGE\A0101\SRC";
            switch (migstring)
            {
                case "A0101":
                case "A0102":
                case "B0101":
                case "B0102":
                case "A0201":
                case "A0202":
                case "B0201":
                case "B0202":
                case "A0301":
                case "A0302":
                    dir = @".\UpCast\B2BEXCHANGE\"+migstring+@"\SRC\";
                    break;
                case "A0401":
                case "B0401":
                case "A0501":
                case "B0501":
                case "A0601":
                    dir = @".\UpCast\B2BSTORAGE\" + migstring + @"\SRC\";
                    break;
                case "C0401":
                case "C0501":
                case "C0701":
                case "D0401":
                case "D0501":
                    dir = @".\UpCast\B2CSTORAGE\" + migstring + @"\SRC\";
                    break;
                case "E0401":
                case "E0402":
                //case "E0501":
                    dir = @".\UpCast\B2PMESSAGE\" + migstring + @"\SRC\";
                    break;
            }
            
            return dir;
        }
        public static void WriteErrorLog(string msg)
        {
            string path = logDir + DateTime.Today.ToString("yyyyMMdd") + ".log";
            System.IO.FileInfo fi = new System.IO.FileInfo(path);
            System.IO.StreamWriter sw;
            if (fi.Exists) sw = fi.AppendText();
            else sw = fi.CreateText();
            sw.Write(msg);
            sw.Flush();
            sw.Close();
            sw.Dispose();
        }
        private static string ReadErrorLog(string date)
        {
            string msg = "";
            System.IO.FileInfo fi = new System.IO.FileInfo(date + ".log");
            System.IO.StreamReader sr = null;
            if (fi.Exists)
            {
                fi.OpenRead();
                sr = fi.OpenText();
                msg = sr.ReadToEnd();
            }
            sr.Close();
            sr.Dispose();
            return msg;
        }
        //移除空白 XML 資料
        public static void Deces(XmlElement mxel)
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
                    string tmpi = tmpx.InnerText.Trim();
                    if (tmpi == "") lx.Add(tmpx);
                }
            }
            foreach (XmlElement sy in lx)
            {
                mxel.RemoveChild(sy);
            }
        }
        //XML DataTable Struct
        public static System.Data.DataTable CreateTable(string migstring)
        {
            System.Data.DataTable dt = null;
            switch (migstring)
            {
                case "A0101":
                case "A0401":
                    dt = A0101.CreateTable();
                    break;
                case "A0102":
                    dt = A0102.CreateTable();
                    break;
                case "B0101":
                    dt = B0101.CreateTable();
                    break;
                case "B0102":
                    dt = B0102.CreateTable();
                    break;
                case "A0201":
                    dt = A0201.CreateTable();
                    break;
                case "A0202":
                    dt = A0202.CreateTable();
                    break;
                case "B0201":
                    dt = B0201.CreateTable();
                    break;
                case "B0202":
                    dt = B0202.CreateTable();
                    break;
                case "A0301":
                    dt = A0301.CreateTable();
                    break;
                case "A0302":
                    dt = A0302.CreateTable();
                    break;
                case "C0401":
                    dt = C0401.CreateTable();
                    break;
                case "C0701":
                    dt = C0701.CreateTable();
                    break;
                case "E0402":
                    dt = E0402.CreateTable();
                    break;
                case "E0401":
                    dt = E0401.CreateTable();
                    break;
            }
            return dt;
        }
        public static string CheckDbField(string ColumnName, string value, string migstring)
        {
            string msg = "";
            switch (migstring)
            {
                case "A0101":
                case "A0401":
                    msg = A0101.CheckDbField(ColumnName, value);
                    break;
                case "B0101":
                case "B0401":
                    msg = B0101.CheckDbField(ColumnName, value);
                    break;
                case "B0102":
                    msg = B0102.CheckDbField(ColumnName, value);
                      break;
                case "A0201":
                case "A0501":
                case "C0501":
                      msg = A0201.CheckDbField(ColumnName, value);
                    break;
                case "B0201":
                case "B0501":
                    msg = B0201.CheckDbField(ColumnName, value);
                    break;
                case "B0202":
                    msg = B0202.CheckDbField(ColumnName, value);
                    break;
                case "A0301":
                case "A0601":
                    msg = A0301.CheckDbField(ColumnName, value);
                    break;
                case "C0701":
                    msg = C0701.CheckDbField(ColumnName, value);
                    break;
                case "E0402":
                    msg = E0402.CheckDbField(ColumnName, value);
                    break;
            }
            return msg;
        }
        //檢查必要欄位傳回標準 TABLE
        public static System.Data.DataTable CheckMustFields(System.Data.DataTable dt, string migstring)
        {
            System.Text.StringBuilder msg = new StringBuilder("");
            switch (migstring)
            {
                case "A0101":
                    break;
                case "A0401":
                    break;
                //case "A0102":
                //    msg = A0102.CheckDbFields(dt);
                //    break;
                case "B0101":
                case "B0401":
                    migstring = "B0101";
                    break;
                //case "B0102":
                //    msg = B0102.CheckDbFields(dt);
                //    break;
                case "A0201":
                case "A0501":
                    migstring = "A0201";
                    break;
                //case "A0202":
                //    msg = A0202.CheckDbFields(dt);
                //    break;
                case "B0201":
                case "B0501":
                    migstring = "B0201";
                    break;
                //case "B0202":
                //    msg = B0202.CheckDbFields(dt);
                //    break;
                //case "A0301":
                //case "A0601":
                //    msg = A0301.CheckDbFields(dt);
                //    break;
                //case "A0302":
                //    msg = A0302.CheckDbFields(dt);
                //    break;
                //case "C0401":
                //    msg = C0401.CheckDbFields(dt);
                //    break;
                //case "C0701":
                //    msg = C0701.CheckDbFields(dt);
                //    break;
                //case "E0401":
                //    msg = E0401.CheckDbFields(dt);
                //    break;
                //case "E0402":
                //    msg = E0402.CheckDbFields(dt);
                //    break;
            }
            //必要欄位
            System.Data.SQLite.SQLiteConnection scn = new System.Data.SQLite.SQLiteConnection("Data source=companyconfig.db");
            System.Data.SQLite.SQLiteCommand scmd = new System.Data.SQLite.SQLiteCommand("select * from mig301 where mi_id='" + migstring + "' AND mi_check=1 order by mi_sort;", scn);
            scmd.Connection.Open();
            System.Data.SQLite.SQLiteDataReader sdr = scmd.ExecuteReader();
            System.Data.DataTable dt1 = new System.Data.DataTable();
            dt1.Load(sdr);
            scmd.Connection.Close();
            List<string[]> fieldsname = new List<string[]>();
            foreach (System.Data.DataRow dr in dt1.Rows)
            {
                string[] tmp = { dr["mi_name"].ToString(), dr["mi_cname"].ToString() };
                if (Convert.ToBoolean(dr["mi_master"])) fieldsname.Add(tmp);
            }

            foreach(string[] field in fieldsname)
            {
                bool hascolumn = false;
                foreach(DataColumn dc in dt.Columns)
                {
                    if (field[0] == dc.ColumnName)
                    {
                        hascolumn = true;
                        break;
                    }
                   
                }
                if (!hascolumn) msg.AppendLine(field[1] + "["+field[0]+"]:必要欄位不存在!!!!");
            }
            //轉入標準資料表
            if (msg.ToString() == "")
            {
                //DataTable空表格結構
                System.Data.DataTable desdt = CreateTable(migstring);
                StringBuilder errorsb = new StringBuilder("");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //try
                    //{
                        System.Data.DataRow dedr = desdt.NewRow();
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {

                            string coloumnName = dt.Columns[j].ColumnName;
                            string columon = dt.Rows[i][j].ToString();
                            dedr[coloumnName] = columon;
                            //string tmperror = CheckDbField(coloumnName, columon, migstring);
                            //if (tmperror == "") dedr[coloumnName] = columon;
                            //else errorsb.AppendLine(tmperror);
                        }
                        desdt.Rows.Add(dedr);
                    //}
                    //catch { errorsb.AppendLine(); }
                }
                //test
                if (errorsb.ToString().Trim() != "")
                {
                    System.Windows.Forms.MessageBox.Show(errorsb.ToString());
                    desdt=null;
                }
                //
                return desdt;
            }
            else
            {
                System.Windows.Forms.MessageBox.Show(msg.ToString());
                return null;
            }

        }
        //檢查資料格式
        public static ErpToXml.msgIfo CheckDbFields(System.Data.DataTable dt, string migstring)
        {
            ErpToXml.msgIfo msg = new ErpToXml.msgIfo();
            switch (migstring)
            {
                case "A0101":
                    msg = A0101.CheckDbFields(dt, migstring);
                    break;
                case "A0401":
                    msg = A0401.CheckDbFields(dt, migstring);
                    break;
                //case "A0102":
                //    msg = A0102.CheckDbFields(dt);
                //    break;
                case "B0101":
                case "B0401":
                    msg = B0101.CheckDbFields(dt);
                    break;
                //case "B0102":
                //    msg = B0102.CheckDbFields(dt);
                //    break;
                case "A0201":
                case "A0501":
                      msg = A0201.CheckDbFields(dt);
                    break;
                //case "A0202":
                //    msg = A0202.CheckDbFields(dt);
                //    break;
                case "B0201":
                case "B0501":
                    msg = B0201.CheckDbFields(dt);
                    break;
                //case "B0202":
                //    msg = B0202.CheckDbFields(dt);
                //    break;
                //case "A0301":
                //case "A0601":
                //    msg = A0301.CheckDbFields(dt);
                //    break;
                //case "A0302":
                //    msg = A0302.CheckDbFields(dt);
                //    break;
                //case "C0401":
                //    msg = C0401.CheckDbFields(dt);
                //    break;
                //case "C0701":
                //    msg = C0701.CheckDbFields(dt);
                //    break;
                //case "E0401":
                //    msg = E0401.CheckDbFields(dt);
                //    break;
                //case "E0402":
                //    msg = E0402.CheckDbFields(dt);
                //    break;
            }
            return msg;
        }
        //
        public static ErpToXml.msgIfo CheckAllDatatable(System.Data.DataTable dt, string MigName)
        {
            ErpToXml.msgIfo msginfo = new ErpToXml.msgIfo();
            DataTable dts = XmlMigOperation.CheckMustFields(dt, MigName);
            if (dts != null)
            {
                msginfo = XmlMigOperation.CheckDbFields(dts, MigName);
                if (msginfo.errorCount ==0)
                {
                    string tmpmsg = XmlMigOperation.DataTableToJson(dts, MigName);
                    if(string.IsNullOrEmpty(tmpmsg.Trim()))
                    {
                        msginfo.errorCount = -1;
                        msginfo.msg.Add("資料傳送錯誤!!!" + tmpmsg);
                    }
                }
            }
            else
            {
                msginfo.errorCount = -1;
                msginfo.msg.Add("查無資料!!!");
            }
            return msginfo;
        }
        /// <summary>
        /// 設定MIG範例格式
        /// </summary>
        /// <param name="cbs">MIG欄位名稱</param>
        /// <param name="migstring">MIG表單名稱</param>
        public static void SetSample(System.Collections.Generic.List<System.Windows.Forms.CheckBox> cbs, string migstring)
        {
            System.Data.SQLite.SQLiteConnection scn = new System.Data.SQLite.SQLiteConnection("Data source=companyconfig.db");
            System.Data.SQLite.SQLiteCommand scmd = new System.Data.SQLite.SQLiteCommand("", scn);
            scmd.Connection.Open();
            foreach (System.Windows.Forms.CheckBox cl in cbs)
            {
                if (cl.Enabled)
                {
                    string mi_check = cl.Checked ? "1" : "0";
                    string mi_name = cl.Name;
                    string sql = "update mig301 set mi_check =" + mi_check + " where mi_id='" + migstring + "' AND mi_name='" + mi_name + "';";
                    scmd.CommandText = sql;
                    scmd.ExecuteNonQuery();
                }
            }
            scmd.Connection.Close();
        }

        /// <summary>
        /// XML範例檔建立
        /// </summary>
        /// <param name="FileName">XML範例檔名稱</param>
        /// <param name="migstring">MIG表單名稱</param>
        public static string CreateExcelSample(string FileName, string migstring)
        {
            try
            {
                System.Data.SQLite.SQLiteConnection scn = new System.Data.SQLite.SQLiteConnection("Data source=companyconfig.db");
                System.Data.SQLite.SQLiteCommand scmd = new System.Data.SQLite.SQLiteCommand("select * from mig301 where mi_id='" + migstring + "' AND mi_check=1 order by mi_sort;", scn);
                scmd.Connection.Open();
                System.Data.SQLite.SQLiteDataReader sdr = scmd.ExecuteReader();
                System.Data.DataTable dt = new System.Data.DataTable();
                dt.Load(sdr);
                System.IO.FileInfo newFile = new System.IO.FileInfo(@FileName);

                using (OfficeOpenXml.ExcelPackage package = new OfficeOpenXml.ExcelPackage(newFile))
                {
                    OfficeOpenXml.ExcelWorksheet worksheet = package.Workbook.Worksheets.Add(migstring);
                    worksheet.Protection.IsProtected = true;

                    List<MigInfo.datainfo.dbfield> dfs = new List<MigInfo.datainfo.dbfield>();
                    int index = 0;
                    foreach (System.Data.DataRow dr in dt.Rows)
                    {
                        index++;
                        string name = dr["mi_name"].ToString();
                        string cname = dr["mi_cname"].ToString();
                        int len = Convert.ToInt16(dr["mi_len"]);
                        string format = dr["mi_format"].ToString();
                        worksheet.Cells[1, index].Value = name;
                        worksheet.Cells[2, index].Value = cname;
                        MigInfo.datainfo.dbfield df = new MigInfo.datainfo.dbfield();
                        df.name = name;
                        df.cname = cname;
                        df.len = len;
                        df.formate = format;
                        dfs.Add(df);
                    }
                    if (index > 0)
                    {
                        for (int i = 0; i < dfs.Count; i++)
                        {
                            worksheet.Column(i + 1).Style.Numberformat.Format = dfs[i].formate;
                            worksheet.Column(i + 1).AutoFit();
                            worksheet.Column(i + 1).Style.Locked = false;
                        }
                        worksheet.Cells[1, 1, worksheet.Dimension.End.Row, worksheet.Dimension.End.Column].Style.Locked = true;
                        package.SaveAs(newFile);
                    }
                }
                scmd.Connection.Close();
                return "";
            }
            catch (Exception e) { return e.Message; }
        }

        /// <summary>
        /// EXCEL檔轉出 DataTable
        /// </summary>
        /// <param name="FileName">EXCEL檔名稱</param>
        /// <param name="migstring">MIG表單名稱</param>
        /// <returns></returns>
        public static ErpToXml.msgIfo ExcelToDatatable(string FileName, string migstring)
        {
            //DataTable空表格結構
            System.Data.DataTable dt = CreateTable(migstring);
            ErpToXml.msgIfo msginfo = new ErpToXml.msgIfo();
            List<string> msg = new List<string>();
            //必要欄位
            System.Data.SQLite.SQLiteConnection scn = new System.Data.SQLite.SQLiteConnection("Data source=companyconfig.db");
            System.Data.SQLite.SQLiteCommand scmd = new System.Data.SQLite.SQLiteCommand("select * from mig301 where mi_id='" + migstring + "' AND mi_check=1 order by mi_sort;", scn);
            scmd.Connection.Open();
            System.Data.SQLite.SQLiteDataReader sdr = scmd.ExecuteReader();
            System.Data.DataTable dt1 = new System.Data.DataTable();
            dt1.Load(sdr);
            List<string[]> fieldsname = new List<string[]>();
            foreach (System.Data.DataRow dr in dt1.Rows)
            {
                string[] tmp = { dr["mi_name"].ToString(), dr["mi_cname"].ToString() };
                if (Convert.ToBoolean(dr["mi_master"])) fieldsname.Add(tmp);
            }
            scmd.Connection.Close();

            //載入EXCEL
            System.IO.FileInfo newFile = new System.IO.FileInfo(@FileName);
            if (newFile.Exists)
            {
                using (OfficeOpenXml.ExcelPackage package = new OfficeOpenXml.ExcelPackage(newFile))
                {
                    OfficeOpenXml.ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                    int rows = worksheet.Dimension.End.Row;
                    int cell = worksheet.Dimension.End.Column;
                    if (rows > 2)
                    {
                        //檢查必要欄位
                        foreach (string[] xfield in fieldsname)
                        {
                            bool hasrow = false;
                            string xname = xfield[0];
                            for (int cellindex = 0; cellindex < cell; cellindex++)
                            {
                                if (xname == worksheet.Cells[1, cellindex + 1].Value.ToString())
                                {
                                    hasrow = true;
                                }
                            }
                            if (!hasrow) msg.Add(DateTime.Now.ToString("yyyy-MM=dd hh:mm:ss") +"  "+xfield[1]+ "必要欄位[" + xname + "]不存在！！！");
                        }

                        //EXCEL資料匯入Table
                        if (msg.Count == 0)
                        {
                            for (int i = 3; i <= rows; i++)
                            {
                                System.Data.DataRow dr = dt.NewRow();
                                for (int j = 1; j <= cell; j++)
                                {
                                    try
                                    {
                                        string coloumnName = worksheet.Cells[1, j ].Value.ToString();
                                        string columon = worksheet.Cells[i , j ].Value.ToString();
                                        dr[coloumnName] = columon;
                                    }
                                    catch { msg.Add("欄位名稱:" + worksheet.Cells[1, j].Value.ToString() + "/t欄位值:" + worksheet.Cells[i, j].Value.ToString()+"匯入失敗 !!!"); }
                                }
                                dt.Rows.Add(dr);
                            }
                        }
                        //Datatable資料內容驗證
                        if (msg.Count == 0)
                        {
                            msginfo = XmlMigOperation.CheckDbFields(dt, migstring);
                            if (msginfo.errorCount == 0)
                            {
                                string tmpmsg = XmlMigOperation.DataTableToJson(dt, migstring);
                                if (string.IsNullOrEmpty(tmpmsg.Trim()))
                                {
                                    msginfo.errorCount = -1;
                                    msginfo.msg.Add("資料傳送錯誤!!!" + tmpmsg);
                                }
                            }                 
                        }                        
                    }
                    else msg.Add("匯入檔無資料或資料異常,匯入失敗 !!!"); 
                }
            }
            return msginfo;
        }

        
        ///千筆測試       
        public static string DataTableToExcel(System.Data.DataTable dt, string FileName, string migstring,int invmuber,string yearmoth,string prifix)
        {
            //取得EXCEL全部欄位名稱
            //DataTable空表格結構
            int excel_no = 3;
            string msg = "";
            try
            {
                //載入EXCEL
                System.IO.FileInfo newFile = new System.IO.FileInfo(@FileName);
                if (newFile.Exists)
                {
                    using (OfficeOpenXml.ExcelPackage package = new OfficeOpenXml.ExcelPackage(newFile))
                    {
                        OfficeOpenXml.ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                        int cell = worksheet.Dimension.End.Column;
                        string trueInvoiceNumber = "";
                        foreach (System.Data.DataRow dr in dt.Rows)
                        {
                            //取出TABLE欄位名稱、值放入fieldsname
                            List<string[]> fieldsname = new List<string[]>();
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                string[] tmp = { dt.Columns[i].ToString(), dr[i].ToString() };                              
                                fieldsname.Add(tmp);
                            }
                            //新增資料到EXCEL檔
                            if (fieldsname.Count > 0)
                            {                                
                                foreach (string[] xfield in fieldsname)
                                {
                                    for (int i = 1; i <= cell; i++)
                                    {
                                        //取出EXCEL欄位名稱
                                        string xlsSriong = worksheet.Cells[1, i].Value.ToString().Trim();
                                        if (xlsSriong == xfield[0])
                                        {                                            
                                            if (xfield[0] == "InvoiceNumber")
                                            {
                                                if (trueInvoiceNumber != "" && trueInvoiceNumber != xfield[1] )
                                                {
                                                    invmuber++;
                                                }
                                                trueInvoiceNumber = xfield[1];
                                                xfield[1] = prifix + invmuber.ToString();
                                            }
                                            if (xfield[0] == "InvoiceDate")
                                            {
                                                xfield[1] = yearmoth;
                                            }
                                            worksheet.Cells[excel_no, i].Value = xfield[1];
                                            break;
                                        }
                                    }
                                }
                                excel_no++;
                            }
                        }
                        package.SaveAs(newFile);
                    }
                    msg = "EXCEL全部欄位轉檔成功.....";
                }
            }
            catch (Exception e) { msg = e.Message; }
            return msg;
        }

        /// <summary>
        /// DataTable檔轉出 EXCEL 
        /// </summary>
        /// <param name="FileName">EXCEL檔名稱</param>
        /// <param name="migstring">MIG表單名稱</param>
        /// <returns></returns>
        public static string DataTableToExcel(System.Data.DataTable dt, string FileName, string migstring)
        {
            //取得EXCEL全部欄位名稱
            //DataTable空表格結構
            int excel_no = 3;
            string msg = "";
            try
            {
                //載入EXCEL
                System.IO.FileInfo newFile = new System.IO.FileInfo(@FileName);
                if (newFile.Exists)
                {
                    using (OfficeOpenXml.ExcelPackage package = new OfficeOpenXml.ExcelPackage(newFile))
                    {
                        OfficeOpenXml.ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                        int cell = worksheet.Dimension.End.Column;
                        foreach (System.Data.DataRow dr in dt.Rows)
                        {
                            //取出TABLE欄位名稱、值放入fieldsname
                            List<string[]> fieldsname = new List<string[]>();
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                string[] tmp = { dt.Columns[i].ToString(), dr[i].ToString() };
                                fieldsname.Add(tmp);
                            }
                            //新增資料到EXCEL檔
                            if (fieldsname.Count > 0)
                            {
                                foreach (string[] xfield in fieldsname)
                                {
                                    for (int i = 1; i <= cell; i++)
                                    {
                                        //取出EXCEL欄位名稱
                                        string xlsSriong = worksheet.Cells[1, i].Value.ToString().Trim();
                                        if (xlsSriong == xfield[0])
                                        {
                                            worksheet.Cells[excel_no, i].Value = xfield[1];
                                            break;
                                        }
                                    }
                                }
                                excel_no++;
                            }
                        }
                        package.SaveAs(newFile);
                    }
                    msg = "EXCEL全部欄位轉檔成功.....";
                }                
            }
            catch (Exception e) { msg=e.Message; }
            return msg;
        }

        /// <summary>
        /// DataTable轉成Json
        /// </summary>
        /// <param name="dt">資料表</param>
        /// <param name="migstring">MIG表單名稱</param>
        /// <returns></returns>
        public static string DataTableToJson(System.Data.DataTable dt, string migstring)
        {
            string jsonstring = "";
            switch(migstring)
            {
                case "A0101" :
                    jsonstring=A0101.DataTableToJson(dt);
                    break;
                case "A0401":
                    jsonstring = A0401.DataTableToJson(dt);
                    break;
                case "A0501":
                    jsonstring = A0501.DataTableToJson(dt);
                    break;
                case "A0601":
                    jsonstring = A0601.DataTableToJson(dt);
                    break;
                case "A0102":
                    jsonstring = A0102.DataTableToJson(dt);
                    break;
                case "B0101":
                    jsonstring = B0101.DataTableToJson(dt);
                    break;
                case "B0102":
                    jsonstring = B0102.DataTableToJson(dt);
                    break;
                case "A0201":
                    jsonstring = A0201.DataTableToJson(dt);
                    break;
                case "A0202":
                    jsonstring = A0202.DataTableToJson(dt);
                    break;
                case "B0201":
                    jsonstring = B0201.DataTableToJson(dt);
                    break;
                case "B0501":
                    jsonstring = B0501.DataTableToJson(dt);
                    break;
                case "B0401":
                    jsonstring = B0401.DataTableToJson(dt);
                    break;               
                case "B0202":
                    jsonstring = B0202.DataTableToJson(dt);
                    break;
                case "A0301":
                    jsonstring = A0301.DataTableToJson(dt);
                    break;
                case "A0302":
                    jsonstring = A0302.DataTableToJson(dt);
                    break;
                case "C0401":
                    jsonstring = C0401.DataTableToJson(dt);
                    break;
                case "C0501":
                    jsonstring = C0501.DataTableToJson(dt);
                    break;
                case "C0701":
                    jsonstring = C0701.DataTableToJson(dt);
                    break;
                case "D0401":
                    jsonstring = D0401.DataTableToJson(dt);
                    break;
                case "D0501":
                    jsonstring = D0501.DataTableToJson(dt);
                    break;
                case "E0402":
                    jsonstring = E0402.DataTableToJson(dt);
                    break;
                case "E0401":
                    jsonstring = E0401.DataTableToJson(dt);
                    break;
            }           
            return jsonstring;
        }

        /// <summary>
        /// Json轉成XML
        /// </summary>
        /// <param name="dt">資料表</param>
        /// <param name="migstring">MIG表單名稱</param>
        /// <returns></returns>
        public static string JsonToXml(string json, string migstring)
        {
            string msg = "";
            switch (migstring)
            {
                case "A0101":
                    msg=A0101.JsonToXml(json);
                    break;
                case "A0102":
                    msg = A0102.JsonToXml(json);
                    break;
                case "B0101":
                    B0101.JsonToXml(json);
                    break;
                case "B0102":
                    msg = B0102.JsonToXml(json);
                    break;
                case "A0201":
                    msg = A0201.JsonToXml(json);
                    break;
                case "A0202":
                    msg = A0202.JsonToXml(json);
                    break;
                case "B0201":
                    B0201.JsonToXml(json);
                    break;
                case "B0202":
                    B0202.JsonToXml(json);
                    break;
                case "A0301":
                    msg = A0301.JsonToXml(json);
                    break;
                case "A0302":
                    msg = A0302.JsonToXml(json);
                    break;
                case "A0401":
                    msg=A0401.JsonToXml(json);
                    break;
                case "A0501":
                    A0501.JsonToXml(json);
                    break;
                case "B0401":
                    msg = B0401.JsonToXml(json);
                    break;
                case "C0401":
                    C0401.JsonToXml(json);
                    break;
                case "B0501":
                    B0501.JsonToXml(json);
                    break;
                case "C0501":
                    C0501.JsonToXml(json);
                    break;
                case "A0601":
                    A0601.JsonToXml(json);
                    break;
                case "C0701":
                    C0701.JsonToXml(json);
                    break;
                case "D0401":
                    D0401.JsonToXml(json);
                    break;
                case "D0501":
                    D0501.JsonToXml(json);
                    break;
                case "E0402":
                    E0402.JsonToXml(json);
                    break;
            }
            return msg;
        }
  }
    class A0101
    {
        static string ver = "A0101";       
        public class ClassToJson
        {
            public partial class Invoice
            {
                //public Main Main { get; set; }
                //public DetailsProductItem[] DetailsProductItem;
                //public Amount Amount { get; set; }
                
                private Main mainField;

                private DetailsProductItem[] detailsField;

                private Amount amountField;

                /// <remarks/>
                public Main Main
                {
                    get
                    {
                        return this.mainField;
                    }
                    set
                    {
                        this.mainField = value;
                    }
                }

                public DetailsProductItem[] Details
                {
                    get
                    {
                        return this.detailsField;
                    }
                    set
                    {
                        this.detailsField = value;
                    }
                }

                /// <remarks/>
                public Amount Amount
                {
                    get
                    {
                        return this.amountField;
                    }
                    set
                    {
                        this.amountField = value;
                    }
                }
            }
            public partial class Main
            {

                private string invoiceNumberField;

                private string invoiceDateField;

                private string invoiceTimeField;

                private MainSeller sellerField;

                private MainBuyer buyerField;

                private string checkNumberField;

                private string buyerRemarkField;

                private string mainRemarkField;

                private string customsClearanceMarkField;

                private string categoryField;

                private string relateNumberField;

                private string invoiceTypeField;

                private string groupMarkField;

                private string donateMarkField;

                private byte[] attachmentField;

                private string BondedAreaConfirmField;

                /// <remarks/>
                public string InvoiceNumber
                {
                    get
                    {
                        return this.invoiceNumberField;
                    }
                    set
                    {
                        this.invoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceDate
                {
                    get
                    {
                        return this.invoiceDateField;
                    }
                    set
                    {
                        this.invoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceTime
                {
                    get
                    {
                        return this.invoiceTimeField;
                    }
                    set
                    {
                        this.invoiceTimeField = value;
                    }
                }

                /// <remarks/>
                public MainSeller Seller
                {
                    get
                    {
                        return this.sellerField;
                    }
                    set
                    {
                        this.sellerField = value;
                    }
                }

                /// <remarks/>
                public MainBuyer Buyer
                {
                    get
                    {
                        return this.buyerField;
                    }
                    set
                    {
                        this.buyerField = value;
                    }
                }

                /// <remarks/>
                public string CheckNumber
                {
                    get
                    {
                        return this.checkNumberField;
                    }
                    set
                    {
                        this.checkNumberField = value;
                    }
                }

                /// <remarks/>
                public string BuyerRemark
                {
                    get
                    {
                        return this.buyerRemarkField;
                    }
                    set
                    {
                        this.buyerRemarkField = value;
                    }
                }

                public string MainRemark
                {
                    get
                    {
                        return this.mainRemarkField;
                    }
                    set
                    {
                        this.mainRemarkField = value;
                    }
                }

                /// <remarks/>
                public string CustomsClearanceMark
                {
                    get
                    {
                        return this.customsClearanceMarkField;
                    }
                    set
                    {
                        this.customsClearanceMarkField = value;
                    }
                }


                /// <remarks/>
                public string Category
                {
                    get
                    {
                        return this.categoryField;
                    }
                    set
                    {
                        this.categoryField = value;
                    }
                }

                /// <remarks/>
                public string RelateNumber
                {
                    get
                    {
                        return this.relateNumberField;
                    }
                    set
                    {
                        this.relateNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceType
                {
                    get
                    {
                        return this.invoiceTypeField;
                    }
                    set
                    {
                        this.invoiceTypeField = value;
                    }
                }

                /// <remarks/>
                public string GroupMark
                {
                    get
                    {
                        return this.groupMarkField;
                    }
                    set
                    {
                        this.groupMarkField = value;
                    }
                }

                /// <remarks/>
                public string DonateMark
                {
                    get
                    {
                        return this.donateMarkField;
                    }
                    set
                    {
                        this.donateMarkField = value;
                    }
                }

                /// <remarks/>
                public byte[] Attachment
                {
                    get
                    {
                        return this.attachmentField;
                    }
                    set
                    {
                        this.attachmentField = value;
                    }
                }

                public string BondedAreaConfirm
                {
                    get
                    {
                        return this.BondedAreaConfirmField;
                    }
                    set
                    {
                        this.BondedAreaConfirmField = value;
                    }
                }

            }
            public partial class MainSeller
            {

                private string identifierField;

                private string nameField;

                private string addressField;

                private string personInChargeField;

                private string telephoneNumberField;

                private string facsimileNumberField;

                private string emailAddressField;

                private string customerNumberField;

                private string roleRemarkField;

                /// <remarks/>
                public string Identifier
                {
                    get
                    {
                        return this.identifierField;
                    }
                    set
                    {
                        this.identifierField = value;
                    }
                }

                /// <remarks/>
                public string Name
                {
                    get
                    {
                        return this.nameField;
                    }
                    set
                    {
                        this.nameField = value;
                    }
                }

                /// <remarks/>
                public string Address
                {
                    get
                    {
                        return this.addressField;
                    }
                    set
                    {
                        this.addressField = value;
                    }
                }

                /// <remarks/>
                public string PersonInCharge
                {
                    get
                    {
                        return this.personInChargeField;
                    }
                    set
                    {
                        this.personInChargeField = value;
                    }
                }

                /// <remarks/>
                public string TelephoneNumber
                {
                    get
                    {
                        return this.telephoneNumberField;
                    }
                    set
                    {
                        this.telephoneNumberField = value;
                    }
                }

                /// <remarks/>
                public string FacsimileNumber
                {
                    get
                    {
                        return this.facsimileNumberField;
                    }
                    set
                    {
                        this.facsimileNumberField = value;
                    }
                }

                /// <remarks/>
                public string EmailAddress
                {
                    get
                    {
                        return this.emailAddressField;
                    }
                    set
                    {
                        this.emailAddressField = value;
                    }
                }

                /// <remarks/>
                public string CustomerNumber
                {
                    get
                    {
                        return this.customerNumberField;
                    }
                    set
                    {
                        this.customerNumberField = value;
                    }
                }

                /// <remarks/>
                public string RoleRemark
                {
                    get
                    {
                        return this.roleRemarkField;
                    }
                    set
                    {
                        this.roleRemarkField = value;
                    }
                }
            }
            public partial class DetailsProductItem
            {

                private string descriptionField;

                private decimal quantityField;

                private string unitField;

                private decimal unitPriceField;

                private decimal amountField;

                private int sequenceNumberField;

                private string remarkField;

                private string relateNumberField;

                /// <remarks/>
                public string Description
                {
                    get
                    {
                        return this.descriptionField;
                    }
                    set
                    {
                        this.descriptionField = value;
                    }
                }

                /// <remarks/>
                public decimal Quantity
                {
                    get
                    {
                        return this.quantityField;
                    }
                    set
                    {
                        this.quantityField = value;
                    }
                }

                /// <remarks/>
                public string Unit
                {
                    get
                    {
                        return this.unitField;
                    }
                    set
                    {
                        this.unitField = value;
                    }
                }

                /// <remarks/>
                public decimal UnitPrice
                {
                    get
                    {
                        return this.unitPriceField;
                    }
                    set
                    {
                        this.unitPriceField = value;
                    }
                }

                /// <remarks/>
                public decimal Amount
                {
                    get
                    {
                        return this.amountField;
                    }
                    set
                    {
                        this.amountField = value;
                    }
                }

                /// <remarks/>
                public int SequenceNumber
                {
                    get
                    {
                        return this.sequenceNumberField;
                    }
                    set
                    {
                        this.sequenceNumberField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }

                /// <remarks/>
                public string RelateNumber
                {
                    get
                    {
                        return this.relateNumberField;
                    }
                    set
                    {
                        this.relateNumberField = value;
                    }
                }
            }
            public partial class Amount
            {

                private long salesAmountField;

                private string taxTypeField;

                private decimal taxRateField;

                private long taxAmountField;

                private long totalAmountField;

                private long discountAmountField;

                private decimal originalCurrencyAmountField;

                private decimal exchangeRateField;

                private string currencyField;

                /// <remarks/>
                public long SalesAmount
                {
                    get
                    {
                        return this.salesAmountField;
                    }
                    set
                    {
                        this.salesAmountField = value;
                    }
                }

                /// <remarks/>
                public string TaxType
                {
                    get
                    {
                        return this.taxTypeField;
                    }
                    set
                    {
                        this.taxTypeField = value;
                    }
                }

                /// <remarks/>
                public decimal TaxRate
                {
                    get
                    {
                        return this.taxRateField;
                    }
                    set
                    {
                        this.taxRateField = value;
                    }
                }

                /// <remarks/>
                public long TaxAmount
                {
                    get
                    {
                        return this.taxAmountField;
                    }
                    set
                    {
                        this.taxAmountField = value;
                    }
                }

                /// <remarks/>
                public long TotalAmount
                {
                    get
                    {
                        return this.totalAmountField;
                    }
                    set
                    {
                        this.totalAmountField = value;
                    }
                }

                /// <remarks/>
                public long DiscountAmount
                {
                    get
                    {
                        return this.discountAmountField;
                    }
                    set
                    {
                        this.discountAmountField = value;
                    }
                }

               
                /// <remarks/>
                public decimal OriginalCurrencyAmount
                {
                    get
                    {
                        return this.originalCurrencyAmountField;
                    }
                    set
                    {
                        this.originalCurrencyAmountField = value;
                    }
                }

                /// <remarks/>
                public decimal ExchangeRate
                {
                    get
                    {
                        return this.exchangeRateField;
                    }
                    set
                    {
                        this.exchangeRateField = value;
                    }
                }

                /// <remarks/>
                public string Currency
                {
                    get
                    {
                        return this.currencyField;
                    }
                    set
                    {
                        this.currencyField = value;
                    }
                }

            }
            public partial class MainBuyer
            {

                private string identifierField;

                private string nameField;

                private string addressField;

                private string personInChargeField;

                private string telephoneNumberField;

                private string facsimileNumberField;

                private string emailAddressField;

                private string customerNumberField;

                private string roleRemarkField;

                /// <remarks/>
                public string Identifier
                {
                    get
                    {
                        return this.identifierField;
                    }
                    set
                    {
                        this.identifierField = value;
                    }
                }

                /// <remarks/>
                public string Name
                {
                    get
                    {
                        return this.nameField;
                    }
                    set
                    {
                        this.nameField = value;
                    }
                }

                /// <remarks/>
                public string Address
                {
                    get
                    {
                        return this.addressField;
                    }
                    set
                    {
                        this.addressField = value;
                    }
                }

                /// <remarks/>
                public string PersonInCharge
                {
                    get
                    {
                        return this.personInChargeField;
                    }
                    set
                    {
                        this.personInChargeField = value;
                    }
                }

                /// <remarks/>
                public string TelephoneNumber
                {
                    get
                    {
                        return this.telephoneNumberField;
                    }
                    set
                    {
                        this.telephoneNumberField = value;
                    }
                }

                /// <remarks/>
                public string FacsimileNumber
                {
                    get
                    {
                        return this.facsimileNumberField;
                    }
                    set
                    {
                        this.facsimileNumberField = value;
                    }
                }

                /// <remarks/>
                public string EmailAddress
                {
                    get
                    {
                        return this.emailAddressField;
                    }
                    set
                    {
                        this.emailAddressField = value;
                    }
                }

                /// <remarks/>
                public string CustomerNumber
                {
                    get
                    {
                        return this.customerNumberField;
                    }
                    set
                    {
                        this.customerNumberField = value;
                    }
                }

                /// <remarks/>
                public string RoleRemark
                {
                    get
                    {
                        return this.roleRemarkField;
                    }
                    set
                    {
                        this.roleRemarkField = value;
                    }
                }
            }
        }        
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn();
            dc = new System.Data.DataColumn("InvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);
            
            dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Identifier", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Name", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 60;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Address", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 100;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_PersonInCharge", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 30;
            dt.Columns.Add(dc);
            dc = new System.Data.DataColumn("S_TelephoneNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_FacsimileNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_EmailAddress", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 80;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_CustomerNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_RoleRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 40;
            dt.Columns.Add(dc);


            dc = new System.Data.DataColumn("B_Identifier", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_Name", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 60;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_Address", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 100;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_PersonInCharge", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 30;
            dt.Columns.Add(dc);
            dc = new System.Data.DataColumn("B_TelephoneNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_FacsimileNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_EmailAddress", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 80;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_CustomerNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_RoleRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 40;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CheckNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("MainRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            dc = new System.Data.DataColumn("CustomsClearanceMark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Category", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("RelateNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("GroupMark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("DonateMark", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Attachment", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BondedAreaConfirm", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Description", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 256;
            dt.Columns.Add(dc);
            
            dc = new System.Data.DataColumn("Quantity", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Unit", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 6;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("UnitPrice", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Amount", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SequenceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 3;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 40;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("I_RelateNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SalesAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.DefaultValue = "1";
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxRate", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dc.DefaultValue = "0.05";
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TotalAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("DiscountAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = true;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("OriginalCurrencyAmount", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = true;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ExchangeRate", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = true;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Currency", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 3;
            dt.Columns.Add(dc);
            return dt;
        }
        public static ErpToXml.msgIfo CheckDbFields(System.Data.DataTable dt,string migstring)
        {
            List<string> errormsg = new List<string>();
            int errorcount = 0,totalcount=0;
            bool isnew = true;
            int SequenceNumber = 0;
            string InvoiceNumber = "";
            foreach (DataRow dr in dt.Rows)
            {
                string msg = "";
                if (InvoiceNumber != dr["InvoiceNumber"].ToString().Trim())
                {
                    isnew = true;
                    totalcount++;
                    SequenceNumber = 1;
                    InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                }
                else
                {
                    SequenceNumber++;
                    //SequenceNumber = dr["SequenceNumber"].ToString().Trim();
                }
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName;
                    switch (tmp)
                    {
                        case "InvoiceNumber":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票號碼不得空白,";
                            else msg += MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString().Trim(), dr["InvoiceDate"].ToString().Trim(), dr["S_Identifier"].ToString().Trim(), false, migstring);
                            break;
                        case "InvoiceDate":
                            string tmp1 = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                            else msg += MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                            break;
                        case "InvoiceTime":
                            string tre = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票時間不得空白,";
                            else msg += MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                            break;
                        case "CheckNumber":
                            if (dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 10) msg += tmp + "->發票檢查碼長度錯誤,";
                            break;
                        case "BuyerRemark":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 1) msg += tmp + "->買受人註記長度錯誤,";
                                if (!MigInfo.datainfo.CkBuyerRemark(dr[tmp].ToString().Trim())) msg += tmp + "->買受人註記格式錯誤,";
                            }
                            break;
                        case "MainRemark":
                            if (dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 200) msg += tmp + "->總備註長度錯誤,";
                            break;
                        case "CustomsClearanceMark":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!MigInfo.datainfo.CkCustomsClearanceMark(dr[tmp].ToString().Trim())) msg += tmp + "->通關方式格式錯誤,";
                            }
                            break;
                        case "Category":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 2) msg += tmp + "->沖帳別長度錯誤,";
                            }
                            break;
                        case "RelateNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->相關號碼長度錯誤,";
                            }
                            break;
                        case "InvoiceType":
                            string tmp2 = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票類別不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkInvoiceType(dr[tmp].ToString().Trim())) msg += tmp + "->發票類別格式錯誤,";
                            }
                            break;
                        case "GroupMark":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim() != "*") msg += tmp + "->彙開碼錯誤,";
                            }
                            break;
                        case "DonateMark":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->捐贈註記不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkDonateMark(dr[tmp].ToString().Trim())) msg += tmp + "->捐贈註記格式錯誤,";
                            }
                            break;
                        //case "Attachment":
                        //    if (dr[tmp].ToString().Trim() != "")
                        //    {
                        //        //if(Convert.ToBase64CharArray(dr[tmpAttachment"]). >1) msg +=tmp+"->買受人簽署適用稅率長度錯誤,";
                        //        //if(!BondedAreaConfirm.Contains(dr[tmpBondedAreaConfirm"].ToString().Trim())) msg +=tmp+"->買受人簽署適用稅率格式錯誤,";
                        //    }
                        //    break;                        
                        case "S_Identifier":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統編不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->賣方統編長度錯誤,";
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
                                if (!MigInfo.datainfo.CkIsEmail(dr[tmp].ToString().Trim())) msg += tmp + "->賣方Email格式錯誤,";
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
                        case "B_Identifier":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統編不得空白,";
                            else
                            {                                
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買方統編長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統編格式錯誤,";
                            }
                            break;
                        case "B_Name":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方名稱不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length < 2 || dr[tmp].ToString().Trim().Length > 60) msg += tmp + "->買方名稱錯誤,";
                            }
                            break;
                        case "B_Address":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 100) msg += tmp + "->買方地址長度錯誤,";
                            }
                            break;
                        case "B_PersonInCharge":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 30) msg += tmp + "->買方負責人長度錯誤,";
                            }
                            break;
                        case "B_TelephoneNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 26) msg += tmp + "->買方電話號碼長度錯誤,";
                            }
                            break;
                        case "B_FacsimileNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 26) msg += tmp + "->買方傳真號碼長度錯誤,";
                            }
                            break;
                        case "B_EmailAddress":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 80) msg += tmp + "->買方Email長度錯誤,";
                                if (!MigInfo.datainfo.CkIsEmail(dr[tmp].ToString().Trim())) msg += tmp + "->買方Email格式錯誤,";
                            }
                            break;
                        case "B_CustomerNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->買方客戶碼長度錯誤,";
                            }
                            break;
                        case "B_RoleRemark":
                            if (dr[tmp] != null && dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->買方角色註記長度錯誤,";
                            }
                            break;
                        case "SalesAmount":
                            string test = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->銷售額合計不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->銷售額合計格式錯誤,";
                                else if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->銷售額不得為負數,";
                            }
                            break;
                        case "TaxType":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->課稅別不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkTaxType(dr[tmp].ToString().Trim())) msg += tmp + "->課稅別格式錯誤,";
                            }
                            break;
                        case "TaxRate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->稅率不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->稅率格式錯誤,";
                            }
                            break;
                        case "TaxAmount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->營業稅額不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->營業稅額格式錯誤,";
                            }
                            break;
                        case "TotalAmount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->總計額不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->總計額格式錯誤,";
                                else if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->總計額不得為負數,";
                            }
                            break;
                        case "DiscountAmount":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->扣抵金額格式錯誤,";
                            }

                            break;
                        case "OriginalCurrencyAmount":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->原幣金額格式錯誤,";
                            }
                            break;
                        case "ExchangeRate":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->匯率格式錯誤,";
                            }

                            break;
                        case "Currency":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length != 3) msg += tmp + "->幣別格式錯誤,";
                            }
                            break;
                        case "Description":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->品名不得空白,";
                            else if (dr[tmp].ToString().Trim().Length > 256) msg += tmp + "Description->品名長度錯誤,";
                            break;
                        case "Quantity":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->數量不得空白,";
                            else if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->數量格式錯誤,";
                            break;
                        case "UnitPrice":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->單價不得空白,";
                            else if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->單價格式錯誤,";
                            break;
                        case "Amount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->金額不得空白,";
                            else if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->金額格式錯誤,";
                            break;
                        //case "SequenceNumber":
                        //    if (dr[tmp].ToString().Trim() != "")// msg += tmp + "->明細排列序號不得空白,";
                        //    {
                        //        if (dr[tmp].ToString().Trim().Length > 3) msg += tmp + "->明細排列序號長度錯誤,";
                        //        if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->明細排列序號格式錯誤,";
                        //    }
                        //    break;
                        case "Unit":
                            if (dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 6) msg += tmp + "->單位長度錯誤,";
                            break;
                        case "Remark":
                            if (dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->單一欄位備註長度錯誤,";
                            break;
                        case "I_RelateNumber":
                            if (dr[tmp] != null && dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->相關號碼長度錯誤,";
                            break;
                    }
                }
                if (msg != "")
                {
                    if (isnew)
                    {
                        isnew = false;
                        errorcount++;
                    }
                    errormsg.Add(DateTime.Now.ToString() + "  " + InvoiceNumber + "[" + SequenceNumber + "] : " + msg);
                }
            }
            ErpToXml.msgIfo reinfo = new ErpToXml.msgIfo();
            reinfo.allCount = totalcount;
            reinfo.errorCount = errorcount;
            reinfo.msg = errormsg;
            return reinfo;
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "", errorstring="";
            switch (ColumnName)
            {
                case "InvoiceNumber":
                    if (value == "") msg += ColumnName + "->發票號碼不得空白,";
                    else
                    {
                        if (value.Length != 10) msg += ColumnName + "->發票長度錯誤,";
                        if (!MigInfo.datainfo.CkInvoiceNumber(value)) msg += ColumnName + "->發票號碼格式錯誤,";
                    }
                    break;
                case "InvoiceDate":
                    if (value == "") msg += ColumnName + "->發票日期不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsDate(value);
                        if (errorstring != "") msg += ColumnName + "->發票" + errorstring;
                    }
                    break;
                case "InvoiceTime":
                    if (value == "") msg += ColumnName + "->發票時間不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsTime(value);
                        if (errorstring != "") msg += ColumnName + "->發票" + errorstring;
                    }
                    break;
                case "CheckNumber":
                    if (value != "" && value.Length > 10) msg += ColumnName + "->發票檢查碼長度錯誤,";
                    break;
                case "BuyerRemark":
                    if (value != "")
                    {
                        if (value.Length > 1) msg += ColumnName + "->買受人註記長度錯誤,";
                        if (!MigInfo.datainfo.CkBuyerRemark(value)) msg += ColumnName + "->買受人註記格式錯誤,";
                    }
                    break;
                case "MainRemark":
                    if (value != "" && value.Length > 200) msg += ColumnName + "->總備註長度錯誤,";
                    break;
                case "CustomsClearanceMark":
                    if (value != "")
                    {
                        if (!MigInfo.datainfo.CkCustomsClearanceMark(value)) msg += ColumnName + "->通關方式格式錯誤,";
                    }
                    break;
                case "Category":
                    if (value != "")
                    {
                        if (value.Length > 2) msg += ColumnName + "->沖帳別長度錯誤,";
                    }
                    break;
                case "RelateNumber":
                    if (value != "")
                    {
                        if (value.Length > 20) msg += ColumnName + "->相關號碼長度錯誤,";
                    }
                    break;
                case "InvoiceType":
                    string ColumnName2 = value;
                    if (value == "") msg += ColumnName + "->發票類別不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkInvoiceType(value)) msg += ColumnName + "->發票類別格式錯誤,";
                    }
                    break;
                case "GroupMark":
                    if (value != "")
                    {
                        if (value != "*") msg += ColumnName + "->彙開碼錯誤,";
                    }
                    break;
                case "DonateMark":
                    if (value == "") msg += ColumnName + "->捐贈註記不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkDonateMark(value)) msg += ColumnName + "->捐贈註記格式錯誤,";
                    }
                    break;
                case "Attachment":
                    if (value != "")
                    {
                        //if(Convert.ToBase64CharArray(dr[ColumnNameAttachment"]). >1) msg +=ColumnName+"->買受人簽署適用稅率長度錯誤,";
                        //if(!BondedAreaConfirm.Contains(dr[ColumnNameBondedAreaConfirm"].ToString().Trim())) msg +=ColumnName+"->買受人簽署適用稅率格式錯誤,";
                    }
                    break;
                case "BondedAreaConfirm":
                    if (value != "")
                    {
                        if (value.Length > 1) msg += ColumnName + "->買受人簽署適用稅率長度錯誤,";
                        if (!MigInfo.datainfo.CkBondedAreaConfirm(value)) msg += ColumnName + "->買受人簽署適用稅率格式錯誤,";
                    }
                    break;
                case "S_Identifier":
                    if (value == "") msg += ColumnName + "->賣方統編不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統編長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統編格式錯誤,";
                    }
                    break;
                case "S_Name":
                    if (value == "") msg += ColumnName + "->賣方名稱不得空白,";
                    else
                    {
                        if (value.Length < 2 || value.Length > 60) msg += ColumnName + "->賣方名稱錯誤,";
                    }
                    break;
                case "S_Address":
                    if (value != "")
                    {
                        if (value.Length > 100) msg += ColumnName + "->賣方地址長度錯誤,";
                    }
                    break;
                case "S_PersonInCharge":
                    if (value != "")
                    {
                        if (value.Length > 30) msg += ColumnName + "->賣方負責人長度錯誤,";
                    }
                    break;
                case "S_TelephoneNumber":
                    if (value != "")
                    {
                        if (value.Length > 26) msg += ColumnName + "->賣方電話號碼長度錯誤,";
                    }
                    break;
                case "S_FacsimileNumber":
                    if (value != "")
                    {
                        if (value.Length > 26) msg += ColumnName + "->賣方傳真號碼長度錯誤,";
                    }
                    break;
                case "S_EmailAddress":
                    if (value != "")
                    {
                        if (value.Length > 80) msg += ColumnName + "->賣方Email長度錯誤,";
                        if (!MigInfo.datainfo.CkIsEmail(value)) msg += ColumnName + "->賣方Email格式錯誤,";
                    }
                    break;
                case "S_CustomerNumber":
                    if (value != "")
                    {
                        if (value.Length > 20) msg += ColumnName + "->賣方客戶碼長度錯誤,";
                    }
                    break;
                case "S_RoleRemark":
                    if (value != null && value != "")
                    {
                        if (value.Length > 40) msg += ColumnName + "->賣方角色註記長度錯誤,";
                    }
                    break;
                case "B_Identifier":
                    if (value == "") msg += ColumnName + "->買方統編不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統編長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統編格式錯誤,";
                    }
                    break;
                case "B_Name":
                    if (value == "") msg += ColumnName + "->買方名稱不得空白,";
                    else
                    {
                        if (value.Length < 2 || value.Length > 60) msg += ColumnName + "->買方名稱錯誤,";
                    }
                    break;
                case "B_Address":
                    if (value != "")
                    {
                        if (value.Length > 100) msg += ColumnName + "->買方地址長度錯誤,";
                    }
                    break;
                case "B_PersonInCharge":
                    if (value != "")
                    {
                        if (value.Length > 30) msg += ColumnName + "->買方負責人長度錯誤,";
                    }
                    break;
                case "B_TelephoneNumber":
                    if (value != "")
                    {
                        if (value.Length > 26) msg += ColumnName + "->買方電話號碼長度錯誤,";
                    }
                    break;
                case "B_FacsimileNumber":
                    if (value != "")
                    {
                        if (value.Length > 26) msg += ColumnName + "->買方傳真號碼長度錯誤,";
                    }
                    break;
                case "B_EmailAddress":
                    if (value != "")
                    {
                        if (value.Length > 80) msg += ColumnName + "->買方Email長度錯誤,";
                        if (!MigInfo.datainfo.CkIsEmail(value)) msg += ColumnName + "->買方Email格式錯誤,";
                    }
                    break;
                case "B_CustomerNumber":
                    if (value != "")
                    {
                        if (value.Length > 20) msg += ColumnName + "->買方客戶碼長度錯誤,";
                    }
                    break;
                case "B_RoleRemark":
                    if (value != null && value != "")
                    {
                        if (value.Length > 40) msg += ColumnName + "->買方角色註記長度錯誤,";
                    }
                    break;
                case "SalesAmount":
                    string test = value;
                    if (value == "") msg += ColumnName + "->銷售額合計不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsLong(value)) msg += ColumnName + "->銷售額合計格式錯誤,";
                        else if (System.Convert.ToInt64(value) < 0) msg += ColumnName + "->銷售額不得為負數,";
                    }
                    break;
                case "TaxType":
                    if (value == "") msg += ColumnName + "->課稅別不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkTaxType(value)) msg += ColumnName + "->課稅別格式錯誤,";
                    }
                    break;
                case "TaxRate":
                    if (value == "") msg += ColumnName + "->稅率不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->稅率格式錯誤,";
                    }
                    break;
                case "TaxAmount":
                    if (value == "") msg += ColumnName + "->營業稅額不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsLong(value)) msg += ColumnName + "->營業稅額格式錯誤,";
                    }
                    break;
                case "TotalAmount":
                    if (value == "") msg += ColumnName + "->總計額不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsLong(value)) msg += ColumnName + "->總計額格式錯誤,";
                        else if (System.Convert.ToInt64(value) < 0) msg += ColumnName + "->總計額不得為負數,";
                    }
                    break;
                case "DiscountAmount":
                    if (value != "")
                    {
                        if (!MigInfo.datainfo.CkIsLong(value)) msg += ColumnName + "->扣抵金額格式錯誤,";
                    }

                    break;
                case "OriginalCurrencyAmount":
                    if (value != "")
                    {
                        if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->原幣金額格式錯誤,";
                    }
                    break;
                case "ExchangeRate":
                    if (value != "")
                    {
                        if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->匯率格式錯誤,";
                    }

                    break;
                case "Currency":
                    if (value != "")
                    {
                        if (value.Length != 3) msg += ColumnName + "->幣別格式錯誤,";
                    }
                    break;
                case "Description":
                    if (value == "") msg += ColumnName + "->品名不得空白,";
                    else if (value.Length > 256) msg += ColumnName + "Description->品名長度錯誤,";
                    break;
                case "Quantity":
                    if (value == "") msg += ColumnName + "->數量不得空白,";
                    else if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->數量格式錯誤,";
                    break;
                case "UnitPrice":
                    if (value == "") msg += ColumnName + "->單價不得空白,";
                    else if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->單價格式錯誤,";
                    break;
                case "Amount":
                    if (value == "") msg += ColumnName + "->金額不得空白,";
                    else if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->金額格式錯誤,";
                    break;
                case "SequenceNumber":
                    if (value != "")// msg += ColumnName + "->明細排列序號不得空白,";
                    {
                        if (value.Length > 3) msg += ColumnName + "->明細排列序號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->明細排列序號格式錯誤,";
                    }
                    break;
                case "Unit":
                    if (value != "" && value.Length > 6) msg += ColumnName + "->單位長度錯誤,";
                    break;
                case "Remark":
                    if (value != "" && value.Length > 40) msg += ColumnName + "->單一欄位備註長度錯誤,";
                    break;
                case "I_RelateNumber":
                    if (value != null && value != "" && value.Length > 20) msg += ColumnName + "->相關號碼長度錯誤,";
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.DetailsProductItem> ProductItems = new List<ClassToJson.DetailsProductItem>();
            List<ClassToJson.Invoice> invoices = new List<ClassToJson.Invoice>();
            ClassToJson.Invoice invoice = new ClassToJson.Invoice();
            invoice.Main = new ClassToJson.Main();
            invoice.Main.Buyer = new ClassToJson.MainBuyer();
            invoice.Main.Seller = new ClassToJson.MainSeller();
            invoice.Amount=new ClassToJson.Amount();
            string invtemp = "", invtempold = "";
            int items = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if (invtemp != dr["InvoiceNumber"].ToString().Trim())
                {
                    //新增發票
                    if (invtemp != "")
                    {
                        invtempold = invtemp;
                        invoice.Details = ProductItems.ToArray();
                        invoices.Add(invoice);
                        invoice = new ClassToJson.Invoice();
                        invoice.Main = new ClassToJson.Main();
                        invoice.Main.Buyer = new ClassToJson.MainBuyer();
                        invoice.Main.Seller = new ClassToJson.MainSeller();
                        invoice.Amount = new ClassToJson.Amount();
                        ProductItems = new List<ClassToJson.DetailsProductItem>();
                        items = 0;
                    }
                    invtemp = dr["InvoiceNumber"].ToString().Trim();
                    invoice.Main.InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                    invoice.Main.InvoiceDate =MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                    invoice.Main.InvoiceTime = dr["InvoiceTime"].ToString().Trim();
                    if (dr["CheckNumber"].ToString().Trim() != "") invoice.Main.CheckNumber = dr["CheckNumber"].ToString().Trim();
                    if (dr["BuyerRemark"].ToString().Trim() != "") invoice.Main.BuyerRemark = dr["BuyerRemark"].ToString().Trim();
                    if (dr["MainRemark"].ToString().Trim() != "") invoice.Main.MainRemark = dr["MainRemark"].ToString().Trim();
                    if (dr["CustomsClearanceMark"].ToString().Trim() != "") invoice.Main.CustomsClearanceMark = dr["CustomsClearanceMark"].ToString().Trim();
                    if (dr["Category"].ToString().Trim() != "") invoice.Main.Category = dr["Category"].ToString().Trim();
                    if (dr["RelateNumber"].ToString().Trim() != "") invoice.Main.RelateNumber = dr["RelateNumber"].ToString().Trim();
                    invoice.Main.InvoiceType =String.Format("{0:00}", Convert.ToInt16(dr["InvoiceType"]));
                    if (dr["GroupMark"].ToString().Trim() != "") invoice.Main.GroupMark = dr["GroupMark"].ToString().Trim();
                    invoice.Main.DonateMark = dr["DonateMark"].ToString().Trim();
                    if (dr["BondedAreaConfirm"].ToString().Trim() != "") invoice.Main.BondedAreaConfirm = dr["BondedAreaConfirm"].ToString().Trim();
                    //    bc.Attachment = dr["Attachment"].ToString().Trim();
                    invoice.Main.Seller.Identifier = dr["S_Identifier"].ToString().Trim();
                    invoice.Main.Seller.Name = dr["S_Name"].ToString().Trim();
                    if (dr["S_Address"].ToString().Trim() != "") invoice.Main.Seller.Address = dr["S_Address"].ToString().Trim();
                    if (dr["S_PersonInCharge"].ToString().Trim() != "") invoice.Main.Seller.PersonInCharge = dr["S_PersonInCharge"].ToString().Trim();
                    if (dr["S_TelephoneNumber"].ToString().Trim() != "") invoice.Main.Seller.TelephoneNumber = dr["S_TelephoneNumber"].ToString().Trim();
                    if (dr["S_FacsimileNumber"].ToString().Trim() != "") invoice.Main.Seller.FacsimileNumber = dr["S_FacsimileNumber"].ToString().Trim();
                    if (dr["S_EmailAddress"].ToString().Trim() != "") invoice.Main.Seller.EmailAddress = dr["S_EmailAddress"].ToString().Trim();
                    if (dr["S_CustomerNumber"].ToString().Trim() != "") invoice.Main.Seller.CustomerNumber = dr["S_CustomerNumber"].ToString().Trim();
                    if (dr["S_RoleRemark"].ToString().Trim() != "") invoice.Main.Seller.RoleRemark = dr["S_RoleRemark"].ToString().Trim();
                    invoice.Main.Buyer.Identifier = dr["B_Identifier"].ToString().Trim();
                    invoice.Main.Buyer.Name = dr["B_Name"].ToString().Trim();
                    if (dr["B_Address"].ToString().Trim() != "") invoice.Main.Buyer.Address = dr["B_Address"].ToString().Trim();
                    if (dr["B_PersonInCharge"].ToString().Trim() != "") invoice.Main.Buyer.PersonInCharge = dr["B_PersonInCharge"].ToString().Trim();
                    if (dr["B_TelephoneNumber"].ToString().Trim() != "") invoice.Main.Buyer.TelephoneNumber = dr["B_TelephoneNumber"].ToString().Trim();
                    if (dr["B_FacsimileNumber"].ToString().Trim() != "") invoice.Main.Buyer.FacsimileNumber = dr["B_FacsimileNumber"].ToString().Trim();
                    if (dr["B_EmailAddress"].ToString().Trim() != "") invoice.Main.Buyer.EmailAddress = dr["B_EmailAddress"].ToString().Trim();
                    if (dr["B_CustomerNumber"].ToString().Trim() != "") invoice.Main.Buyer.CustomerNumber = dr["B_CustomerNumber"].ToString().Trim();
                    if (dr["B_RoleRemark"].ToString().Trim() != "") invoice.Main.Buyer.RoleRemark = dr["B_RoleRemark"].ToString().Trim();
                    invoice.Amount.SalesAmount = Convert.ToInt64(dr["SalesAmount"]);
                    invoice.Amount.TaxType = dr["TaxType"].ToString().Trim();
                    invoice.Amount.TaxRate = Convert.ToDecimal(dr["TaxRate"]);
                    invoice.Amount.TaxAmount = Convert.ToInt64(dr["TaxAmount"]);
                    invoice.Amount.TotalAmount = Convert.ToInt64(dr["TotalAmount"]);
                    if (dr["DiscountAmount"].ToString().Trim() != "") invoice.Amount.DiscountAmount = Convert.ToInt64(dr["DiscountAmount"]);
                    if (dr["OriginalCurrencyAmount"].ToString().Trim() != "") invoice.Amount.OriginalCurrencyAmount = Convert.ToDecimal(dr["OriginalCurrencyAmount"]);
                    if (dr["ExchangeRate"].ToString().Trim() != "") invoice.Amount.ExchangeRate = Convert.ToDecimal(dr["ExchangeRate"]);
                    if (dr["Currency"].ToString().Trim() != "") invoice.Amount.Currency = dr["Currency"].ToString().Trim();
                }
                items++;
                A0101.ClassToJson.DetailsProductItem ProductItem = new A0101.ClassToJson.DetailsProductItem();
                ProductItem.Description = dr["Description"].ToString().Trim();
                ProductItem.Quantity = Convert.ToDecimal(dr["Quantity"]);
                ProductItem.UnitPrice = Convert.ToDecimal(dr["UnitPrice"]);
                ProductItem.Amount = Convert.ToDecimal(dr["Amount"]);
                ProductItem.SequenceNumber = items; 
                if (dr["Unit"].ToString().Trim() != "") ProductItem.Unit = dr["Unit"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") ProductItem.Remark = dr["Remark"].ToString().Trim();
                if (dr["I_RelateNumber"].ToString().Trim() != "") ProductItem.RelateNumber = dr["I_RelateNumber"].ToString().Trim();
                ProductItems.Add(ProductItem);
            }
            if (invtempold != invtemp)
            {
                invoices.Add(invoice);
                invoice.Details = ProductItems.ToArray();
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(invoices, Newtonsoft.Json.Formatting.Indented);
            string filedname =ver + "_" + invoice.Main.Seller.Identifier + "_" + invoice.Main.InvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring,0);
            return filedname;
        }
        //public static void CreateXmlDoc(A0101.ClassToJson.Invoice invoice, XmlDocument xdoc,string migstring)
        //{
        //    XmlElement Main = xdoc.CreateElement("Main");
        //    XmlElement Seller = xdoc.CreateElement("Seller");
        //    XmlElement Buyer = xdoc.CreateElement("Buyer");
        //    XmlElement Details = xdoc.CreateElement("Details");
        //    XmlElement Amount = xdoc.CreateElement("Amount");

        //    XmlElement Seller_Identifier = xdoc.CreateElement("Identifier");
        //    XmlElement Seller_Name = xdoc.CreateElement("Name");
        //    XmlElement Seller_Address = xdoc.CreateElement("Address");
        //    XmlElement Seller_PersonInCharge = xdoc.CreateElement("PersonInCharge");
        //    XmlElement Seller_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
        //    XmlElement Seller_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
        //    XmlElement Seller_EmailAddress = xdoc.CreateElement("EmailAddress");
        //    XmlElement Seller_CustomerNumber = xdoc.CreateElement("CustomerNumber");
        //    XmlElement Seller_RoleRemark = xdoc.CreateElement("RoleRemark");
        //    Seller.AppendChild(Seller_Identifier);
        //    Seller.AppendChild(Seller_Name);
        //    Seller.AppendChild(Seller_Address);
        //    Seller.AppendChild(Seller_PersonInCharge);
        //    Seller.AppendChild(Seller_TelephoneNumber);
        //    Seller.AppendChild(Seller_FacsimileNumber);
        //    Seller.AppendChild(Seller_EmailAddress);
        //    Seller.AppendChild(Seller_CustomerNumber);
        //    Seller.AppendChild(Seller_RoleRemark);

        //    XmlElement Buyer_Identifier = xdoc.CreateElement("Identifier");
        //    XmlElement Buyer_Name = xdoc.CreateElement("Name");
        //    XmlElement Buyer_Address = xdoc.CreateElement("Address");
        //    XmlElement Buyer_PersonInCharge = xdoc.CreateElement("PersonInCharge");
        //    XmlElement Buyer_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
        //    XmlElement Buyer_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
        //    XmlElement Buyer_EmailAddress = xdoc.CreateElement("EmailAddress");
        //    XmlElement Buyer_CustomerNumber = xdoc.CreateElement("CustomerNumber");
        //    XmlElement Buyer_RoleRemark = xdoc.CreateElement("RoleRemark");
        //    Buyer.AppendChild(Buyer_Identifier);
        //    Buyer.AppendChild(Buyer_Name);
        //    Buyer.AppendChild(Buyer_Address);
        //    Buyer.AppendChild(Buyer_PersonInCharge);
        //    Buyer.AppendChild(Buyer_TelephoneNumber);
        //    Buyer.AppendChild(Buyer_FacsimileNumber);
        //    Buyer.AppendChild(Buyer_EmailAddress);
        //    Buyer.AppendChild(Buyer_CustomerNumber);
        //    Buyer.AppendChild(Buyer_RoleRemark);

        //    XmlElement Main_InvoiceNumber = xdoc.CreateElement("InvoiceNumber");
        //    XmlElement Main_InvoiceDate = xdoc.CreateElement("InvoiceDate");
        //    XmlElement Main_InvoiceTime = xdoc.CreateElement("InvoiceTime");
        //    XmlElement Main_CheckNumber = xdoc.CreateElement("CheckNumber");
        //    XmlElement Main_BuyerRemark = xdoc.CreateElement("BuyerRemark");
        //    XmlElement Main_MainRemark = xdoc.CreateElement("MainRemark");
        //    XmlElement Main_CustomsClearanceMark = xdoc.CreateElement("CustomsClearanceMark");
        //    XmlElement Main_Category = xdoc.CreateElement("Category");
        //    XmlElement Main_RelateNumber = xdoc.CreateElement("RelateNumber");
        //    XmlElement Main_InvoiceType = xdoc.CreateElement("InvoiceType");
        //    XmlElement Main_GroupMark = xdoc.CreateElement("GroupMark");
        //    XmlElement Main_DonateMark = xdoc.CreateElement("DonateMark");
        //    XmlElement Main_BondedAreaConfirm = xdoc.CreateElement("BondedAreaConfirm");
        //    Main.AppendChild(Main_InvoiceNumber);
        //    Main.AppendChild(Main_InvoiceDate);
        //    Main.AppendChild(Main_InvoiceTime);
        //    Main.AppendChild(Seller);
        //    Main.AppendChild(Buyer);
        //    Main.AppendChild(Main_CheckNumber);
        //    Main.AppendChild(Main_BuyerRemark);
        //    Main.AppendChild(Main_MainRemark);
        //    Main.AppendChild(Main_CustomsClearanceMark);
        //    Main.AppendChild(Main_Category);
        //    Main.AppendChild(Main_RelateNumber);
        //    Main.AppendChild(Main_InvoiceType);
        //    Main.AppendChild(Main_GroupMark);
        //    Main.AppendChild(Main_DonateMark);
        //    Main.AppendChild(Main_BondedAreaConfirm);

        //    XmlElement Amount_SalesAmount = xdoc.CreateElement("SalesAmount");
        //    XmlElement Amount_TaxType = xdoc.CreateElement("TaxType");
        //    XmlElement Amount_TaxRate = xdoc.CreateElement("TaxRate");
        //    XmlElement Amount_TaxAmount = xdoc.CreateElement("TaxAmount");
        //    XmlElement Amount_TotalAmount = xdoc.CreateElement("TotalAmount");
        //    XmlElement Amount_DiscountAmount = xdoc.CreateElement("DiscountAmount");
        //    XmlElement Amount_OriginalCurrencyAmount = xdoc.CreateElement("OriginalCurrencyAmount");
        //    XmlElement Amount_ExchangeRate = xdoc.CreateElement("ExchangeRate");
        //    XmlElement Amount_Currency = xdoc.CreateElement("Currency");
        //    Amount.AppendChild(Amount_SalesAmount);
        //    Amount.AppendChild(Amount_TaxType);
        //    Amount.AppendChild(Amount_TaxRate);
        //    Amount.AppendChild(Amount_TaxAmount);
        //    Amount.AppendChild(Amount_TotalAmount);
        //    Amount.AppendChild(Amount_DiscountAmount);
        //    Amount.AppendChild(Amount_OriginalCurrencyAmount);
        //    Amount.AppendChild(Amount_ExchangeRate);
        //    Amount.AppendChild(Amount_Currency);

        //    xdoc.DocumentElement.AppendChild(Main);
        //    xdoc.DocumentElement.AppendChild(Details);
        //    xdoc.DocumentElement.AppendChild(Amount);
        //    Main_InvoiceNumber.InnerText = invoice.Main.InvoiceNumber;
        //    Main_InvoiceDate.InnerText = invoice.Main.InvoiceDate;
        //    Main_InvoiceTime.InnerText = invoice.Main.InvoiceTime;
        //    if (invoice.Main.CheckNumber != null) Main_CheckNumber.InnerText = invoice.Main.CheckNumber;
        //    if (invoice.Main.BuyerRemark != null) Main_BuyerRemark.InnerText = invoice.Main.BuyerRemark;
        //    if (invoice.Main.MainRemark != null) Main_MainRemark.InnerText = invoice.Main.MainRemark;
        //    if (invoice.Main.CustomsClearanceMark != null) Main_CustomsClearanceMark.InnerText = invoice.Main.CustomsClearanceMark;
        //    if (invoice.Main.Category != null) Main_Category.InnerText = invoice.Main.Category;
        //    if (invoice.Main.RelateNumber != null) Main_RelateNumber.InnerText = invoice.Main.RelateNumber;
        //    Main_InvoiceType.InnerText = invoice.Main.InvoiceType;
        //    if (invoice.Main.GroupMark != null) Main_GroupMark.InnerText = invoice.Main.GroupMark;
        //    Main_DonateMark.InnerText = invoice.Main.DonateMark;
        //    if (invoice.Main.BondedAreaConfirm != null) Main_BondedAreaConfirm.InnerText = invoice.Main.BondedAreaConfirm;
        //    //case "Attachment":
        //    //    bc.Attachment = dr["Attachment"].ToString().Trim();
        //    //    break;
        //    Seller_Identifier.InnerText = invoice.Main.Seller.Identifier;
        //    Seller_Name.InnerText = invoice.Main.Seller.Name;
        //    if (invoice.Main.Seller.Address != null) Seller_Address.InnerText = invoice.Main.Seller.Address;
        //    if (invoice.Main.Seller.PersonInCharge != null) Seller_PersonInCharge.InnerText = invoice.Main.Seller.PersonInCharge;
        //    if (invoice.Main.Seller.TelephoneNumber != null) Seller_TelephoneNumber.InnerText = invoice.Main.Seller.TelephoneNumber;
        //    if (invoice.Main.Seller.FacsimileNumber != null) Seller_FacsimileNumber.InnerText = invoice.Main.Seller.FacsimileNumber;
        //    if (invoice.Main.Seller.EmailAddress != null) Seller_EmailAddress.InnerText = invoice.Main.Seller.EmailAddress;
        //    if (invoice.Main.Seller.CustomerNumber != null) Seller_CustomerNumber.InnerText = invoice.Main.Seller.CustomerNumber;
        //    if (invoice.Main.Seller.RoleRemark != null) Seller_RoleRemark.InnerText = invoice.Main.Seller.RoleRemark;
        //    Buyer_Identifier.InnerText = invoice.Main.Buyer.Identifier;
        //    Buyer_Name.InnerText = invoice.Main.Buyer.Name;
        //    if (invoice.Main.Buyer.Address != null) Buyer_Address.InnerText = invoice.Main.Buyer.Address;
        //    if (invoice.Main.Buyer.PersonInCharge != null) Buyer_PersonInCharge.InnerText = invoice.Main.Buyer.PersonInCharge;
        //    if (invoice.Main.Buyer.TelephoneNumber != null) Buyer_TelephoneNumber.InnerText = invoice.Main.Buyer.TelephoneNumber;
        //    if (invoice.Main.Buyer.FacsimileNumber != null) Buyer_FacsimileNumber.InnerText = invoice.Main.Buyer.FacsimileNumber;
        //    if (invoice.Main.Buyer.EmailAddress != null) Buyer_EmailAddress.InnerText = invoice.Main.Buyer.EmailAddress;
        //    if (invoice.Main.Buyer.CustomerNumber != null) Buyer_CustomerNumber.InnerText = invoice.Main.Buyer.CustomerNumber;
        //    if (invoice.Main.Buyer.RoleRemark != null) Buyer_RoleRemark.InnerText = invoice.Main.Buyer.RoleRemark;
        //    Amount_SalesAmount.InnerText = invoice.Amount.SalesAmount.ToString();
        //    Amount_TaxType.InnerText = invoice.Amount.TaxType;
        //    Amount_TaxRate.InnerText = invoice.Amount.TaxRate.ToString();
        //    Amount_TaxAmount.InnerText = invoice.Amount.TaxAmount.ToString();
        //    Amount_TotalAmount.InnerText = invoice.Amount.TaxAmount.ToString();
        //    if (invoice.Amount.DiscountAmount != null) Amount_DiscountAmount.InnerText = invoice.Amount.DiscountAmount.ToString();
        //    if (invoice.Amount.OriginalCurrencyAmount != null) Amount_OriginalCurrencyAmount.InnerText = invoice.Amount.OriginalCurrencyAmount.ToString();
        //    if (invoice.Amount.ExchangeRate != null) Amount_ExchangeRate.InnerText = invoice.Amount.ExchangeRate.ToString();
        //    if (invoice.Amount.Currency != null) Amount_Currency.InnerText = invoice.Amount.Currency;

        //    foreach (A0101.ClassToJson.DetailsProductItem productitem in invoice.Details)
        //    {
        //        XmlElement ProductItem = xdoc.CreateElement("ProductItem");
        //        XmlElement ProductItem_Description = xdoc.CreateElement("Description");
        //        XmlElement ProductItem_Quantity = xdoc.CreateElement("Quantity");
        //        XmlElement ProductItem_Unit = xdoc.CreateElement("Unit");
        //        XmlElement ProductItem_UnitPrice = xdoc.CreateElement("UnitPrice");
        //        XmlElement ProductItem_Amount = xdoc.CreateElement("Amount");
        //        XmlElement ProductItem_SequenceNumber = xdoc.CreateElement("SequenceNumber");
        //        XmlElement ProductItem_Remark = xdoc.CreateElement("Remark");
        //        XmlElement ProductItem_RelateNumber = xdoc.CreateElement("RelateNumber");
        //        ProductItem.AppendChild(ProductItem_Description);
        //        ProductItem.AppendChild(ProductItem_Quantity);
        //        ProductItem.AppendChild(ProductItem_Unit);
        //        ProductItem.AppendChild(ProductItem_UnitPrice);
        //        ProductItem.AppendChild(ProductItem_Amount);
        //        ProductItem.AppendChild(ProductItem_SequenceNumber);
        //        ProductItem.AppendChild(ProductItem_Remark);
        //        ProductItem.AppendChild(ProductItem_RelateNumber);
        //        ProductItem_Description.InnerText = productitem.Description;
        //        ProductItem_Quantity.InnerText = productitem.Quantity.ToString();
        //        ProductItem_UnitPrice.InnerText = productitem.UnitPrice.ToString();
        //        ProductItem_Amount.InnerText = productitem.Amount.ToString();
        //        ProductItem_SequenceNumber.InnerText = productitem.SequenceNumber.ToString();
        //        if (productitem.Unit != null) ProductItem_Unit.InnerText = productitem.Unit;
        //        if (productitem.Remark != null) ProductItem_Remark.InnerText = productitem.Remark;
        //        if (productitem.RelateNumber != null) ProductItem_RelateNumber.InnerText = productitem.RelateNumber;
        //        Details.AppendChild(ProductItem);
        //    }
        //    XmlMigOperation.Deces(xdoc.DocumentElement);
        //    //寫入檔案  
        //    string path = XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + invoice.Main.Seller.Identifier + "_" + invoice.Main.InvoiceNumber + ".xml";
        //    xdoc.Save(path);
        //}
        
        //public static void JsonToXml(string json)
        //{
        //    A0101.ClassToJson.Invoice[] invoices = Newtonsoft.Json.JsonConvert.DeserializeObject<A0101.ClassToJson.Invoice[]>(json);
        //    foreach (A0101.ClassToJson.Invoice invoice in invoices)
        //    {
        //        MigDoSomething mighead = new MigDoSomething();
        //        XmlDocument xdoc = mighead.GetHeadMig("Invoice", ver, "3.1");
        //        A0101.CreateXmlDoc(invoice, xdoc, ver);
        //    }
        //}
        public static string CreateXmlDoc(A0101.ClassToJson.Invoice invoice, XmlDocument xdoc, string migstring)
        {
            string msg = "";
            XmlElement Main = xdoc.CreateElement("Main");
            XmlElement Seller = xdoc.CreateElement("Seller");
            XmlElement Buyer = xdoc.CreateElement("Buyer");
            XmlElement Details = xdoc.CreateElement("Details");
            XmlElement Amount = xdoc.CreateElement("Amount");

            XmlElement Seller_Identifier = xdoc.CreateElement("Identifier");
            XmlElement Seller_Name = xdoc.CreateElement("Name");
            XmlElement Seller_Address = xdoc.CreateElement("Address");
            XmlElement Seller_PersonInCharge = xdoc.CreateElement("PersonInCharge");
            XmlElement Seller_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
            XmlElement Seller_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
            XmlElement Seller_EmailAddress = xdoc.CreateElement("EmailAddress");
            XmlElement Seller_CustomerNumber = xdoc.CreateElement("CustomerNumber");
            XmlElement Seller_RoleRemark = xdoc.CreateElement("RoleRemark");
            Seller.AppendChild(Seller_Identifier);
            Seller.AppendChild(Seller_Name);
            Seller.AppendChild(Seller_Address);
            Seller.AppendChild(Seller_PersonInCharge);
            Seller.AppendChild(Seller_TelephoneNumber);
            Seller.AppendChild(Seller_FacsimileNumber);
            Seller.AppendChild(Seller_EmailAddress);
            Seller.AppendChild(Seller_CustomerNumber);
            Seller.AppendChild(Seller_RoleRemark);

            XmlElement Buyer_Identifier = xdoc.CreateElement("Identifier");
            XmlElement Buyer_Name = xdoc.CreateElement("Name");
            XmlElement Buyer_Address = xdoc.CreateElement("Address");
            XmlElement Buyer_PersonInCharge = xdoc.CreateElement("PersonInCharge");
            XmlElement Buyer_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
            XmlElement Buyer_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
            XmlElement Buyer_EmailAddress = xdoc.CreateElement("EmailAddress");
            XmlElement Buyer_CustomerNumber = xdoc.CreateElement("CustomerNumber");
            XmlElement Buyer_RoleRemark = xdoc.CreateElement("RoleRemark");
            Buyer.AppendChild(Buyer_Identifier);
            Buyer.AppendChild(Buyer_Name);
            Buyer.AppendChild(Buyer_Address);
            Buyer.AppendChild(Buyer_PersonInCharge);
            Buyer.AppendChild(Buyer_TelephoneNumber);
            Buyer.AppendChild(Buyer_FacsimileNumber);
            Buyer.AppendChild(Buyer_EmailAddress);
            Buyer.AppendChild(Buyer_CustomerNumber);
            Buyer.AppendChild(Buyer_RoleRemark);

            XmlElement Main_InvoiceNumber = xdoc.CreateElement("InvoiceNumber");
            XmlElement Main_InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement Main_InvoiceTime = xdoc.CreateElement("InvoiceTime");
            XmlElement Main_CheckNumber = xdoc.CreateElement("CheckNumber");
            XmlElement Main_BuyerRemark = xdoc.CreateElement("BuyerRemark");
            XmlElement Main_MainRemark = xdoc.CreateElement("MainRemark");
            XmlElement Main_CustomsClearanceMark = xdoc.CreateElement("CustomsClearanceMark");
            XmlElement Main_Category = xdoc.CreateElement("Category");
            XmlElement Main_RelateNumber = xdoc.CreateElement("RelateNumber");
            XmlElement Main_InvoiceType = xdoc.CreateElement("InvoiceType");
            XmlElement Main_GroupMark = xdoc.CreateElement("GroupMark");
            XmlElement Main_DonateMark = xdoc.CreateElement("DonateMark");
            XmlElement Main_BondedAreaConfirm = xdoc.CreateElement("BondedAreaConfirm");
            Main.AppendChild(Main_InvoiceNumber);
            Main.AppendChild(Main_InvoiceDate);
            Main.AppendChild(Main_InvoiceTime);
            Main.AppendChild(Seller);
            Main.AppendChild(Buyer);
            Main.AppendChild(Main_CheckNumber);
            Main.AppendChild(Main_BuyerRemark);
            Main.AppendChild(Main_MainRemark);
            Main.AppendChild(Main_CustomsClearanceMark);
            Main.AppendChild(Main_Category);
            Main.AppendChild(Main_RelateNumber);
            Main.AppendChild(Main_InvoiceType);
            Main.AppendChild(Main_GroupMark);
            Main.AppendChild(Main_DonateMark);
            Main.AppendChild(Main_BondedAreaConfirm);

            XmlElement Amount_SalesAmount = xdoc.CreateElement("SalesAmount");
            XmlElement Amount_TaxType = xdoc.CreateElement("TaxType");
            XmlElement Amount_TaxRate = xdoc.CreateElement("TaxRate");
            XmlElement Amount_TaxAmount = xdoc.CreateElement("TaxAmount");
            XmlElement Amount_TotalAmount = xdoc.CreateElement("TotalAmount");
            XmlElement Amount_DiscountAmount = xdoc.CreateElement("DiscountAmount");
            XmlElement Amount_OriginalCurrencyAmount = xdoc.CreateElement("OriginalCurrencyAmount");
            XmlElement Amount_ExchangeRate = xdoc.CreateElement("ExchangeRate");
            XmlElement Amount_Currency = xdoc.CreateElement("Currency");
            Amount.AppendChild(Amount_SalesAmount);
            Amount.AppendChild(Amount_TaxType);
            Amount.AppendChild(Amount_TaxRate);
            Amount.AppendChild(Amount_TaxAmount);
            Amount.AppendChild(Amount_TotalAmount);
            Amount.AppendChild(Amount_DiscountAmount);
            Amount.AppendChild(Amount_OriginalCurrencyAmount);
            Amount.AppendChild(Amount_ExchangeRate);
            Amount.AppendChild(Amount_Currency);

            xdoc.DocumentElement.AppendChild(Main);
            xdoc.DocumentElement.AppendChild(Details);
            xdoc.DocumentElement.AppendChild(Amount);
            try
            {
                Main_InvoiceNumber.InnerText = invoice.Main.InvoiceNumber;
                Main_InvoiceDate.InnerText = invoice.Main.InvoiceDate;
                Main_InvoiceTime.InnerText = invoice.Main.InvoiceTime;
                if (invoice.Main.CheckNumber != null) Main_CheckNumber.InnerText = invoice.Main.CheckNumber;
                if (invoice.Main.BuyerRemark != null) Main_BuyerRemark.InnerText = invoice.Main.BuyerRemark;
                if (invoice.Main.MainRemark != null) Main_MainRemark.InnerText = invoice.Main.MainRemark;
                if (invoice.Main.CustomsClearanceMark != null) Main_CustomsClearanceMark.InnerText = invoice.Main.CustomsClearanceMark;
                if (invoice.Main.Category != null) Main_Category.InnerText = invoice.Main.Category;
                if (invoice.Main.RelateNumber != null) Main_RelateNumber.InnerText = invoice.Main.RelateNumber;
                Main_InvoiceType.InnerText = invoice.Main.InvoiceType;
                if (invoice.Main.GroupMark != null) Main_GroupMark.InnerText = invoice.Main.GroupMark;
                Main_DonateMark.InnerText = invoice.Main.DonateMark;
                if (invoice.Main.BondedAreaConfirm != null) Main_BondedAreaConfirm.InnerText = invoice.Main.BondedAreaConfirm;
                Seller_Identifier.InnerText = invoice.Main.Seller.Identifier;
                Seller_Name.InnerText = invoice.Main.Seller.Name;
                if (invoice.Main.Seller.Address != null) Seller_Address.InnerText = invoice.Main.Seller.Address;
                if (invoice.Main.Seller.PersonInCharge != null) Seller_PersonInCharge.InnerText = invoice.Main.Seller.PersonInCharge;
                if (invoice.Main.Seller.TelephoneNumber != null) Seller_TelephoneNumber.InnerText = invoice.Main.Seller.TelephoneNumber;
                if (invoice.Main.Seller.FacsimileNumber != null) Seller_FacsimileNumber.InnerText = invoice.Main.Seller.FacsimileNumber;
                if (invoice.Main.Seller.EmailAddress != null) Seller_EmailAddress.InnerText = invoice.Main.Seller.EmailAddress;
                if (invoice.Main.Seller.CustomerNumber != null) Seller_CustomerNumber.InnerText = invoice.Main.Seller.CustomerNumber;
                if (invoice.Main.Seller.RoleRemark != null) Seller_RoleRemark.InnerText = invoice.Main.Seller.RoleRemark;
                Buyer_Identifier.InnerText = invoice.Main.Buyer.Identifier;
                Buyer_Name.InnerText = invoice.Main.Buyer.Name;
                if (invoice.Main.Buyer.Address != null) Buyer_Address.InnerText = invoice.Main.Buyer.Address;
                if (invoice.Main.Buyer.PersonInCharge != null) Buyer_PersonInCharge.InnerText = invoice.Main.Buyer.PersonInCharge;
                if (invoice.Main.Buyer.TelephoneNumber != null) Buyer_TelephoneNumber.InnerText = invoice.Main.Buyer.TelephoneNumber;
                if (invoice.Main.Buyer.FacsimileNumber != null) Buyer_FacsimileNumber.InnerText = invoice.Main.Buyer.FacsimileNumber;
                if (invoice.Main.Buyer.EmailAddress != null) Buyer_EmailAddress.InnerText = invoice.Main.Buyer.EmailAddress;
                if (invoice.Main.Buyer.CustomerNumber != null) Buyer_CustomerNumber.InnerText = invoice.Main.Buyer.CustomerNumber;
                if (invoice.Main.Buyer.RoleRemark != null) Buyer_RoleRemark.InnerText = invoice.Main.Buyer.RoleRemark;
                Amount_SalesAmount.InnerText = invoice.Amount.SalesAmount.ToString();
                Amount_TaxType.InnerText = invoice.Amount.TaxType;
                Amount_TaxRate.InnerText = invoice.Amount.TaxRate.ToString();
                Amount_TaxAmount.InnerText = invoice.Amount.TaxAmount.ToString();
                Amount_TotalAmount.InnerText = invoice.Amount.TaxAmount.ToString();
                if (invoice.Amount.DiscountAmount != null) Amount_DiscountAmount.InnerText = invoice.Amount.DiscountAmount.ToString();
                if (invoice.Amount.OriginalCurrencyAmount != null) Amount_OriginalCurrencyAmount.InnerText = invoice.Amount.OriginalCurrencyAmount.ToString();
                if (invoice.Amount.ExchangeRate != null) Amount_ExchangeRate.InnerText = invoice.Amount.ExchangeRate.ToString();
                if (invoice.Amount.Currency != null) Amount_Currency.InnerText = invoice.Amount.Currency;

                foreach (A0101.ClassToJson.DetailsProductItem productitem in invoice.Details)
                {
                    XmlElement ProductItem = xdoc.CreateElement("ProductItem");
                    XmlElement ProductItem_Description = xdoc.CreateElement("Description");
                    XmlElement ProductItem_Quantity = xdoc.CreateElement("Quantity");
                    XmlElement ProductItem_Unit = xdoc.CreateElement("Unit");
                    XmlElement ProductItem_UnitPrice = xdoc.CreateElement("UnitPrice");
                    XmlElement ProductItem_Amount = xdoc.CreateElement("Amount");
                    XmlElement ProductItem_SequenceNumber = xdoc.CreateElement("SequenceNumber");
                    XmlElement ProductItem_Remark = xdoc.CreateElement("Remark");
                    XmlElement ProductItem_RelateNumber = xdoc.CreateElement("RelateNumber");
                    ProductItem.AppendChild(ProductItem_Description);
                    ProductItem.AppendChild(ProductItem_Quantity);
                    ProductItem.AppendChild(ProductItem_Unit);
                    ProductItem.AppendChild(ProductItem_UnitPrice);
                    ProductItem.AppendChild(ProductItem_Amount);
                    ProductItem.AppendChild(ProductItem_SequenceNumber);
                    ProductItem.AppendChild(ProductItem_Remark);
                    ProductItem.AppendChild(ProductItem_RelateNumber);
                    ProductItem_Description.InnerText = productitem.Description;
                    ProductItem_Quantity.InnerText = productitem.Quantity.ToString();
                    ProductItem_UnitPrice.InnerText = productitem.UnitPrice.ToString();
                    ProductItem_Amount.InnerText = productitem.Amount.ToString();
                    ProductItem_SequenceNumber.InnerText = productitem.SequenceNumber.ToString();
                    if (productitem.Unit != null) ProductItem_Unit.InnerText = productitem.Unit;
                    if (productitem.Remark != null) ProductItem_Remark.InnerText = productitem.Remark;
                    if (productitem.RelateNumber != null) ProductItem_RelateNumber.InnerText = productitem.RelateNumber;
                    Details.AppendChild(ProductItem);
                }
                XmlMigOperation.Deces(xdoc.DocumentElement);
                //寫入檔案  
                string path = XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + invoice.Main.Seller.Identifier + "_" + invoice.Main.InvoiceNumber + ".xml";
                xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + invoice.Main.Seller.Identifier + "_" + invoice.Main.InvoiceNumber + ".xml";
            }
            return msg;
        }
        public static string JsonToXml(string json)
        {
            StringBuilder msg = new StringBuilder();
            A0101.ClassToJson.Invoice[] invoices = Newtonsoft.Json.JsonConvert.DeserializeObject<A0101.ClassToJson.Invoice[]>(json);
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);
            foreach (A0101.ClassToJson.Invoice invoice in invoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("Invoice", A0101.ver, "3.1");
                string ErrorMsg = A0101.CreateXmlDoc(invoice, xdoc, A0101.ver);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg.AppendLine(ErrorMsg);
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += invoice.Main.Seller.Identifier + "','";
                    sqlok += invoice.Main.InvoiceNumber + "','";
                    sqlok += invoice.Main.InvoiceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += invoice.Main.Seller.Identifier + "','";
                    sqlerror += invoice.Main.InvoiceNumber + "','";
                    sqlerror += invoice.Main.InvoiceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg.AppendLine(e.Message); }
                }
            }
            return msg.ToString();
        }
 
    }
    class C0401
    {
        static string ver = "C0401";
        public class ClassToJson
        {
            public partial class Invoice
            {

                private Main mainField;

                private DetailsProductItem[] detailsField;

                private Amount amountField;

                /// <remarks/>
                public Main Main
                {
                    get
                    {
                        return this.mainField;
                    }
                    set
                    {
                        this.mainField = value;
                    }
                }

                /// <remarks/>
                public DetailsProductItem[] Details
                {
                    get
                    {
                        return this.detailsField;
                    }
                    set
                    {
                        this.detailsField = value;
                    }
                }

                /// <remarks/>
                public Amount Amount
                {
                    get
                    {
                        return this.amountField;
                    }
                    set
                    {
                        this.amountField = value;
                    }
                }
            }
            public partial class Main
            {

                private string invoiceNumberField;

                private string invoiceDateField;

                private string invoiceTimeField;

                private MainSeller sellerField;

                private MainBuyer buyerField;

                private string checkNumberField;

                private string buyerRemarkField;

                private string mainRemarkField;

                private string customsClearanceMarkField;

                private string categoryField;

                private string relateNumberField;

                private string invoiceTypeField;

                private string groupMarkField;

                private string donateMarkField;

                private string carrierTypeField;

                private string carrierId1Field;

                private string carrierId2Field;

                private string printMarkField;

                private string nPOBANField;

                private string randomNumberField;

                /// <remarks/>
                public string InvoiceNumber
                {
                    get
                    {
                        return this.invoiceNumberField;
                    }
                    set
                    {
                        this.invoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceDate
                {
                    get
                    {
                        return this.invoiceDateField;
                    }
                    set
                    {
                        this.invoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceTime
                {
                    get
                    {
                        return this.invoiceTimeField;
                    }
                    set
                    {
                        this.invoiceTimeField = value;
                    }
                }

                /// <remarks/>
                public MainSeller Seller
                {
                    get
                    {
                        return this.sellerField;
                    }
                    set
                    {
                        this.sellerField = value;
                    }
                }

                /// <remarks/>
                public MainBuyer Buyer
                {
                    get
                    {
                        return this.buyerField;
                    }
                    set
                    {
                        this.buyerField = value;
                    }
                }

                /// <remarks/>
                public string CheckNumber
                {
                    get
                    {
                        return this.checkNumberField;
                    }
                    set
                    {
                        this.checkNumberField = value;
                    }
                }

                /// <remarks/>
                public string BuyerRemark
                {
                    get
                    {
                        return this.buyerRemarkField;
                    }
                    set
                    {
                        this.buyerRemarkField = value;
                    }
                }

                /// <remarks/>
                public string MainRemark
                {
                    get
                    {
                        return this.mainRemarkField;
                    }
                    set
                    {
                        this.mainRemarkField = value;
                    }
                }

                /// <remarks/>
                public string CustomsClearanceMark
                {
                    get
                    {
                        return this.customsClearanceMarkField;
                    }
                    set
                    {
                        this.customsClearanceMarkField = value;
                    }
                }

                /// <remarks/>

                /// <remarks/>
                public string Category
                {
                    get
                    {
                        return this.categoryField;
                    }
                    set
                    {
                        this.categoryField = value;
                    }
                }

                /// <remarks/>
                public string RelateNumber
                {
                    get
                    {
                        return this.relateNumberField;
                    }
                    set
                    {
                        this.relateNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceType
                {
                    get
                    {
                        return this.invoiceTypeField;
                    }
                    set
                    {
                        this.invoiceTypeField = value;
                    }
                }

                /// <remarks/>
                public string GroupMark
                {
                    get
                    {
                        return this.groupMarkField;
                    }
                    set
                    {
                        this.groupMarkField = value;
                    }
                }

                /// <remarks/>
                public string DonateMark
                {
                    get
                    {
                        return this.donateMarkField;
                    }
                    set
                    {
                        this.donateMarkField = value;
                    }
                }

                /// <remarks/>
                public string CarrierType
                {
                    get
                    {
                        return this.carrierTypeField;
                    }
                    set
                    {
                        this.carrierTypeField = value;
                    }
                }

                /// <remarks/>
                public string CarrierId1
                {
                    get
                    {
                        return this.carrierId1Field;
                    }
                    set
                    {
                        this.carrierId1Field = value;
                    }
                }

                /// <remarks/>
                public string CarrierId2
                {
                    get
                    {
                        return this.carrierId2Field;
                    }
                    set
                    {
                        this.carrierId2Field = value;
                    }
                }

                /// <remarks/>
                public string PrintMark
                {
                    get
                    {
                        return this.printMarkField;
                    }
                    set
                    {
                        this.printMarkField = value;
                    }
                }

                /// <remarks/>
                public string NPOBAN
                {
                    get
                    {
                        return this.nPOBANField;
                    }
                    set
                    {
                        this.nPOBANField = value;
                    }
                }

                /// <remarks/>
                public string RandomNumber
                {
                    get
                    {
                        return this.randomNumberField;
                    }
                    set
                    {
                        this.randomNumberField = value;
                    }
                }
            }
            public partial class MainSeller
            {

                private string identifierField;

                private string nameField;

                private string addressField;

                private string personInChargeField;

                private string telephoneNumberField;

                private string facsimileNumberField;

                private string emailAddressField;

                private string customerNumberField;

                private string roleRemarkField;

                /// <remarks/>
                public string Identifier
                {
                    get
                    {
                        return this.identifierField;
                    }
                    set
                    {
                        this.identifierField = value;
                    }
                }

                /// <remarks/>
                public string Name
                {
                    get
                    {
                        return this.nameField;
                    }
                    set
                    {
                        this.nameField = value;
                    }
                }

                /// <remarks/>
                public string Address
                {
                    get
                    {
                        return this.addressField;
                    }
                    set
                    {
                        this.addressField = value;
                    }
                }

                /// <remarks/>
                public string PersonInCharge
                {
                    get
                    {
                        return this.personInChargeField;
                    }
                    set
                    {
                        this.personInChargeField = value;
                    }
                }

                /// <remarks/>
                public string TelephoneNumber
                {
                    get
                    {
                        return this.telephoneNumberField;
                    }
                    set
                    {
                        this.telephoneNumberField = value;
                    }
                }

                /// <remarks/>
                public string FacsimileNumber
                {
                    get
                    {
                        return this.facsimileNumberField;
                    }
                    set
                    {
                        this.facsimileNumberField = value;
                    }
                }

                /// <remarks/>
                public string EmailAddress
                {
                    get
                    {
                        return this.emailAddressField;
                    }
                    set
                    {
                        this.emailAddressField = value;
                    }
                }

                /// <remarks/>
                public string CustomerNumber
                {
                    get
                    {
                        return this.customerNumberField;
                    }
                    set
                    {
                        this.customerNumberField = value;
                    }
                }

                /// <remarks/>
                public string RoleRemark
                {
                    get
                    {
                        return this.roleRemarkField;
                    }
                    set
                    {
                        this.roleRemarkField = value;
                    }
                }
            }
            public partial class Amount
            {

                private long salesAmountField;

                private decimal freeTaxSalesAmountField;

                private decimal zeroTaxSalesAmountField;

                private string taxTypeField;

                private decimal taxRateField;

                private long taxAmountField;

                private long totalAmountField;

                private long discountAmountField;

                private decimal originalCurrencyAmountField;

                private decimal exchangeRateField;

                private string currencyField;


                /// <remarks/>
                public long SalesAmount
                {
                    get
                    {
                        return this.salesAmountField;
                    }
                    set
                    {
                        this.salesAmountField = value;
                    }
                }

                /// <remarks/>
                public decimal FreeTaxSalesAmount
                {
                    get
                    {
                        return this.freeTaxSalesAmountField;
                    }
                    set
                    {
                        this.freeTaxSalesAmountField = value;
                    }
                }

                /// <remarks/>
                public decimal ZeroTaxSalesAmount
                {
                    get
                    {
                        return this.zeroTaxSalesAmountField;
                    }
                    set
                    {
                        this.zeroTaxSalesAmountField = value;
                    }
                }

                /// <remarks/>
                public string TaxType
                {
                    get
                    {
                        return this.taxTypeField;
                    }
                    set
                    {
                        this.taxTypeField = value;
                    }
                }

                /// <remarks/>
                public decimal TaxRate
                {
                    get
                    {
                        return this.taxRateField;
                    }
                    set
                    {
                        this.taxRateField = value;
                    }
                }

                /// <remarks/>
                public long TaxAmount
                {
                    get
                    {
                        return this.taxAmountField;
                    }
                    set
                    {
                        this.taxAmountField = value;
                    }
                }

                /// <remarks/>
                public long TotalAmount
                {
                    get
                    {
                        return this.totalAmountField;
                    }
                    set
                    {
                        this.totalAmountField = value;
                    }
                }

                /// <remarks/>
                public long DiscountAmount
                {
                    get
                    {
                        return this.discountAmountField;
                    }
                    set
                    {
                        this.discountAmountField = value;
                    }
                }

                public decimal OriginalCurrencyAmount
                {
                    get
                    {
                        return this.originalCurrencyAmountField;
                    }
                    set
                    {
                        this.originalCurrencyAmountField = value;
                    }
                }

                public decimal ExchangeRate
                {
                    get
                    {
                        return this.exchangeRateField;
                    }
                    set
                    {
                        this.exchangeRateField = value;
                    }
                }


                public string Currency
                {
                    get
                    {
                        return this.currencyField;
                    }
                    set
                    {
                        this.currencyField = value;
                    }
                }

            }
            public partial class MainBuyer
            {

                private string identifierField;

                private string nameField;

                private string addressField;

                private string personInChargeField;

                private string telephoneNumberField;

                private string facsimileNumberField;

                private string emailAddressField;

                private string customerNumberField;

                private string roleRemarkField;

                /// <remarks/>
                public string Identifier
                {
                    get
                    {
                        return this.identifierField;
                    }
                    set
                    {
                        this.identifierField = value;
                    }
                }

                /// <remarks/>
                public string Name
                {
                    get
                    {
                        return this.nameField;
                    }
                    set
                    {
                        this.nameField = value;
                    }
                }

                /// <remarks/>
                public string Address
                {
                    get
                    {
                        return this.addressField;
                    }
                    set
                    {
                        this.addressField = value;
                    }
                }

                /// <remarks/>
                public string PersonInCharge
                {
                    get
                    {
                        return this.personInChargeField;
                    }
                    set
                    {
                        this.personInChargeField = value;
                    }
                }

                /// <remarks/>
                public string TelephoneNumber
                {
                    get
                    {
                        return this.telephoneNumberField;
                    }
                    set
                    {
                        this.telephoneNumberField = value;
                    }
                }

                /// <remarks/>
                public string FacsimileNumber
                {
                    get
                    {
                        return this.facsimileNumberField;
                    }
                    set
                    {
                        this.facsimileNumberField = value;
                    }
                }

                /// <remarks/>
                public string EmailAddress
                {
                    get
                    {
                        return this.emailAddressField;
                    }
                    set
                    {
                        this.emailAddressField = value;
                    }
                }

                /// <remarks/>
                public string CustomerNumber
                {
                    get
                    {
                        return this.customerNumberField;
                    }
                    set
                    {
                        this.customerNumberField = value;
                    }
                }

                /// <remarks/>
                public string RoleRemark
                {
                    get
                    {
                        return this.roleRemarkField;
                    }
                    set
                    {
                        this.roleRemarkField = value;
                    }
                }
            }
            public partial class DetailsProductItem
            {

                private string descriptionField;

                private decimal quantityField;

                private string unitField;

                private decimal unitPriceField;

                private decimal amountField;

                private string sequenceNumberField;

                private string remarkField;

                private string relateNumberField;

                /// <remarks/>
                public string Description
                {
                    get
                    {
                        return this.descriptionField;
                    }
                    set
                    {
                        this.descriptionField = value;
                    }
                }

                /// <remarks/>
                public decimal Quantity
                {
                    get
                    {
                        return this.quantityField;
                    }
                    set
                    {
                        this.quantityField = value;
                    }
                }

                /// <remarks/>
                public string Unit
                {
                    get
                    {
                        return this.unitField;
                    }
                    set
                    {
                        this.unitField = value;
                    }
                }

                /// <remarks/>
                public decimal UnitPrice
                {
                    get
                    {
                        return this.unitPriceField;
                    }
                    set
                    {
                        this.unitPriceField = value;
                    }
                }

                /// <remarks/>
                public decimal Amount
                {
                    get
                    {
                        return this.amountField;
                    }
                    set
                    {
                        this.amountField = value;
                    }
                }

                /// <remarks/>
                public string SequenceNumber
                {
                    get
                    {
                        return this.sequenceNumberField;
                    }
                    set
                    {
                        this.sequenceNumberField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }

                /// <remarks/>
                public string RelateNumber
                {
                    get
                    {
                        return this.relateNumberField;
                    }
                    set
                    {
                        this.relateNumberField = value;
                    }
                }
            }

        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("InvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Identifier", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Name", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 60;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Address", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 100;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_PersonInCharge", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 30;
            dt.Columns.Add(dc);
            dc = new System.Data.DataColumn("S_TelephoneNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_FacsimileNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_EmailAddress", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 80;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_CustomerNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_RoleRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 40;
            dt.Columns.Add(dc);


            dc = new System.Data.DataColumn("B_Identifier", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dc.DefaultValue = "0000000000";
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_Name", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 60;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_Address", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 100;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_PersonInCharge", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 30;
            dt.Columns.Add(dc);
            dc = new System.Data.DataColumn("B_TelephoneNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_FacsimileNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_EmailAddress", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 80;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_CustomerNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_RoleRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 40;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CheckNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("MainRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            dc = new System.Data.DataColumn("CustomsClearanceMark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Category", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("RelateNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("GroupMark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("DonateMark", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 1;
            dc.DefaultValue = "0";
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CarrierType", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 6;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CarrierId1", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 64;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CarrierId2", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 64;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("PrintMark", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("NPOBAN", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 7;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("RandomNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 4;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Description", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 256;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Quantity", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Unit", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 6;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("UnitPrice", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Amount", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SequenceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 3;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 40;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("I_RelateNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SalesAmount", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("FreeTaxSalesAmount", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dc.DefaultValue = 0;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ZeroTaxSalesAmount", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dc.DefaultValue = 0;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxRate", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TotalAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("DiscountAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = true;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("OriginalCurrencyAmount", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = true;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ExchangeRate", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = true;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Currency", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 3;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", SequenceNumber = "", msg = "", errorstring="";
                    InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                    SequenceNumber = dr["SequenceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName;
                        switch (tmp)
                        {
                            case "InvoiceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票號碼不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->發票長度錯誤,";
                                    if (!MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString())) msg += tmp + "->發票號碼格式錯誤,";
                                }
                                break;
                            case "InvoiceDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                                else
                                {
                                    errorstring = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (errorstring != "") msg += tmp + "->折讓證明單" + errorstring;
                                }
                                break;
                            case "InvoiceTime":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票時間不得空白,";
                                else
                                {
                                    errorstring = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                    if (errorstring != "") msg += tmp + "->折讓證明單" + errorstring;
                                }
                                break;
                            case "CheckNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 1) msg += tmp + "->發票檢查碼長度錯誤,";
                                }
                                break;
                            case "BuyerRemark":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 1) msg += tmp + "->買受人註記長度錯誤,";
                                    if (!MigInfo.datainfo.CkBuyerRemark(dr[tmp].ToString().Trim())) msg += tmp + "->買受人註記格式錯誤,";
                                }
                                break;
                            case "MainRemark":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 200) msg += tmp + "->總備註長度錯誤,";
                                }
                                break;
                            case "CustomsClearanceMark":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 1) msg += tmp + "->通關方式長度錯誤,";
                                    if (!MigInfo.datainfo.CkCustomsClearanceMark(dr[tmp].ToString().Trim())) msg += tmp + "->通關方式格式錯誤,";
                                }
                                break;
                            case "Category":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 2) msg += tmp + "->沖帳別長度錯誤,";
                                }
                                break;
                            case "RelateNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->相關號碼長度錯誤,";
                                }
                                break;
                            case "InvoiceType":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票類別不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 2) msg += tmp + "->發票類別長度錯誤,";
                                    if (!MigInfo.datainfo.CkInvoiceType(dr[tmp].ToString().Trim())) msg += tmp + "->發票類別格式錯誤,";
                                }
                                break;
                            case "GroupMark":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim() != "*") msg += tmp + "->彙開碼錯誤,";
                                }
                                break;
                            case "DonateMark":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->捐贈註記不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 1) msg += tmp + "->捐贈註記長度錯誤,";
                                    if (!MigInfo.datainfo.CkDonateMark(dr[tmp].ToString().Trim())) msg += tmp + "->捐贈註記格式錯誤,";
                                    else
                                    {
                                        if (dr[tmp].ToString().Trim() == "1")
                                        {
                                            if (dr["NPOBAN"].ToString().Trim() == "") msg += "社福團體->NPOBAN 捐贈發票社福團體編號不可為空值,";
                                            if (dr["PrintMark"].ToString().Trim() != "N") msg += "發票列印註記->PrintMark 必為 N,";
                                        }
                                    }
                                }
                                break;
                            case "CarrierType":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    string ctmp = MigInfo.datainfo.CkCarrierType(dr[tmp].ToString(), dr["CarrierId1"].ToString().Trim(), dr["CarrierId2"].ToString().Trim(), dr["PrintMark"].ToString().Trim());
                                    if (ctmp != "") msg += ctmp;
                                }
                                break;
                            case "CarrierId1":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 64) msg += tmp + "->載具顯碼id長度錯誤,";
                                    else if (dr["CarrierType"].ToString().Trim() == "") msg += "發票使用載具內外顯碼->CarrierType 載具類別號碼不可為空白值,";
                                    else if (dr["CarrierId2"].ToString().Trim() == "") msg += "發票使用載具內外顯碼->CarrierId2 載具類別號碼不可為空白值,";
                                }
                                break;
                            case "CarrierId2":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 64) msg += tmp + "->載具隱碼id長度錯誤,";
                                    else if (dr["CarrierType"].ToString().Trim() == "") msg += "發票使用載具內外顯碼->CarrierType 載具類別號碼不可為空白值,";
                                    else if (dr["CarrierId1"].ToString().Trim() == "") msg += "發票使用載具內外顯碼->CarrierId1 載具類別號碼不可為空白值,";
                                }
                                break;
                            case "PrintMark":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->紙本電子發票已列印註記不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 1) msg += tmp + "->紙本電子發票已列印註記長度錯誤,";
                                    if (!MigInfo.datainfo.CkPrintMark(dr[tmp].ToString().Trim())) msg += tmp + "->紙本電子發票已列印註記格式錯誤,";
                                    else
                                    {
                                        if (dr[tmp].ToString().Trim() == "Y" && dr["CarrierType"].ToString().Trim() != "3J0002")
                                        {
                                            if (dr["CarrierType"].ToString().Trim() != "") msg += "發票已列印->CarrierType 載具類別號碼不可填入值,";
                                            if (dr["CarrierId1"].ToString().Trim() != "") msg += "發票已列印->CarrierId1 載具外顯碼號碼不可填入值,";
                                            if (dr["CarrierId2"].ToString().Trim() != "") msg += "發票已列印->CarrierId2 載具內碼號碼不可填入值,";
                                        }
                                    }
                                }
                                break;
                            case "NPOBAN":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length < 3 || dr[tmp].ToString().Trim().Length > 7) msg += tmp + "->發票捐贈對象長度錯誤,";
                                }
                                break;
                            case "RandomNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票防偽隨機碼不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 4) msg += tmp + "->發票防偽隨機碼長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票防偽隨機碼格式錯誤,";
                                }
                                break;
                            case "S_Identifier":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統編不得空白,";
                                else
                                {
                                    int itmp = dr[tmp].ToString().Trim().Length;
                                    if (!(itmp == 8 || itmp == 10)) msg += tmp + "->賣方統編格式錯誤,";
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
                            case "PersonInCharge":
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
                                    if (MigInfo.datainfo.CkIsEmail(dr[tmp].ToString().Trim())) msg += "EmailAddress->買受人Email長度錯誤,";
                                }
                                break;
                            case "S_CustomerNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->賣方客戶碼長度錯誤,";
                                }
                                break;
                            case "S_RoleRemark":
                                if (dr[tmp] != null && dr["S_RoleRemark"].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->賣方角色註記長度錯誤,";
                                }
                                break;
                            case "B_dentifier":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買受人統編不得空白,";
                                else
                                {
                                    int itmp = dr[tmp].ToString().Trim().Length;
                                    if (!(itmp == 8 || itmp == 10)) msg += tmp+"->買受人統編長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買受人統編格式錯誤,";
                                    else if (dr[tmp].ToString().Trim() == "0000000000" && Convert.ToInt64(dr["TaxAmount"]) != 0) msg += "TaxAmount->買方為一般消費者稅額須為 0,";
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
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->買受人角色註記長度錯誤,";
                                }
                                break;
                            case "SalesAmount":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->銷售額合計不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->銷售額合計格式錯誤,";
                                    if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->銷售額不得為負數,";
                                }
                                break;
                            case "FreeTaxSalesAmount":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->免稅銷售額合計不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->免稅銷售額合計格式錯誤,";
                                    if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->免稅銷售額合計不得為負數,";
                                }
                                break;
                            case "ZeroTaxSalesAmount":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->零稅率銷售額合計不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->零稅率銷售額合計格式錯誤,";
                                    if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->零稅率銷售額合計不得為負數,";
                                }
                                break;
                            case "TaxType":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->課稅別不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkTaxType(dr[tmp].ToString().Trim())) msg += tmp + "->課稅別格式錯誤,";
                                }
                                break;
                            case "TaxRate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->稅率不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->稅率格式錯誤,";
                                }
                                break;
                            case "TaxAmount":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->營業稅額不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->營業稅額格式錯誤,";
                                    if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->營業稅不得為負數,";
                                }
                                break;
                            case "TotalAmount":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->總計額不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->總計額格式錯誤,";
                                    if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->總計額不得為負數,";
                                    else if (System.Convert.ToInt64(dr[tmp]) == 0 && dr["PrintMark"].ToString().Trim() != "N") msg += tmp + "->總計額為 0 發票列印註記須為[N],";
                                }
                                break;
                            case "DiscountAmount":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->扣抵金額格式錯誤,";
                                }

                                break;
                            case "OriginalCurrencyAmount":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->原幣金額格式錯誤,";
                                }
                                break;
                            case "ExchangeRate":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->匯率格式錯誤,";
                                }

                                break;
                            case "Currency":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (!MigInfo.datainfo.CkIsCurrency(dr[tmp].ToString().Trim())) msg += tmp + "->幣別格式錯誤,";
                                }
                                break;
                            case "Description":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->品名不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length > 256) msg += tmp + "->品名長度錯誤,";
                                }
                                break;
                            case "Quantity":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->數量不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->數量格式錯誤,";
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
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->金額不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->金額格式錯誤,";
                                }
                                break;
                            //case "SequenceNumber":
                            //    if (dr[tmp].ToString().Trim() != "")
                            //    {
                            //        if (dr[tmp].ToString().Trim().Length > 3) msg += tmp + "->明細排列序號長度錯誤,";
                            //        if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->明細排列序號格式錯誤,";
                            //    }
                            //    break;
                            case "Unit":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 6) msg += tmp + "->單位長度錯誤,";
                                }
                                break;
                            case "Remark":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->單一欄位備註長度錯誤,";
                                }
                                break;
                            case "I_RelateNumber":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->相關號碼長度錯誤,";
                                }
                                break;
                        }
                    }
                    if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + "[" + SequenceNumber + "] : " + msg);
                }
            }
            return errormsg.ToString();
        }
        public static string DataTableToJson(System.Data.DataTable dt)
            {
                string jsonstring = "";
                List<ClassToJson.DetailsProductItem> ProductItems = new List<ClassToJson.DetailsProductItem>();
                List<ClassToJson.Invoice> invoices = new List<ClassToJson.Invoice>();
                ClassToJson.Invoice invoice = new ClassToJson.Invoice();
                invoice.Main = new ClassToJson.Main();
                invoice.Main.Buyer = new ClassToJson.MainBuyer();
                invoice.Main.Seller = new ClassToJson.MainSeller();
                invoice.Amount = new ClassToJson.Amount();
                string invtemp = "", invtempold = "";
                int items = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    if (invtemp != dr["InvoiceNumber"].ToString().Trim())
                    {
                        //新增發票
                        if (invtemp != "")
                        {
                            invtempold = invtemp;
                            invoice.Details = ProductItems.ToArray();
                            invoices.Add(invoice);
                            invoice = new ClassToJson.Invoice();
                            invoice.Main = new ClassToJson.Main();
                            invoice.Main.Buyer = new ClassToJson.MainBuyer();
                            invoice.Main.Seller = new ClassToJson.MainSeller();
                            invoice.Amount = new ClassToJson.Amount();
                            ProductItems = new List<ClassToJson.DetailsProductItem>();
                            items = 0;
                        }
                        invtemp = dr["InvoiceNumber"].ToString().Trim();
                        invoice.Main.InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                        invoice.Main.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                        invoice.Main.InvoiceTime = dr["InvoiceTime"].ToString().Trim();
                        if (dr["CheckNumber"].ToString().Trim() != "") invoice.Main.CheckNumber = dr["CheckNumber"].ToString().Trim();
                        if (dr["BuyerRemark"].ToString().Trim() != "") invoice.Main.BuyerRemark = dr["BuyerRemark"].ToString().Trim();
                        if (dr["MainRemark"].ToString().Trim() != "") invoice.Main.MainRemark = dr["MainRemark"].ToString().Trim();
                        if (dr["CustomsClearanceMark"].ToString().Trim() != "") invoice.Main.CustomsClearanceMark = dr["CustomsClearanceMark"].ToString().Trim();
                        if (dr["Category"].ToString().Trim() != "") invoice.Main.Category = dr["Category"].ToString().Trim();
                        if (dr["RelateNumber"].ToString().Trim() != "") invoice.Main.RelateNumber = dr["RelateNumber"].ToString().Trim();
                        invoice.Main.InvoiceType = String.Format("{0:00}", Convert.ToInt16(dr["InvoiceType"]));
                        if (dr["GroupMark"].ToString().Trim() != "") invoice.Main.GroupMark = dr["GroupMark"].ToString().Trim();
                        invoice.Main.DonateMark = dr["DonateMark"].ToString().Trim();
                        if (dr["CarrierType"].ToString().Trim() != "") invoice.Main.CarrierType = dr["CarrierType"].ToString().Trim();
                        if (dr["CarrierId1"].ToString().Trim() != "") invoice.Main.CarrierId1 = dr["CarrierId1"].ToString().Trim();
                        if (dr["CarrierId2"].ToString().Trim() != "") invoice.Main.CarrierId2 = dr["CarrierId2"].ToString().Trim();
                        if (dr["PrintMark"].ToString().Trim() != "") invoice.Main.PrintMark = dr["PrintMark"].ToString().Trim();
                        if (dr["NPOBAN"].ToString().Trim() != "") invoice.Main.NPOBAN = dr["NPOBAN"].ToString().Trim();
                        if (dr["RandomNumber"].ToString().Trim() != "") invoice.Main.RandomNumber = dr["RandomNumber"].ToString().Trim();
                        //    bc.Attachment = dr["Attachment"].ToString().Trim();
                        invoice.Main.Seller.Identifier = dr["S_Identifier"].ToString().Trim();
                        invoice.Main.Seller.Name = dr["S_Name"].ToString().Trim();
                        if (dr["S_Address"].ToString().Trim() != "") invoice.Main.Seller.Address = dr["S_Address"].ToString().Trim();
                        if (dr["S_PersonInCharge"].ToString().Trim() != "") invoice.Main.Seller.PersonInCharge = dr["S_PersonInCharge"].ToString().Trim();
                        if (dr["S_TelephoneNumber"].ToString().Trim() != "") invoice.Main.Seller.TelephoneNumber = dr["S_TelephoneNumber"].ToString().Trim();
                        if (dr["S_FacsimileNumber"].ToString().Trim() != "") invoice.Main.Seller.FacsimileNumber = dr["S_FacsimileNumber"].ToString().Trim();
                        if (dr["S_EmailAddress"].ToString().Trim() != "") invoice.Main.Seller.EmailAddress = dr["S_EmailAddress"].ToString().Trim();
                        if (dr["S_CustomerNumber"].ToString().Trim() != "") invoice.Main.Seller.CustomerNumber = dr["S_CustomerNumber"].ToString().Trim();
                        if (dr["S_RoleRemark"].ToString().Trim() != "") invoice.Main.Seller.RoleRemark = dr["S_RoleRemark"].ToString().Trim();
                        invoice.Main.Buyer.Identifier = dr["B_Identifier"].ToString().Trim();
                        invoice.Main.Buyer.Name = dr["B_Name"].ToString().Trim();
                        //if (dr["B_Address"].ToString().Trim() != "") invoice.Main.Buyer.Address = dr["B_Address"].ToString().Trim();
                        if (dr["B_PersonInCharge"].ToString().Trim() != "") invoice.Main.Buyer.PersonInCharge = dr["B_PersonInCharge"].ToString().Trim();
                        if (dr["B_TelephoneNumber"].ToString().Trim() != "") invoice.Main.Buyer.TelephoneNumber = dr["B_TelephoneNumber"].ToString().Trim();
                        if (dr["B_FacsimileNumber"].ToString().Trim() != "") invoice.Main.Buyer.FacsimileNumber = dr["B_FacsimileNumber"].ToString().Trim();
                        if (dr["B_EmailAddress"].ToString().Trim() != "") invoice.Main.Buyer.EmailAddress = dr["B_EmailAddress"].ToString().Trim();
                        if (dr["B_CustomerNumber"].ToString().Trim() != "") invoice.Main.Buyer.CustomerNumber = dr["B_CustomerNumber"].ToString().Trim();
                        if (dr["B_RoleRemark"].ToString().Trim() != "") invoice.Main.Buyer.RoleRemark = dr["B_RoleRemark"].ToString().Trim();
                        invoice.Amount.SalesAmount = Convert.ToInt64(dr["SalesAmount"]);
                        invoice.Amount.FreeTaxSalesAmount = Convert.ToDecimal(dr["FreeTaxSalesAmount"]);
                        invoice.Amount.ZeroTaxSalesAmount = Convert.ToDecimal(dr["ZeroTaxSalesAmount"]);
                        invoice.Amount.TaxType = dr["TaxType"].ToString().Trim();
                        invoice.Amount.TaxRate = Convert.ToDecimal(dr["TaxRate"]);
                        invoice.Amount.TaxAmount = Convert.ToInt64(dr["TaxAmount"]);
                        invoice.Amount.TotalAmount = Convert.ToInt64(dr["TotalAmount"]);
                        if (dr["DiscountAmount"].ToString().Trim() != "") invoice.Amount.DiscountAmount = Convert.ToInt64(dr["DiscountAmount"]);
                        if (dr["OriginalCurrencyAmount"].ToString().Trim() != "") invoice.Amount.OriginalCurrencyAmount = Convert.ToDecimal(dr["OriginalCurrencyAmount"]);
                        if (dr["ExchangeRate"].ToString().Trim() != "") invoice.Amount.ExchangeRate = Convert.ToDecimal(dr["ExchangeRate"]);
                        if (dr["Currency"].ToString().Trim() != "") invoice.Amount.Currency = dr["Currency"].ToString().Trim();
                    }
                    items++;
                    ClassToJson.DetailsProductItem ProductItem = new ClassToJson.DetailsProductItem();
                    ProductItem.Description = dr["Description"].ToString().Trim();
                    ProductItem.Quantity = Convert.ToDecimal(dr["Quantity"]);
                    ProductItem.UnitPrice = Convert.ToDecimal(dr["UnitPrice"]);
                    ProductItem.Amount = Convert.ToDecimal(dr["Amount"]);
                    ProductItem.SequenceNumber = String.Format("{0:00}", items);
                    if (dr["Unit"].ToString().Trim() != "") ProductItem.Unit = dr["Unit"].ToString().Trim();
                    if (dr["Remark"].ToString().Trim() != "") ProductItem.Remark = dr["Remark"].ToString().Trim();
                    if (dr["I_RelateNumber"].ToString().Trim() != "") ProductItem.RelateNumber = dr["I_RelateNumber"].ToString().Trim();
                    ProductItems.Add(ProductItem);
                }
                if (invtempold != invtemp)
                {
                    invoices.Add(invoice);
                    invoice.Details = ProductItems.ToArray();
                }
                jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(invoices, Newtonsoft.Json.Formatting.Indented);
                string filedname = ver + "_" + invoice.Main.Seller.Identifier + "_" + invoice.Main.InvoiceNumber + ".json";
                XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
                return filedname;
            }
        public static void CreateXmlDoc(ClassToJson.Invoice invoice, XmlDocument xdoc)
        {
            XmlElement Main = xdoc.CreateElement("Main");
            XmlElement Seller = xdoc.CreateElement("Seller");
            XmlElement Buyer = xdoc.CreateElement("Buyer");
            XmlElement Details = xdoc.CreateElement("Details");
            XmlElement Amount = xdoc.CreateElement("Amount");
            xdoc.DocumentElement.AppendChild(Main);
            xdoc.DocumentElement.AppendChild(Details);
            xdoc.DocumentElement.AppendChild(Amount);
            XmlElement Seller_Identifier = xdoc.CreateElement("Identifier");
            XmlElement Seller_Name = xdoc.CreateElement("Name");
            XmlElement Seller_Address = xdoc.CreateElement("Address");
            XmlElement Seller_PersonInCharge = xdoc.CreateElement("PersonInCharge");
            XmlElement Seller_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
            XmlElement Seller_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
            XmlElement Seller_EmailAddress = xdoc.CreateElement("EmailAddress");
            XmlElement Seller_CustomerNumber = xdoc.CreateElement("CustomerNumber");
            XmlElement Seller_RoleRemark = xdoc.CreateElement("RoleRemark");
            Seller.AppendChild(Seller_Identifier);
            Seller.AppendChild(Seller_Name);
            Seller.AppendChild(Seller_Address);
            Seller.AppendChild(Seller_PersonInCharge);
            Seller.AppendChild(Seller_TelephoneNumber);
            Seller.AppendChild(Seller_FacsimileNumber);
            Seller.AppendChild(Seller_EmailAddress);
            Seller.AppendChild(Seller_CustomerNumber);
            Seller.AppendChild(Seller_RoleRemark);

            XmlElement Buyer_Identifier = xdoc.CreateElement("Identifier");
            XmlElement Buyer_Name = xdoc.CreateElement("Name");
            XmlElement Buyer_Address = xdoc.CreateElement("Address");
            XmlElement Buyer_PersonInCharge = xdoc.CreateElement("PersonInCharge");
            XmlElement Buyer_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
            XmlElement Buyer_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
            XmlElement Buyer_EmailAddress = xdoc.CreateElement("EmailAddress");
            XmlElement Buyer_CustomerNumber = xdoc.CreateElement("CustomerNumber");
            XmlElement Buyer_RoleRemark = xdoc.CreateElement("RoleRemark");
            Buyer.AppendChild(Buyer_Identifier);
            Buyer.AppendChild(Buyer_Name);
            Buyer.AppendChild(Buyer_Address);
            Buyer.AppendChild(Buyer_PersonInCharge);
            Buyer.AppendChild(Buyer_TelephoneNumber);
            Buyer.AppendChild(Buyer_FacsimileNumber);
            Buyer.AppendChild(Buyer_EmailAddress);
            Buyer.AppendChild(Buyer_CustomerNumber);
            Buyer.AppendChild(Buyer_RoleRemark);

            XmlElement Main_InvoiceNumber = xdoc.CreateElement("InvoiceNumber");
            XmlElement Main_InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement Main_InvoiceTime = xdoc.CreateElement("InvoiceTime");
            XmlElement Main_CheckNumber = xdoc.CreateElement("CheckNumber");
            XmlElement Main_BuyerRemark = xdoc.CreateElement("BuyerRemark");
            XmlElement Main_MainRemark = xdoc.CreateElement("MainRemark");
            XmlElement Main_CustomsClearanceMark = xdoc.CreateElement("CustomsClearanceMark");
            XmlElement Main_Category = xdoc.CreateElement("Category");
            XmlElement Main_RelateNumber = xdoc.CreateElement("RelateNumber");
            XmlElement Main_InvoiceType = xdoc.CreateElement("InvoiceType");
            XmlElement Main_GroupMark = xdoc.CreateElement("GroupMark");
            XmlElement Main_DonateMark = xdoc.CreateElement("DonateMark");
            XmlElement Main_CarrierType = xdoc.CreateElement("CarrierType");
            XmlElement Main_CarrierId1 = xdoc.CreateElement("CarrierId1");
            XmlElement Main_CarrierId2 = xdoc.CreateElement("CarrierId2");
            XmlElement Main_PrintMark = xdoc.CreateElement("PrintMark");
            XmlElement Main_NPOBAN = xdoc.CreateElement("NPOBAN");
            XmlElement Main_RandomNumber = xdoc.CreateElement("RandomNumber");
            Main.AppendChild(Main_InvoiceNumber);
            Main.AppendChild(Main_InvoiceDate);
            Main.AppendChild(Main_InvoiceTime);
            Main.AppendChild(Seller);
            Main.AppendChild(Buyer);
            Main.AppendChild(Main_CheckNumber);
            Main.AppendChild(Main_BuyerRemark);
            Main.AppendChild(Main_MainRemark);
            Main.AppendChild(Main_CustomsClearanceMark);
            Main.AppendChild(Main_Category);
            Main.AppendChild(Main_RelateNumber);
            Main.AppendChild(Main_InvoiceType);
            Main.AppendChild(Main_GroupMark);
            Main.AppendChild(Main_DonateMark);
            Main.AppendChild(Main_CarrierType);
            Main.AppendChild(Main_CarrierId1);
            Main.AppendChild(Main_CarrierId2);
            Main.AppendChild(Main_PrintMark);
            Main.AppendChild(Main_NPOBAN);
            Main.AppendChild(Main_RandomNumber);

            XmlElement Amount_SalesAmount = xdoc.CreateElement("SalesAmount");
            XmlElement Amount_FreeTaxSalesAmount = xdoc.CreateElement("FreeTaxSalesAmount");
            XmlElement Amount_ZeroTaxSalesAmount = xdoc.CreateElement("ZeroTaxSalesAmount");
            XmlElement Amount_TaxType = xdoc.CreateElement("TaxType");
            XmlElement Amount_TaxRate = xdoc.CreateElement("TaxRate");
            XmlElement Amount_TaxAmount = xdoc.CreateElement("TaxAmount");
            XmlElement Amount_TotalAmount = xdoc.CreateElement("TotalAmount");
            XmlElement Amount_DiscountAmount = xdoc.CreateElement("DiscountAmount");
            XmlElement Amount_OriginalCurrencyAmount = xdoc.CreateElement("OriginalCurrencyAmount");
            XmlElement Amount_ExchangeRate = xdoc.CreateElement("ExchangeRate");
            XmlElement Amount_Currency = xdoc.CreateElement("Currency");
            Amount.AppendChild(Amount_SalesAmount);
            Amount.AppendChild(Amount_FreeTaxSalesAmount);
            Amount.AppendChild(Amount_ZeroTaxSalesAmount);
            Amount.AppendChild(Amount_TaxType);
            Amount.AppendChild(Amount_TaxRate);
            Amount.AppendChild(Amount_TaxAmount);
            Amount.AppendChild(Amount_TotalAmount);
            Amount.AppendChild(Amount_DiscountAmount);
            Amount.AppendChild(Amount_OriginalCurrencyAmount);
            Amount.AppendChild(Amount_ExchangeRate);
            Amount.AppendChild(Amount_Currency);

            Main_InvoiceNumber.InnerText = invoice.Main.InvoiceNumber;
            Main_InvoiceDate.InnerText = invoice.Main.InvoiceDate;
            Main_InvoiceTime.InnerText = invoice.Main.InvoiceTime;
            if (invoice.Main.CheckNumber != null) Main_CheckNumber.InnerText = invoice.Main.CheckNumber;
            if (invoice.Main.BuyerRemark != null) Main_BuyerRemark.InnerText = invoice.Main.BuyerRemark;
            if (invoice.Main.MainRemark != null) Main_MainRemark.InnerText = invoice.Main.MainRemark;
            if (invoice.Main.CustomsClearanceMark != null) Main_CustomsClearanceMark.InnerText = invoice.Main.CustomsClearanceMark;
            if (invoice.Main.Category != null) Main_Category.InnerText = invoice.Main.Category;
            if (invoice.Main.RelateNumber != null) Main_RelateNumber.InnerText = invoice.Main.RelateNumber;
            Main_InvoiceType.InnerText = invoice.Main.InvoiceType;
            if (invoice.Main.GroupMark != null) Main_GroupMark.InnerText = invoice.Main.GroupMark;
            Main_DonateMark.InnerText = invoice.Main.DonateMark;
            if (invoice.Main.CarrierType != null) Main_CarrierType.InnerText = invoice.Main.CarrierType;
            if (invoice.Main.CarrierId1 != null) Main_CarrierId1.InnerText = invoice.Main.CarrierId1;
            if (invoice.Main.CarrierId2 != null) Main_CarrierId2.InnerText = invoice.Main.CarrierId2;
            Main_PrintMark.InnerText = invoice.Main.PrintMark;
            if (invoice.Main.BuyerRemark != null) Main_NPOBAN.InnerText = invoice.Main.NPOBAN;
            Main_RandomNumber.InnerText = invoice.Main.RandomNumber;
            //case "Attachment":
            //    bc.Attachment = dr["Attachment"].ToString().Trim();
            //    break;
            Seller_Identifier.InnerText = invoice.Main.Seller.Identifier;
            Seller_Name.InnerText = invoice.Main.Seller.Name;
            if (invoice.Main.Seller.Address != null) Seller_Address.InnerText = invoice.Main.Seller.Address;
            if (invoice.Main.Seller.PersonInCharge != null) Seller_PersonInCharge.InnerText = invoice.Main.Seller.PersonInCharge;
            if (invoice.Main.Seller.TelephoneNumber != null) Seller_TelephoneNumber.InnerText = invoice.Main.Seller.TelephoneNumber;
            if (invoice.Main.Seller.FacsimileNumber != null) Seller_FacsimileNumber.InnerText = invoice.Main.Seller.FacsimileNumber;
            if (invoice.Main.Seller.EmailAddress != null) Seller_EmailAddress.InnerText = invoice.Main.Seller.EmailAddress;
            if (invoice.Main.Seller.CustomerNumber != null) Seller_CustomerNumber.InnerText = invoice.Main.Seller.CustomerNumber;
            if (invoice.Main.Seller.RoleRemark != null) Seller_RoleRemark.InnerText = invoice.Main.Seller.RoleRemark;
            Buyer_Identifier.InnerText = invoice.Main.Buyer.Identifier;
            Buyer_Name.InnerText = invoice.Main.Buyer.Name;
            if (invoice.Main.Buyer.Address != null) Buyer_Address.InnerText = invoice.Main.Buyer.Address;
            if (invoice.Main.Buyer.PersonInCharge != null) Buyer_PersonInCharge.InnerText = invoice.Main.Buyer.PersonInCharge;
            if (invoice.Main.Buyer.TelephoneNumber != null) Buyer_TelephoneNumber.InnerText = invoice.Main.Buyer.TelephoneNumber;
            if (invoice.Main.Buyer.FacsimileNumber != null) Buyer_FacsimileNumber.InnerText = invoice.Main.Buyer.FacsimileNumber;
            if (invoice.Main.Buyer.EmailAddress != null) Buyer_EmailAddress.InnerText = invoice.Main.Buyer.EmailAddress;
            if (invoice.Main.Buyer.CustomerNumber != null) Buyer_CustomerNumber.InnerText = invoice.Main.Buyer.CustomerNumber;
            if (invoice.Main.Buyer.RoleRemark != null) Buyer_RoleRemark.InnerText = invoice.Main.Buyer.RoleRemark;
            Amount_SalesAmount.InnerText = invoice.Amount.SalesAmount.ToString();
            Amount_FreeTaxSalesAmount.InnerText = invoice.Amount.FreeTaxSalesAmount.ToString();
            Amount_ZeroTaxSalesAmount.InnerText = invoice.Amount.ZeroTaxSalesAmount.ToString();
            Amount_TaxType.InnerText = invoice.Amount.TaxType;
            Amount_TaxRate.InnerText = invoice.Amount.TaxRate.ToString();
            Amount_TaxAmount.InnerText = invoice.Amount.TaxAmount.ToString();
            Amount_TotalAmount.InnerText = invoice.Amount.TaxAmount.ToString();
            if (invoice.Amount.DiscountAmount != null) Amount_DiscountAmount.InnerText = invoice.Amount.DiscountAmount.ToString();
            if (invoice.Amount.OriginalCurrencyAmount != null) Amount_OriginalCurrencyAmount.InnerText = invoice.Amount.OriginalCurrencyAmount.ToString();
            if (invoice.Amount.ExchangeRate != null) Amount_ExchangeRate.InnerText = invoice.Amount.ExchangeRate.ToString();
            if (invoice.Amount.Currency != null) Amount_Currency.InnerText = invoice.Amount.Currency;

            foreach (ClassToJson.DetailsProductItem productitem in invoice.Details)
            {
                XmlElement ProductItem = xdoc.CreateElement("ProductItem");
                XmlElement ProductItem_Description = xdoc.CreateElement("Description");
                XmlElement ProductItem_Quantity = xdoc.CreateElement("Quantity");
                XmlElement ProductItem_Unit = xdoc.CreateElement("Unit");
                XmlElement ProductItem_UnitPrice = xdoc.CreateElement("UnitPrice");
                XmlElement ProductItem_Amount = xdoc.CreateElement("Amount");
                XmlElement ProductItem_SequenceNumber = xdoc.CreateElement("SequenceNumber");
                XmlElement ProductItem_Remark = xdoc.CreateElement("Remark");
                XmlElement ProductItem_RelateNumber = xdoc.CreateElement("RelateNumber");
                ProductItem.AppendChild(ProductItem_Description);
                ProductItem.AppendChild(ProductItem_Quantity);
                ProductItem.AppendChild(ProductItem_Unit);
                ProductItem.AppendChild(ProductItem_UnitPrice);
                ProductItem.AppendChild(ProductItem_Amount);
                ProductItem.AppendChild(ProductItem_SequenceNumber);
                ProductItem.AppendChild(ProductItem_Remark);
                ProductItem.AppendChild(ProductItem_RelateNumber);
                ProductItem_Description.InnerText = productitem.Description;
                ProductItem_Quantity.InnerText = productitem.Quantity.ToString();
                ProductItem_UnitPrice.InnerText = productitem.UnitPrice.ToString();
                ProductItem_Amount.InnerText = productitem.Amount.ToString();
                ProductItem_SequenceNumber.InnerText = productitem.SequenceNumber.ToString();
                if (productitem.Unit != null) ProductItem_Unit.InnerText = productitem.Unit;
                if (productitem.Remark != null) ProductItem_Remark.InnerText = productitem.Remark;
                if (productitem.RelateNumber != null) ProductItem_RelateNumber.InnerText = productitem.RelateNumber;
                Details.AppendChild(ProductItem);
            }
            XmlMigOperation.Deces(xdoc.DocumentElement);
            //寫入檔案  
            xdoc.Save(ver + "_" + invoice.Main.InvoiceNumber + "_" + invoice.Main.Seller.Identifier + ".xml");
        }
        public static void JsonToXml(string json)
        {
            ClassToJson.Invoice[] invoices = Newtonsoft.Json.JsonConvert.DeserializeObject<ClassToJson.Invoice[]>(json);           
            foreach (ClassToJson.Invoice invoice in invoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("Invoice", ver, "3.1");
                CreateXmlDoc(invoice, xdoc);
            }
        }
    } 
    class A0401
    {
        static string ver = "A0401";
        public static ErpToXml.msgIfo CheckDbFields(System.Data.DataTable dt, string migstring)
        {
            List<string> errormsg = new List<string>();
            int errorcount = 0, totalcount = 0;
            bool isnew = true;
            int SequenceNumber = 0;
            string InvoiceNumber = "";
            foreach (DataRow dr in dt.Rows)
            {
                string msg = "";
                if (InvoiceNumber != dr["InvoiceNumber"].ToString().Trim())
                {
                    isnew = true;
                    totalcount++;
                    SequenceNumber = 1;
                    InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                }
                else
                {
                    SequenceNumber++;
                }
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName;
                    switch (tmp)
                    {
                        case "InvoiceNumber":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票號碼不得空白,";
                            else msg += MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString().Trim(), dr["InvoiceDate"].ToString().Trim(), dr["S_Identifier"].ToString().Trim(), false, migstring);
                            break;
                        case "InvoiceDate":
                            string tmp1 = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                            else msg += MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                            break;
                        case "InvoiceTime":
                            string tre = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票時間不得空白,";
                            else msg += MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                            break;
                        case "CheckNumber":
                            if (dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 10) msg += tmp + "->發票檢查碼長度錯誤,";
                            break;
                        case "BuyerRemark":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 1) msg += tmp + "->買受人註記長度錯誤,";
                                if (!MigInfo.datainfo.CkBuyerRemark(dr[tmp].ToString().Trim())) msg += tmp + "->買受人註記格式錯誤,";
                            }
                            break;
                        case "MainRemark":
                            if (dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 200) msg += tmp + "->總備註長度錯誤,";
                            break;
                        case "CustomsClearanceMark":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!MigInfo.datainfo.CkCustomsClearanceMark(dr[tmp].ToString().Trim())) msg += tmp + "->通關方式格式錯誤,";
                            }
                            break;
                        case "Category":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 2) msg += tmp + "->沖帳別長度錯誤,";
                            }
                            break;
                        case "RelateNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->相關號碼長度錯誤,";
                            }
                            break;
                        case "InvoiceType":
                            string tmp2 = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票類別不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkInvoiceType(dr[tmp].ToString().Trim())) msg += tmp + "->發票類別格式錯誤,";
                            }
                            break;
                        case "GroupMark":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim() != "*") msg += tmp + "->彙開碼錯誤,";
                            }
                            break;
                        case "DonateMark":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->捐贈註記不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkDonateMark(dr[tmp].ToString().Trim())) msg += tmp + "->捐贈註記格式錯誤,";
                            }
                            break;
                        //case "Attachment":
                        //    if (dr[tmp].ToString().Trim() != "")
                        //    {
                        //        //if(Convert.ToBase64CharArray(dr[tmpAttachment"]). >1) msg +=tmp+"->買受人簽署適用稅率長度錯誤,";
                        //        //if(!BondedAreaConfirm.Contains(dr[tmpBondedAreaConfirm"].ToString().Trim())) msg +=tmp+"->買受人簽署適用稅率格式錯誤,";
                        //    }
                        //    break;
                        case "BondedAreaConfirm":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 1) msg += tmp + "->買受人簽署適用稅率長度錯誤,";
                                if (!MigInfo.datainfo.CkBondedAreaConfirm(dr[tmp].ToString().Trim())) msg += tmp + "->買受人簽署適用稅率格式錯誤,";
                            }
                            break;
                        case "S_Identifier":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統編不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->賣方統編長度錯誤,";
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
                                if (!MigInfo.datainfo.CkIsEmail(dr[tmp].ToString().Trim())) msg += tmp + "->賣方Email格式錯誤,";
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
                        case "B_Identifier":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統編不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買方統編長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統編格式錯誤,";
                            }
                            break;
                        case "B_Name":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方名稱不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length < 2 || dr[tmp].ToString().Trim().Length > 60) msg += tmp + "->買方名稱錯誤,";
                            }
                            break;
                        case "B_Address":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 100) msg += tmp + "->買方地址長度錯誤,";
                            }
                            break;
                        case "B_PersonInCharge":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 30) msg += tmp + "->買方負責人長度錯誤,";
                            }
                            break;
                        case "B_TelephoneNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 26) msg += tmp + "->買方電話號碼長度錯誤,";
                            }
                            break;
                        case "B_FacsimileNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 26) msg += tmp + "->買方傳真號碼長度錯誤,";
                            }
                            break;
                        case "B_EmailAddress":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 80) msg += tmp + "->買方Email長度錯誤,";
                                if (!MigInfo.datainfo.CkIsEmail(dr[tmp].ToString().Trim())) msg += tmp + "->買方Email格式錯誤,";
                            }
                            break;
                        case "B_CustomerNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->買方客戶碼長度錯誤,";
                            }
                            break;
                        case "B_RoleRemark":
                            if (dr[tmp] != null && dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->買方角色註記長度錯誤,";
                            }
                            break;
                        case "SalesAmount":
                            string test = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->銷售額合計不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->銷售額合計格式錯誤,";
                                else if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->銷售額不得為負數,";
                            }
                            break;
                        case "TaxType":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->課稅別不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkTaxType(dr[tmp].ToString().Trim())) msg += tmp + "->課稅別格式錯誤,";
                            }
                            break;
                        case "TaxRate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->稅率不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->稅率格式錯誤,";
                            }
                            break;
                        case "TaxAmount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->營業稅額不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->營業稅額格式錯誤,";
                            }
                            break;
                        case "TotalAmount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->總計額不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->總計額格式錯誤,";
                                else if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->總計額不得為負數,";
                            }
                            break;
                        case "DiscountAmount":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!MigInfo.datainfo.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->扣抵金額格式錯誤,";
                            }

                            break;
                        case "OriginalCurrencyAmount":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->原幣金額格式錯誤,";
                            }
                            break;
                        case "ExchangeRate":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->匯率格式錯誤,";
                            }

                            break;
                        case "Currency":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length != 3) msg += tmp + "->幣別格式錯誤,";
                            }
                            break;
                        case "Description":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->品名不得空白,";
                            else if (dr[tmp].ToString().Trim().Length > 256) msg += tmp + "Description->品名長度錯誤,";
                            break;
                        case "Quantity":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->數量不得空白,";
                            else if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->數量格式錯誤,";
                            break;
                        case "UnitPrice":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->單價不得空白,";
                            else if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->單價格式錯誤,";
                            break;
                        case "Amount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->金額不得空白,";
                            else if (!MigInfo.datainfo.CkIsDecimal(dr[tmp].ToString().Trim())) msg += tmp + "->金額格式錯誤,";
                            break;
                        case "Unit":
                            if (dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 6) msg += tmp + "->單位長度錯誤,";
                            break;
                        case "Remark":
                            if (dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 40) msg += tmp + "->單一欄位備註長度錯誤,";
                            break;
                        case "I_RelateNumber":
                            if (dr[tmp] != null && dr[tmp].ToString().Trim() != "" && dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->相關號碼長度錯誤,";
                            break;
                    }
                }
                if (msg != "")
                {
                    if (isnew)
                    {
                        isnew = false;
                        errorcount++;
                    }
                    errormsg.Add(DateTime.Now.ToString() + "  " + InvoiceNumber + "[" + SequenceNumber + "] : " + msg);
                }
            }
            ErpToXml.msgIfo reinfo = new ErpToXml.msgIfo();
            reinfo.allCount = totalcount;
            reinfo.errorCount = errorcount;
            reinfo.msg = errormsg;
            return reinfo;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<A0101.ClassToJson.DetailsProductItem> ProductItems = new List<A0101.ClassToJson.DetailsProductItem>();
            List<A0101.ClassToJson.Invoice> invoices = new List<A0101.ClassToJson.Invoice>();
            A0101.ClassToJson.Invoice invoice = new A0101.ClassToJson.Invoice();
            invoice.Main = new A0101.ClassToJson.Main();
            invoice.Main.Buyer = new A0101.ClassToJson.MainBuyer();
            invoice.Main.Seller = new A0101.ClassToJson.MainSeller();
            invoice.Amount = new A0101.ClassToJson.Amount();
            string invtemp = "", invtempold = "";
            int items = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if (invtemp != dr["InvoiceNumber"].ToString().Trim())
                {
                    //新增發票
                    if (invtemp != "")
                    {
                        invtempold = invtemp;
                        invoice.Details = ProductItems.ToArray();
                        invoices.Add(invoice);
                        invoice = new A0101.ClassToJson.Invoice();
                        invoice.Main = new A0101.ClassToJson.Main();
                        invoice.Main.Buyer = new A0101.ClassToJson.MainBuyer();
                        invoice.Main.Seller = new A0101.ClassToJson.MainSeller();
                        invoice.Amount = new A0101.ClassToJson.Amount();
                        ProductItems = new List<A0101.ClassToJson.DetailsProductItem>();
                        items = 0;
                    }
                    invtemp = dr["InvoiceNumber"].ToString().Trim();
                    invoice.Main.InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                    invoice.Main.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                    invoice.Main.InvoiceTime = dr["InvoiceTime"].ToString().Trim();
                    if (dr["CheckNumber"].ToString().Trim() != "") invoice.Main.CheckNumber = dr["CheckNumber"].ToString().Trim();
                    if (dr["BuyerRemark"].ToString().Trim() != "") invoice.Main.BuyerRemark = dr["BuyerRemark"].ToString().Trim();
                    if (dr["MainRemark"].ToString().Trim() != "") invoice.Main.MainRemark = dr["MainRemark"].ToString().Trim();
                    if (dr["CustomsClearanceMark"].ToString().Trim() != "") invoice.Main.CustomsClearanceMark = dr["CustomsClearanceMark"].ToString().Trim();
                    if (dr["Category"].ToString().Trim() != "") invoice.Main.Category = dr["Category"].ToString().Trim();
                    if (dr["RelateNumber"].ToString().Trim() != "") invoice.Main.RelateNumber = dr["RelateNumber"].ToString().Trim();
                    invoice.Main.InvoiceType = String.Format("{0:00}", Convert.ToInt16(dr["InvoiceType"]));
                    if (dr["GroupMark"].ToString().Trim() != "") invoice.Main.GroupMark = dr["GroupMark"].ToString().Trim();
                    invoice.Main.DonateMark = dr["DonateMark"].ToString().Trim();
                    if (dr["BondedAreaConfirm"].ToString().Trim() != "") invoice.Main.BondedAreaConfirm = dr["BondedAreaConfirm"].ToString().Trim();
                    //    bc.Attachment = dr["Attachment"].ToString().Trim();
                    invoice.Main.Seller.Identifier = dr["S_Identifier"].ToString().Trim();
                    invoice.Main.Seller.Name = dr["S_Name"].ToString().Trim();
                    if (dr["S_Address"].ToString().Trim() != "") invoice.Main.Seller.Address = dr["S_Address"].ToString().Trim();
                    if (dr["S_PersonInCharge"].ToString().Trim() != "") invoice.Main.Seller.PersonInCharge = dr["S_PersonInCharge"].ToString().Trim();
                    if (dr["S_TelephoneNumber"].ToString().Trim() != "") invoice.Main.Seller.TelephoneNumber = dr["S_TelephoneNumber"].ToString().Trim();
                    if (dr["S_FacsimileNumber"].ToString().Trim() != "") invoice.Main.Seller.FacsimileNumber = dr["S_FacsimileNumber"].ToString().Trim();
                    if (dr["S_EmailAddress"].ToString().Trim() != "") invoice.Main.Seller.EmailAddress = dr["S_EmailAddress"].ToString().Trim();
                    if (dr["S_CustomerNumber"].ToString().Trim() != "") invoice.Main.Seller.CustomerNumber = dr["S_CustomerNumber"].ToString().Trim();
                    if (dr["S_RoleRemark"].ToString().Trim() != "") invoice.Main.Seller.RoleRemark = dr["S_RoleRemark"].ToString().Trim();
                    invoice.Main.Buyer.Identifier = dr["B_Identifier"].ToString().Trim();
                    invoice.Main.Buyer.Name = dr["B_Name"].ToString().Trim();
                    if (dr["B_Address"].ToString().Trim() != "") invoice.Main.Buyer.Address = dr["B_Address"].ToString().Trim();
                    if (dr["B_PersonInCharge"].ToString().Trim() != "") invoice.Main.Buyer.PersonInCharge = dr["B_PersonInCharge"].ToString().Trim();
                    if (dr["B_TelephoneNumber"].ToString().Trim() != "") invoice.Main.Buyer.TelephoneNumber = dr["B_TelephoneNumber"].ToString().Trim();
                    if (dr["B_FacsimileNumber"].ToString().Trim() != "") invoice.Main.Buyer.FacsimileNumber = dr["B_FacsimileNumber"].ToString().Trim();
                    if (dr["B_EmailAddress"].ToString().Trim() != "") invoice.Main.Buyer.EmailAddress = dr["B_EmailAddress"].ToString().Trim();
                    if (dr["B_CustomerNumber"].ToString().Trim() != "") invoice.Main.Buyer.CustomerNumber = dr["B_CustomerNumber"].ToString().Trim();
                    if (dr["B_RoleRemark"].ToString().Trim() != "") invoice.Main.Buyer.RoleRemark = dr["B_RoleRemark"].ToString().Trim();
                    invoice.Amount.SalesAmount = Convert.ToInt64(dr["SalesAmount"]);
                    invoice.Amount.TaxType = dr["TaxType"].ToString().Trim();
                    invoice.Amount.TaxRate = Convert.ToDecimal(dr["TaxRate"]);
                    invoice.Amount.TaxAmount = Convert.ToInt64(dr["TaxAmount"]);
                    invoice.Amount.TotalAmount = Convert.ToInt64(dr["TotalAmount"]);
                    if (dr["DiscountAmount"].ToString().Trim() != "") invoice.Amount.DiscountAmount = Convert.ToInt64(dr["DiscountAmount"]);
                    if (dr["OriginalCurrencyAmount"].ToString().Trim() != "") invoice.Amount.OriginalCurrencyAmount = Convert.ToDecimal(dr["OriginalCurrencyAmount"]);
                    if (dr["ExchangeRate"].ToString().Trim() != "") invoice.Amount.ExchangeRate = Convert.ToDecimal(dr["ExchangeRate"]);
                    if (dr["Currency"].ToString().Trim() != "") invoice.Amount.Currency = dr["Currency"].ToString().Trim();
                }
                items++;
                A0101.ClassToJson.DetailsProductItem ProductItem = new A0101.ClassToJson.DetailsProductItem();
                ProductItem.Description = dr["Description"].ToString().Trim();
                ProductItem.Quantity = Convert.ToDecimal(dr["Quantity"]);
                ProductItem.UnitPrice = Convert.ToDecimal(dr["UnitPrice"]);
                ProductItem.Amount = Convert.ToDecimal(dr["Amount"]);
                ProductItem.SequenceNumber = items;
                if (dr["Unit"].ToString().Trim() != "") ProductItem.Unit = dr["Unit"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") ProductItem.Remark = dr["Remark"].ToString().Trim();
                if (dr["I_RelateNumber"].ToString().Trim() != "") ProductItem.RelateNumber = dr["I_RelateNumber"].ToString().Trim();
                ProductItems.Add(ProductItem);
            }
            if (invtempold != invtemp)
            {
                invoices.Add(invoice);
                invoice.Details = ProductItems.ToArray();
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(invoices, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + invoice.Main.Seller.Identifier + "_" + invoice.Main.InvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static string CreateXmlDoc(A0101.ClassToJson.Invoice invoice, XmlDocument xdoc, string migstring)
        {
            string msg = "";
            XmlElement Main = xdoc.CreateElement("Main");
            XmlElement Seller = xdoc.CreateElement("Seller");
            XmlElement Buyer = xdoc.CreateElement("Buyer");
            XmlElement Details = xdoc.CreateElement("Details");
            XmlElement Amount = xdoc.CreateElement("Amount");

            XmlElement Seller_Identifier = xdoc.CreateElement("Identifier");
            XmlElement Seller_Name = xdoc.CreateElement("Name");
            XmlElement Seller_Address = xdoc.CreateElement("Address");
            XmlElement Seller_PersonInCharge = xdoc.CreateElement("PersonInCharge");
            XmlElement Seller_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
            XmlElement Seller_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
            XmlElement Seller_EmailAddress = xdoc.CreateElement("EmailAddress");
            XmlElement Seller_CustomerNumber = xdoc.CreateElement("CustomerNumber");
            XmlElement Seller_RoleRemark = xdoc.CreateElement("RoleRemark");
            Seller.AppendChild(Seller_Identifier);
            Seller.AppendChild(Seller_Name);
            Seller.AppendChild(Seller_Address);
            Seller.AppendChild(Seller_PersonInCharge);
            Seller.AppendChild(Seller_TelephoneNumber);
            Seller.AppendChild(Seller_FacsimileNumber);
            Seller.AppendChild(Seller_EmailAddress);
            Seller.AppendChild(Seller_CustomerNumber);
            Seller.AppendChild(Seller_RoleRemark);

            XmlElement Buyer_Identifier = xdoc.CreateElement("Identifier");
            XmlElement Buyer_Name = xdoc.CreateElement("Name");
            XmlElement Buyer_Address = xdoc.CreateElement("Address");
            XmlElement Buyer_PersonInCharge = xdoc.CreateElement("PersonInCharge");
            XmlElement Buyer_TelephoneNumber = xdoc.CreateElement("TelephoneNumber");
            XmlElement Buyer_FacsimileNumber = xdoc.CreateElement("FacsimileNumber");
            XmlElement Buyer_EmailAddress = xdoc.CreateElement("EmailAddress");
            XmlElement Buyer_CustomerNumber = xdoc.CreateElement("CustomerNumber");
            XmlElement Buyer_RoleRemark = xdoc.CreateElement("RoleRemark");
            Buyer.AppendChild(Buyer_Identifier);
            Buyer.AppendChild(Buyer_Name);
            Buyer.AppendChild(Buyer_Address);
            Buyer.AppendChild(Buyer_PersonInCharge);
            Buyer.AppendChild(Buyer_TelephoneNumber);
            Buyer.AppendChild(Buyer_FacsimileNumber);
            Buyer.AppendChild(Buyer_EmailAddress);
            Buyer.AppendChild(Buyer_CustomerNumber);
            Buyer.AppendChild(Buyer_RoleRemark);

            XmlElement Main_InvoiceNumber = xdoc.CreateElement("InvoiceNumber");
            XmlElement Main_InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement Main_InvoiceTime = xdoc.CreateElement("InvoiceTime");
            XmlElement Main_CheckNumber = xdoc.CreateElement("CheckNumber");
            XmlElement Main_BuyerRemark = xdoc.CreateElement("BuyerRemark");
            XmlElement Main_MainRemark = xdoc.CreateElement("MainRemark");
            XmlElement Main_CustomsClearanceMark = xdoc.CreateElement("CustomsClearanceMark");
            XmlElement Main_Category = xdoc.CreateElement("Category");
            XmlElement Main_RelateNumber = xdoc.CreateElement("RelateNumber");
            XmlElement Main_InvoiceType = xdoc.CreateElement("InvoiceType");
            XmlElement Main_GroupMark = xdoc.CreateElement("GroupMark");
            XmlElement Main_DonateMark = xdoc.CreateElement("DonateMark");
            XmlElement Main_BondedAreaConfirm = xdoc.CreateElement("BondedAreaConfirm");
            Main.AppendChild(Main_InvoiceNumber);
            Main.AppendChild(Main_InvoiceDate);
            Main.AppendChild(Main_InvoiceTime);
            Main.AppendChild(Seller);
            Main.AppendChild(Buyer);
            Main.AppendChild(Main_CheckNumber);
            Main.AppendChild(Main_BuyerRemark);
            Main.AppendChild(Main_MainRemark);
            Main.AppendChild(Main_CustomsClearanceMark);
            Main.AppendChild(Main_Category);
            Main.AppendChild(Main_RelateNumber);
            Main.AppendChild(Main_InvoiceType);
            Main.AppendChild(Main_GroupMark);
            Main.AppendChild(Main_DonateMark);
            Main.AppendChild(Main_BondedAreaConfirm);

            XmlElement Amount_SalesAmount = xdoc.CreateElement("SalesAmount");
            XmlElement Amount_TaxType = xdoc.CreateElement("TaxType");
            XmlElement Amount_TaxRate = xdoc.CreateElement("TaxRate");
            XmlElement Amount_TaxAmount = xdoc.CreateElement("TaxAmount");
            XmlElement Amount_TotalAmount = xdoc.CreateElement("TotalAmount");
            XmlElement Amount_DiscountAmount = xdoc.CreateElement("DiscountAmount");
            XmlElement Amount_OriginalCurrencyAmount = xdoc.CreateElement("OriginalCurrencyAmount");
            XmlElement Amount_ExchangeRate = xdoc.CreateElement("ExchangeRate");
            XmlElement Amount_Currency = xdoc.CreateElement("Currency");
            Amount.AppendChild(Amount_SalesAmount);
            Amount.AppendChild(Amount_TaxType);
            Amount.AppendChild(Amount_TaxRate);
            Amount.AppendChild(Amount_TaxAmount);
            Amount.AppendChild(Amount_TotalAmount);
            Amount.AppendChild(Amount_DiscountAmount);
            Amount.AppendChild(Amount_OriginalCurrencyAmount);
            Amount.AppendChild(Amount_ExchangeRate);
            Amount.AppendChild(Amount_Currency);

            xdoc.DocumentElement.AppendChild(Main);
            xdoc.DocumentElement.AppendChild(Details);
            xdoc.DocumentElement.AppendChild(Amount);

            try
            {
            Main_InvoiceNumber.InnerText = invoice.Main.InvoiceNumber;
            Main_InvoiceDate.InnerText = invoice.Main.InvoiceDate;
            Main_InvoiceTime.InnerText = invoice.Main.InvoiceTime;
            if (invoice.Main.CheckNumber != null) Main_CheckNumber.InnerText = invoice.Main.CheckNumber;
            if (invoice.Main.BuyerRemark != null) Main_BuyerRemark.InnerText = invoice.Main.BuyerRemark;
            if (invoice.Main.MainRemark != null) Main_MainRemark.InnerText = invoice.Main.MainRemark;
            if (invoice.Main.CustomsClearanceMark != null) Main_CustomsClearanceMark.InnerText = invoice.Main.CustomsClearanceMark;
            if (invoice.Main.Category != null) Main_Category.InnerText = invoice.Main.Category;
            if (invoice.Main.RelateNumber != null) Main_RelateNumber.InnerText = invoice.Main.RelateNumber;
            Main_InvoiceType.InnerText = invoice.Main.InvoiceType;
            if (invoice.Main.GroupMark != null) Main_GroupMark.InnerText = invoice.Main.GroupMark;
            Main_DonateMark.InnerText = invoice.Main.DonateMark;
            if (invoice.Main.BondedAreaConfirm != null) Main_BondedAreaConfirm.InnerText = invoice.Main.BondedAreaConfirm;
            Seller_Identifier.InnerText = invoice.Main.Seller.Identifier;
            Seller_Name.InnerText = invoice.Main.Seller.Name;
            if (invoice.Main.Seller.Address != null) Seller_Address.InnerText = invoice.Main.Seller.Address;
            if (invoice.Main.Seller.PersonInCharge != null) Seller_PersonInCharge.InnerText = invoice.Main.Seller.PersonInCharge;
            if (invoice.Main.Seller.TelephoneNumber != null) Seller_TelephoneNumber.InnerText = invoice.Main.Seller.TelephoneNumber;
            if (invoice.Main.Seller.FacsimileNumber != null) Seller_FacsimileNumber.InnerText = invoice.Main.Seller.FacsimileNumber;
            if (invoice.Main.Seller.EmailAddress != null) Seller_EmailAddress.InnerText = invoice.Main.Seller.EmailAddress;
            if (invoice.Main.Seller.CustomerNumber != null) Seller_CustomerNumber.InnerText = invoice.Main.Seller.CustomerNumber;
            if (invoice.Main.Seller.RoleRemark != null) Seller_RoleRemark.InnerText = invoice.Main.Seller.RoleRemark;
            Buyer_Identifier.InnerText = invoice.Main.Buyer.Identifier;
            Buyer_Name.InnerText = invoice.Main.Buyer.Name;
            if (invoice.Main.Buyer.Address != null) Buyer_Address.InnerText = invoice.Main.Buyer.Address;
            if (invoice.Main.Buyer.PersonInCharge != null) Buyer_PersonInCharge.InnerText = invoice.Main.Buyer.PersonInCharge;
            if (invoice.Main.Buyer.TelephoneNumber != null) Buyer_TelephoneNumber.InnerText = invoice.Main.Buyer.TelephoneNumber;
            if (invoice.Main.Buyer.FacsimileNumber != null) Buyer_FacsimileNumber.InnerText = invoice.Main.Buyer.FacsimileNumber;
            if (invoice.Main.Buyer.EmailAddress != null) Buyer_EmailAddress.InnerText = invoice.Main.Buyer.EmailAddress;
            if (invoice.Main.Buyer.CustomerNumber != null) Buyer_CustomerNumber.InnerText = invoice.Main.Buyer.CustomerNumber;
            if (invoice.Main.Buyer.RoleRemark != null) Buyer_RoleRemark.InnerText = invoice.Main.Buyer.RoleRemark;
            Amount_SalesAmount.InnerText = invoice.Amount.SalesAmount.ToString();
            Amount_TaxType.InnerText = invoice.Amount.TaxType;
            Amount_TaxRate.InnerText = invoice.Amount.TaxRate.ToString();
            Amount_TaxAmount.InnerText = invoice.Amount.TaxAmount.ToString();
            Amount_TotalAmount.InnerText = invoice.Amount.TaxAmount.ToString();
            if (invoice.Amount.DiscountAmount != null) Amount_DiscountAmount.InnerText = invoice.Amount.DiscountAmount.ToString();
            if (invoice.Amount.OriginalCurrencyAmount != null) Amount_OriginalCurrencyAmount.InnerText = invoice.Amount.OriginalCurrencyAmount.ToString();
            if (invoice.Amount.ExchangeRate != null) Amount_ExchangeRate.InnerText = invoice.Amount.ExchangeRate.ToString();
            if (invoice.Amount.Currency != null) Amount_Currency.InnerText = invoice.Amount.Currency;

            foreach (A0101.ClassToJson.DetailsProductItem productitem in invoice.Details)
            {
                XmlElement ProductItem = xdoc.CreateElement("ProductItem");
                XmlElement ProductItem_Description = xdoc.CreateElement("Description");
                XmlElement ProductItem_Quantity = xdoc.CreateElement("Quantity");
                XmlElement ProductItem_Unit = xdoc.CreateElement("Unit");
                XmlElement ProductItem_UnitPrice = xdoc.CreateElement("UnitPrice");
                XmlElement ProductItem_Amount = xdoc.CreateElement("Amount");
                XmlElement ProductItem_SequenceNumber = xdoc.CreateElement("SequenceNumber");
                XmlElement ProductItem_Remark = xdoc.CreateElement("Remark");
                XmlElement ProductItem_RelateNumber = xdoc.CreateElement("RelateNumber");
                ProductItem.AppendChild(ProductItem_Description);
                ProductItem.AppendChild(ProductItem_Quantity);
                ProductItem.AppendChild(ProductItem_Unit);
                ProductItem.AppendChild(ProductItem_UnitPrice);
                ProductItem.AppendChild(ProductItem_Amount);
                ProductItem.AppendChild(ProductItem_SequenceNumber);
                ProductItem.AppendChild(ProductItem_Remark);
                ProductItem.AppendChild(ProductItem_RelateNumber);
                ProductItem_Description.InnerText = productitem.Description;
                ProductItem_Quantity.InnerText = productitem.Quantity.ToString();
                ProductItem_UnitPrice.InnerText = productitem.UnitPrice.ToString();
                ProductItem_Amount.InnerText = productitem.Amount.ToString();
                ProductItem_SequenceNumber.InnerText = productitem.SequenceNumber.ToString();
                if (productitem.Unit != null) ProductItem_Unit.InnerText = productitem.Unit;
                if (productitem.Remark != null) ProductItem_Remark.InnerText = productitem.Remark;
                if (productitem.RelateNumber != null) ProductItem_RelateNumber.InnerText = productitem.RelateNumber;
                Details.AppendChild(ProductItem);
            }
            XmlMigOperation.Deces(xdoc.DocumentElement);
            //寫入檔案  
            string path = XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + invoice.Main.Seller.Identifier + "_" + invoice.Main.InvoiceNumber + ".xml";
                xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + invoice.Main.Seller.Identifier + "_" + invoice.Main.InvoiceNumber + ".xml";
            }
            return msg;        
        }
        public static string JsonToXml(string json)
        {
            string msg = "";
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);
            if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();

            A0101.ClassToJson.Invoice[] invoices = Newtonsoft.Json.JsonConvert.DeserializeObject<A0101.ClassToJson.Invoice[]>(json);
            foreach (A0101.ClassToJson.Invoice invoice in invoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("Invoice", ver, "3.1");
                string ErrorMsg = A0101.CreateXmlDoc(invoice, xdoc, ver);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg += ErrorMsg;
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += invoice.Main.Seller.Identifier + "','";
                    sqlok += invoice.Main.InvoiceNumber + "','";
                    sqlok += invoice.Main.InvoiceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += invoice.Main.Seller.Identifier + "','";
                    sqlerror += invoice.Main.InvoiceNumber + "','";
                    sqlerror += invoice.Main.InvoiceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg += e.Message; }
                }
            }
            if (cmd.Connection.State == System.Data.ConnectionState.Open) cmd.Connection.Close();

            return msg;
        }
    }
    class A0102
    {
        static string ver = "A0102";
        public class ClassToJson
        {
            public partial class InvoiceConfirm
            {

                private string invoiceNumberField;

                private string invoiceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string receiveDateField;

                private string receiveTimeField;

                private string buyerRemarkField;

                private string remarkField;

                private string bondedAreaConfirmField;

                /// <remarks/>
                public string InvoiceNumber
                {
                    get
                    {
                        return this.invoiceNumberField;
                    }
                    set
                    {
                        this.invoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceDate
                {
                    get
                    {
                        return this.invoiceDateField;
                    }
                    set
                    {
                        this.invoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string ReceiveDate
                {
                    get
                    {
                        return this.receiveDateField;
                    }
                    set
                    {
                        this.receiveDateField = value;
                    }
                }

                /// <remarks/>
                public string ReceiveTime
                {
                    get
                    {
                        return this.receiveTimeField;
                    }
                    set
                    {
                        this.receiveTimeField = value;
                    }
                }

                /// <remarks/>
                public string BuyerRemark
                {
                    get
                    {
                        return this.buyerRemarkField;
                    }
                    set
                    {
                        this.buyerRemarkField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }

                /// <remarks/>
                public string BondedAreaConfirm
                {
                    get
                    {
                        return this.bondedAreaConfirmField;
                    }
                    set
                    {
                        this.bondedAreaConfirmField = value;
                    }
                }
            } 
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("InvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ReceiveDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ReceiveTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerRemark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BondedAreaConfirm", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "",ckisdate="";
            switch (ColumnName)
            {
                case "InvoiceNumber":
                    if (value == "") msg += ColumnName + "->發票號碼不得空白,";
                    else
                    {
                        if (value.Length != 10) msg += ColumnName + "->發票號碼長度錯誤,";
                        if (!MigInfo.datainfo.CkInvoiceNumber(value)) msg += ColumnName + "->退回(拒收)發票號碼格式錯誤,";
                    }
                    break;
                case "InvoiceDate":
                    if (value == "") msg += ColumnName + "->發票日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate !="") msg += ColumnName + "->發票"+ckisdate;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "ReceiveDate":
                    if (value == "") msg += ColumnName + "->發票接收日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate !="") msg += ColumnName + "->發票接收"+ckisdate;
                    }
                    break;
                case "ReceiveTime":
                    if (value == "") msg += ColumnName + "->發票接收時間不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsTime(value);
                        if (ckisdate != "") msg += ColumnName + "->發票接收" + ckisdate;
                    }
                    break;
                case "BuyerRemark":
                    if (value != "")
                    {
                        if (!MigInfo.datainfo.CkBuyerRemark(value)) msg += ColumnName + "->買受人註記欄長度錯誤,";
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
                case "BondedAreaConfirm":
                    if (value != "")
                    {
                        if (!MigInfo.datainfo.CkBondedAreaConfirm(value)) msg += ColumnName + "->買受人簽署適用零稅率註記長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
                foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName,ckisdate="";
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
                                    ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->發票" + ckisdate;
                                }
                                break;
                            case "BuyerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                                else
                                {                                    
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                                }
                                break;
                            case "SellerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                                else
                                {
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10))  msg += tmp + "->賣方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                                }
                                break;
                            case "ReceiveDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票接收日期不得空白,";
                                else
                                {
                                    ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->發票接收" + ckisdate;
                                }
                                break;
                            case "ReceiveTime":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票接收時間不得空白,";
                                else
                                {
                                    ckisdate = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->發票接收" + ckisdate;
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
                    if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
                }
            return errormsg.ToString();
        }
        public static string CreateXmlDoc(A0102.ClassToJson.InvoiceConfirm invoiceconfirm)
        {
            string msg = "";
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
          try{
            InvoiceNumber.InnerText = invoiceconfirm.InvoiceNumber;
            InvoiceDate.InnerText = MigInfo.datainfo.ToXmlDate(invoiceconfirm.InvoiceDate);
            BuyerId.InnerText = invoiceconfirm.BuyerId;
            SellerId.InnerText = invoiceconfirm.SellerId;
            ReceiveDate.InnerText = MigInfo.datainfo.ToXmlDate(invoiceconfirm.ReceiveDate);
            ReceiveTime.InnerText = invoiceconfirm.ReceiveTime;
            if (invoiceconfirm.BuyerRemark != null) BuyerRemark.InnerText = invoiceconfirm.BuyerRemark;
            if (invoiceconfirm.Remark != null) Remark.InnerText = invoiceconfirm.Remark;
            if (invoiceconfirm.BondedAreaConfirm != null) BondedAreaConfirm.InnerText =invoiceconfirm.BondedAreaConfirm;
            XmlMigOperation.Deces(Invoice);
            //寫入檔案  
            string path = XmlMigOperation.GetFieldPath(ver) + ver + "_" + invoiceconfirm.InvoiceNumber + "_" + invoiceconfirm.BuyerId + ".xml";
            xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(ver) + ver + "_" + invoiceconfirm.BuyerId + "_" + invoiceconfirm.InvoiceNumber + ".xml";
            }
            return msg;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<A0102.ClassToJson.InvoiceConfirm> invoices = new List<A0102.ClassToJson.InvoiceConfirm>();
            A0102.ClassToJson.InvoiceConfirm invoice = new A0102.ClassToJson.InvoiceConfirm();
            
            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {                   
                invoice = new A0102.ClassToJson.InvoiceConfirm();                     
                invtemp = dr["InvoiceNumber"].ToString().Trim();
                invoice.InvoiceNumber = dr["InvoiceNumber"].ToString().Trim();
                invoice.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                invoice.BuyerId = dr["BuyerId"].ToString().Trim();
                invoice.SellerId = dr["SellerId"].ToString().Trim();
                invoice.ReceiveDate = MigInfo.datainfo.ToXmlDate(dr["ReceiveDate"].ToString());
                invoice.ReceiveTime = dr["ReceiveTime"].ToString().Trim();
                if (dr["BuyerRemark"].ToString().Trim() != "") invoice.BuyerRemark = dr["BuyerRemark"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") invoice.Remark = dr["Remark"].ToString().Trim();
                if (dr["BondedAreaConfirm"].ToString().Trim() != "") invoice.BondedAreaConfirm = dr["BondedAreaConfirm"].ToString().Trim();           
                invoices.Add(invoice);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(invoices, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + invoice.SellerId + "_" + invoice.InvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static string JsonToXml(string json)
        {
            string msg = "";
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);

            A0102.ClassToJson.InvoiceConfirm[] invoiceconfirms = Newtonsoft.Json.JsonConvert.DeserializeObject<A0102.ClassToJson.InvoiceConfirm[]>(json);
            foreach (A0102.ClassToJson.InvoiceConfirm invoiceconfirm in invoiceconfirms)
            {
                string ErrorMsg = CreateXmlDoc(invoiceconfirm);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg += ErrorMsg;
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += invoiceconfirm.BuyerId + "','";
                    sqlok += invoiceconfirm.InvoiceNumber + "','";
                    sqlok += invoiceconfirm.InvoiceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += invoiceconfirm.BuyerId + "','";
                    sqlerror += invoiceconfirm.InvoiceNumber + "','";
                    sqlerror += invoiceconfirm.InvoiceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg += e.Message; }
                }
            }
            return msg;
        }
    }
    class B0101
    {
        static string ver = "B0101";
        public class ClassToJson
        {
            public partial class Allowance
            {

                private Main mainField;

                private DetailsProductItem[] detailsField;

                private Amount amountField;

                /// <remarks/>
                public Main Main
                {
                    get
                    {
                        return this.mainField;
                    }
                    set
                    {
                        this.mainField = value;
                    }
                }

                /// <remarks/>
                public DetailsProductItem[] Details
                {
                    get
                    {
                        return this.detailsField;
                    }
                    set
                    {
                        this.detailsField = value;
                    }
                }

                /// <remarks/>
                public Amount Amount
                {
                    get
                    {
                        return this.amountField;
                    }
                    set
                    {
                        this.amountField = value;
                    }
                }
            }
            public partial class Main
            {

                private string allowanceNumberField;

                private string allowanceDateField;

                private MainSeller sellerField;

                private MainBuyer buyerField;

                private string allowanceTypeField;

                private byte[] attachmentField;

                /// <remarks/>
                public string AllowanceNumber
                {
                    get
                    {
                        return this.allowanceNumberField;
                    }
                    set
                    {
                        this.allowanceNumberField = value;
                    }
                }

                /// <remarks/>
                public string AllowanceDate
                {
                    get
                    {
                        return this.allowanceDateField;
                    }
                    set
                    {
                        this.allowanceDateField = value;
                    }
                }

                /// <remarks/>
                public MainSeller Seller
                {
                    get
                    {
                        return this.sellerField;
                    }
                    set
                    {
                        this.sellerField = value;
                    }
                }

                /// <remarks/>
                public MainBuyer Buyer
                {
                    get
                    {
                        return this.buyerField;
                    }
                    set
                    {
                        this.buyerField = value;
                    }
                }

                /// <remarks/>
                public string AllowanceType
                {
                    get
                    {
                        return this.allowanceTypeField;
                    }
                    set
                    {
                        this.allowanceTypeField = value;
                    }
                }

                /// <remarks/>
                public byte[] Attachment
                {
                    get
                    {
                        return this.attachmentField;
                    }
                    set
                    {
                        this.attachmentField = value;
                    }
                }
            }
            public partial class MainSeller
            {

                private string identifierField;

                private string nameField;

                private string addressField;

                private string personInChargeField;

                private string telephoneNumberField;

                private string facsimileNumberField;

                private string emailAddressField;

                private string customerNumberField;

                private string roleRemarkField;

                /// <remarks/>
                public string Identifier
                {
                    get
                    {
                        return this.identifierField;
                    }
                    set
                    {
                        this.identifierField = value;
                    }
                }

                /// <remarks/>
                public string Name
                {
                    get
                    {
                        return this.nameField;
                    }
                    set
                    {
                        this.nameField = value;
                    }
                }

                /// <remarks/>
                public string Address
                {
                    get
                    {
                        return this.addressField;
                    }
                    set
                    {
                        this.addressField = value;
                    }
                }

                /// <remarks/>
                public string PersonInCharge
                {
                    get
                    {
                        return this.personInChargeField;
                    }
                    set
                    {
                        this.personInChargeField = value;
                    }
                }

                /// <remarks/>
                public string TelephoneNumber
                {
                    get
                    {
                        return this.telephoneNumberField;
                    }
                    set
                    {
                        this.telephoneNumberField = value;
                    }
                }

                /// <remarks/>
                public string FacsimileNumber
                {
                    get
                    {
                        return this.facsimileNumberField;
                    }
                    set
                    {
                        this.facsimileNumberField = value;
                    }
                }

                /// <remarks/>
                public string EmailAddress
                {
                    get
                    {
                        return this.emailAddressField;
                    }
                    set
                    {
                        this.emailAddressField = value;
                    }
                }

                /// <remarks/>
                public string CustomerNumber
                {
                    get
                    {
                        return this.customerNumberField;
                    }
                    set
                    {
                        this.customerNumberField = value;
                    }
                }

                /// <remarks/>
                public string RoleRemark
                {
                    get
                    {
                        return this.roleRemarkField;
                    }
                    set
                    {
                        this.roleRemarkField = value;
                    }
                }
            }
            public partial class MainBuyer
            {

                private string identifierField;

                private string nameField;

                private string addressField;

                private string personInChargeField;

                private string telephoneNumberField;

                private string facsimileNumberField;

                private string emailAddressField;

                private string customerNumberField;

                private string roleRemarkField;

                /// <remarks/>
                public string Identifier
                {
                    get
                    {
                        return this.identifierField;
                    }
                    set
                    {
                        this.identifierField = value;
                    }
                }

                /// <remarks/>
                public string Name
                {
                    get
                    {
                        return this.nameField;
                    }
                    set
                    {
                        this.nameField = value;
                    }
                }

                /// <remarks/>
                public string Address
                {
                    get
                    {
                        return this.addressField;
                    }
                    set
                    {
                        this.addressField = value;
                    }
                }

                /// <remarks/>
                public string PersonInCharge
                {
                    get
                    {
                        return this.personInChargeField;
                    }
                    set
                    {
                        this.personInChargeField = value;
                    }
                }

                /// <remarks/>
                public string TelephoneNumber
                {
                    get
                    {
                        return this.telephoneNumberField;
                    }
                    set
                    {
                        this.telephoneNumberField = value;
                    }
                }

                /// <remarks/>
                public string FacsimileNumber
                {
                    get
                    {
                        return this.facsimileNumberField;
                    }
                    set
                    {
                        this.facsimileNumberField = value;
                    }
                }

                /// <remarks/>
                public string EmailAddress
                {
                    get
                    {
                        return this.emailAddressField;
                    }
                    set
                    {
                        this.emailAddressField = value;
                    }
                }

                /// <remarks/>
                public string CustomerNumber
                {
                    get
                    {
                        return this.customerNumberField;
                    }
                    set
                    {
                        this.customerNumberField = value;
                    }
                }

                /// <remarks/>
                public string RoleRemark
                {
                    get
                    {
                        return this.roleRemarkField;
                    }
                    set
                    {
                        this.roleRemarkField = value;
                    }
                }
            }
            public partial class DetailsProductItem
            {

                private string originalInvoiceDateField;

                private string originalInvoiceNumberField;

                private string originalSequenceNumberField;

                private string originalDescriptionField;

                private decimal quantityField;

                private string unitField;

                private decimal unitPriceField;

                private decimal amountField;

                private long taxField;

                private string allowanceSequenceNumberField;

                private string taxTypeField;

                /// <remarks/>
                public string OriginalInvoiceDate
                {
                    get
                    {
                        return this.originalInvoiceDateField;
                    }
                    set
                    {
                        this.originalInvoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string OriginalInvoiceNumber
                {
                    get
                    {
                        return this.originalInvoiceNumberField;
                    }
                    set
                    {
                        this.originalInvoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string OriginalSequenceNumber
                {
                    get
                    {
                        return this.originalSequenceNumberField;
                    }
                    set
                    {
                        this.originalSequenceNumberField = value;
                    }
                }

                /// <remarks/>
                public string OriginalDescription
                {
                    get
                    {
                        return this.originalDescriptionField;
                    }
                    set
                    {
                        this.originalDescriptionField = value;
                    }
                }

                /// <remarks/>
                public decimal Quantity
                {
                    get
                    {
                        return this.quantityField;
                    }
                    set
                    {
                        this.quantityField = value;
                    }
                }

                /// <remarks/>
                public string Unit
                {
                    get
                    {
                        return this.unitField;
                    }
                    set
                    {
                        this.unitField = value;
                    }
                }

                /// <remarks/>
                public decimal UnitPrice
                {
                    get
                    {
                        return this.unitPriceField;
                    }
                    set
                    {
                        this.unitPriceField = value;
                    }
                }

                /// <remarks/>
                public decimal Amount
                {
                    get
                    {
                        return this.amountField;
                    }
                    set
                    {
                        this.amountField = value;
                    }
                }

                /// <remarks/>
                public long Tax
                {
                    get
                    {
                        return this.taxField;
                    }
                    set
                    {
                        this.taxField = value;
                    }
                }

                /// <remarks/>
                public string AllowanceSequenceNumber
                {
                    get
                    {
                        return this.allowanceSequenceNumberField;
                    }
                    set
                    {
                        this.allowanceSequenceNumberField = value;
                    }
                }

                /// <remarks/>
                public string TaxType
                {
                    get
                    {
                        return this.taxTypeField;
                    }
                    set
                    {
                        this.taxTypeField = value;
                    }
                }
            }
            public partial class Amount
            {

                private long taxAmountField;

                private long totalAmountField;

                /// <remarks/>
                public long TaxAmount
                {
                    get
                    {
                        return this.taxAmountField;
                    }
                    set
                    {
                        this.taxAmountField = value;
                    }
                }

                /// <remarks/>
                public long TotalAmount
                {
                    get
                    {
                        return this.totalAmountField;
                    }
                    set
                    {
                        this.totalAmountField = value;
                    }
                }
            }

        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("AllowanceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 16;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("AllowanceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Identifier", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Name", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 60;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_Address", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 100;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_PersonInCharge", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 30;
            dt.Columns.Add(dc);
            dc = new System.Data.DataColumn("S_TelephoneNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_FacsimileNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_EmailAddress", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 80;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("S_CustomerNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_Identifier", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_Name", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 60;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_Address", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 100;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_PersonInCharge", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 30;
            dt.Columns.Add(dc);
            dc = new System.Data.DataColumn("B_TelephoneNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_FacsimileNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 26;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_EmailAddress", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 80;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("B_CustomerNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("AllowanceType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Attachment", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("OriginalInvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("OriginalInvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("OriginalSequenceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 3;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("OriginalDescription", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 256;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Quantity", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Unit", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 6;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("UnitPrice", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Amount", System.Type.GetType("System.Decimal"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Tax", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("AllowanceSequenceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 3;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TotalAmount", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            return dt;
        }
        public static ErpToXml.msgIfo CheckDbFields(System.Data.DataTable dt)
        {
            List<string> errormsg = new List<string>();
            int errorcount = 0, totalcount = 0;
            bool isnew = true;
            int SequenceNumber = 0;
            string InvoiceNumber = "";
                foreach (DataRow dr in dt.Rows)
                {
                    string msg = "", ItemNumber;
                    if (InvoiceNumber != dr["AllowanceNumber"].ToString().Trim())
                    {
                        isnew = true;
                        totalcount++;
                        SequenceNumber = 1;
                        InvoiceNumber = dr["AllowanceNumber"].ToString().Trim();
                    }
                    else
                    {
                        SequenceNumber++;
                    }
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName,ckisdate="";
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
                                    ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->折讓證明單" + ckisdate;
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
                                    ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->原發票" + ckisdate;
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
                                //if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單明細排列序號不得空白,";
                                //else
                                //{
                                    if (dr[tmp].ToString().Trim().Length > 3) msg += tmp + "->折讓證明單明細排列序號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->折讓證明單明細排列序號格式錯誤,";
                                //}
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
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->賣方統編長度錯誤,";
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
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買受人統編長度錯誤,";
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
                                    if (!MigInfo.datainfo.CkIsEmail(dr[tmp].ToString().Trim())) msg += tmp + "->買受人Email格式錯誤,";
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
                    if (msg != "")
                    {
                        if (isnew)
                        {
                            isnew = false;
                            errorcount++;
                        }
                        errormsg.Add(DateTime.Now.ToString() + "  " + InvoiceNumber + "[" + SequenceNumber + "] : " + msg);
                    }
                }
                ErpToXml.msgIfo reinfo = new ErpToXml.msgIfo();
                reinfo.allCount = totalcount;
                reinfo.errorCount = errorcount;
                reinfo.msg = errormsg;
                return reinfo;
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "",ckisdate="";
            switch (ColumnName)
            {
                case "AllowanceNumber":
                    if (value == "") msg += ColumnName + "->折讓證明號碼不得空白,";
                    else
                    {
                        if (value.Length > 16) msg += ColumnName + "->折讓證明長度錯誤,";
                    }
                    break;
                case "AllowanceDate":
                    if (value == "") msg += ColumnName + "->折讓證明單日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單" + ckisdate;
                    }
                    break;
                case "AllowanceType":
                    if (value == "") msg += ColumnName + "->折讓種類不得空白,";
                    else
                    {
                        if (value.Length != 1) msg += ColumnName + "->折讓種類長度錯誤,";
                        if (!MigInfo.datainfo.CkAllowanceType(value)) msg += ColumnName + "-折讓種類格式錯誤,";
                    }
                    break;
                case "Attachment":
                    if (value != "")
                    {
                        //if(Convert.ToBase64CharArray(dr["Attachment"]). >1) msg +="BondedAreaConfirm->買受人簽署適用稅率長度錯誤,";
                        //if(!BondedAreaConfirm.Contains(dr["BondedAreaConfirm"].ToString().Trim())) msg +="BondedAreaConfirm->買受人簽署適用稅率格式錯誤,";
                    }
                    break;
                case "OriginalInvoiceDate":
                    if (value == "") msg += ColumnName + "->原發票日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->原發票" + ckisdate;
                    }
                    break;
                case "OriginalInvoiceNumber":
                    if (value == "") msg += ColumnName + "->原發票號碼不得空白,";
                    else
                    {
                        if (value.Length != 10) msg += ColumnName + "->原發票長度錯誤,";
                        if (!MigInfo.datainfo.CkIsString(value.Substring(0, 2)) || !MigInfo.datainfo.CkIsInt(value.Substring(2, 8))) msg += ColumnName + "->原發票號碼格式錯誤,";
                    }
                    break;
                case "OriginalSequenceNumber":
                    if (value != "")
                    {
                        if (value.Length > 3) msg += ColumnName + "->原明細排列序號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->原明細排列序號格式錯誤,";
                    }
                    break;
                case "OriginalDescription":
                    if (value == "") msg += ColumnName + "->原品名不得空白,";
                    else
                    {
                        if (value.Length > 256) msg += ColumnName + "->原品名長度錯誤,";
                    }
                    break;
                case "Quantity":
                    if (value == "") msg += ColumnName + "->數量不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->數量格式錯誤,";
                    }
                    break;
                case "Unit":
                    if (value != "")
                    {
                        if (value.Length > 6) msg += ColumnName + "單位->長度錯誤,";
                    }
                    break;
                case "UnitPrice":
                    if (value == "") msg += ColumnName + "->單價不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->單價格式錯誤,";
                    }
                    break;
                case "Amount":
                    if (value == "") msg += ColumnName + "->金額(不含稅之進貨額)不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsDecimal(value)) msg += ColumnName + "->金額格式錯誤,";
                    }
                    break;
                case "Tax":
                    if (value == "") msg += ColumnName + "->營業稅額不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsLong(value)) msg += ColumnName + "->營業稅額格式錯誤,";
                    }
                    break;
                case "AllowanceSequenceNumber":
                    //if (value == "") msg += ColumnName + "->折讓證明單明細排列序號不得空白,";
                    //else
                    //{
                    if (value.Length > 3) msg += ColumnName + "->折讓證明單明細排列序號長度錯誤,";
                    if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->折讓證明單明細排列序號格式錯誤,";
                    //}
                    break;
                case "TaxType":
                    if (value == "") msg += ColumnName + "->課稅別不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkTaxType(value)) msg += ColumnName + "->課稅別格式錯誤,";
                    }
                    break;
                case "S_Identifier":
                    if (value == "") msg += ColumnName + "->賣方統編不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統編長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統編格式錯誤,";
                    }
                    break;
                case "S_Name":
                    if (value == "") msg += ColumnName + "->賣方名稱不得空白,";
                    else
                    {
                        if (value.Length < 2 || value.Length > 60) msg += ColumnName + "->賣方名稱錯誤,";
                    }
                    break;
                case "S_Address":
                    if (value != "")
                    {
                        if (value.Length > 100) msg += ColumnName + "->賣方地址長度錯誤,";
                    }
                    break;
                case "S_PersonInCharge":
                    if (value != "")
                    {
                        if (value.Length > 30) msg += ColumnName + "->賣方負責人長度錯誤,";
                    }
                    break;
                case "S_TelephoneNumber":
                    if (value != "")
                    {
                        if (value.Length > 26) msg += ColumnName + "->賣方電話號碼長度錯誤,";
                    }
                    break;
                case "S_FacsimileNumber":
                    if (value != "")
                    {
                        if (value.Length > 26) msg += ColumnName + "->賣方傳真號碼長度錯誤,";
                    }
                    break;
                case "S_EmailAddress":
                    if (value != "")
                    {
                        if (value.Length > 80) msg += ColumnName + "->賣方Email長度錯誤,";
                        if (MigInfo.datainfo.CkIsEmail(value)) msg += ColumnName + "->買受人Email長度錯誤,";
                    }
                    break;
                case "S_CustomerNumber":
                    if (value != "")
                    {
                        if (value.Length > 20) msg += ColumnName + "->賣方客戶碼長度錯誤,";
                    }
                    break;
                case "S_RoleRemark":
                    if (value != null && value != "")
                    {
                        if (value.Length > 40) msg += ColumnName + "->賣方角色註記長度錯誤,";
                    }
                    break;
                case "B_dentifier":
                    if (value == "") msg += ColumnName + "->買受人統編不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買受人統編長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買受人統編格式錯誤,";
                    }
                    break;
                case "B_Name":
                    if (value == "") msg += ColumnName + "->買受人名稱不得空白,";
                    else
                    {
                        if (value.Length < 2 || value.Length > 60) msg += ColumnName + "->買受人名稱錯誤,";
                    }
                    break;
                case "B_Address":
                    if (value != "")
                    {
                        if (value.Length > 100) msg += ColumnName + "->買受人地址長度錯誤,";
                    }
                    break;
                case "B_PersonInCharge":
                    if (value != "")
                    {
                        if (value.Length > 30) msg += ColumnName + "->買受人負責人長度錯誤,";
                    }
                    break;
                case "B_TelephoneNumber":
                    if (value != "")
                    {
                        if (value.Length > 26) msg += ColumnName + "->買受人電話號碼長度錯誤,";
                    }
                    break;
                case "B_FacsimileNumber":
                    if (value != "")
                    {
                        if (value.Length > 26) msg += ColumnName + "->買受人傳真號碼長度錯誤,";
                    }
                    break;
                case "B_EmailAddress":
                    if (value != "")
                    {
                        if (value.Length > 80) msg += ColumnName + "->買受人Email長度錯誤,";
                        if (!MigInfo.datainfo.CkIsEmail(value)) msg += ColumnName + "->買受人Email格式錯誤,";
                    }
                    break;
                case "B_CustomerNumber":
                    if (value != "")
                    {
                        if (value.Length > 20) msg += ColumnName + "->買受人客戶碼長度錯誤,";
                    }
                    break;
                case "B_RoleRemark":
                    if (value != null && value != "")
                    {
                        if (value.Length > 40) msg += ColumnName + "->買受人角色註記長度錯誤,";
                    }
                    break;
                case "TaxAmount":
                    if (value == "") msg += ColumnName + "->營業稅額合計不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsLong(value)) msg += ColumnName + "->營業稅額格式錯誤,";
                    }
                    break;
                case "TotalAmount":
                    if (value == "") msg += ColumnName + "->金額(不含稅之進貨額)合計,";
                    else
                    {
                        if (!MigInfo.datainfo.CkIsLong(value)) msg += ColumnName + "->進貨額總計格式錯誤,";
                        if (System.Convert.ToInt64(value) < 0) msg += ColumnName + "->進貨額總計不得為負數,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CreateXmlDoc(B0101.ClassToJson.Allowance allowance, XmlDocument xdoc, string migstring)
        {
            string msg = "";
            XmlElement Main = xdoc.CreateElement("Main");
            XmlElement Seller = xdoc.CreateElement("Seller");
            XmlElement Buyer = xdoc.CreateElement("Buyer");
            XmlElement Details = xdoc.CreateElement("Details");
            XmlElement Amount = xdoc.CreateElement("Amount");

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

            xdoc.DocumentElement.AppendChild(Main);
            xdoc.DocumentElement.AppendChild(Details);
            xdoc.DocumentElement.AppendChild(Amount);
            try{
            Main_AllowanceNumber.InnerText = allowance.Main.AllowanceNumber;
            Main_AllowanceDate.InnerText = allowance.Main.AllowanceDate;
            Main_AllowanceType.InnerText = allowance.Main.AllowanceType;
            //if (allowance.Main.Attachment != "") Main_Attachment.InnerText = allowance.Main.Attachment;
            Seller_Identifier.InnerText = allowance.Main.Seller.Identifier;
            Seller_Name.InnerText = allowance.Main.Seller.Name;
            if (allowance.Main.Seller.Address != "") Seller_Address.InnerText = allowance.Main.Seller.Address;
            if (allowance.Main.Seller.PersonInCharge != "") Seller_PersonInCharge.InnerText = allowance.Main.Seller.PersonInCharge;
            if (allowance.Main.Seller.TelephoneNumber != "") Seller_TelephoneNumber.InnerText = allowance.Main.Seller.TelephoneNumber;
            if (allowance.Main.Seller.FacsimileNumber != "") Seller_FacsimileNumber.InnerText = allowance.Main.Seller.FacsimileNumber;
            if (allowance.Main.Seller.EmailAddress != "") Seller_EmailAddress.InnerText = allowance.Main.Seller.EmailAddress;
            if (allowance.Main.Seller.CustomerNumber != "") Seller_CustomerNumber.InnerText = allowance.Main.Seller.CustomerNumber;
            Buyer_Identifier.InnerText = allowance.Main.Buyer.Identifier;
            Buyer_Name.InnerText = allowance.Main.Buyer.Name;
            if (allowance.Main.Buyer.Address != "") Buyer_Address.InnerText = allowance.Main.Buyer.Address;
            if (allowance.Main.Buyer.PersonInCharge != "") Buyer_PersonInCharge.InnerText = allowance.Main.Buyer.PersonInCharge;
            if (allowance.Main.Buyer.TelephoneNumber != "") Buyer_TelephoneNumber.InnerText = allowance.Main.Buyer.TelephoneNumber;
            if (allowance.Main.Buyer.FacsimileNumber != "") Buyer_FacsimileNumber.InnerText = allowance.Main.Buyer.FacsimileNumber;
            if (allowance.Main.Buyer.EmailAddress != "") Buyer_EmailAddress.InnerText = allowance.Main.Buyer.EmailAddress;
            if (allowance.Main.Buyer.CustomerNumber != "") Buyer_CustomerNumber.InnerText = allowance.Main.Buyer.CustomerNumber;
            Amount_TaxAmount.InnerText = allowance.Amount.TaxAmount.ToString();
            Amount_TotalAmount.InnerText = allowance.Amount.TotalAmount.ToString();

            int items = 0;
            foreach (B0101.ClassToJson.DetailsProductItem productitem in allowance.Details)
            {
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

                ProductItem_OriginalInvoiceDate.InnerText = productitem.OriginalInvoiceDate;
                ProductItem_OriginalInvoiceNumber.InnerText = productitem.OriginalInvoiceNumber;
                ProductItem_OriginalDescription.InnerText = productitem.OriginalDescription;
                ProductItem_Quantity.InnerText = productitem.Quantity.ToString();
                ProductItem_UnitPrice.InnerText = productitem.UnitPrice.ToString();
                ProductItem_Amount.InnerText = productitem.Amount.ToString();
                ProductItem_Tax.InnerText = productitem.Tax.ToString();
                //ProductItem_AllowanceSequenceNumber.InnerText = items.ToString();
                ProductItem_AllowanceSequenceNumber.InnerText = productitem.AllowanceSequenceNumber;
                ProductItem_TaxType.InnerText = productitem.TaxType;
                if (productitem.Unit != "") ProductItem_Unit.InnerText = productitem.Unit;
                if (productitem.OriginalSequenceNumber != "") ProductItem_OriginalSequenceNumber.InnerText = productitem.OriginalSequenceNumber;
                Details.AppendChild(ProductItem);
            }
            XmlMigOperation.Deces(xdoc.DocumentElement);
            //寫入檔案  
            string path = XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + allowance.Main.Seller.Identifier + "_" + allowance.Main.AllowanceNumber + ".xml";
                xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + allowance.Main.Seller.Identifier + "_" + allowance.Main.AllowanceNumber + ".xml";
            }
            return msg;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.DetailsProductItem> ProductItems = new List<ClassToJson.DetailsProductItem>();
            List<ClassToJson.Allowance> allowances = new List<ClassToJson.Allowance>();
            ClassToJson.Allowance allowance = new ClassToJson.Allowance();
            allowance.Main = new ClassToJson.Main();
            allowance.Main.Buyer = new ClassToJson.MainBuyer();
            allowance.Main.Seller = new ClassToJson.MainSeller();
            allowance.Amount = new ClassToJson.Amount();
            string invtemp = "", invtempold = "";
            int items = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if (invtemp != dr["AllowanceNumber"].ToString().Trim())
                {
                    //新增發票
                    if (invtemp != "")
                    {
                        invtempold = invtemp;
                        allowance.Details = ProductItems.ToArray();
                        allowances.Add(allowance);
                        allowance = new ClassToJson.Allowance();
                        allowance.Main = new ClassToJson.Main();
                        allowance.Main.Buyer = new ClassToJson.MainBuyer();
                        allowance.Main.Seller = new ClassToJson.MainSeller();
                        allowance.Amount = new ClassToJson.Amount();
                        ProductItems = new List<ClassToJson.DetailsProductItem>();
                        items = 0;
                    }
                    invtemp = dr["AllowanceNumber"].ToString().Trim();
                    allowance.Main.AllowanceNumber = dr["AllowanceNumber"].ToString().Trim();
                    allowance.Main.AllowanceDate = MigInfo.datainfo.ToXmlDate(dr["AllowanceDate"].ToString());
                    allowance.Main.Seller.Identifier = dr["S_Identifier"].ToString().Trim();
                    allowance.Main.Seller.Name = dr["S_Name"].ToString().Trim();
                    if (dr["S_Address"].ToString().Trim() != "") allowance.Main.Seller.Address = dr["S_Address"].ToString().Trim();
                    if (dr["S_PersonInCharge"].ToString().Trim() != "") allowance.Main.Seller.PersonInCharge = dr["S_PersonInCharge"].ToString().Trim();
                    if (dr["S_TelephoneNumber"].ToString().Trim() != "") allowance.Main.Seller.TelephoneNumber = dr["S_TelephoneNumber"].ToString().Trim();
                    if (dr["S_FacsimileNumber"].ToString().Trim() != "") allowance.Main.Seller.FacsimileNumber = dr["S_FacsimileNumber"].ToString().Trim();
                    if (dr["S_EmailAddress"].ToString().Trim() != "") allowance.Main.Seller.EmailAddress = dr["S_EmailAddress"].ToString().Trim();
                    if (dr["S_CustomerNumber"].ToString().Trim() != "") allowance.Main.Seller.CustomerNumber = dr["S_CustomerNumber"].ToString().Trim();
                    allowance.Main.Buyer.Identifier = dr["B_Identifier"].ToString().Trim();
                    allowance.Main.Buyer.Name = dr["B_Name"].ToString().Trim();
                    if (dr["B_Address"].ToString().Trim() != "") allowance.Main.Buyer.Address = dr["B_Address"].ToString().Trim();
                    if (dr["B_PersonInCharge"].ToString().Trim() != "") allowance.Main.Buyer.PersonInCharge = dr["B_PersonInCharge"].ToString().Trim();
                    if (dr["B_TelephoneNumber"].ToString().Trim() != "") allowance.Main.Buyer.TelephoneNumber = dr["B_TelephoneNumber"].ToString().Trim();
                    if (dr["B_FacsimileNumber"].ToString().Trim() != "") allowance.Main.Buyer.FacsimileNumber = dr["B_FacsimileNumber"].ToString().Trim();
                    if (dr["B_EmailAddress"].ToString().Trim() != "") allowance.Main.Buyer.EmailAddress = dr["B_EmailAddress"].ToString().Trim();
                    if (dr["B_CustomerNumber"].ToString().Trim() != "") allowance.Main.Buyer.CustomerNumber = dr["B_CustomerNumber"].ToString().Trim();
                    allowance.Main.AllowanceType = dr["AllowanceType"].ToString();
                    allowance.Amount.TaxAmount = Convert.ToInt64(dr["TaxAmount"]);
                    allowance.Amount.TotalAmount = Convert.ToInt64(dr["TotalAmount"]);
                }
                items++;
                ClassToJson.DetailsProductItem ProductItem = new ClassToJson.DetailsProductItem();
                ProductItem.OriginalInvoiceDate = MigInfo.datainfo.ToXmlDate(dr["OriginalInvoiceDate"].ToString().Trim());
                ProductItem.OriginalInvoiceNumber = dr["OriginalInvoiceNumber"].ToString().Trim();
                if(dr["OriginalSequenceNumber"].ToString().Trim() !="") ProductItem.OriginalSequenceNumber = dr["OriginalSequenceNumber"].ToString().Trim();
                ProductItem.OriginalDescription = dr["OriginalDescription"].ToString().Trim();
                ProductItem.Quantity = Convert.ToDecimal(dr["Quantity"]);
                if (dr["Unit"].ToString().Trim() != "") ProductItem.Unit = dr["Unit"].ToString().Trim();
                ProductItem.UnitPrice = Convert.ToDecimal(dr["UnitPrice"]);
                ProductItem.Amount = Convert.ToDecimal(dr["Amount"]);
                ProductItem.Tax = Convert.ToInt64(dr["Tax"]);
                ProductItem.AllowanceSequenceNumber = items.ToString();
                ProductItem.TaxType = dr["TaxType"].ToString().Trim();
                ProductItems.Add(ProductItem);
            }
            if (invtempold != invtemp)
            {
                allowances.Add(allowance);
                allowance.Details = ProductItems.ToArray();
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(allowances, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + allowance.Main.Seller.Identifier + "_" + allowance.Main.AllowanceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static void JsonToXml(string json)
        {
            B0101.ClassToJson.Allowance[] allowances = Newtonsoft.Json.JsonConvert.DeserializeObject<B0101.ClassToJson.Allowance[]>(json);
            foreach (B0101.ClassToJson.Allowance allowance in allowances)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("Allowance", ver, "3.1");
                B0101.CreateXmlDoc(allowance, xdoc, ver);
            }
        }  
    }
    class B0401
    {
        static string ver = "B0401";
        public static string JsonToXml(string json)
        {
            StringBuilder msg = new StringBuilder();
            B0101.ClassToJson.Allowance[] allowances = Newtonsoft.Json.JsonConvert.DeserializeObject<B0101.ClassToJson.Allowance[]>(json);
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);
            foreach (B0101.ClassToJson.Allowance allowance in allowances)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("Allowance", ver, "3.1");
                string ErrorMsg = B0101.CreateXmlDoc(allowance, xdoc, ver);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg.AppendLine(ErrorMsg);
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState,IsAllowance) VALUES('";
                    sqlok += allowance.Main.Seller.Identifier + "','";
                    sqlok += allowance.Main.AllowanceNumber + "','";
                    sqlok += allowance.Main.AllowanceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState,IsAllowance) VALUES('";
                    sqlerror += allowance.Main.Seller.Identifier + "','";
                    sqlerror += allowance.Main.AllowanceNumber + "','";
                    sqlerror += allowance.Main.AllowanceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N','Y')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg.AppendLine(e.Message); }
                }
            }
            return msg.ToString();
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<B0101.ClassToJson.DetailsProductItem> ProductItems = new List<B0101.ClassToJson.DetailsProductItem>();
            List<B0101.ClassToJson.Allowance> allowances = new List<B0101.ClassToJson.Allowance>();
            B0101.ClassToJson.Allowance allowance = new B0101.ClassToJson.Allowance();
            allowance.Main = new B0101.ClassToJson.Main();
            allowance.Main.Buyer = new B0101.ClassToJson.MainBuyer();
            allowance.Main.Seller = new B0101.ClassToJson.MainSeller();
            allowance.Amount = new B0101.ClassToJson.Amount();
            string invtemp = "", invtempold = "";
            int items = 0;
            string NewAllowanceNumber = MigInfo.datainfo.GetAllowanceNumber();
            int indexNumber = Convert.ToInt32(NewAllowanceNumber.Substring(6, 4));

            foreach (DataRow dr in dt.Rows)
            {
                if (invtemp != dr["AllowanceNumber"].ToString().Trim())
                {
                    //新增發票
                    if (invtemp != "")
                    {
                        invtempold = invtemp;
                        allowance.Details = ProductItems.ToArray();
                        allowances.Add(allowance);
                        allowance = new B0101.ClassToJson.Allowance();
                        allowance.Main = new B0101.ClassToJson.Main();
                        allowance.Main.Buyer = new B0101.ClassToJson.MainBuyer();
                        allowance.Main.Seller = new B0101.ClassToJson.MainSeller();
                        allowance.Amount = new B0101.ClassToJson.Amount();
                        ProductItems = new List<B0101.ClassToJson.DetailsProductItem>();
                        items = 0;//交易明細
                        //折讓單單號
                        indexNumber++;
                        NewAllowanceNumber = NewAllowanceNumber.Substring(0, 6) + indexNumber.ToString("0000");
                    }
                    invtemp = dr["AllowanceNumber"].ToString().Trim();
                    allowance.Main.AllowanceNumber = NewAllowanceNumber;//dr["AllowanceNumber"].ToString().Trim();
                    allowance.Main.AllowanceDate = MigInfo.datainfo.ToXmlDate(dr["AllowanceDate"].ToString());
                    allowance.Main.Seller.Identifier = dr["S_Identifier"].ToString().Trim();
                    allowance.Main.Seller.Name = dr["S_Name"].ToString().Trim();
                    if (dr["S_Address"].ToString().Trim() != "") allowance.Main.Seller.Address = dr["S_Address"].ToString().Trim();
                    if (dr["S_PersonInCharge"].ToString().Trim() != "") allowance.Main.Seller.PersonInCharge = dr["S_PersonInCharge"].ToString().Trim();
                    if (dr["S_TelephoneNumber"].ToString().Trim() != "") allowance.Main.Seller.TelephoneNumber = dr["S_TelephoneNumber"].ToString().Trim();
                    if (dr["S_FacsimileNumber"].ToString().Trim() != "") allowance.Main.Seller.FacsimileNumber = dr["S_FacsimileNumber"].ToString().Trim();
                    if (dr["S_EmailAddress"].ToString().Trim() != "") allowance.Main.Seller.EmailAddress = dr["S_EmailAddress"].ToString().Trim();
                    if (dr["S_CustomerNumber"].ToString().Trim() != "") allowance.Main.Seller.CustomerNumber = dr["S_CustomerNumber"].ToString().Trim();
                    allowance.Main.Buyer.Identifier = dr["B_Identifier"].ToString().Trim();
                    allowance.Main.Buyer.Name = dr["B_Name"].ToString().Trim();
                    if (dr["B_Address"].ToString().Trim() != "") allowance.Main.Buyer.Address = dr["B_Address"].ToString().Trim();
                    if (dr["B_PersonInCharge"].ToString().Trim() != "") allowance.Main.Buyer.PersonInCharge = dr["B_PersonInCharge"].ToString().Trim();
                    if (dr["B_TelephoneNumber"].ToString().Trim() != "") allowance.Main.Buyer.TelephoneNumber = dr["B_TelephoneNumber"].ToString().Trim();
                    if (dr["B_FacsimileNumber"].ToString().Trim() != "") allowance.Main.Buyer.FacsimileNumber = dr["B_FacsimileNumber"].ToString().Trim();
                    if (dr["B_EmailAddress"].ToString().Trim() != "") allowance.Main.Buyer.EmailAddress = dr["B_EmailAddress"].ToString().Trim();
                    if (dr["B_CustomerNumber"].ToString().Trim() != "") allowance.Main.Buyer.CustomerNumber = dr["B_CustomerNumber"].ToString().Trim();
                    allowance.Main.AllowanceType = dr["AllowanceType"].ToString();
                    allowance.Amount.TaxAmount = Convert.ToInt64(dr["TaxAmount"]);
                    allowance.Amount.TotalAmount = Convert.ToInt64(dr["TotalAmount"]);
                }
                items++;
                B0101.ClassToJson.DetailsProductItem ProductItem = new B0101.ClassToJson.DetailsProductItem();
                ProductItem.OriginalInvoiceDate = MigInfo.datainfo.ToXmlDate(dr["OriginalInvoiceDate"].ToString());
                ProductItem.OriginalInvoiceNumber = dr["OriginalInvoiceNumber"].ToString().Trim();
                if (dr["OriginalSequenceNumber"].ToString().Trim() != "") ProductItem.OriginalSequenceNumber = dr["OriginalSequenceNumber"].ToString().Trim();
                ProductItem.OriginalDescription = dr["OriginalDescription"].ToString().Trim();
                ProductItem.Quantity = Convert.ToDecimal(dr["Quantity"]);
                if (dr["Unit"].ToString().Trim() != "") ProductItem.Unit = dr["Unit"].ToString().Trim();
                ProductItem.UnitPrice = Convert.ToDecimal(dr["UnitPrice"]);
                ProductItem.Amount = Convert.ToDecimal(dr["Amount"]);
                ProductItem.Tax = Convert.ToInt64(dr["Tax"]);
                ProductItem.AllowanceSequenceNumber = items.ToString();
                ProductItem.TaxType = dr["TaxType"].ToString().Trim();
                ProductItems.Add(ProductItem);
            }
            if (invtempold != invtemp)
            {
                allowances.Add(allowance);
                allowance.Details = ProductItems.ToArray();
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(allowances, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + allowance.Main.Seller.Identifier + "_" + allowance.Main.AllowanceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
    }
    class D0401
    {
        static string ver = "D0401";
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<B0101.ClassToJson.DetailsProductItem> ProductItems = new List<B0101.ClassToJson.DetailsProductItem>();
            List<B0101.ClassToJson.Allowance> allowances = new List<B0101.ClassToJson.Allowance>();
            B0101.ClassToJson.Allowance allowance = new B0101.ClassToJson.Allowance();
            allowance.Main = new B0101.ClassToJson.Main();
            allowance.Main.Buyer = new B0101.ClassToJson.MainBuyer();
            allowance.Main.Seller = new B0101.ClassToJson.MainSeller();
            allowance.Amount = new B0101.ClassToJson.Amount();
            string invtemp = "", invtempold = "";
            int items = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if (invtemp != dr["AllowanceNumber"].ToString().Trim())
                {
                    //新增發票
                    if (invtemp != "")
                    {
                        invtempold = invtemp;
                        allowance.Details = ProductItems.ToArray();
                        allowances.Add(allowance);
                        allowance = new B0101.ClassToJson.Allowance();
                        allowance.Main = new B0101.ClassToJson.Main();
                        allowance.Main.Buyer = new B0101.ClassToJson.MainBuyer();
                        allowance.Main.Seller = new B0101.ClassToJson.MainSeller();
                        allowance.Amount = new B0101.ClassToJson.Amount();
                        ProductItems = new List<B0101.ClassToJson.DetailsProductItem>();
                        items = 0;
                    }
                    invtemp = dr["AllowanceNumber"].ToString().Trim();
                    allowance.Main.AllowanceNumber = dr["AllowanceNumber"].ToString().Trim();
                    allowance.Main.AllowanceDate = MigInfo.datainfo.ToXmlDate(dr["AllowanceDate"].ToString());
                    allowance.Main.Seller.Identifier = dr["S_Identifier"].ToString().Trim();
                    allowance.Main.Seller.Name = dr["S_Name"].ToString().Trim();
                    if (dr["S_Address"].ToString().Trim() != "") allowance.Main.Seller.Address = dr["S_Address"].ToString().Trim();
                    if (dr["S_PersonInCharge"].ToString().Trim() != "") allowance.Main.Seller.PersonInCharge = dr["S_PersonInCharge"].ToString().Trim();
                    if (dr["S_TelephoneNumber"].ToString().Trim() != "") allowance.Main.Seller.TelephoneNumber = dr["S_TelephoneNumber"].ToString().Trim();
                    if (dr["S_FacsimileNumber"].ToString().Trim() != "") allowance.Main.Seller.FacsimileNumber = dr["S_FacsimileNumber"].ToString().Trim();
                    if (dr["S_EmailAddress"].ToString().Trim() != "") allowance.Main.Seller.EmailAddress = dr["S_EmailAddress"].ToString().Trim();
                    if (dr["S_CustomerNumber"].ToString().Trim() != "") allowance.Main.Seller.CustomerNumber = dr["S_CustomerNumber"].ToString().Trim();
                    allowance.Main.Buyer.Identifier = dr["B_Identifier"].ToString().Trim();
                    allowance.Main.Buyer.Name = dr["B_Name"].ToString().Trim();
                    if (dr["B_Address"].ToString().Trim() != "") allowance.Main.Buyer.Address = dr["B_Address"].ToString().Trim();
                    if (dr["B_PersonInCharge"].ToString().Trim() != "") allowance.Main.Buyer.PersonInCharge = dr["B_PersonInCharge"].ToString().Trim();
                    if (dr["B_TelephoneNumber"].ToString().Trim() != "") allowance.Main.Buyer.TelephoneNumber = dr["B_TelephoneNumber"].ToString().Trim();
                    if (dr["B_FacsimileNumber"].ToString().Trim() != "") allowance.Main.Buyer.FacsimileNumber = dr["B_FacsimileNumber"].ToString().Trim();
                    if (dr["B_EmailAddress"].ToString().Trim() != "") allowance.Main.Buyer.EmailAddress = dr["B_EmailAddress"].ToString().Trim();
                    if (dr["B_CustomerNumber"].ToString().Trim() != "") allowance.Main.Buyer.CustomerNumber = dr["B_CustomerNumber"].ToString().Trim();
                    allowance.Main.AllowanceType = dr["AllowanceType"].ToString();
                    allowance.Amount.TaxAmount = Convert.ToInt64(dr["TaxAmount"]);
                    allowance.Amount.TotalAmount = Convert.ToInt64(dr["TotalAmount"]);
                }
                items++;
                B0101.ClassToJson.DetailsProductItem ProductItem = new B0101.ClassToJson.DetailsProductItem();
                ProductItem.OriginalInvoiceDate = dr["OriginalInvoiceDate"].ToString().Trim();
                ProductItem.OriginalInvoiceNumber = dr["OriginalInvoiceNumber"].ToString().Trim();
                if (dr["OriginalSequenceNumber"].ToString().Trim() != "") ProductItem.OriginalSequenceNumber = dr["OriginalSequenceNumber"].ToString().Trim();
                ProductItem.OriginalDescription = dr["OriginalDescription"].ToString().Trim();
                ProductItem.Quantity = Convert.ToDecimal(dr["Quantity"]);
                if (dr["Unit"].ToString().Trim() != "") ProductItem.Unit = dr["Unit"].ToString().Trim();
                ProductItem.UnitPrice = Convert.ToDecimal(dr["UnitPrice"]);
                ProductItem.Amount = Convert.ToDecimal(dr["Amount"]);
                ProductItem.Tax = Convert.ToInt64(dr["Tax"]);
                ProductItem.AllowanceSequenceNumber = String.Format("{0:00}", items);
                ProductItem.TaxType = dr["TaxType"].ToString().Trim();
                ProductItems.Add(ProductItem);
            }
            if (invtempold != invtemp)
            {
                allowances.Add(allowance);
                allowance.Details = ProductItems.ToArray();
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(allowances, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + allowance.Main.Seller.Identifier + "_" + allowance.Main.AllowanceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }

        public static void JsonToXml(string json)
        {
            B0101.ClassToJson.Allowance[] allowances = Newtonsoft.Json.JsonConvert.DeserializeObject<B0101.ClassToJson.Allowance[]>(json);
            foreach (B0101.ClassToJson.Allowance allowance in allowances)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("Allowance", ver, "3.1");
                B0101.CreateXmlDoc(allowance, xdoc, ver);
            }
        }
    }
    class B0102
    {
        static string ver = "B0102";
        public class ClassToJson
        {
            public partial class AllowanceConfirm
            {
                private string allowanceNumberField;

                private string allowanceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string receiveDateField;

                private string receiveTimeField;

                private string allowanceTypeField;

                private string remarkField;

                /// <remarks/>
                public string AllowanceNumber
                {
                    get
                    {
                        return this.allowanceNumberField;
                    }
                    set
                    {
                        this.allowanceNumberField = value;
                    }
                }

                /// <remarks/>
                public string AllowanceDate
                {
                    get
                    {
                        return this.allowanceDateField;
                    }
                    set
                    {
                        this.allowanceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string ReceiveDate
                {
                    get
                    {
                        return this.receiveDateField;
                    }
                    set
                    {
                        this.receiveDateField = value;
                    }
                }

                public string ReceiveTime
                {
                    get
                    {
                        return this.receiveTimeField;
                    }
                    set
                    {
                        this.receiveTimeField = value;
                    }
                }

                /// <remarks/>
                public string AllowanceType
                {
                    get
                    {
                        return this.allowanceTypeField;
                    }
                    set
                    {
                        this.allowanceTypeField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("AllowanceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 16;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("AllowanceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ReceiveDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ReceiveTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("AllowanceType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
            foreach (DataRow dr in dt.Rows)
            {
                string InvoiceNumber = "", msg = "";
                InvoiceNumber = dr["AllowanceNumber"].ToString().Trim();
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName,ckisdate="";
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
                                ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->折讓證明單" + ckisdate;
                            }
                            break;
                        case "BuyerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10))  msg += tmp + "->買方統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                            }
                            break;
                        case "SellerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10))  msg += tmp + "->賣方統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                            }
                            break;
                        case "ReceiveDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單接收日期不得空白,";
                            else
                            {
                                ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->折讓證明單接收" + ckisdate;
                            }
                            break;
                        case "ReceiveTime":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單接收時間不得空白,";
                            else
                            {
                                ckisdate = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->折讓證明單接收" + ckisdate;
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
                if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
            }
            return errormsg.ToString();
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "",ckisdate="";
            switch (ColumnName)
            {
                case "AllowanceNumber":
                    if (value == "") msg += ColumnName + "->折讓證明單號碼不得空白,";
                    else
                    {
                        if (value.Length > 16) msg += ColumnName + "->折讓證明單號碼長度錯誤,";
                    }
                    break;
                case "AllowanceDate":
                    if (value == "") msg += ColumnName + "->折讓證明單日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單" + ckisdate;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "ReceiveDate":
                    if (value == "") msg += ColumnName + "->折讓證明單接收日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單接收" + ckisdate;
                    }
                    break;
                case "ReceiveTime":
                    if (value == "") msg += ColumnName + "->折讓證明單接收時間不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsTime(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單接收" + ckisdate;
                    }
                    break;
                case "AllowanceType":
                    if (value == "") msg += ColumnName + "->折讓種類不得空白,";
                    else
                    {
                        if (value.Length != 1) msg += ColumnName + "->折讓種類長度錯誤,";
                        if (!MigInfo.datainfo.CkAllowanceType(value)) msg += ColumnName + "->折讓種類格式錯誤,";
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg =DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CreateXmlDoc(B0102.ClassToJson.AllowanceConfirm AllowanceConfirm)
        {
            string msg = "";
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
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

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
            try{
            AllowanceNumber.InnerText = AllowanceConfirm.AllowanceNumber;
            AllowanceDate.InnerText = AllowanceConfirm.AllowanceDate;
            BuyerId.InnerText = AllowanceConfirm.BuyerId;
            SellerId.InnerText = AllowanceConfirm.SellerId;
            ReceiveDate.InnerText = MigInfo.datainfo.ToXmlDate(AllowanceConfirm.ReceiveDate);
            ReceiveTime.InnerText = AllowanceConfirm.ReceiveTime;
            AllowanceType.InnerText = AllowanceConfirm.AllowanceType;
            if (AllowanceConfirm.Remark != null) Remark.InnerText = AllowanceConfirm.Remark;
            XmlMigOperation.Deces(Invoice);
             //寫入檔案  
            string path = XmlMigOperation.GetFieldPath(ver) + ver + "_" + AllowanceConfirm.AllowanceNumber + "_" + AllowanceConfirm.SellerId + ".xml";
                xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(ver) + ver + "_" + AllowanceConfirm.SellerId + "_" + AllowanceConfirm.AllowanceNumber + ".xml";
            }
            return msg;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.AllowanceConfirm> AllowanceConfirms = new List<ClassToJson.AllowanceConfirm>();
            ClassToJson.AllowanceConfirm AllowanceConfirm = new ClassToJson.AllowanceConfirm();

            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {
                AllowanceConfirm = new ClassToJson.AllowanceConfirm();
                invtemp = dr["AllowanceNumber"].ToString().Trim();
                AllowanceConfirm.AllowanceNumber = dr["AllowanceNumber"].ToString().Trim();
                AllowanceConfirm.AllowanceDate = MigInfo.datainfo.ToXmlDate(dr["AllowanceDate"].ToString());
                AllowanceConfirm.BuyerId = dr["BuyerId"].ToString().Trim();
                AllowanceConfirm.SellerId = dr["SellerId"].ToString().Trim();
                AllowanceConfirm.ReceiveDate = MigInfo.datainfo.ToXmlDate(dr["ReceiveDate"].ToString());
                AllowanceConfirm.ReceiveTime = dr["ReceiveTime"].ToString().Trim();
                AllowanceConfirm.AllowanceType = dr["AllowanceType"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") AllowanceConfirm.Remark = dr["Remark"].ToString().Trim();
                AllowanceConfirms.Add(AllowanceConfirm);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(AllowanceConfirms, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + AllowanceConfirm.SellerId + "_" + AllowanceConfirm.AllowanceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static string JsonToXml(string json)
        {
            StringBuilder msg = new StringBuilder();
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);
            B0102.ClassToJson.AllowanceConfirm[] allowanceconfirms = Newtonsoft.Json.JsonConvert.DeserializeObject<B0102.ClassToJson.AllowanceConfirm[]>(json);
            foreach (B0102.ClassToJson.AllowanceConfirm allowanceconfirm in allowanceconfirms)
            {
                string ErrorMsg = CreateXmlDoc(allowanceconfirm);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg.AppendLine(ErrorMsg);
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += allowanceconfirm.SellerId + "','";
                    sqlok += allowanceconfirm.AllowanceNumber + "','";
                    sqlok += allowanceconfirm.AllowanceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += allowanceconfirm.SellerId + "','";
                    sqlerror += allowanceconfirm.AllowanceNumber + "','";
                    sqlerror += allowanceconfirm.AllowanceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg.AppendLine(e.Message); }
                }
            }
            return msg.ToString();
        }         
    }
    class A0201
    {
        static string ver = "A0201";
        public class ClassToJson
        {
            public partial class CancelInvoice
            {

                private string cancelInvoiceNumberField;

                private string invoiceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string cancelDateField;

                private string cancelTimeField;

                private string cancelReasonField;

                private string returnTaxDocumentNumberField;

                private string remarkField;

                /// <remarks/>
                public string CancelInvoiceNumber
                {
                    get
                    {
                        return this.cancelInvoiceNumberField;
                    }
                    set
                    {
                        this.cancelInvoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceDate
                {
                    get
                    {
                        return this.invoiceDateField;
                    }
                    set
                    {
                        this.invoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string CancelDate
                {
                    get
                    {
                        return this.cancelDateField;
                    }
                    set
                    {
                        this.cancelDateField = value;
                    }
                }

                /// <remarks/>
                public string CancelTime
                {
                    get
                    {
                        return this.cancelTimeField;
                    }
                    set
                    {
                        this.cancelTimeField = value;
                    }
                }

                /// <remarks/>
                public string CancelReason
                {
                    get
                    {
                        return this.cancelReasonField;
                    }
                    set
                    {
                        this.cancelReasonField = value;
                    }
                }

                /// <remarks/>
                public string ReturnTaxDocumentNumber
                {
                    get
                    {
                        return this.returnTaxDocumentNumberField;
                    }
                    set
                    {
                        this.returnTaxDocumentNumberField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("CancelInvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelReason", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ReturnTaxDocumentNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 60;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            return dt;
        }
        public static ErpToXml.msgIfo CheckDbFields(System.Data.DataTable dt)
        {
            List<string> errormsg = new List<string>();
            int errorcount = 0, totalcount = 0;
            bool isnew = true;
            int SequenceNumber = 0;
            string InvoiceNumber = "";
            foreach (DataRow dr in dt.Rows)
            {
                string msg = "",ckisdate;
                //InvoiceNumber = dr["CancelInvoiceNumber"].ToString().Trim();
                if (InvoiceNumber != dr["CancelInvoiceNumber"].ToString().Trim())
                {
                    isnew = true;
                    totalcount++;
                    SequenceNumber = 1;
                    InvoiceNumber = dr["CancelInvoiceNumber"].ToString().Trim();
                }
                else
                {
                    SequenceNumber++;
                    //SequenceNumber = dr["SequenceNumber"].ToString().Trim();
                }
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName;
                    switch (tmp)
                    {
                        case "CancelInvoiceNumber":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢發票號碼不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->作廢發票號碼長度錯誤,";
                                if (!MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString().Trim())) msg += tmp + "->作廢發票號碼格式錯誤,";
                            }
                            break;
                        case "InvoiceDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                            else
                            {
                                ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->發票" + ckisdate;
                            }
                            break;
                        case "BuyerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買方統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                            }
                            break;
                        case "SellerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->賣方統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                            }
                            break;
                        case "CancelDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票作廢日期不得空白,";
                            else
                            {
                                ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->發票作廢" + ckisdate;
                            }
                            break;
                        case "CancelTime":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票作廢時間不得空白,";
                            else
                            {
                                ckisdate = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->發票作廢" + ckisdate;
                            }
                            break;
                        case "CancelReason":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票作廢原因不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->發票作廢原因長度錯誤,";
                            }
                            break;
                        case "ReturnTaxDocumentNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 60) msg += tmp + "->專案作廢核准文號長度錯誤,";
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
                if (msg != "")
                {
                    if (isnew)
                    {
                        isnew = false;
                        errorcount++;
                    }
                    errormsg.Add(DateTime.Now.ToString() + "  " + InvoiceNumber + msg);
                }
            }
            ErpToXml.msgIfo reinfo = new ErpToXml.msgIfo();
            reinfo.allCount = totalcount;
            reinfo.errorCount = errorcount;
            reinfo.msg = errormsg;
            return reinfo;
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "",ckisdate="";
            switch (ColumnName)
            {
                case "CancelInvoiceNumber":
                    if (value == "") msg += ColumnName + "->作廢發票號碼不得空白,";
                    else
                    {
                        if (value.Length != 10) msg += ColumnName + "->作廢發票號碼長度錯誤,";
                        if (!MigInfo.datainfo.CkInvoiceNumber(value)) msg += ColumnName + "->作廢發票號碼格式錯誤,";
                    }
                    break;
                case "InvoiceDate":
                    if (value == "") msg += ColumnName + "->發票日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->作廢發票" + ckisdate;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "CancelDate":
                    if (value == "") msg += ColumnName + "->發票作廢日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->作廢發票" + ckisdate;
                    }
                    break;
                case "CancelTime":
                    if (value == "") msg += ColumnName + "->發票作廢時間不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsTime(value);
                        if (ckisdate != "") msg += ColumnName + "->發票作廢" + ckisdate;
                    }
                    break;
                case "CancelReason":
                    if (value == "") msg += ColumnName + "->發票作廢原因不得空白,";
                    else
                    {
                        if (value.Length > 20) msg += ColumnName + "->發票作廢原因長度錯誤,";
                    }
                    break;
                case "ReturnTaxDocumentNumber":
                    if (value != "")
                    {
                        if (value.Length > 60) msg += ColumnName + "->專案作廢核准文號長度錯誤,";
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CreateXmlDoc(ClassToJson.CancelInvoice cancelinvoice, XmlDocument xdoc, string migstring)
        {
            string msg = "";
            XmlElement CancelInvoiceNumber = xdoc.CreateElement("CancelInvoiceNumber");
            XmlElement InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement CancelDate = xdoc.CreateElement("CancelDate");
            XmlElement CancelTime = xdoc.CreateElement("CancelTime");
            XmlElement CancelReason = xdoc.CreateElement("CancelReason");
            XmlElement ReturnTaxDocumentNumber = xdoc.CreateElement("ReturnTaxDocumentNumber");
            XmlElement Remark = xdoc.CreateElement("Remark");
            xdoc.DocumentElement.AppendChild(CancelInvoiceNumber);
            xdoc.DocumentElement.AppendChild(InvoiceDate);
            xdoc.DocumentElement.AppendChild(BuyerId);
            xdoc.DocumentElement.AppendChild(SellerId);
            xdoc.DocumentElement.AppendChild(CancelDate);
            xdoc.DocumentElement.AppendChild(CancelTime);
            xdoc.DocumentElement.AppendChild(CancelReason);
            xdoc.DocumentElement.AppendChild(Remark);
            xdoc.DocumentElement.AppendChild(ReturnTaxDocumentNumber);
            try{
            CancelInvoiceNumber.InnerText = cancelinvoice.CancelInvoiceNumber;
            InvoiceDate.InnerText = cancelinvoice.InvoiceDate;
            BuyerId.InnerText = cancelinvoice.BuyerId;
            SellerId.InnerText = cancelinvoice.SellerId;
            CancelDate.InnerText = cancelinvoice.CancelDate;
            CancelTime.InnerText = cancelinvoice.CancelTime;
            CancelReason.InnerText = cancelinvoice.CancelReason;
            if (cancelinvoice.Remark != null) Remark.InnerText = cancelinvoice.Remark;
            if (cancelinvoice.ReturnTaxDocumentNumber != null) ReturnTaxDocumentNumber.InnerText = cancelinvoice.ReturnTaxDocumentNumber;
            XmlMigOperation.Deces(xdoc.DocumentElement);
            //寫入檔案  
            string path = XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + cancelinvoice.CancelInvoiceNumber + "_" + cancelinvoice.SellerId + ".xml";
                xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + cancelinvoice.SellerId + "_" + cancelinvoice.CancelInvoiceNumber + ".xml";
            }
            return msg;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.CancelInvoice> cancelinvoices = new List<ClassToJson.CancelInvoice>();
            ClassToJson.CancelInvoice cancelinvoice = new ClassToJson.CancelInvoice();

            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {
                cancelinvoice = new ClassToJson.CancelInvoice();
                invtemp = dr["CancelInvoiceNumber"].ToString().Trim();
                cancelinvoice.CancelInvoiceNumber = dr["CancelInvoiceNumber"].ToString().Trim();
                cancelinvoice.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                cancelinvoice.BuyerId = dr["BuyerId"].ToString().Trim();
                cancelinvoice.SellerId = dr["SellerId"].ToString().Trim();
                cancelinvoice.CancelDate = MigInfo.datainfo.ToXmlDate(dr["CancelDate"].ToString());
                cancelinvoice.CancelTime = dr["CancelTime"].ToString().Trim();
                cancelinvoice.CancelReason = dr["CancelReason"].ToString().Trim();
                if (dr["ReturnTaxDocumentNumber"].ToString().Trim() != "") cancelinvoice.ReturnTaxDocumentNumber = dr["ReturnTaxDocumentNumber"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") cancelinvoice.Remark = dr["Remark"].ToString().Trim();
                cancelinvoices.Add(cancelinvoice);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(cancelinvoices, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + cancelinvoice.SellerId + "_" + cancelinvoice.CancelInvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static string JsonToXml(string json)
        {
            StringBuilder msg = new StringBuilder();
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);

            A0201.ClassToJson.CancelInvoice[] cancelinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<A0201.ClassToJson.CancelInvoice[]>(json);
            foreach (A0201.ClassToJson.CancelInvoice cancelinvoice in cancelinvoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("CancelInvoice", ver, "3.1");
                string ErrorMsg = A0201.CreateXmlDoc(cancelinvoice, xdoc, ver); 
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg.AppendLine(ErrorMsg);
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += cancelinvoice.SellerId + "','";
                    sqlok += cancelinvoice.CancelInvoiceNumber + "','";
                    sqlok += cancelinvoice.InvoiceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += cancelinvoice.SellerId + "','";
                    sqlerror += cancelinvoice.CancelInvoiceNumber + "','";
                    sqlerror += cancelinvoice.InvoiceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg.AppendLine(e.Message); }
                }
            }
            return msg.ToString();
        }         
    }
    class A0501
    {
        static string ver = "A0501";
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<A0201.ClassToJson.CancelInvoice> cancelinvoices = new List<A0201.ClassToJson.CancelInvoice>();
            A0201.ClassToJson.CancelInvoice cancelinvoice = new A0201.ClassToJson.CancelInvoice();

            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {
                cancelinvoice = new A0201.ClassToJson.CancelInvoice();
                invtemp = dr["CancelInvoiceNumber"].ToString().Trim();
                cancelinvoice.CancelInvoiceNumber = dr["CancelInvoiceNumber"].ToString().Trim();
                cancelinvoice.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                cancelinvoice.BuyerId = dr["BuyerId"].ToString().Trim();
                cancelinvoice.SellerId = dr["SellerId"].ToString().Trim();
                cancelinvoice.CancelDate = MigInfo.datainfo.ToXmlDate(dr["CancelDate"].ToString());
                cancelinvoice.CancelTime = dr["CancelTime"].ToString().Trim();
                cancelinvoice.CancelReason = dr["CancelReason"].ToString().Trim();
                if (dr["ReturnTaxDocumentNumber"].ToString().Trim() != "") cancelinvoice.ReturnTaxDocumentNumber = dr["ReturnTaxDocumentNumber"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") cancelinvoice.Remark = dr["Remark"].ToString().Trim();
                cancelinvoices.Add(cancelinvoice);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(cancelinvoices, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + cancelinvoice.SellerId + "_" + cancelinvoice.CancelInvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        
        public static string JsonToXml(string json)
        {
            string msg = "";
            A0201.ClassToJson.CancelInvoice[] cancelinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<A0201.ClassToJson.CancelInvoice[]>(json);
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn); 
            foreach (A0201.ClassToJson.CancelInvoice cancelinvoice in cancelinvoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("CancelInvoice", ver, "3.1");
                string ErrorMsg = A0201.CreateXmlDoc(cancelinvoice, xdoc, ver);
               if (!string.IsNullOrEmpty(ErrorMsg))
               {
                   msg += ErrorMsg;
                   string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                   sqlok += cancelinvoice.SellerId + "','";
                   sqlok += cancelinvoice.CancelInvoiceNumber + "','";
                   sqlok += cancelinvoice.InvoiceDate + "','";
                   sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                   cmd.CommandText = sqlok;
                   if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                   cmd.ExecuteNonQuery();
               }
               else
               {
                   string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                   sqlerror += cancelinvoice.SellerId + "','";
                   sqlerror += cancelinvoice.CancelInvoiceNumber + "','";
                   sqlerror += cancelinvoice.InvoiceDate + "','";
                   sqlerror += ErrorMsg + "','";
                   sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                   cmd.CommandText = sqlerror;
                   if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                   try { cmd.ExecuteNonQuery(); }
                   catch (Exception e) { msg += e.Message; }
               }
            }
            return msg;
        }         
    }
    class C0501
    {
        static string ver = "C0501";
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<A0201.ClassToJson.CancelInvoice> cancelinvoices = new List<A0201.ClassToJson.CancelInvoice>();
            A0201.ClassToJson.CancelInvoice cancelinvoice = new A0201.ClassToJson.CancelInvoice();

            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {
                cancelinvoice = new A0201.ClassToJson.CancelInvoice();
                invtemp = dr["CancelInvoiceNumber"].ToString().Trim();
                cancelinvoice.CancelInvoiceNumber = dr["CancelInvoiceNumber"].ToString().Trim();
                cancelinvoice.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                cancelinvoice.BuyerId = dr["BuyerId"].ToString().Trim();
                cancelinvoice.SellerId = dr["SellerId"].ToString().Trim();
                cancelinvoice.CancelDate = MigInfo.datainfo.ToXmlDate(dr["CancelDate"].ToString());
                cancelinvoice.CancelTime = dr["CancelTime"].ToString().Trim();
                cancelinvoice.CancelReason = dr["CancelReason"].ToString().Trim();
                if (dr["ReturnTaxDocumentNumber"].ToString().Trim() != "") cancelinvoice.ReturnTaxDocumentNumber = dr["ReturnTaxDocumentNumber"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") cancelinvoice.Remark = dr["Remark"].ToString().Trim();
                cancelinvoices.Add(cancelinvoice);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(cancelinvoices, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + cancelinvoice.SellerId + "_" + cancelinvoice.CancelInvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
  
        public static void JsonToXml(string json)
        {
            A0201.ClassToJson.CancelInvoice[] cancelinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<A0201.ClassToJson.CancelInvoice[]>(json);
            foreach (A0201.ClassToJson.CancelInvoice cancelinvoice in cancelinvoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("CancelInvoice", ver, "3.1");
                A0201.CreateXmlDoc(cancelinvoice, xdoc,ver);
            }
        }
    }
    class A0202
    {
        static string ver = "A0202";
        public class ClassToJson
        {
            public partial class CancelInvoiceConfirm
            {

                private string cancelInvoiceNumberField;

                private string invoiceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string cancelDateField;

                private string cancelTimeField;

                private string remarkField;

                /// <remarks/>
                public string CancelInvoiceNumber
                {
                    get
                    {
                        return this.cancelInvoiceNumberField;
                    }
                    set
                    {
                        this.cancelInvoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceDate
                {
                    get
                    {
                        return this.invoiceDateField;
                    }
                    set
                    {
                        this.invoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string CancelDate
                {
                    get
                    {
                        return this.cancelDateField;
                    }
                    set
                    {
                        this.cancelDateField = value;
                    }
                }

                /// <remarks/>
                public string CancelTime
                {
                    get
                    {
                        return this.cancelTimeField;
                    }
                    set
                    {
                        this.cancelTimeField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("CancelInvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "",ckisdate="";
            switch (ColumnName)
            {
                case "CancelInvoiceNumber":
                    if (value == "") msg += ColumnName + "->作廢發票號碼不得空白,";
                    else
                    {
                        if (value.Length != 10) msg += ColumnName + "->作廢發票號碼長度錯誤,";
                        if (!MigInfo.datainfo.CkInvoiceNumber(value)) msg += ColumnName + "->退回(拒收)發票號碼格式錯誤,";
                    }
                    break;
                case "InvoiceDate":
                    if (value == "") msg += ColumnName + "->發票日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->發票" + ckisdate;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "CancelDate":
                    if (value == "") msg += ColumnName + "->作廢發票日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->作廢發票" + ckisdate;
                    }
                    break;
                case "CancelTime":
                    if (value == "") msg += ColumnName + "->作廢發票時間不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsTime(value);
                        if (ckisdate != "") msg += ColumnName + "->作廢發" + ckisdate;
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
            dt=XmlMigOperation.CheckMustFields(dt, "A0202");
            if(dt !=null && dt.Rows.Count>0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["CancelInvoiceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName,ckisdate="";
                        switch (tmp)
                        {
                            case "CancelInvoiceNumber":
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
                                    ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->發票" + ckisdate;
                                }
                                break;
                            case "BuyerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                                else
                                {
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                                }
                                break;
                            case "SellerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                                else
                                {
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->賣方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                                }
                                break;
                            case "CancelDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢發票日期不得空白,";
                                else
                                {
                                    ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->作廢發票" + ckisdate;
                                }
                                break;
                            case "CancelTime":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢發票時間不得空白,";
                                else
                                {
                                    ckisdate = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->作廢發票" + ckisdate;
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
                    if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
                }
            
            }
            return errormsg.ToString();
        }
        public static string CreateXmlDoc(A0202.ClassToJson.CancelInvoiceConfirm cancelinvoiceconfirm)
        {
            string msg = "";
            XmlDocument xdoc = new System.Xml.XmlDocument();
            XmlDeclaration xmldecl;
            xmldecl = xdoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement Invoice = xdoc.CreateElement("CancelInvoiceConfirm");

            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

            XmlElement CancelInvoiceNumber = xdoc.CreateElement("CancelInvoiceNumber");
            XmlElement InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement CancelDate = xdoc.CreateElement("CancelDate");
            XmlElement CancelTime = xdoc.CreateElement("CancelTime");
            XmlElement Remark = xdoc.CreateElement("Remark");
            Invoice.AppendChild(CancelInvoiceNumber);
            Invoice.AppendChild(InvoiceDate);
            Invoice.AppendChild(BuyerId);
            Invoice.AppendChild(SellerId);
            Invoice.AppendChild(CancelDate);
            Invoice.AppendChild(CancelTime);
            Invoice.AppendChild(Remark);
            try{
            CancelInvoiceNumber.InnerText = cancelinvoiceconfirm.CancelInvoiceNumber;
            InvoiceDate.InnerText = MigInfo.datainfo.ToXmlDate(cancelinvoiceconfirm.InvoiceDate);
            BuyerId.InnerText = cancelinvoiceconfirm.BuyerId;
            SellerId.InnerText = cancelinvoiceconfirm.SellerId;
            CancelDate.InnerText = MigInfo.datainfo.ToXmlDate(cancelinvoiceconfirm.CancelDate);
            CancelTime.InnerText = cancelinvoiceconfirm.CancelTime;
            if (cancelinvoiceconfirm.Remark != null) Remark.InnerText = cancelinvoiceconfirm.Remark;
            XmlMigOperation.Deces(Invoice);
            xdoc.Save(ver + "_" + cancelinvoiceconfirm.CancelInvoiceNumber +"_"+cancelinvoiceconfirm.BuyerId+ ".xml");
            //寫入檔案  
            string path = XmlMigOperation.GetFieldPath(ver) + ver + "_" + cancelinvoiceconfirm.BuyerId + "_" + cancelinvoiceconfirm.CancelInvoiceNumber + ".xml";
            xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(ver) + ver + "_" + cancelinvoiceconfirm.BuyerId + "_" + cancelinvoiceconfirm.CancelInvoiceNumber + ".xml";
            }
            return msg;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.CancelInvoiceConfirm> cancelinvoiceconfirms = new List<ClassToJson.CancelInvoiceConfirm>();
            ClassToJson.CancelInvoiceConfirm cancelinvoiceconfirm = new ClassToJson.CancelInvoiceConfirm();

            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {
                cancelinvoiceconfirm = new ClassToJson.CancelInvoiceConfirm();
                invtemp = dr["CancelInvoiceNumber"].ToString().Trim();
                cancelinvoiceconfirm.CancelInvoiceNumber = dr["CancelInvoiceNumber"].ToString().Trim();
                cancelinvoiceconfirm.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                cancelinvoiceconfirm.BuyerId = dr["BuyerId"].ToString().Trim();
                cancelinvoiceconfirm.SellerId = dr["SellerId"].ToString().Trim();
                cancelinvoiceconfirm.CancelDate = MigInfo.datainfo.ToXmlDate(dr["CancelDate"].ToString());
                cancelinvoiceconfirm.CancelTime = dr["CancelTime"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") cancelinvoiceconfirm.Remark = dr["Remark"].ToString().Trim();
                cancelinvoiceconfirms.Add(cancelinvoiceconfirm);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(cancelinvoiceconfirms, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + cancelinvoiceconfirm.SellerId + "_" + cancelinvoiceconfirm.CancelInvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static string JsonToXml(string json)
        {
            StringBuilder msg = new StringBuilder();
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);
            A0202.ClassToJson.CancelInvoiceConfirm[] cancelinvoiceconfirms = Newtonsoft.Json.JsonConvert.DeserializeObject<A0202.ClassToJson.CancelInvoiceConfirm[]>(json);
            foreach (A0202.ClassToJson.CancelInvoiceConfirm cancelinvoiceconfirm in cancelinvoiceconfirms)
            {
                string ErrorMsg = CreateXmlDoc(cancelinvoiceconfirm);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg.AppendLine(ErrorMsg);
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += cancelinvoiceconfirm.SellerId + "','";
                    sqlok += cancelinvoiceconfirm.CancelInvoiceNumber + "','";
                    sqlok += cancelinvoiceconfirm.InvoiceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += cancelinvoiceconfirm.SellerId + "','";
                    sqlerror += cancelinvoiceconfirm.CancelInvoiceNumber + "','";
                    sqlerror += cancelinvoiceconfirm.InvoiceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg.AppendLine(e.Message); }
                }
            }
            return msg.ToString();
        }         
    }
    class B0201
    {
        static string ver = "B0201";
        public class ClassToJson
        {
            public partial class CancelAllowance
            {

                private string cancelAllowanceNumberField;

                private string allowanceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string cancelDateField;

                private string cancelTimeField;

                private string cancelReasonField;

                private string remarkField;

                /// <remarks/>
                public string CancelAllowanceNumber
                {
                    get
                    {
                        return this.cancelAllowanceNumberField;
                    }
                    set
                    {
                        this.cancelAllowanceNumberField = value;
                    }
                }

                /// <remarks/>
                public string AllowanceDate
                {
                    get
                    {
                        return this.allowanceDateField;
                    }
                    set
                    {
                        this.allowanceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string CancelDate
                {
                    get
                    {
                        return this.cancelDateField;
                    }
                    set
                    {
                        this.cancelDateField = value;
                    }
                }

                public string CancelTime
                {
                    get
                    {
                        return this.cancelTimeField;
                    }
                    set
                    {
                        this.cancelTimeField = value;
                    }
                }

                /// <remarks/>
                public string CancelReason
                {
                    get
                    {
                        return this.cancelReasonField;
                    }
                    set
                    {
                        this.cancelReasonField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }
            }

        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("CancelAllowanceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 16;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("AllowanceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelReason", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            return dt;
        }
        public static ErpToXml.msgIfo CheckDbFields(System.Data.DataTable dt)
        {
            List<string> errormsg = new List<string>();
            int errorcount = 0, totalcount = 0;
            bool isnew = true;
            int SequenceNumber = 0;
            string InvoiceNumber = "";
            foreach (DataRow dr in dt.Rows)
            {
                string msg = "";
                if (InvoiceNumber != dr["CancelAllowanceNumber"].ToString().Trim())
                {
                    isnew = true;
                    totalcount++;
                    SequenceNumber = 1;
                    InvoiceNumber = dr["CancelAllowanceNumber"].ToString().Trim();
                }
                else
                {
                    SequenceNumber++;
                }
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName,ckisdate="";
                    switch (tmp)
                    {
                        case "CancelAllowanceNumber":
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
                                ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->折讓證明單" + ckisdate;
                            }
                            break;
                        case "BuyerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買方統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                            }
                            break;
                        case "SellerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->賣方統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                            }
                            break;
                        case "CancelDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單作廢日期不得空白,";
                            else
                            {
                                ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->折讓證明單作廢" + ckisdate;
                            }
                            break;
                        case "CancelTime":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單作廢時間不得空白,";
                            else
                            {
                                ckisdate = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                if (ckisdate != "") msg += tmp + "->折讓證明單作廢" + ckisdate;
                            }
                            break;
                        case "CancelReason":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單作廢原因不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->折讓證明單作廢原因長度錯誤,";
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
                if (msg != "")
                {
                    if (isnew)
                    {
                        isnew = false;
                        errorcount++;
                    }
                    errormsg.Add(DateTime.Now.ToString() + "  " + InvoiceNumber + "[" + SequenceNumber + "] : " + msg);
                }
            }
            ErpToXml.msgIfo reinfo = new ErpToXml.msgIfo();
            reinfo.allCount = totalcount;
            reinfo.errorCount = errorcount;
            reinfo.msg = errormsg;
            return reinfo;
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "",ckisdate="";
            switch (ColumnName)
            {
                case "CancelAllowanceNumber":
                    if (value == "") msg += ColumnName + "->折讓證明單號碼不得空白,";
                    else
                    {
                        if (value.Length > 16) msg += ColumnName + "->折讓證明單號碼長度錯誤,";
                    }
                    break;
                case "AllowanceDate":
                    if (value == "") msg += ColumnName + "->折讓證明單日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單" + ckisdate;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "CancelDate":
                    if (value == "") msg += ColumnName + "->折讓證明單作廢日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單作廢" + ckisdate;
                    }
                    break;
                case "CancelTime":
                    if (value == "") msg += ColumnName + "->折讓證明單作廢時間不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsTime(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單作廢" + ckisdate;
                    }
                    break;
                case "CancelReason":
                    if (value == "") msg += ColumnName + "->折讓證明單作廢原因不得空白,";
                    else
                    {
                        if (value.Length > 20) msg += ColumnName + "->折讓證明單作廢原因長度錯誤,";
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CreateXmlDoc(ClassToJson.CancelAllowance cancelallowance, XmlDocument xdoc,string migstring)
        {
            string msg = "";
            XmlElement CancelAllowanceNumber = xdoc.CreateElement("CancelAllowanceNumber");
            XmlElement AllowanceDate = xdoc.CreateElement("AllowanceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement CancelDate = xdoc.CreateElement("CancelDate");
            XmlElement CancelTime = xdoc.CreateElement("CancelTime");
            XmlElement CancelReason = xdoc.CreateElement("CancelReason");
            XmlElement Remark = xdoc.CreateElement("Remark");
            xdoc.DocumentElement.AppendChild(CancelAllowanceNumber);
            xdoc.DocumentElement.AppendChild(AllowanceDate);
            xdoc.DocumentElement.AppendChild(BuyerId);
            xdoc.DocumentElement.AppendChild(SellerId);
            xdoc.DocumentElement.AppendChild(CancelDate);
            xdoc.DocumentElement.AppendChild(CancelTime);
            xdoc.DocumentElement.AppendChild(CancelReason);
            xdoc.DocumentElement.AppendChild(Remark);
            try
            {
                CancelAllowanceNumber.InnerText = cancelallowance.CancelAllowanceNumber;
                AllowanceDate.InnerText = cancelallowance.AllowanceDate;
                BuyerId.InnerText = cancelallowance.BuyerId;
                SellerId.InnerText = cancelallowance.SellerId;
                CancelDate.InnerText = cancelallowance.CancelDate;
                CancelTime.InnerText = cancelallowance.CancelTime;
                CancelReason.InnerText = cancelallowance.CancelReason;
                if (cancelallowance.Remark != null) Remark.InnerText = cancelallowance.Remark;
                XmlMigOperation.Deces(xdoc.DocumentElement);
                //寫入檔案  
                string path = XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + cancelallowance.BuyerId + "_" + cancelallowance.CancelAllowanceNumber + ".xml";
                xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + cancelallowance.BuyerId + "_" + cancelallowance.CancelAllowanceNumber + ".xml";
            }
            return msg;
        }       
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.CancelAllowance> cancelallowances = new List<ClassToJson.CancelAllowance>();
            ClassToJson.CancelAllowance cancelallowance = new ClassToJson.CancelAllowance();

            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {
                cancelallowance = new ClassToJson.CancelAllowance();
                invtemp = dr["CancelAllowanceNumber"].ToString().Trim();
                cancelallowance.CancelAllowanceNumber = dr["CancelAllowanceNumber"].ToString().Trim();
                cancelallowance.AllowanceDate = MigInfo.datainfo.ToXmlDate(dr["AllowanceDate"].ToString());
                cancelallowance.BuyerId = dr["BuyerId"].ToString().Trim();
                cancelallowance.SellerId = dr["SellerId"].ToString().Trim();
                cancelallowance.CancelDate = MigInfo.datainfo.ToXmlDate(dr["CancelDate"].ToString());
                cancelallowance.CancelTime = dr["CancelTime"].ToString().Trim();
                cancelallowance.CancelReason = dr["CancelReason"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") cancelallowance.Remark = dr["Remark"].ToString().Trim();
                cancelallowances.Add(cancelallowance);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(cancelallowances, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + cancelallowance.SellerId + "_" + cancelallowance.CancelAllowanceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static void JsonToXml(string json)
        {
            B0201.ClassToJson.CancelAllowance[]  cancelinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<B0201.ClassToJson.CancelAllowance[]>(json);           
            foreach (ClassToJson.CancelAllowance cancelinvoice in cancelinvoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("CancelAllowance", ver, "3.1");
                CreateXmlDoc(cancelinvoice, xdoc, ver);
            }
     
        }
    }
    class B0501
    {
        static string ver = "B0501";
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<B0201.ClassToJson.CancelAllowance> cancelallowances = new List<B0201.ClassToJson.CancelAllowance>();
            B0201.ClassToJson.CancelAllowance cancelallowance = new B0201.ClassToJson.CancelAllowance();

            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {
                cancelallowance = new B0201.ClassToJson.CancelAllowance();
                invtemp = dr["CancelAllowanceNumber"].ToString().Trim();
                cancelallowance.CancelAllowanceNumber = dr["CancelAllowanceNumber"].ToString().Trim();
                cancelallowance.AllowanceDate = MigInfo.datainfo.ToXmlDate(dr["AllowanceDate"].ToString());
                cancelallowance.BuyerId = dr["BuyerId"].ToString().Trim();
                cancelallowance.SellerId = dr["SellerId"].ToString().Trim();
                cancelallowance.CancelDate = MigInfo.datainfo.ToXmlDate(dr["CancelDate"].ToString());
                cancelallowance.CancelTime = dr["CancelTime"].ToString().Trim();
                cancelallowance.CancelReason = dr["CancelReason"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") cancelallowance.Remark = dr["Remark"].ToString().Trim();
                cancelallowances.Add(cancelallowance);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(cancelallowances, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + cancelallowance.SellerId + "_" + cancelallowance.CancelAllowanceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }      
        public static string JsonToXml(string json)
        {
            StringBuilder msg = new StringBuilder();
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);

            B0201.ClassToJson.CancelAllowance[] cancelinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<B0201.ClassToJson.CancelAllowance[]>(json);
            foreach (B0201.ClassToJson.CancelAllowance cancelinvoice in cancelinvoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("CancelAllowance", ver, "3.1");
                string ErrorMsg = B0201.CreateXmlDoc(cancelinvoice, xdoc, ver);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg.AppendLine(ErrorMsg);
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += cancelinvoice.SellerId + "','";
                    sqlok += cancelinvoice.CancelAllowanceNumber + "','";
                    sqlok += cancelinvoice.CancelDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += cancelinvoice.SellerId + "','";
                    sqlerror += cancelinvoice.CancelAllowanceNumber + "','";
                    sqlerror += cancelinvoice.CancelDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg.AppendLine(e.Message); }
                }
            }
            return msg.ToString();
        }          
    }
    class D0501
    {
        static string ver = "D0501";
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<B0201.ClassToJson.CancelAllowance> cancelallowances = new List<B0201.ClassToJson.CancelAllowance>();
            B0201.ClassToJson.CancelAllowance cancelallowance = new B0201.ClassToJson.CancelAllowance();

            string invtemp = "";
            foreach (DataRow dr in dt.Rows)
            {
                cancelallowance = new B0201.ClassToJson.CancelAllowance();
                invtemp = dr["CancelAllowanceNumber"].ToString().Trim();
                cancelallowance.CancelAllowanceNumber = dr["CancelAllowanceNumber"].ToString().Trim();
                cancelallowance.AllowanceDate = MigInfo.datainfo.ToXmlDate(dr["AllowanceDate"].ToString());
                cancelallowance.BuyerId = dr["BuyerId"].ToString().Trim();
                cancelallowance.SellerId = dr["SellerId"].ToString().Trim();
                cancelallowance.CancelDate = MigInfo.datainfo.ToXmlDate(dr["CancelDate"].ToString());
                cancelallowance.CancelTime = dr["CancelTime"].ToString().Trim();
                cancelallowance.CancelReason = dr["CancelReason"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") cancelallowance.Remark = dr["Remark"].ToString().Trim();
                cancelallowances.Add(cancelallowance);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(cancelallowances, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + cancelallowance.SellerId + "_" + cancelallowance.CancelAllowanceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }        
        public static void JsonToXml(string json)
        {
            B0201.ClassToJson.CancelAllowance[] cancelinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<B0201.ClassToJson.CancelAllowance[]>(json);
            foreach (B0201.ClassToJson.CancelAllowance cancelinvoice in cancelinvoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("CancelAllowance", ver, "3.1");
                B0201.CreateXmlDoc(cancelinvoice, xdoc, ver);
            }
        }
    }
    class B0202
    {
        static string ver = "B0202";
        public class ClassToJson
        {
            public partial class CancelAllowanceConfirm
            {

                private string cancelAllowanceNumberField;

                private string allowanceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string cancelDateField;

                private string cancelTimeField;

                private string remarkField;

                /// <remarks/>
                public string CancelAllowanceNumber
                {
                    get
                    {
                        return this.cancelAllowanceNumberField;
                    }
                    set
                    {
                        this.cancelAllowanceNumberField = value;
                    }
                }

                /// <remarks/>
                public string AllowanceDate
                {
                    get
                    {
                        return this.allowanceDateField;
                    }
                    set
                    {
                        this.allowanceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string CancelDate
                {
                    get
                    {
                        return this.cancelDateField;
                    }
                    set
                    {
                        this.cancelDateField = value;
                    }
                }

                public string CancelTime
                {
                    get
                    {
                        return this.cancelTimeField;
                    }
                    set
                    {
                        this.cancelTimeField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("CancelAllowanceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 16;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("AllowanceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("CancelTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
            foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["CancelAllowanceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName,ckisdate="";
                        switch (tmp)
                        {
                            case "CancelAllowanceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢折讓證明單號碼不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length > 16) msg += tmp + "->作廢折讓證明單號碼長度錯誤,";
                                }
                                break;
                            case "AllowanceDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->折讓證明單日期不得空白,";
                                else
                                {
                                    ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString());
                                    if (ckisdate != "") msg += tmp + "->折讓證明單" + ckisdate;
                                }
                                break;
                            case "BuyerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                                else
                                {
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                                }
                                break;
                            case "SellerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                                else
                                {
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->賣方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                                }
                                break;
                            case "CancelDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢折讓證明單日期不得空白,";
                                else
                                {
                                    ckisdate = MigInfo.datainfo.CkIsDate(dr[tmp].ToString());
                                    if (ckisdate != "") msg += tmp + "->作廢折讓證明單" + ckisdate;
                                }
                                break;
                            case "CancelTime":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢折讓證明單時間不得空白,";
                                else
                                {
                                    ckisdate = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                    if (ckisdate != "") msg += tmp + "->作廢折讓證明單" + ckisdate;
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
                    if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
            }
            return errormsg.ToString();
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "",ckisdate="";
            switch (ColumnName)
            {
                case "CancelAllowanceNumber":
                    if (value == "") msg += ColumnName + "->折讓證明單號碼不得空白,";
                    else
                    {
                        if (value.Length > 16) msg += ColumnName + "->折讓證明單號碼長度錯誤,";
                    }
                    break;
                case "AllowanceDate":
                    if (value == "") msg += ColumnName + "->折讓證明單日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單" + ckisdate;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "CancelDate":
                    if (value == "") msg += ColumnName + "->折讓證明單作廢日期不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsDate(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單作廢" + ckisdate;
                    }
                    break;
                case "CancelTime":
                    if (value == "") msg += ColumnName + "->折讓證明單作廢時間不得空白,";
                    else
                    {
                        ckisdate = MigInfo.datainfo.CkIsTime(value);
                        if (ckisdate != "") msg += ColumnName + "->折讓證明單作廢" + ckisdate;
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static void CreateXmlDoc(ClassToJson.CancelAllowanceConfirm cancelallowanceconfirm)
        {
            XmlDocument xdoc = new System.Xml.XmlDocument();
            XmlDeclaration xmldecl;
            xmldecl = xdoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement Invoice = xdoc.CreateElement("CancelAllowanceConfirm");

            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

            XmlElement CancelAllowanceNumber = xdoc.CreateElement("CancelAllowanceNumber");
            XmlElement AllowanceDate = xdoc.CreateElement("AllowanceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement CancelDate = xdoc.CreateElement("CancelDate");
            XmlElement CancelTime = xdoc.CreateElement("CancelTime");
            XmlElement Remark = xdoc.CreateElement("Remark");
            Invoice.AppendChild(CancelAllowanceNumber);
            Invoice.AppendChild(AllowanceDate);
            Invoice.AppendChild(BuyerId);
            Invoice.AppendChild(SellerId);
            Invoice.AppendChild(CancelDate);
            Invoice.AppendChild(CancelTime);
            Invoice.AppendChild(Remark);

            CancelAllowanceNumber.InnerText = cancelallowanceconfirm.CancelAllowanceNumber;
            AllowanceDate.InnerText = MigInfo.datainfo.ToXmlDate(cancelallowanceconfirm.AllowanceDate);
            BuyerId.InnerText = cancelallowanceconfirm.BuyerId;
            SellerId.InnerText = cancelallowanceconfirm.SellerId;
            CancelDate.InnerText = MigInfo.datainfo.ToXmlDate(cancelallowanceconfirm.CancelDate);
            CancelTime.InnerText = cancelallowanceconfirm.CancelTime;
            if (cancelallowanceconfirm.Remark != null) Remark.InnerText = cancelallowanceconfirm.Remark;                              
            XmlMigOperation.Deces(Invoice);
            xdoc.Save(ver + "_" + cancelallowanceconfirm.CancelAllowanceNumber + "_"+cancelallowanceconfirm.SellerId+".xml");
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.CancelAllowanceConfirm> cancelallowanceconfirms = new List<ClassToJson.CancelAllowanceConfirm>();
            ClassToJson.CancelAllowanceConfirm cancelallowanceconfirm = new ClassToJson.CancelAllowanceConfirm();

            foreach (DataRow dr in dt.Rows)
            {
                cancelallowanceconfirm = new ClassToJson.CancelAllowanceConfirm();
                cancelallowanceconfirm.CancelAllowanceNumber = dr["CancelAllowanceNumber"].ToString().Trim();
                cancelallowanceconfirm.AllowanceDate = MigInfo.datainfo.ToXmlDate(dr["AllowanceDate"].ToString());
                cancelallowanceconfirm.BuyerId = dr["BuyerId"].ToString().Trim();
                cancelallowanceconfirm.SellerId = dr["SellerId"].ToString().Trim();
                cancelallowanceconfirm.CancelDate = MigInfo.datainfo.ToXmlDate(dr["CancelDate"].ToString());
                cancelallowanceconfirm.CancelTime = dr["CancelTime"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") cancelallowanceconfirm.Remark = dr["Remark"].ToString().Trim();
                cancelallowanceconfirms.Add(cancelallowanceconfirm);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(cancelallowanceconfirms, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + cancelallowanceconfirm.SellerId + "_" + cancelallowanceconfirm.CancelAllowanceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static void JsonToXml(string json)
        {
            ClassToJson.CancelAllowanceConfirm[] cancelallowanceconfirms = Newtonsoft.Json.JsonConvert.DeserializeObject<ClassToJson.CancelAllowanceConfirm[]>(json);
            foreach (ClassToJson.CancelAllowanceConfirm cancelallowanceconfirm in cancelallowanceconfirms)
            {
                CreateXmlDoc(cancelallowanceconfirm);
            }
        }            
    }
    class A0301
    {
        static string ver = "A0301";
        public class ClassToJson
        {
            public partial class RejectInvoice
            {

                private string rejectInvoiceNumberField;

                private string invoiceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string rejectDateField;

                private string rejectTimeField;

                private string rejectReasonField;

                private string remarkField;

                /// <remarks/>
                public string RejectInvoiceNumber
                {
                    get
                    {
                        return this.rejectInvoiceNumberField;
                    }
                    set
                    {
                        this.rejectInvoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceDate
                {
                    get
                    {
                        return this.invoiceDateField;
                    }
                    set
                    {
                        this.invoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string RejectDate
                {
                    get
                    {
                        return this.rejectDateField;
                    }
                    set
                    {
                        this.rejectDateField = value;
                    }
                }

                public string RejectTime
                {
                    get
                    {
                        return this.rejectTimeField;
                    }
                    set
                    {
                        this.rejectTimeField = value;
                    }
                }

                /// <remarks/>
                public string RejectReason
                {
                    get
                    {
                        return this.rejectReasonField;
                    }
                    set
                    {
                        this.rejectReasonField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("RejectInvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("RejectDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("RejectTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("RejectReason", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
                foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["RejectInvoiceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName, errorstring="";
                        switch (tmp)
                        {
                            case "RejectInvoiceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->退回(拒收)發票號碼不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->退回(拒收)發票號碼長度錯誤,";
                                    if (!MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString())) msg += tmp + "->退回(拒收)發票號碼格式錯誤,";
                                }
                                break;
                            case "InvoiceDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                                else
                                {
                                    errorstring = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (errorstring != "") msg += tmp + "->退回(拒收)" + errorstring;
                                }
                                break;
                            case "BuyerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                                else
                                {
                                    if(!(dr[tmp].ToString().Trim().Length==8 || dr[tmp].ToString().Trim().Length==10) ) msg += tmp + "->買方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                                }
                                break;
                            case "SellerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                                else
                                {
                                    if(!(dr[tmp].ToString().Trim().Length==8 || dr[tmp].ToString().Trim().Length==10) ) msg += tmp + "->賣方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                                }
                                break;
                            case "RejectDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->退回(拒收)日期不得空白,";
                                else
                                {
                                    errorstring = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (errorstring != "") msg += tmp + "->退回(拒收)" + errorstring;
                                }
                                break;
                            case "RejectTime":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->退回(拒收)時間不得空白,";
                                else
                                {
                                    errorstring = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                    if (errorstring != "") msg += tmp + "->退回(拒收)" + errorstring;
                                }
                                break;
                            case "RejectReason":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->退回(拒收)原因不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length > 20) msg += tmp + "->退回(拒收)原因長度錯誤,";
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
                    if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
            }
            return errormsg.ToString();
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "", errorstring="";
            switch (ColumnName)
            {
                case "RejectInvoiceNumber":
                    if (value == "") msg += ColumnName + "->退回(拒收)發票號碼不得空白,";
                    else
                    {
                        if (value.Length != 10) msg += ColumnName + "->退回(拒收)發票號碼長度錯誤,";
                        if (!MigInfo.datainfo.CkInvoiceNumber(value)) msg += ColumnName + "->退回(拒收)發票號碼格式錯誤,";
                    }
                    break;
                case "InvoiceDate":
                    if (value == "") msg += ColumnName + "->發票日期不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsDate(value);
                        if (errorstring != "") msg += ColumnName + "->發票" + errorstring;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "RejectDate":
                    if (value == "") msg += ColumnName + "->退回(拒收)日期不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsDate(value);
                        if (errorstring != "") msg += ColumnName + "->退回(拒收)" + errorstring;
                    }
                    break;
                case "RejectTime":
                    if (value == "") msg += ColumnName + "->退回(拒收)時間不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsTime(value);
                        if (errorstring != "") msg += ColumnName + "->退回(拒收)" + errorstring;
                    }
                    break;
                case "RejectReason":
                    if (value == "") msg += ColumnName + "->退回(拒收)原因不得空白,";
                    else
                    {
                        if (value.Length > 20) msg += ColumnName + "->退回(拒收)原因長度錯誤,";
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CreateXmlDoc(A0301.ClassToJson.RejectInvoice rejectinvoice, XmlDocument xdoc,string migstring)
        {
            string msg = "";
            XmlElement RejectInvoiceNumber = xdoc.CreateElement("RejectInvoiceNumber");
            XmlElement InvoiceDate = xdoc.CreateElement("InvoiceDate");
            XmlElement BuyerId = xdoc.CreateElement("BuyerId");
            XmlElement SellerId = xdoc.CreateElement("SellerId");
            XmlElement RejectDate = xdoc.CreateElement("RejectDate");
            XmlElement RejectTime = xdoc.CreateElement("RejectTime");
            XmlElement RejectReason = xdoc.CreateElement("RejectReason");
            XmlElement Remark = xdoc.CreateElement("Remark");
            xdoc.DocumentElement.AppendChild(RejectInvoiceNumber);
            xdoc.DocumentElement.AppendChild(InvoiceDate);
            xdoc.DocumentElement.AppendChild(BuyerId);
            xdoc.DocumentElement.AppendChild(SellerId);
            xdoc.DocumentElement.AppendChild(RejectDate);
            xdoc.DocumentElement.AppendChild(RejectTime);
            xdoc.DocumentElement.AppendChild(RejectReason);
            xdoc.DocumentElement.AppendChild(Remark);
            try { 
            RejectInvoiceNumber.InnerText = rejectinvoice.RejectInvoiceNumber;
            InvoiceDate.InnerText = rejectinvoice.InvoiceDate;
            BuyerId.InnerText = rejectinvoice.BuyerId;
            SellerId.InnerText = rejectinvoice.SellerId;
            RejectDate.InnerText = rejectinvoice.RejectDate;
            RejectTime.InnerText = rejectinvoice.RejectTime;
            RejectReason.InnerText = rejectinvoice.RejectReason;
            if (rejectinvoice.Remark != null) Remark.InnerText = rejectinvoice.Remark;
            XmlMigOperation.Deces(xdoc.DocumentElement);
            //寫入檔案  
            string path = XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + rejectinvoice.BuyerId + "_" + rejectinvoice.RejectInvoiceNumber + ".xml";
            xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(migstring) + migstring + "_" + rejectinvoice.BuyerId + "_" + rejectinvoice.RejectInvoiceNumber + ".xml";
            }
            return msg;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.RejectInvoice> rejectinvoices = new List<ClassToJson.RejectInvoice>();
            ClassToJson.RejectInvoice rejectinvoice = new ClassToJson.RejectInvoice();

            foreach (DataRow dr in dt.Rows)
            {
                rejectinvoice = new ClassToJson.RejectInvoice();
                rejectinvoice.RejectInvoiceNumber = dr["RejectInvoiceNumber"].ToString().Trim();
                rejectinvoice.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                rejectinvoice.BuyerId = dr["BuyerId"].ToString().Trim();
                rejectinvoice.SellerId = dr["SellerId"].ToString().Trim();
                rejectinvoice.RejectDate = MigInfo.datainfo.ToXmlDate(dr["RejectDate"].ToString());
                rejectinvoice.RejectTime = dr["RejectTime"].ToString().Trim();
                rejectinvoice.RejectReason = dr["RejectReason"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") rejectinvoice.Remark = dr["Remark"].ToString().Trim();
                rejectinvoices.Add(rejectinvoice);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(rejectinvoices, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + rejectinvoice.SellerId + "_" + rejectinvoice.RejectInvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static string JsonToXml(string json)
        {
            StringBuilder msg = new StringBuilder();
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);
            A0301.ClassToJson.RejectInvoice[] rejectinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<A0301.ClassToJson.RejectInvoice[]>(json);
            foreach (A0301.ClassToJson.RejectInvoice rejectinvoice in rejectinvoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("RejectInvoice", ver, "3.1");
                string ErrorMsg = A0301.CreateXmlDoc(rejectinvoice, xdoc, ver);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg.AppendLine(ErrorMsg);
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += rejectinvoice.SellerId+ "','";
                    sqlok += rejectinvoice.RejectInvoiceNumber + "','";
                    sqlok += rejectinvoice.InvoiceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += rejectinvoice.SellerId + "','";
                    sqlerror += rejectinvoice.RejectInvoiceNumber + "','";
                    sqlerror += rejectinvoice.InvoiceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg.AppendLine(e.Message); }
                }
            }
            return msg.ToString();
        }               
    }
    class A0601
    {
        static string ver = "A0601";
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<A0301.ClassToJson.RejectInvoice> rejectinvoices = new List<A0301.ClassToJson.RejectInvoice>();
            A0301.ClassToJson.RejectInvoice rejectinvoice = new A0301.ClassToJson.RejectInvoice();

            foreach (DataRow dr in dt.Rows)
            {
                rejectinvoice = new A0301.ClassToJson.RejectInvoice();
                rejectinvoice.RejectInvoiceNumber = dr["RejectInvoiceNumber"].ToString().Trim();
                rejectinvoice.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                rejectinvoice.BuyerId = dr["BuyerId"].ToString().Trim();
                rejectinvoice.SellerId = dr["SellerId"].ToString().Trim();
                rejectinvoice.RejectDate = MigInfo.datainfo.ToXmlDate(dr["RejectDate"].ToString());
                rejectinvoice.RejectTime = dr["RejectTime"].ToString().Trim();
                rejectinvoice.RejectReason = dr["RejectReason"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") rejectinvoice.Remark = dr["Remark"].ToString().Trim();
                rejectinvoices.Add(rejectinvoice);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(rejectinvoices, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + rejectinvoice.SellerId + "_" + rejectinvoice.RejectInvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static void JsonToXml(string json)
        {
            A0301.ClassToJson.RejectInvoice[] rejectinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<A0301.ClassToJson.RejectInvoice[]>(json);
            foreach (A0301.ClassToJson.RejectInvoice rejectinvoice in rejectinvoices)
            {
                MigDoSomething mighead = new MigDoSomething();
                XmlDocument xdoc = mighead.GetHeadMig("RejectInvoice", ver, "3.1");
                A0301.CreateXmlDoc(rejectinvoice, xdoc,ver);
            }
        }               
    }
    class A0302
    {
        static string ver = "A0302";
        public class ClassToJson
        {
            public partial class RejectInvoiceConfirm
            {

                private string rejectInvoiceNumberField;

                private string invoiceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string rejectDateField;

                private string rejectTimeField;

                private string remarkField;

                /// <remarks/>
                public string RejectInvoiceNumber
                {
                    get
                    {
                        return this.rejectInvoiceNumberField;
                    }
                    set
                    {
                        this.rejectInvoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceDate
                {
                    get
                    {
                        return this.invoiceDateField;
                    }
                    set
                    {
                        this.invoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string RejectDate
                {
                    get
                    {
                        return this.rejectDateField;
                    }
                    set
                    {
                        this.rejectDateField = value;
                    }
                }

                /// <remarks/>
                public string RejectTime
                {
                    get
                    {
                        return this.rejectTimeField;
                    }
                    set
                    {
                        this.rejectTimeField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("RejectInvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("RejectDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("RejectTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "",errorstring="";
            switch (ColumnName)
            {
                case "RejectInvoiceNumber":
                    if (value == "") msg += ColumnName + "->作廢發票號碼不得空白,";
                    else
                    {
                        if (value.Length != 10) msg += ColumnName + "->作廢發票號碼長度錯誤,";
                        if (!MigInfo.datainfo.CkInvoiceNumber(value)) msg += ColumnName + "->退回(拒收)發票號碼格式錯誤,";
                    }
                    break;
                case "InvoiceDate":
                    if (value == "") msg += ColumnName + "->發票日期不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsDate(value);
                        if (errorstring != "") msg += ColumnName + "->發票" + errorstring;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "RejectDate":
                    if (value == "") msg += ColumnName + "->作廢發票日期不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsDate(value);
                        if (errorstring != "") msg += ColumnName + "->作廢發票" + errorstring;
                    }
                    break;
                case "RejectTime":
                    if (value == "") msg += ColumnName + "->作廢發票時間不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsDate(value);
                        if (errorstring != "") msg += ColumnName + "->作廢發票" + errorstring;
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
            foreach (DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", msg = "";
                    InvoiceNumber = dr["RejectInvoiceNumber"].ToString().Trim();
                    for (int item = 0; item < dt.Columns.Count; item++)
                    {
                        string tmp = dt.Columns[item].ColumnName, errorstring = "";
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
                                    errorstring = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (errorstring != "") msg += tmp + "->發票" + errorstring;
                                }
                                break;
                            case "BuyerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                                else
                                {
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length ==10)) msg += tmp + "->買方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                                }
                                break;
                            case "SellerId":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                                else
                                {
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length ==10)) msg += tmp + "->賣方統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                                }
                                break;
                            case "RejectDate":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢發票日期不得空白,";
                                else
                                {
                                    errorstring = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                    if (errorstring != "") msg += tmp + "->作廢發票"+errorstring;
                                }
                                break;
                            case "RejectTime":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->作廢發票時間不得空白,";
                                else
                                {
                                    errorstring = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                    if (errorstring != "") msg += tmp + "->作廢發票"+errorstring;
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
                    if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
            }
            return errormsg.ToString();
        }
        public static string CreateXmlDoc(ClassToJson.RejectInvoiceConfirm rejectinvoiceconfirm)
        {
            string msg = "";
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
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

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
            try {
            RejectInvoiceNumber.InnerText = rejectinvoiceconfirm.RejectInvoiceNumber;
            InvoiceDate.InnerText = MigInfo.datainfo.ToXmlDate(rejectinvoiceconfirm.InvoiceDate);
            BuyerId.InnerText = rejectinvoiceconfirm.BuyerId;
            SellerId.InnerText = rejectinvoiceconfirm.SellerId;
            RejectDate.InnerText = MigInfo.datainfo.ToXmlDate(rejectinvoiceconfirm.RejectDate);
            RejectTime.InnerText = rejectinvoiceconfirm.RejectTime;
            if (rejectinvoiceconfirm.Remark != null) Remark.InnerText = rejectinvoiceconfirm.Remark;
                                
            XmlMigOperation.Deces(Invoice);
            //寫入檔案  
            string path = XmlMigOperation.GetFieldPath(ver) + ver + "_" + rejectinvoiceconfirm.SellerId + "_" + rejectinvoiceconfirm.RejectInvoiceNumber + ".xml";
            xdoc.Save(path);
            }
            catch
            {
                msg = DateTime.Now.ToString() + "  轉檔失敗" + XmlMigOperation.GetFieldPath(ver) + ver + "_" + rejectinvoiceconfirm.BuyerId + "_" + rejectinvoiceconfirm.RejectInvoiceNumber + ".xml";
            }
            return msg;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.RejectInvoiceConfirm> rejectinvoiceconfirms = new List<ClassToJson.RejectInvoiceConfirm>();
            ClassToJson.RejectInvoiceConfirm rejectinvoiceconfirm = new ClassToJson.RejectInvoiceConfirm();

            foreach (DataRow dr in dt.Rows)
            {
                rejectinvoiceconfirm = new ClassToJson.RejectInvoiceConfirm();
                rejectinvoiceconfirm.RejectInvoiceNumber = dr["RejectInvoiceNumber"].ToString().Trim();
                rejectinvoiceconfirm.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                rejectinvoiceconfirm.BuyerId = dr["BuyerId"].ToString().Trim();
                rejectinvoiceconfirm.SellerId = dr["SellerId"].ToString().Trim();
                rejectinvoiceconfirm.RejectDate = MigInfo.datainfo.ToXmlDate(dr["RejectDate"].ToString());
                rejectinvoiceconfirm.RejectTime = dr["RejectTime"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") rejectinvoiceconfirm.Remark = dr["Remark"].ToString().Trim();
                rejectinvoiceconfirms.Add(rejectinvoiceconfirm);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(rejectinvoiceconfirms, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + rejectinvoiceconfirm.SellerId + "_" + rejectinvoiceconfirm.RejectInvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static string JsonToXml(string json)
        {
            StringBuilder msg = new StringBuilder();
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(ErpToXml.datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("", cn);

            A0302.ClassToJson.RejectInvoiceConfirm[] rejectinvoiceconfirms = Newtonsoft.Json.JsonConvert.DeserializeObject<A0302.ClassToJson.RejectInvoiceConfirm[]>(json);
            foreach (A0302.ClassToJson.RejectInvoiceConfirm rejectinvoiceconfirm in rejectinvoiceconfirms)
            {
                string ErrorMsg = CreateXmlDoc(rejectinvoiceconfirm);
                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    msg.AppendLine(ErrorMsg);
                    string sqlok = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,UploadDate,InvoiceState) VALUES('";
                    sqlok += rejectinvoiceconfirm.SellerId + "','";
                    sqlok += rejectinvoiceconfirm.RejectInvoiceNumber + "','";
                    sqlok += rejectinvoiceconfirm.InvoiceDate + "','";
                    sqlok += DateTime.Now.ToString("yyyyMMdd") + "','Y')";
                    cmd.CommandText = sqlok;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sqlerror = "INSERT INTO User_EVERDAY_UPLOAD (Ban,InvoiceNumber,InvoiceDate,ErrorMsg,UploadDate,InvoiceState) VALUES('";
                    sqlerror += rejectinvoiceconfirm.SellerId + "','";
                    sqlerror += rejectinvoiceconfirm.RejectInvoiceNumber + "','";
                    sqlerror += rejectinvoiceconfirm.InvoiceDate + "','";
                    sqlerror += ErrorMsg + "','";
                    sqlerror += DateTime.Now.ToString("yyyyMMdd") + "','N')";
                    cmd.CommandText = sqlerror;
                    if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (Exception e) { msg.AppendLine(e.Message); }
                }
            }
            return msg.ToString();
        }                 
    }
    class C0701
    {
        static string ver = "C0701";
        public class ClassToJson
        {
            public partial class VoidInvoice
            {

                private string voidInvoiceNumberField;

                private string invoiceDateField;

                private string buyerIdField;

                private string sellerIdField;

                private string voidDateField;

                private string voidTimeField;

                private string voidReasonField;

                private string remarkField;

                /// <remarks/>
                public string VoidInvoiceNumber
                {
                    get
                    {
                        return this.voidInvoiceNumberField;
                    }
                    set
                    {
                        this.voidInvoiceNumberField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceDate
                {
                    get
                    {
                        return this.invoiceDateField;
                    }
                    set
                    {
                        this.invoiceDateField = value;
                    }
                }

                /// <remarks/>
                public string BuyerId
                {
                    get
                    {
                        return this.buyerIdField;
                    }
                    set
                    {
                        this.buyerIdField = value;
                    }
                }

                /// <remarks/>
                public string SellerId
                {
                    get
                    {
                        return this.sellerIdField;
                    }
                    set
                    {
                        this.sellerIdField = value;
                    }
                }

                /// <remarks/>
                public string VoidDate
                {
                    get
                    {
                        return this.voidDateField;
                    }
                    set
                    {
                        this.voidDateField = value;
                    }
                }

                /// <remarks/>
                public string VoidTime
                {
                    get
                    {
                        return this.voidTimeField;
                    }
                    set
                    {
                        this.voidTimeField = value;
                    }
                }

                /// <remarks/>
                public string VoidReason
                {
                    get
                    {
                        return this.voidReasonField;
                    }
                    set
                    {
                        this.voidReasonField = value;
                    }
                }

                /// <remarks/>
                public string Remark
                {
                    get
                    {
                        return this.remarkField;
                    }
                    set
                    {
                        this.remarkField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("VoidInvoiceNumber", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BuyerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("SellerId", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("VoidDate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("VoidTime", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("VoidReason", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 20;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Remark", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 200;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
            foreach (DataRow dr in dt.Rows)
            {
                string InvoiceNumber = "", msg = "", errorstring="";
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
                                if (!MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString().Trim())) msg += tmp + "->退回(拒收)發票號碼格式錯誤,";
                            }
                            break;
                        case "InvoiceDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                            else
                            {
                                errorstring = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                if (errorstring != "") msg += tmp + errorstring;
                            }
                            break;
                        case "BuyerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->買方統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->買方統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->買方統一編號格式錯誤,";
                            }
                            break;
                        case "SellerId":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->賣方統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統一編號格式錯誤,";
                            }
                            break;
                        case "VoidDate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->註銷日期不得空白,";
                            else
                            {
                                errorstring = MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim());
                                if (errorstring != "") msg += tmp + errorstring;
                            }
                            break;
                        case "VoidTime":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->註銷時間不得空白,";
                            else
                            {
                                errorstring = MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim());
                                if (errorstring != "") msg += tmp +"->註銷"+ errorstring;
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
                if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
            }
            return errormsg.ToString();
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "";
            string errorstring = "";
            switch (ColumnName)
            {
                case "VoidInvoiceNumber":
                    if (value == "") msg += ColumnName + "->註銷發票號碼不得空白,";
                    else
                    {
                        if (value.Length != 10) msg += ColumnName + "->註銷發票號碼長度錯誤,";
                        if (!MigInfo.datainfo.CkInvoiceNumber(value)) msg += ColumnName + "->退回(拒收)發票號碼格式錯誤,";
                    }
                    break;
                case "InvoiceDate":
                    if (value == "") msg += ColumnName + "->發票日期不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsDate(value);
                        if (errorstring != "") msg += ColumnName + errorstring;
                    }
                    break;
                case "BuyerId":
                    if (value == "") msg += ColumnName + "->買方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->買方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->買方統一編號格式錯誤,";
                    }
                    break;
                case "SellerId":
                    if (value == "") msg += ColumnName + "->賣方統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->賣方統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->賣方統一編號格式錯誤,";
                    }
                    break;
                case "VoidDate":
                    if (value == "") msg += ColumnName + "->註銷日期不得空白,";
                    else
                    {
                        errorstring = MigInfo.datainfo.CkIsDate(value);
                        if (errorstring != "") msg += ColumnName + errorstring;
                    }
                    break;
                case "VoidTime":
                    if (value == "") msg += ColumnName + "->註銷時間不得空白,";
                    errorstring = MigInfo.datainfo.CkIsDate(value);
                    if (errorstring != "") msg += ColumnName + errorstring;
                    break;
                case "VoidReason":
                    if (value == "") msg += ColumnName + "->註銷原因不得空白,";
                    else
                    {
                        if (value.Length > 20) msg += ColumnName + "->註銷原因長度錯誤,";
                    }
                    break;
                case "Remark":
                    if (value != "")
                    {
                        if (value.Length > 200) msg += ColumnName + "->備註長度錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static void CreateXmlDoc(ClassToJson.VoidInvoice voidinvoice)
        {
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

            VoidInvoiceNumber.InnerText = voidinvoice.VoidInvoiceNumber;
            InvoiceDate.InnerText = voidinvoice.InvoiceDate;
            BuyerId.InnerText = voidinvoice.BuyerId;
            SellerId.InnerText = voidinvoice.SellerId;
            VoidDate.InnerText = voidinvoice.VoidDate;
            VoidTime.InnerText = voidinvoice.VoidTime;
            VoidReason.InnerText = voidinvoice.VoidReason;
            if (voidinvoice.Remark != null) Remark.InnerText = voidinvoice.Remark;
            XmlMigOperation.Deces(Invoice);
            xdoc.Save(ver + "_" + voidinvoice.VoidInvoiceNumber + "_" + voidinvoice.SellerId + ".xml");
        }     
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.VoidInvoice> voidinvoices = new List<ClassToJson.VoidInvoice>();
            ClassToJson.VoidInvoice voidinvoice = new ClassToJson.VoidInvoice();
            foreach (DataRow dr in dt.Rows)
            {
                voidinvoice = new ClassToJson.VoidInvoice();
                voidinvoice.VoidInvoiceNumber = dr["VoidInvoiceNumber"].ToString().Trim();
                voidinvoice.InvoiceDate = MigInfo.datainfo.ToXmlDate(dr["InvoiceDate"].ToString());
                voidinvoice.BuyerId = dr["BuyerId"].ToString().Trim();
                voidinvoice.SellerId = dr["SellerId"].ToString().Trim();
                voidinvoice.VoidDate = MigInfo.datainfo.ToXmlDate(dr["VoidDate"].ToString());
                voidinvoice.VoidTime = dr["VoidTime"].ToString().Trim();
                voidinvoice.VoidReason = dr["VoidReason"].ToString().Trim();
                if (dr["Remark"].ToString().Trim() != "") voidinvoice.Remark = dr["Remark"].ToString().Trim();
                voidinvoices.Add(voidinvoice);
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(voidinvoices, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + voidinvoice.SellerId + "_" + voidinvoice.VoidInvoiceNumber + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static void JsonToXml(string json)
        {
            ClassToJson.VoidInvoice[] voidinvoices = Newtonsoft.Json.JsonConvert.DeserializeObject<ClassToJson.VoidInvoice[]>(json);
            foreach (ClassToJson.VoidInvoice voidinvoice in voidinvoices)
            {
                CreateXmlDoc(voidinvoice);
            }
        }
    }
    class E0401
    {
        static string ver = "E0401";
        public class ClassToJson
        {
            public partial class BranchTrack
            {

                private Main mainField;

                private DetailsBranchTrackItem[] detailsField;

                /// <remarks/>
                public Main Main
                {
                    get
                    {
                        return this.mainField;
                    }
                    set
                    {
                        this.mainField = value;
                    }
                }

               public DetailsBranchTrackItem[] Details
                {
                    get
                    {
                        return this.detailsField;
                    }
                    set
                    {
                        this.detailsField = value;
                    }
                }
            }
            public partial class Main
            {

                private string headBanField;

                private string branchBanField;

                private string invoiceTypeField;

                private string yearMonthField;

                private string invoiceTrackField;

                private string invoiceBeginNoField;

                private string invoiceEndNoField;

                /// <remarks/>
                public string HeadBan
                {
                    get
                    {
                        return this.headBanField;
                    }
                    set
                    {
                        this.headBanField = value;
                    }
                }

                /// <remarks/>
                public string BranchBan
                {
                    get
                    {
                        return this.branchBanField;
                    }
                    set
                    {
                        this.branchBanField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceType
                {
                    get
                    {
                        return this.invoiceTypeField;
                    }
                    set
                    {
                        this.invoiceTypeField = value;
                    }
                }

                /// <remarks/>
                public string YearMonth
                {
                    get
                    {
                        return this.yearMonthField;
                    }
                    set
                    {
                        this.yearMonthField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceTrack
                {
                    get
                    {
                        return this.invoiceTrackField;
                    }
                    set
                    {
                        this.invoiceTrackField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceBeginNo
                {
                    get
                    {
                        return this.invoiceBeginNoField;
                    }
                    set
                    {
                        this.invoiceBeginNoField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceEndNo
                {
                    get
                    {
                        return this.invoiceEndNoField;
                    }
                    set
                    {
                        this.invoiceEndNoField = value;
                    }
                }
            }
            public partial class DetailsBranchTrackItem
            {

                private string invoiceBeginNoField;

                private string invoiceEndNoField;

                private long invoiceBookletField;

                /// <remarks/>
                public string InvoiceBeginNo
                {
                    get
                    {
                        return this.invoiceBeginNoField;
                    }
                    set
                    {
                        this.invoiceBeginNoField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceEndNo
                {
                    get
                    {
                        return this.invoiceEndNoField;
                    }
                    set
                    {
                        this.invoiceEndNoField = value;
                    }
                }

                /// <remarks/>
                public long InvoiceBooklet
                {
                    get
                    {
                        return this.invoiceBookletField;
                    }
                    set
                    {
                        this.invoiceBookletField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("HeadBan", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BranchBan", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("YearMonth", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 5;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceTrack", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceBeginNo", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceEndNo", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("I_InvoiceBeginNo", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("I_InvoiceEndNo", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceBooklet", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            return dt;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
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
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->總公司統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->總公司統一編號格式錯誤,";
                                }
                                break;
                            case "BranchBan":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->分支機構統一編號不得空白,";
                                else
                                {
                                    if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->分支機構統一編號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->分支機構統一編號格式錯誤,";
                                }
                                break;
                            case "InvoiceType":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票類別不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkInvoiceType(dr["InvoiceType"].ToString().Trim())) msg += "InvoiceType->發票類別格式錯誤,";
                                }
                                break;
                            case "YearMonth":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票期別不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 5) msg += tmp + "->發票期別長度錯誤,";
                                    if (!MigInfo.datainfo.CkYearMonth(dr[tmp].ToString().Trim())) msg += tmp + "->發票期別格式錯誤,";
                                }
                                break;
                            case "InvoiceTrack":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票字軌不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 2) msg += tmp + "->發票字軌長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsString(dr[tmp].ToString().Trim())) msg += tmp + "->發票字軌格式錯誤,";
                                }
                                break;
                            case "InvoiceBeginNo":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票起號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票起號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票起號期格式錯誤,";
                                }
                                break;
                            case "InvoiceEndNo":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票迄號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票迄號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票迄號期格式錯誤,";
                                }
                                break;

                            case "I_InvoiceBeginNo":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票起號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票起號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票起號期格式錯誤,";
                                }
                                break;
                            case "I_InvoiceEndNo":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票迄號不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票迄號長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票迄號格式錯誤,";
                                }
                                break;
                            case "InvoiceBooklet":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->本組數不得空白,";
                                else
                                {
                                    if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->本組數格式錯誤,";
                                }
                                break;
                        }
                    }
                if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
            }
            return errormsg.ToString();
        }
        public static void CreateXmlDoc(ClassToJson.BranchTrack ranchtrack)
        {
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
            Main_HeadBan.InnerText = ranchtrack.Main.HeadBan;
            Main_BranchBan.InnerText = ranchtrack.Main.BranchBan;
            Main_YearMonth.InnerText = ranchtrack.Main.YearMonth;
            Main_InvoiceTrack.InnerText = ranchtrack.Main.InvoiceTrack;
            Main_InvoiceBeginNo.InnerText = ranchtrack.Main.InvoiceBeginNo;
            Main_InvoiceEndNo.InnerText = ranchtrack.Main.InvoiceEndNo;
            Main_InvoiceType.InnerText = ranchtrack.Main.InvoiceType;

            foreach (ClassToJson.DetailsBranchTrackItem productitem in ranchtrack.Details)
            {
                XmlElement ProductItem = xdoc.CreateElement("BranchTrackItem");
                XmlElement ProductItem_InvoiceBeginNo = xdoc.CreateElement("InvoiceBeginNo");
                XmlElement ProductItem_InvoiceEndNo = xdoc.CreateElement("InvoiceEndNo");
                XmlElement ProductItem_InvoiceBooklet = xdoc.CreateElement("InvoiceBooklet");

                ProductItem.AppendChild(ProductItem_InvoiceBeginNo);
                ProductItem.AppendChild(ProductItem_InvoiceEndNo);
                ProductItem.AppendChild(ProductItem_InvoiceBooklet);

                ProductItem_InvoiceBeginNo.InnerText = productitem.InvoiceBeginNo;
                ProductItem_InvoiceEndNo.InnerText = productitem.InvoiceEndNo;
                ProductItem_InvoiceBooklet.InnerText = productitem.InvoiceBooklet.ToString();
                Details.AppendChild(ProductItem);
            }
            XmlMigOperation.Deces(Invoice);
            //寫入檔案  
            xdoc.Save(ver + "_" + ranchtrack.Main.InvoiceTrack + ranchtrack.Main.InvoiceBeginNo + "_" + ranchtrack.Main.HeadBan + ".xml");
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.DetailsBranchTrackItem> ProductItems = new List<ClassToJson.DetailsBranchTrackItem>();
            List<ClassToJson.BranchTrack> ranchtracks = new List<ClassToJson.BranchTrack>();
            ClassToJson.BranchTrack ranchtrack = new ClassToJson.BranchTrack();
            ranchtrack.Main = new ClassToJson.Main();
            string invtemp = "", invtempold = "";
            int items = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if (invtemp != dr["InvoiceBeginNo"].ToString().Trim())
                {
                    //新增發票
                    if (invtemp != "")
                    {
                        invtempold = invtemp;
                        ranchtrack.Details = ProductItems.ToArray();
                        ranchtracks.Add(ranchtrack);
                        ranchtrack = new ClassToJson.BranchTrack();
                        ranchtrack.Main = new ClassToJson.Main();
                        ProductItems = new List<ClassToJson.DetailsBranchTrackItem>();
                        items = 0;
                    }
                    invtemp = dr["InvoiceBeginNo"].ToString().Trim();
                    ranchtrack.Main.HeadBan = dr["HeadBan"].ToString().Trim();
                    ranchtrack.Main.BranchBan = dr["BranchBan"].ToString().Trim();
                    ranchtrack.Main.YearMonth = dr["YearMonth"].ToString().Trim();
                    ranchtrack.Main.InvoiceType = String.Format("{0:00}", Convert.ToInt16(dr["InvoiceType"]));
                    ranchtrack.Main.InvoiceTrack = dr["InvoiceTrack"].ToString().Trim();
                    ranchtrack.Main.InvoiceBeginNo = dr["InvoiceBeginNo"].ToString().Trim();
                    ranchtrack.Main.InvoiceEndNo = dr["InvoiceEndNo"].ToString().Trim();
                }
                items++;
                ClassToJson.DetailsBranchTrackItem ProductItem = new ClassToJson.DetailsBranchTrackItem();
                ProductItem.InvoiceBeginNo = dr["I_InvoiceBeginNo"].ToString().Trim();
                ProductItem.InvoiceEndNo = dr["I_InvoiceEndNo"].ToString().Trim();
                ProductItem.InvoiceBooklet = Convert.ToInt64(dr["InvoiceBooklet"]);
                ProductItems.Add(ProductItem);
            }
            if (invtempold != invtemp)
            {
                ranchtracks.Add(ranchtrack);
                ranchtrack.Details = ProductItems.ToArray();
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(ranchtracks, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + ranchtrack.Main.BranchBan + "_" + ranchtrack.Main.InvoiceTrack + ranchtrack.Main.InvoiceBeginNo + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;

        }
        public static void JsonToXml(string json)
        {
            ClassToJson.BranchTrack[] ranchtracks = Newtonsoft.Json.JsonConvert.DeserializeObject<ClassToJson.BranchTrack[]>(json);
            foreach (ClassToJson.BranchTrack ranchtrack in ranchtracks)
            {
                CreateXmlDoc(ranchtrack);
            }
        }
    }
    class E0402
    {
        static string ver = "E0402";
        public class ClassToJson
        {
            public partial class BranchTrackBlank
            {

                private Main mainField;

                private BranchTrackBlankItem[] detailsField;

                /// <remarks/>
                public Main Main
                {
                    get
                    {
                        return this.mainField;
                    }
                    set
                    {
                        this.mainField = value;
                    }
                }

                public BranchTrackBlankItem[] Details
                {
                    get
                    {
                        return this.detailsField;
                    }
                    set
                    {
                        this.detailsField = value;
                    }
                }
            }
            public partial class Main
            {

                private string headBanField;

                private string branchBanField;

                private string invoiceTypeField;

                private string yearMonthField;

                private string invoiceTrackField;
                /// <remarks/>
                public string HeadBan
                {
                    get
                    {
                        return this.headBanField;
                    }
                    set
                    {
                        this.headBanField = value;
                    }
                }

                /// <remarks/>
                public string BranchBan
                {
                    get
                    {
                        return this.branchBanField;
                    }
                    set
                    {
                        this.branchBanField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceType
                {
                    get
                    {
                        return this.invoiceTypeField;
                    }
                    set
                    {
                        this.invoiceTypeField = value;
                    }
                }

                /// <remarks/>
                public string YearMonth
                {
                    get
                    {
                        return this.yearMonthField;
                    }
                    set
                    {
                        this.yearMonthField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceTrack
                {
                    get
                    {
                        return this.invoiceTrackField;
                    }
                    set
                    {
                        this.invoiceTrackField = value;
                    }
                }
                
            }
            public partial class BranchTrackBlankItem
            {

                private string invoiceBeginNoField;

                private string invoiceEndNoField;

                /// <remarks/>
                public string InvoiceBeginNo
                {
                    get
                    {
                        return this.invoiceBeginNoField;
                    }
                    set
                    {
                        this.invoiceBeginNoField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceEndNo
                {
                    get
                    {
                        return this.invoiceEndNoField;
                    }
                    set
                    {
                        this.invoiceEndNoField = value;
                    }
                }               
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("HeadBan", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("BranchBan", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("YearMonth", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 5;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceTrack", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceBeginNo", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceEndNo", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);
            return dt;
        }
        public static string CheckDbField(string ColumnName, string value)
        {
            string msg = "";
            switch (ColumnName)
            {
                case "HeadBan":
                    if (value == "") msg += ColumnName + "->總公司統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->總公司統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->總公司統一編號格式錯誤,";
                    }
                    break;
                case "BranchBan":
                    if (value == "") msg += ColumnName + "->分支機構統一編號不得空白,";
                    else
                    {
                        if (!(value.Length == 8 || value.Length == 10)) msg += ColumnName + "->分支機構統一編號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->分支機構統一編號格式錯誤,";
                    }
                    break;
                case "InvoiceType":
                    if (value == "") msg += ColumnName + "->發票類別不得空白,";
                    else
                    {
                        if (!MigInfo.datainfo.CkInvoiceType(value)) msg += "InvoiceType->發票類別格式錯誤,";
                    }
                    break;
                case "YearMonth":
                    if (value == "") msg += ColumnName + "->發票期別不得空白,";
                    else
                    {
                        if (value.Length != 5) msg += ColumnName + "->發票期別長度錯誤,";
                        if (!MigInfo.datainfo.CkYearMonth(value)) msg += ColumnName + "->發票期別格式錯誤,";
                    }
                    break;
                case "InvoiceTrack":
                    if (value == "") msg += ColumnName + "->發票字軌不得空白,";
                    else
                    {
                        if (value.Length != 2) msg += ColumnName + "->發票字軌長度錯誤,";
                        if (!MigInfo.datainfo.CkIsString(value)) msg += ColumnName + "->發票字軌格式錯誤,";
                    }
                    break;
                case "InvoiceBeginNo":
                    if (value == "") msg += ColumnName + "->發票起號不得空白,";
                    else
                    {
                        if (value.Length != 8) msg += ColumnName + "->發票起號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->發票起號期格式錯誤,";
                    }
                    break;
                case "InvoiceEndNo":
                    if (value == "") msg += ColumnName + "->發票迄號不得空白,";
                    else
                    {
                        if (value.Length != 8) msg += ColumnName + "->發票迄號長度錯誤,";
                        if (!MigInfo.datainfo.CkIsInt(value)) msg += ColumnName + "->發票迄號期格式錯誤,";
                    }
                    break;
            }
            if (msg != "") msg = DateTime.Now.ToString() + "  " + ColumnName + " : " + msg;
            return msg;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
            foreach (DataRow dr in dt.Rows)
            {
                string InvoiceNumber = "", SequenceNumber = "", msg = "";
                InvoiceNumber = dr["HeadBan"].ToString().Trim();
                SequenceNumber = dr["BranchBan"].ToString().Trim();
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName;
                    switch (tmp)
                    {
                        case "HeadBan":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->總公司統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->總公司統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->總公司統一編號格式錯誤,";
                            }
                            break;
                        case "BranchBan":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->分支機構統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->分支機構統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->分支機構統一編號格式錯誤,";
                            }
                            break;
                        case "InvoiceType":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票類別不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkInvoiceType(dr["InvoiceType"].ToString().Trim())) msg += "InvoiceType->發票類別格式錯誤,";
                            }
                            break;
                        case "YearMonth":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票期別不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 5) msg += tmp + "->發票期別長度錯誤,";
                                if (!MigInfo.datainfo.CkYearMonth(dr[tmp].ToString().Trim())) msg += tmp + "->發票期別格式錯誤,";
                            }
                            break;
                        case "InvoiceTrack":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票字軌不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 2) msg += tmp + "->發票字軌長度錯誤,";
                                if (!MigInfo.datainfo.CkIsString(dr[tmp].ToString().Trim())) msg += tmp + "->發票字軌格式錯誤,";
                            }
                            break;
                        case "InvoiceBeginNo":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票起號不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票起號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票起號期格式錯誤,";
                            }
                            break;
                        case "InvoiceEndNo":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票迄號不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票迄號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票迄號期格式錯誤,";
                            }
                            break;
                    }
                }
                if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
            }
            return errormsg.ToString();
        }
        public static void CreateXmlDoc(ClassToJson.BranchTrackBlank branchtrackblank)
        {
            XmlDocument xdoc = new System.Xml.XmlDocument();
            XmlDeclaration xmldecl;
            xmldecl = xdoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement Invoice = xdoc.CreateElement("BranchTrackBlank");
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
            XmlElement Main_InvoiceType = xdoc.CreateElement("InvoiceType");
            XmlElement Main_YearMonth = xdoc.CreateElement("YearMonth");
            XmlElement Main_InvoiceTrack = xdoc.CreateElement("InvoiceTrack");
                       
            Main.AppendChild(Main_HeadBan);
            Main.AppendChild(Main_BranchBan);
            Main.AppendChild(Main_InvoiceType);
            Main.AppendChild(Main_YearMonth);
            Main.AppendChild(Main_InvoiceTrack);

            Invoice.AppendChild(Main);
            Invoice.AppendChild(Details);
            Main_HeadBan.InnerText = branchtrackblank.Main.HeadBan;
            Main_BranchBan.InnerText = branchtrackblank.Main.BranchBan;
            Main_YearMonth.InnerText = branchtrackblank.Main.YearMonth;
            Main_InvoiceTrack.InnerText = branchtrackblank.Main.InvoiceTrack;
            Main_InvoiceType.InnerText = branchtrackblank.Main.InvoiceType;
            string randstring = "";
            foreach (ClassToJson.BranchTrackBlankItem productitem in branchtrackblank.Details)
            {
                XmlElement ProductItem = xdoc.CreateElement("BranchTrackItem");
                XmlElement ProductItem_InvoiceBeginNo = xdoc.CreateElement("InvoiceBeginNo");
                XmlElement ProductItem_InvoiceEndNo = xdoc.CreateElement("InvoiceEndNo");

                ProductItem.AppendChild(ProductItem_InvoiceBeginNo);
                ProductItem.AppendChild(ProductItem_InvoiceEndNo);

                ProductItem_InvoiceBeginNo.InnerText = productitem.InvoiceBeginNo;
                ProductItem_InvoiceEndNo.InnerText = productitem.InvoiceEndNo;
                Details.AppendChild(ProductItem);
                randstring = productitem.InvoiceBeginNo;
            }
            XmlMigOperation.Deces(Invoice);
            //寫入檔案  
            //string randstring=ErpToXml.RealRandom.Next(1, 100000).ToString();
            xdoc.Save(ver + "_" + branchtrackblank.Main.InvoiceTrack +randstring+"_"+ branchtrackblank.Main.HeadBan + ".xml");
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.BranchTrackBlankItem> ProductItems = new List<ClassToJson.BranchTrackBlankItem>();
            List<ClassToJson.BranchTrackBlank> branchtrackblanks = new List<ClassToJson.BranchTrackBlank>();
            ClassToJson.BranchTrackBlank branchtrackblank = new ClassToJson.BranchTrackBlank();
            branchtrackblank.Main = new ClassToJson.Main();
            string invtemp = "", invtempold = "";
            int items = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if (invtemp != dr["InvoiceBeginNo"].ToString().Trim())
                {
                    //新增發票
                    if (invtemp != "")
                    {
                        invtempold = invtemp;
                        branchtrackblank.Details = ProductItems.ToArray();
                        branchtrackblanks.Add(branchtrackblank);
                        branchtrackblank = new ClassToJson.BranchTrackBlank();
                        branchtrackblank.Main = new ClassToJson.Main();
                        ProductItems = new List<ClassToJson.BranchTrackBlankItem>();
                        items = 0;
                    }
                    invtemp = dr["InvoiceBeginNo"].ToString().Trim();
                    branchtrackblank.Main.HeadBan = dr["HeadBan"].ToString().Trim();
                    branchtrackblank.Main.BranchBan = dr["BranchBan"].ToString().Trim();
                    branchtrackblank.Main.YearMonth = dr["YearMonth"].ToString().Trim();
                    branchtrackblank.Main.InvoiceType = String.Format("{0:00}", Convert.ToInt16(dr["InvoiceType"]));
                    branchtrackblank.Main.InvoiceTrack = dr["InvoiceTrack"].ToString().Trim();
                }
                items++;
                ClassToJson.BranchTrackBlankItem ProductItem = new ClassToJson.BranchTrackBlankItem();
                ProductItem.InvoiceBeginNo = dr["InvoiceBeginNo"].ToString().Trim();
                ProductItem.InvoiceEndNo = dr["InvoiceEndNo"].ToString().Trim();
                ProductItems.Add(ProductItem);
            }
            if (invtempold != invtemp)
            {
                branchtrackblanks.Add(branchtrackblank);
                branchtrackblank.Details = ProductItems.ToArray();
            }
            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(branchtrackblanks, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + branchtrackblank.Main.BranchBan + "_" + branchtrackblank.Main.InvoiceTrack + invtemp + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static void JsonToXml(string json)
        {
            ClassToJson.BranchTrackBlank[] branchtrackblanks = Newtonsoft.Json.JsonConvert.DeserializeObject<ClassToJson.BranchTrackBlank[]>(json);
            foreach (ClassToJson.BranchTrackBlank branchtrackblank in branchtrackblanks)
            {
                CreateXmlDoc(branchtrackblank);
            }
        }
    }
    class E0501
    {
        static string ver = "E0501";
        public class ClassToJson
        {
            public partial class InvoiceAssignNo
            {

                private string banField;

                private string invoiceTypeField;

                private string yearMonthField;

                private string invoiceTrackField;

                private string invoiceBeginNoField;

                private string invoiceEndNoField;

                private long invoiceBookletField;

                /// <remarks/>
                public string Ban
                {
                    get
                    {
                        return this.banField;
                    }
                    set
                    {
                        this.banField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceType
                {
                    get
                    {
                        return this.invoiceTypeField;
                    }
                    set
                    {
                        this.invoiceTypeField = value;
                    }
                }

                /// <remarks/>
                public string YearMonth
                {
                    get
                    {
                        return this.yearMonthField;
                    }
                    set
                    {
                        this.yearMonthField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceTrack
                {
                    get
                    {
                        return this.invoiceTrackField;
                    }
                    set
                    {
                        this.invoiceTrackField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceBeginNo
                {
                    get
                    {
                        return this.invoiceBeginNoField;
                    }
                    set
                    {
                        this.invoiceBeginNoField = value;
                    }
                }

                /// <remarks/>
                public string InvoiceEndNo
                {
                    get
                    {
                        return this.invoiceEndNoField;
                    }
                    set
                    {
                        this.invoiceEndNoField = value;
                    }
                }

                /// <remarks/>
                public long InvoiceBooklet
                {
                    get
                    {
                        return this.invoiceBookletField;
                    }
                    set
                    {
                        this.invoiceBookletField = value;
                    }
                }
            }
        }
        public static System.Data.DataTable CreateTable()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataColumn dc = new System.Data.DataColumn("Ban", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("YearMonth", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 5;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceTrack", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 2;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceBeginNo", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceEndNo", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 8;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("InvoiceBooklet", System.Type.GetType("System.Int64"));
            dc.AllowDBNull = false;
            dt.Columns.Add(dc);

            return dt;
        }
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder("");
            foreach (DataRow dr in dt.Rows)
            {
                string InvoiceNumber = "", msg = "";
                InvoiceNumber = dr["Ban"].ToString().Trim();
                for (int item = 0; item < dt.Columns.Count; item++)
                {
                    string tmp = dt.Columns[item].ColumnName;
                    switch (tmp)
                    {
                        case "Ban":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->司統一編號不得空白,";
                            else
                            {
                                if (!(dr[tmp].ToString().Trim().Length == 8 || dr[tmp].ToString().Trim().Length == 10)) msg += tmp + "->公司統一編號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->公司統一編號格式錯誤,";
                            }
                            break;
                        case "InvoiceType":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票類別不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkInvoiceType(dr["InvoiceType"].ToString().Trim())) msg += "InvoiceType->發票類別格式錯誤,";
                            }
                            break;
                        case "YearMonth":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票期別不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 5) msg += tmp + "->發票期別長度錯誤,";
                                if (!MigInfo.datainfo.CkYearMonth(dr[tmp].ToString().Trim())) msg += tmp + "->發票期別格式錯誤,";
                            }
                            break;
                        case "InvoiceTrack":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票字軌不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 2) msg += tmp + "->發票字軌長度錯誤,";
                                if (!MigInfo.datainfo.CkIsString(dr[tmp].ToString().Trim())) msg += tmp + "->發票字軌格式錯誤,";
                            }
                            break;
                        case "InvoiceBeginNo":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票起號不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票起號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票起號期格式錯誤,";
                            }
                            break;
                        case "InvoiceEndNo":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票迄號不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票迄號長度錯誤,";
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票迄號期格式錯誤,";
                            }
                            break;
                        case "InvoiceBooklet":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->本組數不得空白,";
                            else
                            {
                                if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->本組數格式錯誤,";
                            }
                            break;
                    }
                }
                if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + " : " + msg);
            }
            return errormsg.ToString();
        }
        public static void CreateXmlDoc(ClassToJson.InvoiceAssignNo invoiceassignno)
        {
            XmlDocument xdoc = new System.Xml.XmlDocument();
            XmlDeclaration xmldecl;
            xmldecl = xdoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement Invoice = xdoc.CreateElement("InvoiceAssignNo");
            xdoc.AppendChild(Invoice);
            xdoc.InsertBefore(xmldecl, Invoice);

            XmlAttribute attr = xdoc.CreateAttribute("xsi", "schemaLocation", " ");
            attr.Value = "urn:GEINV:eInvoiceMessage:" + ver + ":3.1 " + ver + ".xsd";
            Invoice.Attributes.Append(attr);
            Invoice.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            Invoice.SetAttribute("xmlns", "urn:GEINV:eInvoiceMessage:" + ver + ":3.1");

            XmlElement Ban = xdoc.CreateElement("Ban");
            XmlElement InvoiceType = xdoc.CreateElement("InvoiceType");
            XmlElement YearMonth = xdoc.CreateElement("YearMonth");
            XmlElement InvoiceTrack = xdoc.CreateElement("InvoiceTrack");
            XmlElement InvoiceBeginNo = xdoc.CreateElement("InvoiceBeginNo");
            XmlElement InvoiceEndNo = xdoc.CreateElement("InvoiceEndNo");
            XmlElement InvoiceBooklet = xdoc.CreateElement("InvoiceBooklet");

            Invoice.AppendChild(Ban);
            Invoice.AppendChild(InvoiceType);
            Invoice.AppendChild(YearMonth);
            Invoice.AppendChild(InvoiceTrack);
            Invoice.AppendChild(InvoiceBeginNo);
            Invoice.AppendChild(InvoiceEndNo);
            Invoice.AppendChild(InvoiceBooklet);

            Ban.InnerText = invoiceassignno.Ban;
            InvoiceType.InnerText = invoiceassignno.InvoiceType;
            YearMonth.InnerText = invoiceassignno.YearMonth;
            InvoiceTrack.InnerText = invoiceassignno.InvoiceTrack;
            InvoiceBeginNo.InnerText = invoiceassignno.InvoiceBeginNo;
            InvoiceEndNo.InnerText = invoiceassignno.InvoiceEndNo;
            InvoiceBooklet.InnerText = invoiceassignno.InvoiceBooklet.ToString();
            XmlMigOperation.Deces(Invoice);
            xdoc.Save(ver + "_" + invoiceassignno.InvoiceTrack + invoiceassignno.InvoiceBeginNo + "_" + invoiceassignno.Ban + ".xml");
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string jsonstring = "";
            List<ClassToJson.InvoiceAssignNo> invoiceassignnos = new List<ClassToJson.InvoiceAssignNo>();
            ClassToJson.InvoiceAssignNo invoiceassignno = new ClassToJson.InvoiceAssignNo();
            foreach (DataRow dr in dt.Rows)
            {
                invoiceassignno = new ClassToJson.InvoiceAssignNo();
                invoiceassignno.Ban = dr["Ban"].ToString().Trim();
                invoiceassignno.InvoiceType = String.Format("{0:00}", Convert.ToInt16(dr["InvoiceType"]));
                invoiceassignno.YearMonth = dr["YearMonth"].ToString().Trim();
                invoiceassignno.InvoiceTrack = dr["InvoiceTrack"].ToString();
                invoiceassignno.InvoiceBeginNo = dr["InvoiceBeginNo"].ToString().Trim();
                invoiceassignno.InvoiceEndNo = dr["InvoiceEndNo"].ToString().Trim();
                invoiceassignno.InvoiceBooklet =Convert.ToInt64(dr["InvoiceBooklet"]);
                invoiceassignnos.Add(invoiceassignno);
            }

            jsonstring = Newtonsoft.Json.JsonConvert.SerializeObject(invoiceassignnos, Newtonsoft.Json.Formatting.Indented);
            string filedname = ver + "_" + invoiceassignno.Ban + "_" + invoiceassignno.InvoiceTrack + invoiceassignno.InvoiceBeginNo + ".json";
            XmlMigOperation.JsonUpdateFtp(filedname, jsonstring, 0);
            return filedname;
        }
        public static void JsonToXml(string json)
        {
            ClassToJson.InvoiceAssignNo[] invoiceassignnos= Newtonsoft.Json.JsonConvert.DeserializeObject<ClassToJson.InvoiceAssignNo[]>(json);
            foreach (ClassToJson.InvoiceAssignNo invoiceassignno in invoiceassignnos)
            {
                CreateXmlDoc(invoiceassignno);
            }
        }
    }
}
