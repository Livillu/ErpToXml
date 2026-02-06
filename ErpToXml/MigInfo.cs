using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using ErpToXml;
using System.Xml.Schema;
using System.Xml.Linq;
namespace MigInfo
{
    //上傳電子發票到財政部
    class config
    {
        public static string formnowmig;
        public static string migname;
        //public string FormNowMig
        //{
        //    get { return formnowmig; }            
        //    set { formnowmig = value; }
        //}
    }
    class network
    {   
        public class ftp
        {
            private string host = "ftp://192.168.2.100/json/";
            private string user = "ray";
            private string pass = "livillu";
            private FtpWebRequest ftpRequest = null;
            private FtpWebResponse ftpResponse = null;
            private Stream ftpStream = null;
            private int bufferSize = 2048;

            /* Construct Object */
            //public ftp(string hostIP, string userName, string password) { host = hostIP; user = userName; pass = password; }

            /* Download File */
            public void download(string remoteFile, string localFile)
            {
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)FtpWebRequest.Create(host + "/" + remoteFile);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.DownloadFile;
                    /* Establish Return Communication with the FTP Server */
                    ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                    /* Get the FTP Server's Response Stream */
                    ftpStream = ftpResponse.GetResponseStream();
                    /* Open a File Stream to Write the Downloaded File */
                    FileStream localFileStream = new FileStream(localFile, FileMode.Create);
                    /* Buffer for the Downloaded Data */
                    byte[] byteBuffer = new byte[bufferSize];
                    int bytesRead = ftpStream.Read(byteBuffer, 0, bufferSize);
                    /* Download the File by Writing the Buffered Data Until the Transfer is Complete */
                    try
                    {
                        while (bytesRead > 0)
                        {
                            localFileStream.Write(byteBuffer, 0, bytesRead);
                            bytesRead = ftpStream.Read(byteBuffer, 0, bufferSize);
                        }
                    }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                    /* Resource Cleanup */
                    localFileStream.Close();
                    ftpStream.Close();
                    ftpResponse.Close();
                    ftpRequest = null;
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                return;
            }

