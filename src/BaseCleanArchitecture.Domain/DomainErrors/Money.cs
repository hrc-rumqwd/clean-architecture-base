using BaseCleanArchitecture.Domain.Commons;

namespace BaseCleanArchitecture.Domain.DomainErrors;

public static class Money
{
    public static readonly Error NegativeCurrencyValue = new(
        "Money.NegativeCurrencyValue",
        "The currency could not be negative.");
}
