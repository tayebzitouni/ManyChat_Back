namespace ManyChat_back.Application.Common.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(
            string mailto,
            string subject,
            string body,
            string link,
            string btnText,
            string message,
            string CustomerName
        );
    }
}
