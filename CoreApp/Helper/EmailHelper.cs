using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MimeKit;
using MailKit.Security;

namespace CoreApp.Helper
{
    public class EmailHelper
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;

        public EmailHelper(string smtpServer, int smtpPort, string smtpUsername, string smtpPassword)
        {
            _smtpServer = smtpServer;
            _smtpPort = smtpPort;
            _smtpUsername = smtpUsername;
            _smtpPassword = smtpPassword;
        }

        public async Task<bool> SendEmailAsync(string fromEmail, string toEmail, string subject, string body)
        {
            try
            {
                // Membuat pesan email
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(fromEmail));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    TextBody = body
                };
                email.Body = bodyBuilder.ToMessageBody();

                // Mengonfigurasi SMTP Client
                using (var smtp = new SmtpClient())
                {
                    // Menghubungkan ke server SMTP
                    await smtp.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);

                    // Autentikasi dengan server SMTP
                    await smtp.AuthenticateAsync(_smtpUsername, _smtpPassword);

                    // Mengirim email
                    await smtp.SendAsync(email);

                    // Menutup koneksi
                    await smtp.DisconnectAsync(true);
                }

                Console.WriteLine("Email sent successfully!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email: {ex.Message}");
                return false;
            }
        }
    }
}
