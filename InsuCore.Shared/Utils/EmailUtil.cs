using System.Net.Mail;
using System.Net;
using System.Net.Mime;

namespace InsuCore.Shared.Utils
{
    public class EmailUtil
    {

        private static string SmtpClient = AppSettingsUtil.GetAppSetting("SmtpClient");
        private static string UserName = AppSettingsUtil.GetAppSetting("UserName");
        private static string Password = AppSettingsUtil.GetAppSetting("Password");
        private static string From = AppSettingsUtil.GetAppSetting("From");
        private static string signatureImagePath = AppSettingsUtil.GetAppSetting("SignatureImage");


        public static void Send(
    List<string> recipients,
    string body,
    string subject = "Confianca seguros",
    List<(byte[] Content, string FileName, string MimeType)> attachments = null
            //,
    //string signatureImagePath = SignatureImagePath // <-- use image path for signature
)
        {
            var smtpClient = new SmtpClient(SmtpClient)
            {
                Port = 587,
                Credentials = new NetworkCredential(UserName, Password),
                EnableSsl = true,
                Timeout = 1200000
            };

            var mail = new MailMessage
            {
                From = new MailAddress(From),
                Subject = subject,
                IsBodyHtml = true
            };

            foreach (var recipient in recipients)
            {
                mail.To.Add(new MailAddress(recipient));
            }

            LinkedResource signatureImage = null;
            
            // If a signature image path is provided
            if (!string.IsNullOrEmpty(signatureImagePath) && File.Exists(signatureImagePath))
            {
                signatureImage = new LinkedResource(signatureImagePath)
                {
                    ContentId = Guid.NewGuid().ToString(),
                    TransferEncoding = System.Net.Mime.TransferEncoding.Base64
                };
            }

            // Normal attachments
            if (attachments != null)
            {
                foreach (var (content, fileName, mimeType) in attachments)
                {
                    var stream = new MemoryStream(content);
                    var attachment = new Attachment(stream, fileName, mimeType);
                    mail.Attachments.Add(attachment);
                }
            }

            if (signatureImage != null)
            {
                // Embed the image in HTML body
                string htmlBody = $@"
            <html>
              <body>
                {body}<br><br>
                <img src='cid:{signatureImage.ContentId}' />
              </body>
            </html>";

                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(
                    htmlBody,
                    null,
                    MediaTypeNames.Text.Html
                );
                htmlView.LinkedResources.Add(signatureImage);

                mail.AlternateViews.Add(htmlView);
            }
            else
            {
                mail.Body = body;
            }

            smtpClient.Send(mail);
        }
        //        public static void send(
        //    List<string> recipients,
        //    string body,
        //    string subject = "Confianca seguros",
        //    List<(byte[] Content, string FileName, string MimeType)> attachments = null
        //)
        //        {
        //            var smtpClient = new SmtpClient(SmtpClient)
        //            {
        //                Port = 587,
        //                Credentials = new NetworkCredential(UserName, Password),
        //                EnableSsl = true,
        //                Timeout = 1200000
        //            };

        //            var mail = new MailMessage
        //            {
        //                From = new MailAddress(From),
        //                Subject = subject,
        //                Body = body,
        //                IsBodyHtml = false
        //            };

        //            foreach (var recipient in recipients)
        //            {
        //                mail.To.Add(new MailAddress(recipient));
        //            }

        //            // Add attachments from byte arrays
        //            if (attachments != null)
        //            {
        //                foreach (var (content, fileName, mimeType) in attachments)
        //                {
        //                    var stream = new MemoryStream(content);
        //                    var attachment = new Attachment(stream, fileName, mimeType);
        //                    mail.Attachments.Add(attachment);
        //                }
        //            }

        //            smtpClient.Send(mail);
        //        }
    }
}
