using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;
namespace ErpToXml
{
    class Xc0401
    {
        /// <summary>
        /// 欄位驗證資料
        /// </summary>
        string ver = "C0401";
        public static string[,] dbfield1 = {
            {"CheckNumber","發票檢查碼","10","@"},
            {"BuyerRemark","買受人註記欄","1","0"},
            {"MainRemark","總備註","200","@"},
            {"CustomsClearanceMark","通關方式註記","1","0"},
            {"Category", "沖帳別","2","@"},          
            {"RelateNumber","發票相關號碼","20","@"},
            {"GroupMark","彙開註記","1","@"},
            {"Attachment","證明附件","50","@"},            
            {"CarrierType", "載具類別號碼","6","@"},          
            {"CarrierId1","載具顯碼id","64","@"},
            {"CarrierId2","載具隱碼id","64","@"},
            {"NPOBAN","發票捐贈對象","10","@"},
            {"S_Address","賣方地址","100","@"},
            {"S_PersonInCharge","賣方負責人姓名","30","@"},
            {"S_TelephoneNumber","賣方電話號碼","26","@"},
            {"S_FacsimileNumber","賣方傳真號碼","26","@"},
            {"S_EmailAddress","賣方電子郵件地址","80","@"},
            {"S_CustomerNumber","賣方客戶編號","20","@"},
            {"S_RoleRemark","賣方營業人角色註記","40","@"},
            {"B_Address","買方地址","100","@"},
            {"B_PersonInCharge","買方負責人姓名","30","@"},
            {"B_TelephoneNumber","買方電話號碼","26","@"},
            {"B_FacsimileNumber","買方傳真號碼","26","@"},
            {"B_EmailAddress","買方電子郵件地址","80","@"},
            {"B_CustomerNumber","買方客戶編號","20","@"},
            {"B_RoleRemark","買方營業人角色註記","40","@"},
            {"Unit","單位","6","@"},
            {"Remark","單一欄位備註","40","@"},
            {"I_RelateNumber","明細相關號碼","20","@"},
            {"DiscountAmount","扣抵金額","10","0"},
            {"OriginalCurrencyAmount","原幣金額","10","0.00"},
            {"ExchangeRate","匯率","5","0.00"},
            {"Currency","幣別","3","@"}
            };

        public static string[,] dbfield2 = {
            {"InvoiceNumber","發票號碼","10","@"},
            {"InvoiceDate","發票日期","10","@"},
            {"InvoiceTime","發票時間","8","@"},
            {"DonateMark","捐贈註記","1","0"},
            {"InvoiceType", "發票類別","2","0"},   
            {"PrintMark","紙本電子發票已列印註記","1","0"},
            {"RandomNumber", "發票防偽隨機碼","4","0"},    
            {"S_Identifier","賣方統編","10","@"},
            {"S_Name","賣方名稱","60","@"},
            {"B_Identifier","買方統編","10","@"},
            {"B_Name","買方名稱","60","@"},
            {"SalesAmount","銷售額合計","10","0"},
            {"FreeTaxSalesAmount","免稅銷售額合計","10","0.00"},
            {"ZeroTaxSalesAmount","零稅率銷售額合計","10","0.00"},
            {"TaxType","課稅別","1","0"},
            {"TaxRate","稅率","5","0.00"},
            {"TaxAmount","營業稅額","10","0"},
            {"TotalAmount","總計額","10","0"},
            {"Description","品名","256","@"},
            {"Quantity","數量","10","0.00"},
            {"UnitPrice","單價","10","0.00"},
            {"Amount","金額","10","0.00"},
            {"SequenceNumber","明細排列序號","3","0"}
            };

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

        /// <summary>
        /// 欄位驗證
        /// </summary>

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

