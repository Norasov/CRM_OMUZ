namespace Application.Interfaces;

public interface IEmailQueue
{
    Task EnqueueAsync(string to, string subject, string body);
}
