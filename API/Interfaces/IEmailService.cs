namespace api.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(string sendBody, string sendFrom, string sendTo, string sendSubject);
    }
}
