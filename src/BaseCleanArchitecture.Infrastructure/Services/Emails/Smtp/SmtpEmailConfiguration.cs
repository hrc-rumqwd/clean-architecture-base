namespace BaseCleanArchitecture.Infrastructure.Services.Emails.Smtp
{
    public class SmtpEmailConfiguration
    {
        public string? SubjectPrefix { get; set; }
        public string Server { get; set; }
        public int Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
