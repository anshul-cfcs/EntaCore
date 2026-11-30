using Application.DTOs;

namespace Application.Interfaces
{
    public interface IMailService
    {
        Task SendMailHtmlAsync(MailConfigModel mailConfigModel);
    }
}
