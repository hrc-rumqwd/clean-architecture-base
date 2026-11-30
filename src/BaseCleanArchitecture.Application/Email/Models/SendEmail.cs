namespace BaseCleanArchitecture.Infrastructure.Services.Emails.Smtp.Models
{
    public record SendMailRequest(
        string Title,
        string Body,
        string ReceiverEmail
    );
    public class SendMailResult
    {
        public bool IsSent { get; set; }
        public string ReceiverEmail { get; set; }
        public DateTime TriggerAt { get; set; }
        public string Message { get; set; }
    }
}
