using System.Text.RegularExpressions;
using MailKit.Net.Smtp;
using MailKit.Security;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.InfraStructre.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ManyChat_back.InfraStructre.Services.EmailService
{
    public class MailService : IEmailService
    {
        private readonly MailSetting _mailSettings;

        private ILogger<MailService> _logger;
        public string _RootPath { get; }

        public MailService(
            IOptions<MailSetting> options,
            ILogger<MailService> logger,
            string rootPath
        )
        {
            _mailSettings = options.Value;
            _logger = logger;
            _RootPath = rootPath;
        }

        public async Task SendEmailAsync(
            string mailto,
            string subject,
            string body,
            string link,
            string btnText,
            string message,
            string CustomerName
        )
        {
            if (
                string.IsNullOrWhiteSpace(mailto)
                || !Regex.IsMatch(mailto, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
            )
            {
                throw new ArgumentException("Invalid email address");
            }

            var email = new MimeMessage()
            {
                Sender = MailboxAddress.Parse(_mailSettings.Email),
                Subject = subject,
            };

            email.To.Add(MailboxAddress.Parse(mailto));
            email.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));

            var templatePath = Path.Combine(_RootPath, "Templates", "EmailTemplete.html");
            if (!File.Exists(templatePath))
            {
                _logger.LogError("Email template not found at path: {Path}", templatePath);
                throw new FileNotFoundException(
                    $"Email template not found at path: {templatePath}",
                    templatePath
                );
            }
            var template = await File.ReadAllTextAsync(templatePath);
            template = template
                .Replace("{{header_title}}", subject)
                .Replace("{{action_button_text}}", btnText)
                .Replace("{{action_link}}", link)
                .Replace("{{customer_name}}", CustomerName)
                .Replace("{{company_email}}", " Zimabedakcompany@gmail.com")
                .Replace("{{company_phone}}", "+967776896588")
                .Replace("{{company_address}}", "حضر موت تريم شارع المحاضر")
                .Replace("{{current_year}}", DateTime.Now.Year.ToString())
                .Replace("{{email_message}}", message);
            Console.WriteLine(template);

            var builder = new BodyBuilder { HtmlBody = template };
            email.Body = builder.ToMessageBody();

            try
            {
                using var smtp = new SmtpClient();
                Console.WriteLine(
                    $"Host is {_mailSettings.Host} and Email is {_mailSettings.Email} and Password is {_mailSettings.Password}"
                );
                await smtp.ConnectAsync(
                    _mailSettings.Host,
                    _mailSettings.Port,
                    SecureSocketOptions.SslOnConnect
                );
                await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
                _logger.LogInformation("Email sent successfully to {Email}", mailto);
            }
            catch (SmtpProtocolException ex)
            {
                _logger.LogError(ex, "SMTP Protocol Error: {Message}", ex.Message);
                throw new InvalidOperationException(
                    "Failed to send email due to an SMTP protocol error.",
                    ex
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected Error: {Message}", ex.Message);
                throw new InvalidOperationException(
                    "Failed to send email due to an unexpected error.",
                    ex
                );
            }
        }
    }
}
