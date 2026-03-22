using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;

namespace Coursework.Classes
{
    internal class EmailSender
    {

        public static void Send(string smtpServer, string fromEmail, string fromName, string fromPassword,
            string toEmail, string toName, string subject, string body)
        {
            try
            {
                // Создаем SMTP клиент
                SmtpClient client = new SmtpClient(smtpServer);
                client.Port = 587;
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(fromEmail, fromPassword);

                // Создаем письмо
                MailMessage message = new MailMessage();
                message.From = new MailAddress(fromEmail, fromName);
                message.To.Add(new MailAddress(toEmail, toName));
                message.Subject = subject;
                message.SubjectEncoding = Encoding.UTF8;
                message.Body = body;
                message.BodyEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;

                // Отправляем
                client.Send(message);
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка отправки: " + ex.Message);
            }
        }

    }
}