            /* Upload File */
            public List<string> GetlocalFields(string localDir)
            {
                List<string> fildslist = new List<string>();
                DirectoryInfo di = new DirectoryInfo(localDir);
                if (di.Exists)
                {
                    foreach (var file in di.GetFiles("*.json"))
                    {
                        fildslist.Add(file.FullName);
                    }
                }
                return fildslist;
            }
            /* Upload File List*/
            public List<string> upload(string remoteFile, List<string> localFiles)
            {
                List<string> errorList = new List<string>();
                System.Text.StringBuilder msg = new StringBuilder("");
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)FtpWebRequest.Create(host + "/" + remoteFile);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.UploadFile;
                    /* Establish Return Communication with the FTP Server */
                    ftpStream = ftpRequest.GetRequestStream();
                    /* Open a File Stream to Read the File for Upload */
                    foreach (string localFile in localFiles)
                    {
                        FileStream localFileStream = new FileStream(localFile, FileMode.Create);
                        /* Buffer for the Downloaded Data */
                        byte[] byteBuffer = new byte[bufferSize];
                        int bytesSent = localFileStream.Read(byteBuffer, 0, bufferSize);
                        /* Upload the File by Sending the Buffered Data Until the Transfer is Complete */
                        try
                        {
                            while (bytesSent != 0)
                            {
                                ftpStream.Write(byteBuffer, 0, bytesSent);
                                bytesSent = localFileStream.Read(byteBuffer, 0, bufferSize);
                            }
                            localFileStream.Close();
                            File.Delete(localFile);
                        }
                        catch (Exception ex)
                        {
                            localFileStream.Close();
                            errorList.Add(localFile + " " + ex.ToString());
                        }
                        /* Resource Cleanup */
                    }
                    ftpStream.Close();
                    ftpRequest = null;
                }
                catch (Exception ex) {
                    errorList.Add(ex.ToString());
                }
                return errorList;
            }

            /* Upload File 開啟檔案傳送*/
            public string upload(string remoteFile, string localFile)
            {
                string msg = "";
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)FtpWebRequest.Create(host + remoteFile);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.UploadFile;
                    /* Establish Return Communication with the FTP Server */
                    ftpStream = ftpRequest.GetRequestStream();
                    /* Open a File Stream to Read the File for Upload */
                    FileStream localFileStream = new FileStream(localFile, FileMode.Open);
                    /* Buffer for the Downloaded Data */
                    byte[] byteBuffer = new byte[bufferSize];
                    int bytesSent = localFileStream.Read(byteBuffer, 0, bufferSize);
                    /* Upload the File by Sending the Buffered Data Until the Transfer is Complete */
                    try
                    {
                        while (bytesSent != 0)
                        {
                            ftpStream.Write(byteBuffer, 0, bytesSent);
                            bytesSent = localFileStream.Read(byteBuffer, 0, bufferSize);
                        }
                    }
                    catch (Exception ex) { msg += localFile + " " + ex.ToString(); }
                    /* Resource Cleanup */
                    localFileStream.Close();
                    ftpStream.Close();
                    ftpRequest = null;
                }
                catch (Exception ex) { msg+=localFile+" "+ex.ToString(); }
                return msg.ToString();
            }
            
            /*直接傳送內容*/
            public string upload(byte[] fileContents, string remoteFile)
            {
                // Get the object used to communicate with the server.
                FtpWebRequest request = (FtpWebRequest)FtpWebRequest.Create(host + remoteFile);
                
                // This example assumes the FTP site uses anonymous logon.
                request.Credentials = new NetworkCredential(user, pass);
                request.Method = WebRequestMethods.Ftp.UploadFile;

                request.ContentLength = fileContents.Length;

                Stream requestStream = request.GetRequestStream();
                requestStream.Write(fileContents, 0, fileContents.Length);
                requestStream.Close();

                FtpWebResponse response = (FtpWebResponse)request.GetResponse();

                string tmp="Upload File Complete, status {0}"+ response.StatusDescription;
                response.Close();

                return tmp;
            }

            /* Delete File */
            public void delete(string deleteFile)
            {
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)WebRequest.Create(host + "/" + deleteFile);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.DeleteFile;
                    /* Establish Return Communication with the FTP Server */
                    ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                    /* Resource Cleanup */
                    ftpResponse.Close();
                    ftpRequest = null;
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                return;
            }

            /* Rename File */
            public void rename(string currentFileNameAndPath, string newFileName)
            {
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)WebRequest.Create(host + "/" + currentFileNameAndPath);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.Rename;
                    /* Rename the File */
                    ftpRequest.RenameTo = newFileName;
                    /* Establish Return Communication with the FTP Server */
                    ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                    /* Resource Cleanup */
                    ftpResponse.Close();
                    ftpRequest = null;
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                return;
            }

            /* Create a New Directory on the FTP Server */
            public void createDirectory(string newDirectory)
            {
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)WebRequest.Create(host + "/" + newDirectory);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.MakeDirectory;
                    /* Establish Return Communication with the FTP Server */
                    ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                    /* Resource Cleanup */
                    ftpResponse.Close();
                    ftpRequest = null;
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                return;
            }

            /* Get the Date/Time a File was Created */
            public string getFileCreatedDateTime(string fileName)
            {
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)FtpWebRequest.Create(host + "/" + fileName);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.GetDateTimestamp;
                    /* Establish Return Communication with the FTP Server */
                    ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                    /* Establish Return Communication with the FTP Server */
                    ftpStream = ftpResponse.GetResponseStream();
                    /* Get the FTP Server's Response Stream */
                    StreamReader ftpReader = new StreamReader(ftpStream);
                    /* Store the Raw Response */
                    string fileInfo = null;
                    /* Read the Full Response Stream */
                    try { fileInfo = ftpReader.ReadToEnd(); }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                    /* Resource Cleanup */
                    ftpReader.Close();
                    ftpStream.Close();
                    ftpResponse.Close();
                    ftpRequest = null;
                    /* Return File Created Date Time */
                    return fileInfo;
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                /* Return an Empty string Array if an Exception Occurs */
                return "";
            }

            /* Get the Size of a File */
            public string getFileSize(string fileName)
            {
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)FtpWebRequest.Create(host + "/" + fileName);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.GetFileSize;
                    /* Establish Return Communication with the FTP Server */
                    ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                    /* Establish Return Communication with the FTP Server */
                    ftpStream = ftpResponse.GetResponseStream();
                    /* Get the FTP Server's Response Stream */
                    StreamReader ftpReader = new StreamReader(ftpStream);
                    /* Store the Raw Response */
                    string fileInfo = null;
                    /* Read the Full Response Stream */
                    try { while (ftpReader.Peek() != -1) { fileInfo = ftpReader.ReadToEnd(); } }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                    /* Resource Cleanup */
                    ftpReader.Close();
                    ftpStream.Close();
                    ftpResponse.Close();
                    ftpRequest = null;
                    /* Return File Size */
                    return fileInfo;
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                /* Return an Empty string Array if an Exception Occurs */
                return "";
            }

            /* List Directory Contents File/Folder Name Only */
            public string[] directoryListSimple(string directory)
            {
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)FtpWebRequest.Create(host + "/" + directory);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.ListDirectory;
                    /* Establish Return Communication with the FTP Server */
                    ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                    /* Establish Return Communication with the FTP Server */
                    ftpStream = ftpResponse.GetResponseStream();
                    /* Get the FTP Server's Response Stream */
                    StreamReader ftpReader = new StreamReader(ftpStream);
                    /* Store the Raw Response */
                    string directoryRaw = null;
                    /* Read Each Line of the Response and Append a Pipe to Each Line for Easy Parsing */
                    try { while (ftpReader.Peek() != -1) { directoryRaw += ftpReader.ReadLine() + "|"; } }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                    /* Resource Cleanup */
                    ftpReader.Close();
                    ftpStream.Close();
                    ftpResponse.Close();
                    ftpRequest = null;
                    /* Return the Directory Listing as a string Array by Parsing 'directoryRaw' with the Delimiter you Append (I use | in This Example) */
                    try { string[] directoryList = directoryRaw.Split("|".ToCharArray()); return directoryList; }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                /* Return an Empty string Array if an Exception Occurs */
                return new string[] { "" };
            }

            /* List Directory Contents in Detail (Name, Size, Created, etc.) */
            public string[] directoryListDetailed(string directory)
            {
                try
                {
                    /* Create an FTP Request */
                    ftpRequest = (FtpWebRequest)FtpWebRequest.Create(host + "/" + directory);
                    /* Log in to the FTP Server with the User Name and Password Provided */
                    ftpRequest.Credentials = new NetworkCredential(user, pass);
                    /* When in doubt, use these options */
                    ftpRequest.UseBinary = true;
                    ftpRequest.UsePassive = true;
                    ftpRequest.KeepAlive = true;
                    /* Specify the Type of FTP Request */
                    ftpRequest.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                    /* Establish Return Communication with the FTP Server */
                    ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                    /* Establish Return Communication with the FTP Server */
                    ftpStream = ftpResponse.GetResponseStream();
                    /* Get the FTP Server's Response Stream */
                    StreamReader ftpReader = new StreamReader(ftpStream);
                    /* Store the Raw Response */
                    string directoryRaw = null;
                    /* Read Each Line of the Response and Append a Pipe to Each Line for Easy Parsing */
                    try { while (ftpReader.Peek() != -1) { directoryRaw += ftpReader.ReadLine() + "|"; } }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                    /* Resource Cleanup */
                    ftpReader.Close();
                    ftpStream.Close();
                    ftpResponse.Close();
                    ftpRequest = null;
                    /* Return the Directory Listing as a string Array by Parsing 'directoryRaw' with the Delimiter you Append (I use | in This Example) */
                    try { string[] directoryList = directoryRaw.Split("|".ToCharArray()); return directoryList; }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                /* Return an Empty string Array if an Exception Occurs */
                return new string[] { "" };
            }
        } 
    }
    public class datainfo
    {
        public class SchemaValidation
        {
            private static bool isValid = true;

            ///
            /// 提供 驗證 XML 是否符合 XSD 格式
            ///
            ///XML File Path
            ///XSD File Path
            ///
            public static bool ValidationSchemaNow(string xmlstring, string schemastring)
            {
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.Load(xmlstring);
                System.Xml.XmlReaderSettings settings = new System.Xml.XmlReaderSettings();
                settings.ValidationType = System.Xml.ValidationType.Schema;
                settings.Schemas.Add("urn:bookstore-schema", schemastring);
                settings.ValidationEventHandler += new ValidationEventHandler(MyValidationEventHandler);

                System.Xml.XmlNodeReader nodeReader = new System.Xml.XmlNodeReader(doc);
                System.Xml.XmlReader xr = System.Xml.XmlReader.Create(nodeReader, settings);
                try
                {
                    while (xr.Read()) ;
                }
                catch (Exception e)
                {
                    isValid = false;
                    WriteErrorLogs("Validation Warning:   " + e.Message);
                }
                finally
                {
                    xr.Close();
                }
                return isValid;
            }


            ///
            /// 驗證處理 Handler
            ///
            private static void MyValidationEventHandler(object sender, ValidationEventArgs args)
            {
                if (args.Severity == XmlSeverityType.Warning)
                {
                    WriteErrorLogs("Validation Warning:   " + args.Message);
                }
                else
                {
                    WriteErrorLogs("Validation Error:   " + args.Message);
                }
                isValid = false;
            }

            ///
            /// 錯誤 log 紀錄
            ///
            private static void WriteErrorLogs(string p)
            {
                System.IO.StreamWriter sw = null;
                try
                {
                    sw = new System.IO.StreamWriter(@"D:\xml\erro.txt", true, Encoding.UTF8);
                    sw.WriteLine("[" + DateTime.Now.ToString() + "]" + p);
                    sw.Flush();
                    sw.Close();
                }
                catch { sw.Close(); }
            }
        }
 
        public class dbfield
        {
            public string name;
            public string cname;
            public int len;
            public string formate;
        }

        //資料內容限制
        private static string BuyerRemark = "1234";
        private static string InvoiceType = "78";
        //private static string CustomsClearanceMark = "12";
        private static string BondedAreaConfirm = "123";
        private static string TaxType = "12349";
        //private static string AllowanceType = "12";

        //資料型態驗證
        //日期轉換發票期別
        public static string DateToInvoiceYearMoth(string sdate)
        {
            string msg = "";
            sdate= Convert.ToDateTime(sdate).ToString("yyyyMMdd");
            if (sdate.Length == 8)
            {
                string newyear = "", newmoth = "";
                string year = sdate.Substring(0, 4);
                string moth = sdate.Substring(4, 2);
                switch (year.Substring(0, 1))
                {
                    case "0":
                        newyear = Convert.ToInt32(year).ToString();
                        break;
                    case "2":
                        newyear = (Convert.ToInt32(year) - 1911).ToString();
                        break;
                }
                if ((Convert.ToInt32(moth) % 2) != 0) newmoth = String.Format("{0:D2}", Convert.ToInt32(moth) + 1);
                else newmoth = moth;
                msg = newyear + newmoth;
            }
            return msg;
        }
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
            int counts = CurrencyCode.Length / 2;
            for (int i = 0; i < counts; i++)
            {
                if (value == CurrencyCode[i, 0])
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
        public static string CkIsTime(string value)
        {
            string msg = "",hour="0,1,2",seconds="0,1,2,3,4,5";
            value = value.Trim();
            if (value.Length != 8) msg = "時間長度錯誤!!!!,";
            else
            {
                for (int i = 0; i < value.Length; i++)
                {
                    switch (i)
                    {
                        case 0:
                            if (!hour.Contains(value.Substring(i, 1))) msg += "時間格式錯誤!!!!,";
                            break;                       
                        case 2:
                        case 5:
                            if (value.Substring(i, 1) != ":") msg +=  "時間格式錯誤!!!!,";
                            break;
                        case 3:
                        case 6:
                            if (!seconds.Contains(value.Substring(i, 1))) msg += "時間格式錯誤!!!!,";
                            break;
                        default:
                            if (!CkIsInt(value.Substring(i, 1))) msg +=  "時間格式錯誤!!!!,";
                            break;
                    }
                }
            }
            return msg;
        }
        public static bool CkIsLong(string value)
        {
            bool isok = true;
            long tmplong = 0;
            value = value.Trim();
            isok = long.TryParse(value, out tmplong);
            return isok;
        }
        public static string CkIsDate(string value)
        {
            string msg = "";
            DateTime tmplong = new DateTime();
            value = value.Trim();
            if (DateTime.TryParse(value, out tmplong))
            {
                if (DateTime.Today.Date < tmplong) msg = "日期不得大於當日!!!!,";
            }
            else msg="日期格式錯誤!!!!,";
            return msg;
        }
        public static bool CkIsDecimal(string value)
        {
            bool isok = true;
            double tmpdouble = 0.01;
            value = value.Trim();
            isok = double.TryParse(value, out tmpdouble);
            return isok;
        }
        public static bool CkIsEmail(string value)
        {
            bool isok = false;
            string email = @"^([\w-]+\.)*?[\w-]+@[\w-]+\.([\w-]+\.)*?[\w]+$";
            //isok = System.Text.RegularExpressions.Regex.IsMatch(value, email);
            //email = @"^.+@.+\..+$";
            //isok = System.Text.RegularExpressions.Regex.IsMatch(value, email);
            //email =@"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
            //isok = System.Text.RegularExpressions.Regex.IsMatch(value, email);
            email = @"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
            isok = System.Text.RegularExpressions.Regex.IsMatch(value, email);
            return isok;

        }
        public static bool CkYearMonth(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"\d{3}0[2|4|6|8]|\d{3}1[0|2]");
        }
        public static bool CkBondedAreaConfirm(string value)
        {
            if (value.Trim().Length == 1 && BondedAreaConfirm.Contains(value)) return true;
            else return false;
        }
        public static bool CkBuyerRemark(string value)
        {
            if (value.Trim().Length == 1 && BuyerRemark.Contains(value)) return true;
            else return false;
        }
        public static bool CkInvoiceType(string value)
        {
            try {
                int dvalue = Convert.ToInt16(value);
                if (InvoiceType.Contains(dvalue.ToString())) return true;
                else return false;
            }
            catch { return false;}
        }
        public static bool CkCustomsClearanceMark(string value)
        {
            if (value == "1" || value == "2") return true;
            else return false; 
        }
        public static bool CkTaxType(string value)
        {
            if (value.Trim().Length == 1 && TaxType.Contains(value)) return true;
            else return false;
        }
        public static bool CkAllowanceType(string value)
        {
            if (value == "1" || value == "2") return true;
            else return false; 
        }
        public static bool CkPrintMark(string value)
        {
            if (value == "Y" || value == "N") return true; 
            else return false; 
        }
        #region 發票檢查
        //檢查發票格式
        public static string CkInvoiceFmate(string value)
        {
            string msg = "";           
            string sPattern = "^[A-Z]{2}[0-9]{8}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(value, sPattern)) msg = "發票格式錯誤 !!!";
            return msg;
        }
        
        //檢查當月字軌號碼
        public static string CkInvoiceIsCompany(string value, string yearmonth, string cpid)
        {
            string msg = "";
            yearmonth=ToYearMonth(yearmonth);
            if (yearmonth == "") msg = "發票期別格式錯誤 !!!";
            else
            {
                string vkey = value.Substring(0, 2);
                string vvalue = value.Substring(2, 8);
                //檢查當月字軌號碼
                string sql = "SELECT HeadBan,BranchBan,YearMonth,InvoiceBeginNo,InvoiceEndNo FROM User_E401MAIN WHERE InvoiceTrack='" + vkey + "'";
                //string sql = "SELECT HeadBan,BranchBan,YearMonth,InvoiceBeginNo,InvoiceEndNo FROM User_E401MAIN WHERE InvoiceTrack='" + vkey + "' AND BranchBan='" + cpid + "' AND YearMonth='" + yearmonth + "'";

                System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(datatools.con1);
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, con);
                if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
                System.Data.SqlClient.SqlDataReader sr = cmd.ExecuteReader();
                if (sr.HasRows)
                {
                    bool isok = false;
                    while (sr.Read())
                    {
                        int BeginNo = Convert.ToInt32(vvalue);
                        if (BeginNo >= Convert.ToInt32(sr["InvoiceBeginNo"]) && BeginNo <= Convert.ToInt32(sr["InvoiceEndNo"]))
                        {
                            if (sr["BranchBan"].ToString() != cpid) msg = value + "發票號碼配號屬於->統編" + sr["BranchBan"].ToString() + "公司所有 !!!";
                            else if (sr["YearMonth"].ToString() != yearmonth) msg = value + "發票開立日期:" + yearmonth + "->非當期發票字軌日期+"+sr["YearMonth"].ToString()+" !!!";
                            isok = true;
                            break;
                        }
                        //else msg = value + "發票號碼尚未配號 !!!";
                    }
                    if (!isok) msg = value + "發票號碼不屬於公司配號檔 !!!";
                }
                else msg = value + "發票字軌不屬於公司配號檔 !!!";
                sr.Close();
                cmd.Connection.Close();
            }          
            return msg;
        }
        
        //已上傳
        public static string CkInvoiceIsUpdate(string value, string cpid,string migstring)
        {
            string msg = "";
            string sql = "SELECT FROM_PARTY_ID FROM TURNKEY_MESSAGE_LOG WHERE SUBSTRING(INVOICE_IDENTIFIER,1,15) = '" + migstring + value + "'";// AND STATUS<>'E'";
            System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, con);
            if (cmd.Connection.State == System.Data.ConnectionState.Closed) cmd.Connection.Open();
            string FROM_PARTY_ID=Convert.ToString(cmd.ExecuteScalar());
            if (!string.IsNullOrEmpty(FROM_PARTY_ID))
            {
                if (FROM_PARTY_ID == cpid) msg = "公司統編:" + FROM_PARTY_ID + "->發票號碼:" + value + "已有上傳紀錄 !!!";
                else msg = "別家公司統編:" + FROM_PARTY_ID + ">發票號碼:" + value + "已有上傳紀錄 !!!";
            }
            cmd.Connection.Close();            
            return msg;
        }

        public static bool CkInvoiceNumber(string value)
        {
            bool iserror = false;
            if (CkInvoiceFmate(value) == "") iserror = true;
            return iserror;
        }
        public static string CkInvoiceNumber(string value, string yearmonth, string cpid, bool isrepeat,string migstring)
        {
            string msg = "";
            msg = CkInvoiceFmate(value);
            if (msg == "") msg = CkInvoiceIsCompany(value, yearmonth, cpid);
            if (msg == "") msg = CkInvoiceIsUpdate(value, cpid,migstring);
            return msg;
        }        
        
        #endregion
        public static bool CkDonateMark(string value)
        {
            if (value == "0" || value == "1") return true;
            else return false;
        }
        public static string CkCarrierType(string CarrierType, string CarrierId1, string CarrierId2, string PrintMark)
        {
            string msg = "";
            if (CarrierType.Length != 6) msg += "載具類別號碼長度錯誤,";
            else
            {
                switch (CarrierType)
                {
                    case "3J0002":
                        if (CarrierId1.Length != 8) msg += "載具顯碼長度錯誤";
                        else if (CarrierId1.Substring(0, 1) != "/") msg += "載具顯碼格式錯誤";
                        if (CarrierId2.Length != 8) msg += "載具隱碼長度錯誤";
                        else if (CarrierId2.Substring(0, 1) != "/") msg += "載具隱碼格式錯誤";
                        break;
                    case "CQ0001":
                        if (CarrierId1.Length != 16) msg += "載具顯碼長度錯誤";
                        if (PrintMark != "N") msg += "紙本電子發票已列印註記錯誤";
                        else
                        {
                            foreach (char ctmp in CarrierId1.Substring(0, 2))
                            {
                                int itmp = Convert.ToInt16(ctmp);
                                if (itmp < 65 || itmp > 90) msg += "載具顯碼格式錯誤";
                            }
                            foreach (char ctmp in CarrierId1.Substring(2, 14))
                            {
                                int itmp = Convert.ToInt16(ctmp);
                                if (itmp < 0 || itmp > 9) msg += "載具顯碼格式錯誤";
                            }
                        }
                        if (CarrierId2.Length != 16) msg += "載具隱碼長度錯誤";
                        else
                        {
                            foreach (char ctmp in CarrierId2.Substring(0, 2))
                            {
                                int itmp = Convert.ToInt16(ctmp);
                                if (itmp < 65 || itmp > 90) msg += "載具隱碼格式錯誤";
                            }
                            foreach (char ctmp in CarrierId2.Substring(2, 14))
                            {
                                int itmp = Convert.ToInt16(ctmp);
                                if (itmp < 0 || itmp > 9) msg += "載具隱碼格式錯誤";
                            }
                        }
                        break;
                }
            }
            return msg;
        }
        
        //轉換XML格式
        public static string ToXmlDate(string value)
        {
            string tmp="";
            for (int i = 0; i < value.Length; i++) if (CkIsInt(value.Substring(i, 1))) tmp +=value.Substring(i, 1);
            return tmp;
        }
        public static string ToXmlInvoiceType(string value)
        {
            int dvalue = Convert.ToInt16(value);
            return String.Format("{0:00}", dvalue);
        }
        public static string ToXmlSequenecNumber(string value)
        {
            int dvalue = Convert.ToInt16(value);
            return String.Format("{0:000}", dvalue);
        }
        public static string ToXmlDecimal(string value)
        {
            string[] tmp=value.Split('.');
            switch(tmp.Length)
            {
                case 1:
                value += ".00";
                    break;
                case 2:
                if(tmp[1].Length>2)
                {
                    value = tmp[0] +"."+ tmp[1].Substring(0, 2);
                }
                else if (tmp[1].Length ==1)
                {
                    value = tmp[0] + "." + tmp[1] + "0";
                }
                break;
            }
            return value;
        }
        public static string ToXmlLong(string value)
        {
            Int64 dvalue = Convert.ToInt64(value);
            return dvalue.ToString();
        }
        public static string ToYearMonth(string value)
        {
            string msg = "";
            DateTime tmplong = new DateTime();
            value = value.Trim();
            if (DateTime.TryParse(value, out tmplong))
            {
                string tmp=tmplong.ToString("yyyyMM");
                int year=Convert.ToInt32(tmp.Substring(0, 4)) - 1911;
                int month = Convert.ToInt32(tmp.Substring(4, 2));
                int tmpint = month % 2;
                if (tmpint == 1) month++;
                msg = year.ToString() + month.ToString("00");
            }
            return msg;
        }
        
        //共用變數
        
        //共用函數
        public static string GetAllowanceNumber()
        {
            string AllowanceNumber = "";
            string sql = "SELECT MAX(InvoiceNumber) FROM [dbo].[User_EVERDAY_UPLOAD] WHERE IsAllowance='Y' AND InvoiceNumber LIKE(SUBSTRING(CONVERT(CHAR(8),GETDATE(),112),1,6));";
            System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(datatools.con1);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, cn);
            cmd.Connection.Open();
            AllowanceNumber = cmd.ExecuteScalar().ToString();
            if (string.IsNullOrEmpty(AllowanceNumber)) AllowanceNumber = DateTime.Today.ToString("yyyyMM") + "0001";
            else AllowanceNumber = AllowanceNumber.Substring(0, 6) + string.Format("0000",(Convert.ToInt32(AllowanceNumber.Substring(6,4))+1));
            cmd.Connection.Close();
            return AllowanceNumber;
        }
        public static Int64[] GetTaxAmount(decimal value, decimal taxrate)
        {
            Int64[] revalue = { 0, 0 };
            //稅額
            revalue[0] = Convert.ToInt64((value / 1m+taxrate) + 0.5m);
            //交易金額
            revalue[1] = Convert.ToInt64(value) - revalue[0];
            return revalue;
        }
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            string json = null;
            if (dt != null && dt.Rows.Count > 0) json = Newtonsoft.Json.JsonConvert.SerializeObject(dt, Newtonsoft.Json.Formatting.Indented);
            return json;
        }
        public static System.Data.DataTable JsonToDatatable(string json)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(json);
            return dt;
        }
        public static void WriteErrorLog(string msg)
        {
            System.IO.FileInfo fi = new System.IO.FileInfo("error.log");
            System.IO.StreamWriter sw;
            if (fi.Exists) sw = fi.AppendText();
            else sw = fi.CreateText();
            sw.Write(msg);
            sw.Flush();
            sw.Close();
            sw.Dispose();
        }
    }

}
