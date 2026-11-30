using BaseCleanArchitecture.Domain.Commons;

namespace BaseCleanArchitecture.Domain.ValueObjects
{
    public sealed class Email : ValueObject
    {
        private Email(string value) => Value = value;

        public string Value { get; }

        public static Result<Email> Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            {
                return Result.Failure<Email>(DomainErrors.Email.InvalidFormat);
            }

            return Result.Success(new Email(email.Trim().ToLowerInvariant()));
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
