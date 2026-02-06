using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;
namespace ErpToXml
{
    class JA0101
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
        public partial class Amount
        {

            private long salesAmountField;

            private string taxTypeField;

            private decimal taxRateField;

            private long taxAmountField;

            private long totalAmountField;

            private long discountAmountField;

            private bool discountAmountFieldSpecified;

            private decimal originalCurrencyAmountField;

            private bool originalCurrencyAmountFieldSpecified;

            private decimal exchangeRateField;

            private bool exchangeRateFieldSpecified;

            private string currencyField;

            private bool currencyFieldSpecified;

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
            [System.Xml.Serialization.XmlIgnoreAttribute()]
            public bool DiscountAmountSpecified
            {
                get
                {
                    return this.discountAmountFieldSpecified;
                }
                set
                {
                    this.discountAmountFieldSpecified = value;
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
            [System.Xml.Serialization.XmlIgnoreAttribute()]
            public bool OriginalCurrencyAmountSpecified
            {
                get
                {
                    return this.originalCurrencyAmountFieldSpecified;
                }
                set
                {
                    this.originalCurrencyAmountFieldSpecified = value;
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
            [System.Xml.Serialization.XmlIgnoreAttribute()]
            public bool ExchangeRateSpecified
            {
                get
                {
                    return this.exchangeRateFieldSpecified;
                }
                set
                {
                    this.exchangeRateFieldSpecified = value;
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

            /// <remarks/>
            [System.Xml.Serialization.XmlIgnoreAttribute()]
            public bool CurrencySpecified
            {
                get
                {
                    return this.currencyFieldSpecified;
                }
                set
                {
                    this.currencyFieldSpecified = value;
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

            dc = new System.Data.DataColumn("Description", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 256;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Quantity", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 10;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Unit", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 6;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("UnitPrice", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 12;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Amount", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 12;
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

            dc = new System.Data.DataColumn("SalesAmount", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 12;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxType", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.DefaultValue = "1";
            dc.MaxLength = 1;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxRate", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 5;
            dc.DefaultValue = "0.05";
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TaxAmount", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 12;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("TotalAmount", System.Type.GetType("System.String"));
            dc.AllowDBNull = false;
            dc.MaxLength = 12;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("DiscountAmount", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 12;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("OriginalCurrencyAmount", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 12;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("ExchangeRate", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 6;
            dt.Columns.Add(dc);

            dc = new System.Data.DataColumn("Currency", System.Type.GetType("System.String"));
            dc.AllowDBNull = true;
            dc.MaxLength = 3;
            dt.Columns.Add(dc);
            return dt;
        } 
    }

    class Xa0101
    {
        /// <summary>
        /// 欄位驗證資料
        /// </summary>
        string ver = "A0101";
        
        static string[,] dbfield1 = {
            {"CheckNumber","發票檢查碼","10","@"},
            {"BuyerRemark","買受人註記欄","1","0"},
            {"MainRemark","總備註","200","@"},
            {"CustomsClearanceMark","通關方式註記","1","0"},
            {"Category", "沖帳別","2","@"},          
            {"RelateNumber","發票相關號碼","20","@"},
            {"GroupMark","彙開註記","1","@"},
            {"Attachment","證明附件","50","@"},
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

        static string[,] dbfield2 = {{"InvoiceNumber","發票號碼","10","@"},
            {"InvoiceDate","發票日期","10","@"},
            {"InvoiceTime","發票時間","8","@"},
            {"DonateMark","捐贈註記","1","0"},
            {"InvoiceType", "發票類別","2","0"},          
            {"S_Identifier","賣方統編","10","@"},
            {"S_Name","賣方名稱","60","@"},
            {"B_Identifier","買方統編","10","@"},
            {"B_Name","買方名稱","60","@"},
            {"SalesAmount","銷售額合計","10","0"},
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

        /// <summary>
        /// 設定 Excel 欄位屬性
        /// </summary>
        /// <param name="value">欄位名稱</param>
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
            if(!hasok)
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
        /// 必要欄位驗證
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
        /// 資料內容型態驗證
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        
        public static string CheckDbFields(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder();
                foreach(DataRow dr in dt.Rows)
                {
                    string InvoiceNumber = "", SequenceNumber = "",msg="";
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
                                    if (!MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString().Trim())) msg += tmp + "->發票號碼格式錯誤,";
                                }
                                break;
                            case "InvoiceDate":
                                string tmp1 = dr[tmp].ToString().Trim();
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->發票日期長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim())) msg += tmp + "->發票日期格式錯誤,";
                                }
                                break;
                            case "InvoiceTime":
                                string tre = dr[tmp].ToString().Trim();
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票時間不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票時間長度錯誤,";
                                    if (!MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim())) msg += tmp + "->發票時間格式錯誤,";
                                }
                                break;
                            case "CheckNumber":
                                if (dr[tmp].ToString().Trim() != ""&& dr[tmp].ToString().Trim().Length > 10) msg += tmp + "->發票檢查碼長度錯誤,";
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
                            case "Attachment":
                                if (dr[tmp].ToString().Trim() != "")
                                {
                                    //if(Convert.ToBase64CharArray(dr[tmpAttachment"]). >1) msg +=tmp+"->買受人簽署適用稅率長度錯誤,";
                                    //if(!BondedAreaConfirm.Contains(dr[tmpBondedAreaConfirm"].ToString().Trim())) msg +=tmp+"->買受人簽署適用稅率格式錯誤,";
                                }
                                break;
                            case "S_Identifier":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統編不得空白,";
                                else
                                {
                                    if (dr[tmp].ToString().Trim().Length < 8 || dr[tmp].ToString().Trim().Length > 10) msg += tmp + "->賣方統編長度錯誤,";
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
                                    if (dr[tmp].ToString().Trim().Length < 8 || dr[tmp].ToString().Trim().Length > 10) msg += tmp + "->買方統編長度錯誤,";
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
                            case "SequenceNumber":
                                if (dr[tmp].ToString().Trim() == "") msg += tmp + "->明細排列序號不得空白,";
                                else if (dr[tmp].ToString().Trim().Length > 3) msg += tmp + "->明細排列序號長度錯誤,";
                                else if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->明細排列序號格式錯誤,";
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
                    if (msg != "") errormsg.AppendLine(DateTime.Now.ToString()+"  "+ InvoiceNumber + "[" + SequenceNumber + "] : " + msg);
            }
            return errormsg.ToString();
        }
        
        public string CheckDbField(System.Data.DataTable dt)
        {
            System.Text.StringBuilder errormsg = new StringBuilder();
            foreach (DataRow dr in dt.Rows)
            {
                string InvoiceNumber = "", SequenceNumber = "", msg = "";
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
                                if (!MigInfo.datainfo.CkInvoiceNumber(dr[tmp].ToString().Trim())) msg += tmp + "->發票號碼格式錯誤,";
                            }
                            break;
                        case "InvoiceDate":
                            string tmp1 = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票日期不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 10) msg += tmp + "->發票日期長度錯誤,";
                                if (!MigInfo.datainfo.CkIsDate(dr[tmp].ToString().Trim())) msg += tmp + "->發票日期格式錯誤,";
                            }
                            break;
                        case "InvoiceTime":
                            string tre = dr[tmp].ToString().Trim();
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->發票時間不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length != 8) msg += tmp + "->發票時間長度錯誤,";
                                if (!MigInfo.datainfo.CkIsTime(dr[tmp].ToString().Trim())) msg += tmp + "->發票時間格式錯誤,";
                            }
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
                        case "Attachment":
                            if (dr[tmp].ToString().Trim() != "")
                            {
                                //if(Convert.ToBase64CharArray(dr[tmpAttachment"]). >1) msg +=tmp+"->買受人簽署適用稅率長度錯誤,";
                                //if(!BondedAreaConfirm.Contains(dr[tmpBondedAreaConfirm"].ToString().Trim())) msg +=tmp+"->買受人簽署適用稅率格式錯誤,";
                            }
                            break;
                        case "S_Identifier":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->賣方統編不得空白,";
                            else
                            {
                                if (dr[tmp].ToString().Trim().Length < 8 || dr[tmp].ToString().Trim().Length > 10) msg += tmp + "->賣方統編長度錯誤,";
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
                                if (dr[tmp].ToString().Trim().Length < 8 || dr[tmp].ToString().Trim().Length > 10) msg += tmp + "->買方統編長度錯誤,";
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
                        case "SequenceNumber":
                            if (dr[tmp].ToString().Trim() == "") msg += tmp + "->明細排列序號不得空白,";
                            else if (dr[tmp].ToString().Trim().Length > 3) msg += tmp + "->明細排列序號長度錯誤,";
                            else if (!MigInfo.datainfo.CkIsInt(dr[tmp].ToString().Trim())) msg += tmp + "->明細排列序號格式錯誤,";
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
                if (msg != "") errormsg.AppendLine(DateTime.Now.ToString() + "  " + InvoiceNumber + "[" + SequenceNumber + "] : " + msg);
            }
            return errormsg.ToString();
        }
 
        /// <summary>
        /// DATATEBLE 轉 XML
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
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
                            xdoc.Save(ver + "_"+invtemp + ".xml");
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
                                    Main_InvoiceDate.InnerText =dr[i].ToString().Trim();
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
                                //case "Attachment":
                                //    bc.Attachment = dr["Attachment"].ToString().Trim();
                                //    break;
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
                                    Amount_SalesAmount.InnerText = Convert.ToInt64(dr[i]).ToString();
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
                    ProductItem_SequenceNumber.InnerText =items.ToString();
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
                foreach(string li in Li)
                {
                    if(invtemp==li)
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
                    dc.AllowDBNull = true;
                    dc.MaxLength = 10;
                    break;
                case "BuyerRemark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 1;
                    break;
                case "MainRemark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 200;
                    break;
                case "CustomsClearanceMark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 1;
                    break;
                case "Category":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 2;
                    break;
                case "RelateNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 20;
                    break;
                case "InvoiceType":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 2;
                    break;
                case "GroupMark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 1;
                    break;
                case "DonateMark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = false;
                    dc.MaxLength = 1;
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
                case "S_RoleRemark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 40;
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
                case "B_RoleRemark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 40;
                    break;
                case "SalesAmount":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.Int64"));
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
                    dc.AllowDBNull = true;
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
                    dc.AllowDBNull = true;
                    dc.MaxLength = 6;
                    break;
                case "Remark":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 40;
                    break;
                case "I_RelateNumber":
                    dc = new System.Data.DataColumn(tmp, System.Type.GetType("System.String"));
                    dc.AllowDBNull = true;
                    dc.MaxLength = 20;
                    break;
                default:
                    dc = null;
                    break;
            }
            return dc;
        }
        
        /// <summary>
        /// SQLdatatable轉換 XMLdatatable
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static DataTable SqltableToDatatable(DataTable dt)
        {
            DataTable copydt = new DataTable();
            if (dt != null && dt.Rows.Count > 0)
            {

                foreach (DataColumn dc in dt.Columns)
                {
                    DataColumn ndc = Xa0101.CreateDataColumn(dc.ColumnName);
                    if (ndc != null) copydt.Columns.Add(ndc);
                }
            }
            foreach (DataRow dr in dt.Rows)
            {
                DataRow cpydr = copydt.NewRow();
                foreach (DataColumn dcc in copydt.Columns)
                {
                    cpydr[dcc.ColumnName] = dr[dcc.ColumnName];
                }
                copydt.Rows.Add(cpydr);
            }
            return copydt;
        }
    }
}
