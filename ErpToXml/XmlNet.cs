using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
namespace ErpToXml
{   
    class XmlMsgSend
    {
        string MailFrom = "ray@dasesing.com";
        string MailFromCName = "ray@dasesing.com";
        string[] MailTos = { "ray@dasesing.com" };
        string[] Ccs;
        string MailSub="電子發票異常通知";
        public string MailBody;
        bool isBodyHtml=true;
        string[] filePaths;
        bool deleteFileAttachment;
        string msg = "";
        string mailAccount = "ray";
        string smtpServer = "mail.dasesing.com";
        string mailPwd = "livillu";
        int smtpPort = 25;
        public void Mail_Send()
        {
            try
            {
                #region SendMail
                //防呆
                if (string.IsNullOrEmpty(MailFrom))
                {//※有些公司的Mail Server會規定寄信人的Domain Name要是該Mail Server的Domain Name
                    MailFrom = "ray@dasesing.com";
                }
                //建立MailMessage物件
                MailMessage mms = new MailMessage();
                mms.SubjectEncoding = System.Text.Encoding.UTF8;
                mms.BodyEncoding = System.Text.Encoding.UTF8;
                //指定一位寄信人MailAddress
                mms.From = new System.Net.Mail.MailAddress(MailFrom, MailFromCName, System.Text.Encoding.UTF8);
                mms.Subject = MailSub;               
                mms.Body = MailBody.Replace("!!!","</br>");
                mms.IsBodyHtml = isBodyHtml;

                if (MailTos != null)//防呆
                {
                    for (int i = 0; i < MailTos.Length; i++)
                    {
                        //加入信件的收信人(們)address
                        if (!string.IsNullOrEmpty(MailTos[i].Trim()))
                        {
                            mms.To.Add(new System.Net.Mail.MailAddress(MailTos[i].Trim(), MailFromCName, System.Text.Encoding.UTF8));
                        }

                    }
                }//End if (MailTos !=null)//防呆

                if (Ccs != null) //防呆
                {
                    for (int i = 0; i < Ccs.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(Ccs[i].Trim()))
                        {
                            //加入信件的副本(們)address
                            mms.CC.Add(new System.Net.Mail.MailAddress(Ccs[i].Trim(), MailFromCName, System.Text.Encoding.UTF8));
                        }

                    }
                }//End if (Ccs!=null) //防呆



                if (filePaths != null)//防呆
                {//有夾帶檔案
                    for (int i = 0; i < filePaths.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(filePaths[i].Trim()))
                        {
                            System.Net.Mail.Attachment file = new System.Net.Mail.Attachment(filePaths[i].Trim());
                            //加入信件的夾帶檔案
                            mms.Attachments.Add(file);
                        }
                    }

                }//End if (filePaths!=null)//防呆

                using (System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient(smtpServer, smtpPort))//或公司、客戶的smtp_server
                {
                    if (!string.IsNullOrEmpty(mailAccount) && !string.IsNullOrEmpty(mailPwd))//.config有帳密的話
                    {
                        client.Credentials = new System.Net.NetworkCredential(mailAccount, mailPwd);//寄信帳密
                    }
                    client.Send(mms);//寄出一封信
                }//end using 
                //釋放每個附件，才不會Lock住
                if (mms.Attachments != null && mms.Attachments.Count > 0)
                {
                    for (int i = 0; i < mms.Attachments.Count; i++)
                    {
                        mms.Attachments[i].Dispose();

                    }
                }
                #endregion

                #region 要刪除附檔
                if (deleteFileAttachment && filePaths != null && filePaths.Length > 0)
                {

                    foreach (string filePath in filePaths)
                    {
                        System.IO.File.Delete(filePath.Trim());
                    }

                }
                #endregion
            }
            catch (Exception ex)
            {
                msg = ex.Message;//寄失敗
            }
        }       
    }

    class SendMail
    {
        public static void Mail_threading(string MailBody)
        {
            XmlMsgSend p = new XmlMsgSend();
            System.Threading.Thread th = new System.Threading.Thread(new System.Threading.ThreadStart(p.Mail_Send));
            p.MailBody = MailBody;
            th.Start();
        }
    }
}
