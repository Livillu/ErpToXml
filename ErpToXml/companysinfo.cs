using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErpToXml
{
    public class companysinfo
    {
        public string S_Identifier = "";
        public string S_Name = "";
        public string S_Address = "";
        public string S_PersonInCharge = "";
        public string S_TelephoneNumber = "";
        public string S_FacsimileNumber = "";
        public string S_EmailAddress = "";
        public string S_CustomerNumber = "";
        public string S_RoleRemark = "";
        public string BuyerRemarkEnum(string val)
        {
            string temp="";
            return temp;
        }
        public string CustomsClearanceMarkEnum(string val)
        {
            string temp = "";
            return temp;
        }
        public string InvoiceTypeEnum(string val)
        {
            string temp = "";
            return temp;
        }
        public string DonateMarkEnum(string val)
        {
            string temp = "";
            return temp;
        }
        public string TaxTypeEnum(string val)
        {
            string temp = "";
            return temp;
        }
        public string CurrencyCodeEnum(string val)
        {
            string temp = "";
            return temp;
        }
        public void GetCompanys(string tmp)
        {
            switch(tmp)
            { 
                case "DS02" :
                    S_Identifier = "53797049";
                    S_Name = "沛鑫包裝科技股份有限公司新竹分公司";
                    S_Address = "新竹縣新豐鄉埔和村埔頂18鄰465-1號";
                    S_PersonInCharge = "張秀琴";
                    S_TelephoneNumber = "03-5686478";
                    S_FacsimileNumber = "03-5686821";
                    S_EmailAddress = "dasesing@dasesing.com";
                    S_CustomerNumber = "";
                    S_RoleRemark = "";
                break;
                case "PS":
                    S_Identifier = "22916864";
                    S_Name = "沛鑫包裝科技股份有限公司";
                    S_Address = "嘉義縣水上鄉中庄村1鄰111-11號";
                    S_PersonInCharge = "黃福全";
                    S_TelephoneNumber = "05-2891306";
                    S_FacsimileNumber = "05-2891212";
                    S_EmailAddress = "dasesing@dasesing.com";
                    S_CustomerNumber = "";
                    S_RoleRemark = "";
                break;
            }
        }
    }
    
    public class datatools
    {
        public static string BuyerRemark = "1234";
        public static string InvoiceType = "01,02,03,04,05,06,07,08";
        public static string CustomsClearanceMark = "12";
        public static string BondedAreaConfirm = "123";
        public static string TaxType = "12349";
        public static string AllowanceType = "12";
        public static string PrintMark = "YN";


        public static string con = "Data Source=ERP;Initial Catalog=PS;Persist Security Info=True;User ID=sa;Password=1234_DS";
        public static string con1 = "Data Source=ERP;Initial Catalog=einvTurnkey;Persist Security Info=True;User ID=turnkey;Password=livillu";
        public static bool CkIsCurrency(string value)
        {
            bool isok = false;
            string[,] CurrencyCode =
            {
                {"AED","United Arab Emirates, Dirhams"},
                {"AFN","Afghanistan, Afghanis"},
                {"ALL","Albania, Leke"},
                {"AMD","Armenia, Drams"},
                {"ANG","Netherlands Antilles, Guilders (also called Florins)"},
                {"AOA","Angola, Kwanza"},
                {"ARS","Argentina, Pesos"},
                {"AUD","Australia, Dollars"},
                {"AWG","Aruba, Guilders (alsocalled Florins)"},
                {"AZN","Azerbaijan, New Manats"},
                {"BAM","Bosnia and Herzegovina, Convertible Marka"},
                {"BBD","Barbados, Dollars"},
                {"BDT","Bangladesh, Taka"},
                {"BGN","Bulgaria, Leva"},
                {"BHD","Bahrain, Dinars"},
                {"BIF","Burundi, Francs"},
                {"BMD","Bermuda, Dollars"},
                {"BND","Brunei Darussalam, Dollars"},
                {"BOB","Bolivia, Bolivianos"},
                {"BRL","Brazil, Brazil Real"},
                {"BSD","Bahamas, Dollars"},
                {"BTN","Bhutan, Ngultrum"},
                {"BWP","Botswana, Pulas"},
                {"BYR","Belarus, Rubles"},
                {"BZD","Belize, Dollars"},
                {"CAD","Canada, Dollars"},
                {"CDF","Congo/Kinshasa, Congolese Francs"},
                {"CHF","Switzerland, Francs"},
                {"CLP","Chile, Pesos"},
                {"CNY","China, Yuan Renminbi"},
                {"COP","Colombia, Pesos"},
                {"CRC","Costa Rica, Colones"},
                {"CUP","Cuba, Pesos"},
                {"CVE","Cape Verde, Escudos"},
                {"CYP","Cyprus, Pounds (expires 2008-Jan-31)"},
                {"CZK","Czech Republic, Koruny"},
                {"DJF","Djibouti, Francs"},
                {"DKK","Denmark, Kroner"},
                {"DOP","Dominican Republic, Pesos"},
                {"DZD","Algeria, Algeria Dinars"},
                {"EGP","Egypt, Pounds"},
                {"ERN","Eritrea, Nakfa"},
                {"ETB","Ethiopia, Birr"},
                {"EUR","Euro Member Countries, Euro"},
                {"FJD","Fiji, Dollars"},
                {"FKP","Falkland Islands (Malvinas), Pounds"},
                {"GBP","United Kingdom, PPounds"},
                {"GEL","Georgia, Lari"},
                {"GGP","Guernsey, Pounds"},
                {"GHS","Ghana, Cedis"},
                {"GIP","Gibraltar, Pounds"},
                {"GMD","Gambia, Dalasi"},
                {"GNF","Guinea, Francs"},
                {"GTQ","Guatemala, Quetzales"},
                {"GYD","Guyana, Dollars"},
                {"HKD","Hong Kong, Dollars"},
                {"HNL","Honduras, Lempiras"},
                {"HRK","Croatia, Kuna"},
                {"HTG","Haiti, Gourdes"},
                {"HUF","Hungary, Forint"},
                {"IDR","Indonesia, Rupiahs"},
                {"ILS","Israel, New Shekels"},
                {"IMP","Isle of Man, Pounds"},
                {"INR","India, Rupees"},
                {"IQD","Iraq, Dinars"},
                {"IRR","Iran, Rials"},
                {"ISK","Iceland, Kronur"},
                {"JEP","Jersey, Pounds"},
                {"JMD","Jamaica, Dollars"},
                {"JOD","Jordan, Dinars"},
                {"JPY","Japan, Yen"},
                {"KES","Kenya, Shillings"},
                {"KGS","Kyrgyzstan, Soms"},
                {"KHR","Cambodia, Riels"},
                {"KMF","Comoros, Francs"},
                {"KPW","Korea (North), Won"},
                {"KRW","Korea (South), Won"},
                {"KWD","Kuwait, Dinars"},
                {"KYD","Cayman Islands, Dollars"},
                {"KZT","Kazakhstan, Tenge"},
                {"LAK","Laos, Kips"},
                {"LBP","Lebanon, Pounds"},
                {"LKR","Sri Lanka, Rupees"},
                {"LRD","Liberia, Dollars"},
                {"LSL","Lesotho, Maloti"},
                {"LTL","Lithuania, Litai"},
                {"LVL","Latvia, Lati"},
                {"LYD","Libya, Dinars"},
                {"MAD","Morocco, Dirhams"},
                {"MDL","Moldova, Lei"},
                {"MGA","Madagascar, Ariary"},
                {"MKD","Macedonia, Denars"},
                {"MMK","Myanmar (Burma), Kyats"},
                {"MNT","Mongolia, Tugriks"},
                {"MOP","Macau, Patacas"},
                {"MRO","Mauritania, Ouguiyas"},
                {"MTL","Malta, Liri (expires 2008-Jan-31)"},
                {"MUR","Mauritius, Rupees"},
                {"MVR","Maldives (Maldive Islands), Rufiyaa"},
                {"MWK","Malawi, Kwachas"},
                {"MXN","Mexico, Pesos"},
                {"MYR","Malaysia, Ringgits"},
                {"MZN","Mozambique, Meticais"},
                {"NAD","Namibia, Dollars"},
                {"NGN","Nigeria, Nairas"},
                {"NIO","Nicaragua, Cordobas"},
                {"NOK","Norway, Krone"},
                {"NPR","Nepal, Nepal Rupees"},
                {"NZD","New Zealand, Dollars"},
                {"OMR","Oman, Rials"},
                {"PAB","Panama, Balboa"},
                {"PEN","Peru, Nuevos Soles"},
                {"PGK","Papua New Guinea, Kina"},
                {"PHP","Philippines, Pesosv"},
                {"PKR","Pakistan, Rupees"},
                {"PLN","Poland, Zlotych"},
                {"PYG","Paraguay, Guarani"},
                {"QAR","Qatar, Rials"},
                {"RON","Romania, New Lei"},
                {"RSD","Serbia, Dinars"},
                {"RUB","Russia, Rubles"},
                {"RWF","Rwanda, Rwanda Francs"},
                {"SAR","Saudi Arabia, Riyals"},
                {"SBD","Solomon Islands, Dollars"},
                {"SCR","Seychelles, Rupees"},
                {"SDG","Sudan, Pounds"},
                {"SEK","Sweden, Kronor"},
                {"SGD","Singapore, Dollars"},
                {"SHP","Saint Helena, Pounds"},
                {"SLL","Sierra Leone, Leones"},
                {"SOS","Somalia, Shillings"},
                {"SPL","Seborga, Luigini"},
                {"SRD","Suriname, Dollars"},
                {"STD","Sao Tome and Principe, Dobras"},
                {"SVC","El Salvador, Colones"},
                {"SYP","Syria, Pounds"},
                {"SZL","Swaziland, Emalangeni"},
                {"THB","Thailand, Baht"},
                {"TJS","Tajikistan, Somoniv"},
                {"TMM","Turkmenistan, Manats"},
                {"TND","Tunisia, Dinars"},
                {"TOP","Tonga, Pa'anga"},
                {"TRY","Turkey, New Lira"},
                {"TTD","Trinidad and Tobago, Dollars"},
                {"TVD","Tuvalu, Tuvalu Dollars"},
                {"TWD","Taiwan, New Dollars"},
                {"TZS","Tanzania, Shillings"},
                {"UAH","Ukraine, Hryvnia"},
                {"UGX","Uganda, Shillings"},
                {"USD","United States of America, Dollars"},
                {"UYU","Uruguay, Pesos"},
                {"UZS","Uzbekistan, Sums"},
                {"VEB","Venezuela, Bolivares (expires 2008-Jun-30)"},
                {"VEF","Venezuela, Bolivares Fuertes"},
                {"VND","Viet Nam, Dong"},
                {"VUV","Vanuatu, Vatu"},
                {"WST","Samoa, Tala"},
                {"XAF","Communaute Financiere Africaine BEAC, Francs"},
                {"XAG","Silver, Ounces"},
                {"XAU","Gold, Ounces"},
                {"XCD","East Caribbean Dollars"},
                {"XDR","International Monetary Fund (IMF) Special Drawing Rights"},
                {"XOF","Communaute Financiere Africaine BCEAO, Francs"},
                {"XPD","Palladium Ounces"},
                {"XPF","Comptoirs Francais du Pacifique Francs"},
                {"XPT","Platinum, Ounces"},
                {"YER","Yemen, Rials"},
                {"ZAR","South Africa, Rand"},
                {"ZMK","Zambia, Kwacha"},
                {"ZWD","Zimbabwe, Zimbabwe Dollars"}
            };
            //value = value.Trim().ToUpper();
            int counts=CurrencyCode.Length/2;
            for (int i = 0; i < counts; i++)
            {
                if(value==CurrencyCode[i,0])
                {
                    isok = true;
                    break;
                }
            }
            return isok;
        }
        public static bool CkIsString(string value)
        {
            bool isok = true;
            value = value.Trim().ToUpper();
            foreach (char ctmp in value)
            {
                int itmp = Convert.ToInt16(ctmp);
                if (itmp < 65 || itmp > 90) isok = false;
            }
            return isok;
        }
        public static bool CkIsInt(string value)
        {
            bool isok = true;
            value = value.Trim();
            foreach (char ctmp in value)
            {
                int itmp = Convert.ToInt16(ctmp);
                if (itmp < 48 || itmp > 57) isok = false;
            }
            return isok;
        }
        public static bool CkIsTime(string value)
        {
            bool isok = true;
            value = value.Trim();
            for (int i = 0; i < value.Length; i++)
            {
                switch (i)
                {
                    case 2:
                    case 5:
                        if (value.Substring(i, 1) != ":") isok = false;
                        break;
                    default:
                        if (!CkIsInt(value.Substring(i, 1))) isok = false;
                        break;
                }
            }
            return isok;
        }
        public static bool CkIsLong(string value)
        {
            bool isok = true;
            long tmplong = 0;
            value = value.Trim();
            isok = long.TryParse(value, out tmplong);
            return isok;
        }
        public static bool CkIsDouble(string value)
        {
            bool isok = true;
            double tmpdouble = 0.01;
            value = value.Trim();
            isok = double.TryParse(value, out tmpdouble);
            return isok;
        }
        public static bool CkIsEmail(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");
        }
        public static bool CkYearMonth(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"\d{3}0[2|4|6|8]|\d{3}1[0|2]");
        }
        public static bool CKBondedAreaConfirm(string value)
        {
            return value.Contains(BondedAreaConfirm); 
        }
        public static bool CKBuyerRemark(string value)
        {
            return value.Contains(BuyerRemark);
        }
        public static bool CKInvoiceType(string value)
        {
            return value.Contains(InvoiceType);
        }
        public static bool CKCustomsClearanceMark(string value)
        {
            return value.Contains(CustomsClearanceMark);
        }
        public static bool CKTaxType(string value)
        {
            return value.Contains(TaxType);
        }
        public static bool CKAllowanceType(string value)
        {
            return value.Contains(AllowanceType);
        }
        public static bool CKPrintMark(string value)
        {
            return value.Contains(PrintMark);
        }     
    }
}
