using BaseCleanArchitecture.Domain.Commons;

namespace BaseCleanArchitecture.Domain.ValueObjects
{
    public class Money
    {
        private Money(decimal value) => Value = value;
        public decimal Value { get; }

        public static Money Zero() => new(0);

        public static Result<Money> Create(decimal value)
        {
            if(value < 0)
            {
                return Result.Failure<Money>(DomainErrors.Money.NegativeCurrencyValue);
            }

            return Result.Success(new Money(value));
        }
    }
}
