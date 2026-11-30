namespace BaseCleanArchitecture.Domain.Commons
{
    public class DomainException : Exception
    {
        public string Message { get; set; }

        public DomainException(string message)
        {
            Message = message;
        }
    }
}
