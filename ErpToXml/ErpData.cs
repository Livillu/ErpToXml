using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErpToXml
{
    class ErpData
    {
        public static DataTable GetMigTable(string sqlwhere)
        {
            DataTable dt = null;
            switch(MigInfo.config.formnowmig)
            {
                case "A0101":
                case "A0401":
                    dt = A0101(sqlwhere);
                    break;
                case "A0102":
                    dt = A0102(sqlwhere);
                    break;
                case "A0201":
                case "A0501":
                case "C0501":
                    dt = A0201Tmp(sqlwhere);
                    break;
                case "A0202":
                    dt = A0202Tmp(sqlwhere);
                    break;
                case "A0301":
                case "A0601":
                    dt = A0301Tmp(sqlwhere);
                    break;
                case "A0302":
                    dt = A0302Tmp(sqlwhere);
                    break;
                case "D0401":
                case "B0401":
                case "B0101":
                    dt = B0101(sqlwhere,"1");
                    break;
                case "B0102":
                    dt = B0102Tmp(sqlwhere);
                    break;
                case "B0501":
                case "D0501":
                case "B0201":
                    dt = B0201Tmp(sqlwhere);
                    break;
                case "B0202":
                    dt = B0202Tmp(sqlwhere);
                    break;              
            }
            return dt;
        }
        public static DataTable GetMigTable(string sqlwhere, string AllowanceType)
        {
            DataTable dt = null;
            switch (MigInfo.config.formnowmig)
            {
                case "A0101":
                case "A0401":
                    dt = A0101(sqlwhere);
                    break;
                case "A0102":
                    dt = A0102(sqlwhere);
                    break;
                case "A0201":
                case "A0501":
                case "C0501":
                    dt = A0201Tmp(sqlwhere);
                    break;
                case "A0202":
                    dt = A0202Tmp(sqlwhere);
                    break;
                case "A0301":
                case "A0601":
                    dt = A0301Tmp(sqlwhere);
                    break;
                case "A0302":
                    dt = A0302Tmp(sqlwhere);
                    break;
                case "D0401":
                case "B0401":
                case "B0101":
                    dt = B0101(sqlwhere,"1");
                    break;
                case "B0102":
                    dt = B0102Tmp(sqlwhere);
                    break;
                case "B0501":
                case "D0501":
                case "B0201":
                    dt = B0201Tmp(sqlwhere);
                    break;
                case "B0202":
                    dt = B0202Tmp(sqlwhere);
                    break;
            }
            return dt;
        }
        public static DataTable A0101_Master(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TG014 InvoiceNumber,TG004,TG007 B_name,");
            sql.AppendLine("CASE TG015 WHEN '' THEN '0000000000' ELSE TG015 END B_Identifier,");
            sql.AppendLine("TG021 InvoiceDate,CONVERT(bigint,TG033) qutys,");
            sql.AppendLine("CONVERT(bigint,TG045) SalesAmount,CONVERT(bigint,TG046) TaxAmount");
            sql.AppendLine("FROM COPTG WHERE TG023='Y' AND TG014<>''  AND TG021 LIKE '" + wheresql+"%'");//AND (TG021 BETWEEN '20170201' AND '20170301')");
            sql.AppendLine("ORDER BY TG014");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }        
        public static DataTable B0101_Master(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TI014 AllowanceNumber,TI021 Name,TI014 OriginalInvoiceNumber,TI038 TaxAmount,TI037 TotalAmount ");
            sql.AppendLine("FROM [dbo].[COPTI] ");
            sql.AppendLine("WHERE TI017<>'' AND TI003 LIKE '" + wheresql+"%' ");
            sql.AppendLine("ORDER BY TI002");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable A0101_Taital(string InvoiceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TH003 SequenceNumber,TH004,TH005 Description,TH008 Quantity,");
            sql.AppendLine("TH009 Unit,TH018 Remark,TH012 UnitPrice,TH013 Amount,TH037,");
            sql.AppendLine("TH038 FROM COPTH ");
            sql.AppendLine("INNER JOIN COPTG ON COPTG.TG001=COPTH.TH001 AND  COPTG.TG002=COPTH.TH002 ");
            sql.AppendLine("WHERE TH020='Y' AND TG014 ='" + InvoiceNumber + "'");
            sql.AppendLine("ORDER BY TG014,COPTH.TH003");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable A0101(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 InvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,'08:00:00' as InvoiceTime,");
            sql.AppendLine("ML007 S_Identifier,ML003 S_Name,ML012 S_Address,ML009 S_PersonInCharge,ML005 S_TelephoneNumber,ML006 S_FacsimileNumber,");
            sql.AppendLine("'' S_EmailAddress,COPTG.TG004 S_CustomerNumber,'' as S_RoleRemark,CASE TG015 WHEN '' THEN '0000000000' ELSE TG015 END B_Identifier,");
            sql.AppendLine("COPTG.TG007 B_Name,MA025 B_Address,MA004 B_PersonInCharge,MA006 B_TelephoneNumber,MA008 B_FacsimileNumber,");
            sql.AppendLine("MA009 B_EmailAddress,COPTG.TG004 B_CustomerNumber,'' as B_RoleRemark,'' as CheckNumber,'' as BuyerRemark,");
            sql.AppendLine("'' as MainRemark,COPTG.TG031 CustomsClearanceMark,'' as Category,'' as RelateNumber,");
            sql.AppendLine("'07' InvoiceType,");
            sql.AppendLine("'' as GroupMark,'0' as DonateMark,'' as Attachment,COPTH.TH005 Description,convert(decimal(18,2),COPTH.TH008) Quantity,");
            sql.AppendLine("COPTH.TH009 Unit,SUBSTRING(TH003,2,3) SequenceNumber,convert(decimal(18,2),COPTH.TH012) UnitPrice,convert(decimal(18,2),COPTH.TH013) Amount,");
            sql.AppendLine("COPTH.TH006 Remark,");
            sql.AppendLine("'' as I_RelateNumber,CONVERT(bigint,TG045) SalesAmount,'0.05' TaxRate,CONVERT(bigint,TG046) TaxAmount,CONVERT(bigint,(TG045+TG046)) TotalAmount,");
            sql.AppendLine("CASE COPTG.TG017 WHEN '1' THEN '1' WHEN '2' THEN '1' WHEN '3' THEN '2' WHEN '4' THEN '3' END TaxType,");
            sql.AppendLine("CONVERT(bigint,TG052) DiscountAmount,convert(numeric(18,3),TG013) OriginalCurrencyAmount,convert(decimal(18,3),TG012) ExchangeRate,'TWD' Currency FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPTH ON COPTG.TG001 = COPTH.TH001 AND COPTG.TG002 = COPTH.TH002 ");
            sql.AppendLine("LEFT JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE TG014 IN(" + wheresql+")");
            sql.AppendLine(" ORDER BY TG014,COPTH.TH003");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable A0102(string InvoiceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 InvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,");
            sql.AppendLine("COPTG.TG015 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) ReceiveDate,");
            sql.AppendLine("CONVERT(CHAR(8), GETDATE(), 108) ReceiveTime,TG020 Remark FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE TG014 IN(" + InvoiceNumber + ") ");
            sql.AppendLine("ORDER BY TG014");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable B0101(string AllowanceNumber,string AllowanceType)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TI014 AllowanceNumber,SUBSTRING(TI003, 1, 4)+'/'+SUBSTRING(TI003, 5, 2)+'/'+SUBSTRING(TI003, 7, 2) as AllowanceDate,");
            sql.AppendLine("ML007 S_Identifier,ML003 S_Name,ML012 S_Address,ML009 S_PersonInCharge,ML005 S_TelephoneNumber,ML006 S_FacsimileNumber,");
            sql.AppendLine("'' S_EmailAddress,TI004 S_CustomerNumber,CASE TI015 WHEN '' THEN '0000000000' ELSE TI015 END B_Identifier,");
            sql.AppendLine("TI021 B_Name,MA025 B_Address,MA004 B_PersonInCharge,MA006 B_TelephoneNumber,MA008 B_FacsimileNumber,");
            sql.AppendLine("MA009 B_EmailAddress,TI004 B_CustomerNumber," + AllowanceType + " AllowanceType,'' Attachment,");
            sql.AppendLine("SUBSTRING(TI017, 1, 4)+'/'+SUBSTRING(TI017, 5, 2)+'/'+SUBSTRING(TI017, 7, 2) as  OriginalInvoiceDate,");
            sql.AppendLine("TI014 OriginalInvoiceNumber,TJ005 OriginalDescription,TJ007 Quantity,TJ008 Unit,TJ011 UnitPrice,TJ033 Amount,");
            sql.AppendLine("CONVERT(bigint,TJ034) Tax,'001' AllowanceSequenceNumber,1 TaxType,CONVERT(bigint,TI038) TaxAmount,CONVERT(bigint,TI037) TotalAmount FROM [dbo].[COPTI] a ");
            sql.AppendLine("INNER JOIN [dbo].[COPTJ] b ON a.TI001=b.TJ001 AND  a.TI002=b.TJ002 ");
            sql.AppendLine("INNER JOIN CMSML ON a.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPMA ON TI004=MA001 ");
            sql.AppendLine("WHERE TI014 IN(" + AllowanceNumber + ") ");
            sql.AppendLine("ORDER BY TI002");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable A0201()
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT TOP 100 TG001,TG002,TG030,TG023,");
            sql.AppendLine("TG098 CancelInvoiceNumber,");
            sql.AppendLine("TG021 InvoiceDate,");
            sql.AppendLine("TG015 BuyerId,");
            sql.AppendLine("ML007 SellerId,");
            sql.AppendLine("TG102 CancelDate,");
            sql.AppendLine("'17:00:00' CancelTime ,");
            sql.AppendLine("TG105 CancelReason,");
            sql.AppendLine("'' ReturnTaxDocumentNumber,");
            sql.AppendLine("TG020 Remark ");
            sql.AppendLine("FROM [dbo].[COPTG] ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("WHERE TG030='Y';");
            
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable A0201Tmp(string InvoiceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 CancelInvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,");
            sql.AppendLine("COPTG.TG015 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) CancelDate,");
            sql.AppendLine("CONVERT(CHAR(8), GETDATE(), 108) CancelTime,'發票開錯了' CancelReason,'AC02145502' ReturnTaxDocumentNumber,TG020 Remark FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE TG014 IN(" + InvoiceNumber + ") ");
            sql.AppendLine("ORDER BY TG014");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }        
        public static DataTable A0202Tmp(string InvoiceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 CancelInvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,");
            sql.AppendLine("COPTG.TG015 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) CancelDate,");
            sql.AppendLine("CONVERT(CHAR(8), GETDATE(), 108) CancelTime,TG020 Remark FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE TG014 IN(" + InvoiceNumber + ") ");
            sql.AppendLine("ORDER BY TG014");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows) dt.Load(sdr);
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable A0301Tmp(string InvoiceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 RejectInvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,");
            sql.AppendLine("'08:00:00' as InvoiceTime,COPTG.TG015 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) RejectDate,");
            sql.AppendLine("CONVERT(CHAR(8), GETDATE(), 108) RejectTime,'不爽退回拒收發票號碼' RejectReason,TG020 Remark FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE TG014 IN(" + InvoiceNumber + ") ");
            sql.AppendLine("ORDER BY TG014");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows) dt.Load(sdr);
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable A0302Tmp(string InvoiceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 RejectInvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,");
            sql.AppendLine("'08:00:00' as InvoiceTime,COPTG.TG015 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) RejectDate,");
            sql.AppendLine("CONVERT(CHAR(8), GETDATE(), 108) RejectTime,TG020 Remark FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE TG014 IN(" + InvoiceNumber + ") ");
            sql.AppendLine("ORDER BY TG014");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows) dt.Load(sdr);
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable C0701Tmp(string InvoiceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 VoidInvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,");
            sql.AppendLine("COPTG.TG015 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) VoidDate,");
            sql.AppendLine("CONVERT(CHAR(8), GETDATE(), 108) VoidTime,'就是要註銷怎樣' VoidReason,TG020 Remark FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE TG014 IN(" + InvoiceNumber + ") ");
            sql.AppendLine("ORDER BY TG014");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows) dt.Load(sdr);
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable B0102Tmp(string AllowanceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TI001+TI002 AllowanceNumber,SUBSTRING(TI003, 1, 4)+'/'+SUBSTRING(TI003, 5, 2)+'/'+SUBSTRING(TI003, 7, 2) as AllowanceDate,");
            sql.AppendLine("TI015 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) ReceiveDate,CONVERT(CHAR(8), GETDATE(), 108)ReceiveTime,1 AllowanceType,");
            sql.AppendLine("'折讓證明單接收確認通知' Remark FROM [dbo].[COPTI] ");
            sql.AppendLine("INNER JOIN CMSML ON COPTI.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("WHERE TI001+TI002 IN(" + AllowanceNumber + ") ");
            sql.AppendLine("ORDER BY TI002");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable B0201Tmp(string AllowanceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TG014 CancelAllowanceNumber,SUBSTRING(TG003, 1, 4)+'/'+SUBSTRING(TG003, 5, 2)+'/'+SUBSTRING(TG003, 7, 2) as AllowanceDate,");
            sql.AppendLine("MA010 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) CancelDate,CONVERT(CHAR(8), GETDATE(), 108) CancelTime,'誤開折讓證明' CancelReason,");
            sql.AppendLine("'折讓證明作廢' Remark FROM [dbo].[COPTG] ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPMA ON COPTG.TG004 = COPMA.MA001 ");
            sql.AppendLine("WHERE TG014 IN(" + AllowanceNumber + ") ");
            sql.AppendLine("ORDER BY TG002");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable B0202Tmp(string AllowanceNumber)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TI001+TI002 CancelAllowanceNumber,SUBSTRING(TI003, 1, 4)+'/'+SUBSTRING(TI003, 5, 2)+'/'+SUBSTRING(TI003, 7, 2) as AllowanceDate,");
            sql.AppendLine("TI015 BuyerId,ML007 SellerId,convert(char(10), GETDATE(), 111) CancelDate,CONVERT(CHAR(8), GETDATE(), 108) CancelTime,");
            sql.AppendLine("'折讓證明確認' Remark FROM [dbo].[COPTI] ");
            sql.AppendLine("INNER JOIN CMSML ON COPTI.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("WHERE TI001+TI002 IN(" + AllowanceNumber + ") ");
            sql.AppendLine("ORDER BY TI002");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable B0201()
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable A0102()
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 InvoiceNumber,");
            sql.AppendLine("SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,");
            sql.AppendLine("COPTG.TG015 BuyerId,ML007 SellerId,'2017/09/19' as ReceiveDate,'08:00:00' as ReceiveTime ");
            sql.AppendLine("FROM COPTG INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("LEFT JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE LEN(TG014)=10 AND TG023='Y' AND TG014 BETWEEN 'MS45284391' AND 'MS45284398' ");
            sql.AppendLine("ORDER BY TG014");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable C0401Tmp(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COPTG.TG014 InvoiceNumber,SUBSTRING(COPTG.TG021, 1, 4)+'/'+SUBSTRING(COPTG.TG021, 5, 2)+'/'+SUBSTRING(COPTG.TG021, 7, 2) as InvoiceDate,'08:00:00' as InvoiceTime,");
            sql.AppendLine("ML007 S_Identifier,ML003 S_Name,ML012 S_Address,ML009 S_PersonInCharge,ML005 S_TelephoneNumber,ML006 S_FacsimileNumber,");
            sql.AppendLine("'' S_EmailAddress,COPTG.TG004 S_CustomerNumber,'' as S_RoleRemark,'0000000000' B_Identifier,");
            sql.AppendLine("'0000000000' B_Name,'' as CheckNumber,'' as BuyerRemark,0 FreeTaxSalesAmount,0.00 ZeroTaxSalesAmount,");
            sql.AppendLine("'' as MainRemark,COPTG.TG031 CustomsClearanceMark,'' as Category,'' as RelateNumber,");
            sql.AppendLine("'07' InvoiceType,'' CarrierId1,'' CarrierId2,'Y' PrintMark,'' NPOBAN,");
            sql.AppendLine("'' as GroupMark,'0' as DonateMark,'' as CarrierType,COPTH.TH005 Description,convert(decimal(18,2),COPTH.TH008) Quantity,");
            sql.AppendLine("COPTH.TH009 Unit,SUBSTRING(TH003, 2, 3) SequenceNumber,convert(decimal(18,2),COPTH.TH012) UnitPrice,convert(decimal(18,2),COPTH.TH013) Amount,");
            sql.AppendLine("round(rand((ABS(CAST(NEWID() AS binary(8)) %10000))),4)*10000 RandomNumber,COPTH.TH006 Remark,");
            sql.AppendLine("'' as I_RelateNumber,CONVERT(bigint,TG045) SalesAmount,'0.05' TaxRate,CONVERT(bigint,TG046) TaxAmount,CONVERT(bigint,(TG045+TG046)) TotalAmount,");
            sql.AppendLine("CASE COPTG.TG017 WHEN '1' THEN '1' WHEN '2' THEN '1' WHEN '3' THEN '2' WHEN '4' THEN '3' END TaxType,");
            sql.AppendLine("CONVERT(bigint,TG052) DiscountAmount,convert(numeric(18,3),TG013) OriginalCurrencyAmount,convert(decimal(18,3),TG012) ExchangeRate,'TWD' Currency FROM COPTG ");
            sql.AppendLine("INNER JOIN CMSML ON COPTG.COMPANY = CMSML.COMPANY ");
            sql.AppendLine("INNER JOIN COPTH ON COPTG.TG001 = COPTH.TH001 AND COPTG.TG002 = COPTH.TH002 ");
            sql.AppendLine("LEFT JOIN COPMA ON TG004=MA001 ");
            sql.AppendLine("WHERE COPTG.TG014 IN(" + wheresql+")");
            sql.AppendLine(" ORDER BY TG014,COPTH.TH003");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable E0402Tmp(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT MB001 HeadBan,MB001 BranchBan,7 InvoiceType,");
            sql.AppendLine("CONVERT(INT,MB003)-191100 YearMonth,SUBSTRING(MB006,1,2) InvoiceTrack,");
            sql.AppendLine("CASE MB008 WHEN '' THEN CONVERT(char(8),CONVERT(INT ,SUBSTRING(MB006,3,8))) ");
            sql.AppendLine("ELSE CONVERT(char(8),CONVERT(INT ,SUBSTRING(MB008,3,8))+1) END InvoiceBeginNo,");
            sql.AppendLine("SUBSTRING(MB007,3,8)InvoiceEndNo FROM [dbo].[TAXMB] ");
            sql.AppendLine("WHERE MB008<>MB007 AND MB006 IN(" + wheresql + ") ORDER BY MB006");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable E0402_Master(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT MB001 BranchBan,MB006 InvoiceBeginNo,MB007 InvoiceEndNo,CONVERT(INT,MB003)-191100 YearMonth,");
            sql.AppendLine("CASE MB008 WHEN '' THEN CONVERT(INT ,SUBSTRING(MB007,3,8))-CONVERT(INT ,SUBSTRING(MB006,3,8)) +1 ");
            sql.AppendLine("ELSE CONVERT(INT ,SUBSTRING(MB007,3,8))-CONVERT(INT ,SUBSTRING(MB008,3,8)) END InvoiceCounts ");
            sql.AppendLine("FROM [dbo].[TAXMB] WHERE MB008<>MB007 AND (MB002 LIKE '" + wheresql + "%' OR MB003 LIKE '" + wheresql + "%') ORDER BY MB006");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable E0401_Master(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT Invoice_Id,HeadBan,BranchBan,YearMonth,InvoiceTrack+InvoiceBeginNo InvoiceBeginNo,");
            sql.AppendLine("InvoiceTrack+InvoiceEndNo InvoiceEndNo ");
            sql.AppendLine("FROM user_invoicemaster WHERE YearMonth LIKE '" + wheresql + "%' ORDER BY InvoiceBeginNo");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        public static DataTable E0401Tmp(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT a.HeadBan,a.BranchBan,a.InvoiceType,a.YearMonth,a.InvoiceTrack,a.InvoiceBeginNo,");
            sql.AppendLine("a.InvoiceEndNo,b.InvoiceBeginNo I_InvoiceBeginNo,b.InvoiceEndNo I_InvoiceEndNo,b.InvoiceBooklet ");
            sql.AppendLine("FROM user_invoicemaster a ");
            sql.AppendLine("INNER JOIN user_invoicedetail b on a.Invoice_Id=b.Invoice_Id ");
            sql.AppendLine("WHERE a.Invoice_Id=" + wheresql + " ORDER BY a.BranchBan");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        //每日漏上傳檢查
        public static DataTable DataAnsys1(string wheresql)
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TML.STATUS, COUNT(*) FROM TURNKEY_MESSAGE_LOG TML ");
            sql.AppendLine("WHERE TML.MESSAGE_TYPE = 'A0101' AND TML.MESSAGE_DTS >= '" + wheresql + "000000000' AND TML.INVOICE_IDENTIFIER LIKE '%" + wheresql + "'; ");
            sql.AppendLine("GROUP BY(TML.STATUS);");           
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        //每日ERROR檢查
        public static DataTable DataAnsys2()
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT EVENTDTS,PARTY_ID,SEQNO,SUBSEQNO,ERRORCODE,UUID,INFORMATION1,INFORMATION2,");
            sql.AppendLine("INFORMATION3,MESSAGE1,MESSAGE2,MESSAGE3,MESSAGE4,MESSAGE5,MESSAGE6 FROM TURNKEY_SYSEVENT_LOG ");
            sql.AppendLine("WHERE TURNKEY_SYSEVENT_LOG.UUID=(SELECT TURNKEY_MESSAGE_LOG.UUID FROM TURNKEY_MESSAGE_LOG WHERE TURNKEY_MESSAGE_LOG.STATUS='E') ");
            sql.AppendLine("OR TURNKEY_SYSEVENT_LOG.SEQNO+TURNKEY_SYSEVENT_LOG.SUBSEQNO=(SELECT TURNKEY_MESSAGE_LOG.SEQNO+TURNKEY_MESSAGE_LOG.SUBSEQNO FROM TURNKEY_MESSAGE_LOG WHERE TURNKEY_MESSAGE_LOG.STATUS='E')");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
        //每日ERROR檢查
        public static DataTable DataAnsys3()
        {
            DataTable dt = new DataTable();
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TURNKEY_SYSEVENT_LOG.EVENTDTS,TURNKEY_SYSEVENT_LOG.PARTY_ID,TURNKEY_SYSEVENT_LOG.ERRORCODE,");
            sql.AppendLine("TURNKEY_SYSEVENT_LOG.INFORMATION1,TURNKEY_SYSEVENT_LOG.INFORMATION2,TURNKEY_SYSEVENT_LOG.INFORMATION3,");
            sql.AppendLine("TURNKEY_SYSEVENT_LOG.MESSAGE1,TURNKEY_SYSEVENT_LOG.MESSAGE2,TURNKEY_SYSEVENT_LOG.MESSAGE3,");
            sql.AppendLine("TURNKEY_SYSEVENT_LOG.MESSAGE4,TURNKEY_SYSEVENT_LOG.MESSAGE5,TURNKEY_SYSEVENT_LOG.MESSAGE6,");
            sql.AppendLine("TURNKEY_MESSAGE_LOG.SEQNO,TURNKEY_MESSAGE_LOG.SUBSEQNO,TURNKEY_MESSAGE_LOG.MESSAGE_TYPE,");
            sql.AppendLine("TURNKEY_MESSAGE_LOG.CATEGORY_TYPE,TURNKEY_MESSAGE_LOG.PROCESS_TYPE,TURNKEY_MESSAGE_LOG.FROM_PARTY_ID,");
            sql.AppendLine("TURNKEY_MESSAGE_LOG.TO_PARTY_ID,TURNKEY_MESSAGE_LOG.MESSAGE_DTS,TURNKEY_MESSAGE_LOG.CHARACTER_COUNT,");
            sql.AppendLine("TURNKEY_MESSAGE_LOG.STATUS,TURNKEY_MESSAGE_LOG.IN_OUT_BOUND,TURNKEY_MESSAGE_LOG.FROM_ROUTING_ID,");
            sql.AppendLine("TURNKEY_MESSAGE_LOG.TO_ROUTING_ID,TURNKEY_MESSAGE_LOG.INVOICE_IDENTIFIER,TURNKEY_MESSAGE_LOG.UUID ");
            sql.AppendLine("FROM dbo.TURNKEY_SYSEVENT_LOG ");
            sql.AppendLine("LEFT JOIN dbo.TURNKEY_MESSAGE_LOG ON (dbo.TURNKEY_MESSAGE_LOG.SEQNO = dbo.TURNKEY_SYSEVENT_LOG.SEQNO AND dbo.TURNKEY_MESSAGE_LOG.SUBSEQNO = dbo.TURNKEY_SYSEVENT_LOG.SUBSEQNO) OR (dbo.TURNKEY_MESSAGE_LOG.UUID = dbo.TURNKEY_SYSEVENT_LOG.UUID) ");
            sql.AppendLine("WHERE TURNKEY_MESSAGE_LOG.STATUS='E'");
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql.ToString(), cn);
            cmd.Connection.Open();
            System.Data.SqlClient.SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.HasRows)
            {
                dt.Load(sdr);
            }
            else dt = null;
            cmd.Connection.Close();
            return dt;
        }
     
    }
}