        /// <summary>
        /// 資料驗證
        /// </summary>
        /// <param name="dr"></param>
        /// <returns></returns>
        public string CheckDbField(System.Data.DataTable dt)
        {
           System.Text.StringBuilder errormsg = new StringBuilder(HasDbField(dt));
            if (errormsg.ToString() == "")
            { 
                foreach(DataRow dr in dt.Rows)
                {
                    string InvoiceNumber="",SequenceNumber="",msg="";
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
                                if (!ErpToXml.datatools.CkIsString(dr[tmp].ToString().Trim().Substring(0, 2)) || !ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim().Substring(2, 8))) msg += tmp + "->發票號碼格式錯誤,";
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
                        case "InvoiceTime":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票時間不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票時間長度錯誤,";
                                if (!ErpToXml.datatools.CkIsTime(dr[tmp].ToString().Trim())) msg += tmp + "->發票時間格式錯誤,";
                            }
                            break;
                        case "CheckNumber":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 10) msg += tmp + "->發票檢查碼長度錯誤,";
                            }
                            break;
                        case "BuyerRemark":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 1) msg += tmp + "->買受人註記長度錯誤,";
                                if (!ErpToXml.datatools.BuyerRemark.Contains(dr[tmp].ToString().Trim())) msg += tmp + "->買受人註記格式錯誤,";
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
                                if (!ErpToXml.datatools.CustomsClearanceMark.Contains(dr[tmp].ToString().Trim())) msg += tmp + "->通關方式格式錯誤,";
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
                                if (!ErpToXml.datatools.InvoiceType.Contains(dr[tmp].ToString().Trim())) msg += tmp + "->發票類別格式錯誤,";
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
                                if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->捐贈註記格式錯誤,";
                            }
                            break;
                        case "CarrierType":
                            if (dr[tmp].ToString().Trim() == "")
                            {
                                if (dr[tmp].ToString().Trim().Length != 6) msg += tmp + "->載具類別號碼長度錯誤,";
                                if (!ErpToXml.datatools.CkIsString(dr[tmp].ToString().Trim().Substring(0, 2)) || !ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim().Substring(2, 4))) msg += "InvoiceNumber->載具類別號碼格式錯誤,";
                            }
                            break;
                        case "CarrierId1":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 64) msg += tmp + "->載具顯碼id長度錯誤,";
                            }
                            break;
                        case "CarrierId2":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (dr[tmp].ToString().Trim().Length > 64) msg += tmp + "->載具隱碼id長度錯誤,";
                            }
                            break;
                        case "PrintMark":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->紙本電子發票已列印註記不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 1) msg += tmp + "->紙本電子發票已列印註記長度錯誤,";
                                if (!ErpToXml.datatools.PrintMark.Contains(dr[tmp].ToString().Trim())) msg += tmp + "->紙本電子發票已列印註記格式錯誤,";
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
                                if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->發票防偽隨機碼格式錯誤,";
                            }
                            break;
                        case "S_Identifier":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統編不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->賣方統編長度錯誤,";
                                if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->賣方統編格式錯誤,";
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
                                if (ErpToXml.datatools.CkIsEmail(dr[tmp].ToString().Trim())) msg += "EmailAddress->買受人Email長度錯誤,";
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
                                //if (dr[tmp].ToString().Trim().Length != 8) msg += "B_dentifier->買受人統編長度錯誤,";
                                if (dr[tmp].ToString().Trim() != "0000000000") msg += tmp + "->買受人統編格式錯誤,";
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
                                if (ErpToXml.datatools.CkIsEmail(dr[tmp].ToString().Trim())) msg += tmp + "->買受人Email長度錯誤,";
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
                                if (!ErpToXml.datatools.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->銷售額合計格式錯誤,";
                                if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->銷售額不得為負數,";
                            }
                            break;
                        case "FreeTaxSalesAmount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->免稅銷售額合計不得空白,";
                            else
                            {
                                if (!ErpToXml.datatools.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->免稅銷售額合計格式錯誤,";
                                if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->免稅銷售額合計不得為負數,";
                            }
                            break;
                        case "ZeroTaxSalesAmount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->零稅率銷售額合計不得空白,";
                            else
                            {
                                if (!ErpToXml.datatools.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->零稅率銷售額合計格式錯誤,";
                                if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->零稅率銷售額合計不得為負數,";
                            }
                            break;
                        case "TaxType":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->課稅別不得空白,";
                            else
                            {
                                if (!ErpToXml.datatools.TaxType.Contains(dr[tmp].ToString().Trim())) msg += tmp + "->課稅別格式錯誤,";
                            }
                            break;
                        case "TaxRate":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->稅率不得空白,";
                            else
                            {
                                if (!ErpToXml.datatools.CkIsDouble(dr[tmp].ToString().Trim())) msg += tmp + "->稅率格式錯誤,";
                            }
                            break;
                        case "TaxAmount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->營業稅額不得空白,";
                            else
                            {
                                if (!ErpToXml.datatools.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->營業稅額格式錯誤,";
                            }
                            break;
                        case "TotalAmount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->總計額不得空白,";
                            else
                            {
                                if (!ErpToXml.datatools.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->總計額格式錯誤,";
                                if (System.Convert.ToInt64(dr[tmp]) < 0) msg += tmp + "->總計額不得為負數,";
                            }
                            break;
                        case "DiscountAmount":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!ErpToXml.datatools.CkIsLong(dr[tmp].ToString().Trim())) msg += tmp + "->扣抵金額格式錯誤,";
                            }

                            break;
                        case "OriginalCurrencyAmount":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!ErpToXml.datatools.CkIsDouble(dr[tmp].ToString().Trim())) msg += tmp + "->原幣金額格式錯誤,";
                            }
                            break;
                        case "ExchangeRate":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!ErpToXml.datatools.CkIsDouble(dr[tmp].ToString().Trim())) msg += tmp + "->匯率格式錯誤,";
                            }

                            break;
                        case "Currency":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                if (!!ErpToXml.datatools.CkIsCurrency(dr[tmp].ToString().Trim())) msg += tmp + "->幣別格式錯誤,";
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
                                if (!ErpToXml.datatools.CkIsDouble(dr[tmp].ToString().Trim())) msg += tmp + "->數量格式錯誤,";
                            }
                            break;
                        case "UnitPrice":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->單價不得空白,";
                            else
                            {
                                if (!ErpToXml.datatools.CkIsDouble(dr[tmp].ToString().Trim())) msg += tmp + "->單價格式錯誤,";
                            }
                            break;
                        case "Amount":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->金額不得空白,";
                            else
                            {
                                if (!ErpToXml.datatools.CkIsDouble(dr[tmp].ToString().Trim())) msg += tmp + "->金額格式錯誤,";
                            }
                            break;
                        case "SequenceNumber":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->明細排列序號不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 3) msg += tmp + "->明細排列序號長度錯誤,";
                                if (!ErpToXml.datatools.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->明細排列序號格式錯誤,";
                            }
                            break;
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
                if (msg != "") errormsg.AppendLine(InvoiceNumber + "[" + SequenceNumber + "]" + msg);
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
            XmlElement Invoice = xdoc.CreateElement("Invoice");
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
                    if (invtemp != dr["InvoiceNumber"].ToString().Trim())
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
                        invtemp = dr["InvoiceNumber"].ToString().Trim();

                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            switch (dt.Columns[i].ColumnName)
                            {
                                case "InvoiceNumber":
                                    Main_InvoiceNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "InvoiceDate":
                                    Main_InvoiceDate.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "InvoiceTime":
                                    Main_InvoiceTime.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "CheckNumber":
                                    if (dr[i].ToString().Trim() != "") Main_CheckNumber.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "BuyerRemark":
                                    if (dr[i].ToString().Trim() != "") Main_BuyerRemark.InnerText = dr["BuyerRemark"].ToString().Trim();
                                    break;
                                case "MainRemark":
                                    if (dr[i].ToString().Trim() != "") Main_MainRemark.InnerText = dr["MainRemark"].ToString().Trim();
                                    break;
                                case "CustomsClearanceMark":
                                    if (dr[i].ToString().Trim() != "") Main_CustomsClearanceMark.InnerText = dr["CustomsClearanceMark"].ToString().Trim();
                                    break;
                                case "Category":
                                    if (dr[i].ToString().Trim() != "") Main_Category.InnerText = dr["Category"].ToString().Trim();
                                    break;
                                case "RelateNumber":
                                    if (dr[i].ToString().Trim() != "") Main_RelateNumber.InnerText = dr["RelateNumber"].ToString().Trim();
                                    break;
                                case "InvoiceType":
                                    Main_InvoiceType.InnerText = dr["InvoiceType"].ToString().Trim();
                                    break;
                                case "GroupMark":
                                    if (dr[i].ToString().Trim() != "") Main_GroupMark.InnerText = dr["GroupMark"].ToString().Trim();
                                    break;
                                case "DonateMark":
                                    Main_DonateMark.InnerText = dr["DonateMark"].ToString().Trim();
                                    break;
                                case "CarrierType":
                                    if (dr[i].ToString().Trim() != "") Main_CarrierType.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "CarrierId1":
                                    if (dr[i].ToString().Trim() != "") Main_CarrierId1.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "CarrierId2":
                                    if (dr[i].ToString().Trim() != "") Main_CarrierId2.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "PrintMark":
                                    Main_PrintMark.InnerText = dr["PrintMark"].ToString().Trim();
                                    break;
                                case "NPOBAN":
                                    if (dr[i].ToString().Trim() != "") Main_NPOBAN.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "RandomNumber":
                                    Main_RandomNumber.InnerText = dr["RandomNumber"].ToString().Trim();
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
                                case "S_RoleRemark":
                                    if (dr[i].ToString().Trim() != "") Seller_RoleRemark.InnerText = dr[i].ToString().Trim();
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
                                case "B_RoleRemark":
                                    if (dr[i].ToString().Trim() != "") Buyer_RoleRemark.InnerText = dr[i].ToString().Trim();
                                    break;
                                case "SalesAmount":
                                    Amount_SalesAmount.InnerText = Convert.ToDecimal(dr[i]).ToString();
                                    break;
                                case "FreeTaxSalesAmount":
                                    Amount_FreeTaxSalesAmount.InnerText = Convert.ToDecimal(dr[i]).ToString();
                                    break;
                                case "ZeroTaxSalesAmount":
                                    Amount_ZeroTaxSalesAmount.InnerText = Convert.ToDecimal(dr[i]).ToString();
                                    break;
                                case "TaxType":
                                    Amount_TaxType.InnerText = dr["TaxType"].ToString().Trim();
                                    break;
                                case "TaxRate":
                                    Amount_TaxRate.InnerText = Convert.ToDecimal(dr[i]).ToString();
                                    break;
                                case "TaxAmount":
                                    Amount_TaxAmount.InnerText = Convert.ToInt64(dr[i]).ToString();
                                    break;
                                case "TotalAmount":
                                    Amount_TotalAmount.InnerText = Convert.ToInt64(dr[i]).ToString();
                                    break;
                                case "DiscountAmount":
                                    if (dr[i].ToString().Trim() != "") Amount_DiscountAmount.InnerText = Convert.ToInt64(dr[i]).ToString();
                                    break;
                                case "OriginalCurrencyAmount":
                                    if (dr[i].ToString().Trim() != "") Amount_OriginalCurrencyAmount.InnerText = Convert.ToDecimal(dr[i]).ToString();
                                    break;
                                case "ExchangeRate":
                                    if (dr[i].ToString().Trim() != "") Amount_ExchangeRate.InnerText = Convert.ToDecimal(dr[i]).ToString();
                                    break;
                                case "Currency":
                                    if (dr[i].ToString().Trim() != "") Amount_Currency.InnerText = dr["Currency"].ToString().Trim();
                                    break;
                            }
                        }
                    }
                    items++;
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

                    ProductItem_Description.InnerText = dr["Description"].ToString().Trim();
                    ProductItem_Quantity.InnerText = Convert.ToDecimal(dr["Quantity"]).ToString();
                    ProductItem_UnitPrice.InnerText = Convert.ToDecimal(dr["UnitPrice"]).ToString();
                    ProductItem_Amount.InnerText = Convert.ToDecimal(dr["Amount"]).ToString();
                    ProductItem_SequenceNumber.InnerText = items.ToString();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        switch (dt.Columns[i].ColumnName)
                        {
                            case "Unit":
                                if (dr[i].ToString().Trim() != "") ProductItem_Unit.InnerText = dr[i].ToString().Trim();
                                break;
                            case "Remark":
                                if (dr[i].ToString().Trim() != "") ProductItem_Remark.InnerText = dr[i].ToString().Trim();
                                break;
                            case "I_RelateNumber":
                                if (dr[i].ToString().Trim() != "") ProductItem_RelateNumber.InnerText = dr[i].ToString().Trim();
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

        public static System.Data.DataColumn CreateDataColumn(string tmp)
        {
            System.Data.DataColumn dc = new System.Data.DataColumn();
            switch (tmp)
            {
                case "InvoiceNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;

                    break;
                case "InvoiceDate":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;
                    
                    break;
                case "InvoiceTime":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 8;
                    
                    break;
                case "CheckNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;
                    
                    break;
                case "BuyerRemark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 1;
                    
                    break;
                case "MainRemark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 200;
                    
                    break;
                case "CustomsClearanceMark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 1;
                    
                    break;
                case "Category":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 2;
                    
                    break;
                case "RelateNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 20;
                    
                    break;
                case "InvoiceType":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 2;
                    
                    break;
                case "GroupMark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 1;
                    
                    break;
                case "DonateMark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 1;
                    
                    break;
                case "CarrierType":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 6;
                    
                    break;
                case "CarrierId1":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 64;
                    
                    break;
                case "CarrierId2":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 64;
                    
                    break;
                case "PrintMark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 1;
                    
                    break;
                case "NPOBAN":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 10;
                    
                    break;
                case "RandomNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 4;
                    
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
                    dc.AllowDBNull = false;
                    dc.MaxLength = 100;
                    
                    break;
                case "S_PersonInCharge":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 30;
                    
                    break;
                case "S_TelephoneNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 26;
                    
                    break;
                case "S_FacsimileNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 26;
                    
                    break;
                case "S_EmailAddress":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 80;
                    
                    break;
                case "S_CustomerNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 20;
                    
                    break;
                case "S_RoleRemark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 40;
                    
                    break;
                case "B_Identifier":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 10;
                    dc.DefaultValue = "0000000000";
                    
                    break;
                case "B_Name":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 60;
                    
                    break;
                case "B_Address":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 100;
                    
                    break;
                case "B_PersonInCharge":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 30;
                    
                    break;
                case "B_TelephoneNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 26;
                    
                    break;
                case "B_FacsimileNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 26;
                    
                    break;
                case "B_EmailAddress":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 80;
                    
                    break;
                case "B_CustomerNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 20;
                    
                    break;
                case "B_RoleRemark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 40;
                    
                    break;
                case "SalesAmount":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int64"));
                    dc.AllowDBNull = false;
                    break;
                case "FreeTaxSalesAmount":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                    dc.AllowDBNull = false;                    
                    break;
                case "ZeroTaxSalesAmount":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                    dc.AllowDBNull = false;
                    break;
                case "TaxType":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int16"));
                    dc.AllowDBNull = false;
                    break;
                case "TaxRate":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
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
                case "DiscountAmount":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int64"));
                    dc.AllowDBNull = true;
                    break;
                case "OriginalCurrencyAmount":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                    dc.AllowDBNull = true;
                    break;
                case "ExchangeRate":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                    dc.AllowDBNull = true;
                    break;
                case "Currency":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 3;
                    
                    break;
                case "Description":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 256;
                    
                    break;
                case "Quantity":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                    dc.AllowDBNull = false;
                    break;
                case "UnitPrice":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                    dc.AllowDBNull = false;
                    break;
                case "Amount":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Double"));
                    dc.AllowDBNull = false;
                    break;
                case "SequenceNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int16"));
                    dc.AllowDBNull = false;
                    break;
                case "Unit":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 6;                    
                    break;
                case "Remark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 40;                    
                    break;
                case "I_RelateNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 20;                    
                    break;
                default:
                    dc = null;
                    break;
            }
            return dc;
        }
      
    }
}
