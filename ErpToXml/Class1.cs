using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErpToXml
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:GEINV:eInvoiceMessage:A0101:3.1")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:GEINV:eInvoiceMessage:A0101:3.1", IsNullable = false)]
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
        [System.Xml.Serialization.XmlArrayItemAttribute("ProductItem", IsNullable = false)]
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

    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "urn:GEINV:eInvoiceMessage:A0101:3.1")]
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
        [System.Xml.Serialization.XmlElementAttribute(DataType = "base64Binary")]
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

    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "urn:GEINV:eInvoiceMessage:A0101:3.1")]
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

    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "urn:GEINV:eInvoiceMessage:A0101:3.1")]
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

    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "urn:GEINV:eInvoiceMessage:A0101:3.1")]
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

    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "urn:GEINV:eInvoiceMessage:A0101:3.1")]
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
