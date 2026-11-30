using BaseCleanArchitecture.Domain.Commons;
namespace BaseCleanArchitecture.Domain.DomainErrors
{
    public static class Email
    {
        public static readonly Error InvalidFormat = new(
            "Email.InvalidFormat",
            "The email address is not in a valid format.");
    }
}
