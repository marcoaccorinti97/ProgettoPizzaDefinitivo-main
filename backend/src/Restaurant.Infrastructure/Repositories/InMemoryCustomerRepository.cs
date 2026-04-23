using System.Collections.Concurrent;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;

namespace Restaurant.Infrastructure.Repositories;

public sealed class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly ConcurrentDictionary<Guid, Customer> _customers = new();

    public Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToUpperInvariant();
        var customer = _customers.Values.FirstOrDefault(x => x.Email.ToUpperInvariant() == normalized);
        return Task.FromResult(customer);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _customers.TryGetValue(id, out var customer);
        return Task.FromResult(customer);
    }

    public Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        if (_customers.Values.Any(x => x.Email.Equals(customer.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Email already exists.");
        }

        _customers.TryAdd(customer.Id, customer);
        return Task.CompletedTask;
    }
}
