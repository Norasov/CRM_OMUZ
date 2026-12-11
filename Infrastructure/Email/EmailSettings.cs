namespace Infrastructure.Email;

public class EmailSettings
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Education CRM";

    public int WorkerIntervalSeconds { get; set; } = 5;

    public int MaxAttempts { get; set; } = 3;
}
