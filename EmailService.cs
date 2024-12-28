using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

public class EmailSettings
{
    public string SMTPHost { get; set; }
    public int SMTPPort { get; set; }
    public string SenderEmail { get; set; }
    public string SenderPassword { get; set; }
    public string SenderName { get; set; }  // Add SenderName property
}

public class EmailService
{
    private readonly EmailSettings _emailSettings;

    public EmailService(IOptions<EmailSettings> emailSettings)
    {
        _emailSettings = emailSettings.Value;
    }

    public async Task SendEmailAsync(string recipientEmail, string subject, string body)
    {
        using (var client = new SmtpClient(_emailSettings.SMTPHost, _emailSettings.SMTPPort))
        {
            client.Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.SenderPassword);
            client.EnableSsl = true;

            var mailMessage = new MailMessage
            {
                // Include the SenderName in the From address
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(recipientEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
}
