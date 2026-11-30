using BaseCleanArchitecture.Domain.Commons;
using BaseCleanArchitecture.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaseCleanArchitecture.Domain.Customers
{
    public class Customer : Entity
    {
        private Customer(Guid id, string name, Email email) : base(id)
        {
            Name = name;
            Email = email;
        }

        public string Name { get; private set; }
        public Email Email { get; private set; }

        public static Customer Create(string name, Email email)
        {
            if (string.IsNullOrEmpty(name))
                throw new DomainException("Customer name cannot be empty");

            var customer = new Customer(Guid.NewGuid(), name, email);

            customer.RaiseDomainEvent(new CustomerCreatedDomainEvent(customer.Id));

            return customer;
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException("Customer name cannot be empty.");
            }

            Name = name;
        }
    }
}
