using CRMConnect.Data;
using CRMConnect.Models;

namespace CRMConnect.Services;

public class CustomerService
{
    private readonly CustomerRepository _repository;

    public CustomerService(CustomerRepository repository)
    {
        _repository = repository;
    }

    public List<Customer> GetAll() => _repository.GetAll();

    public Customer? GetById(int id) => _repository.GetById(id);

    public (bool Success, string? Error) Create(Customer customer)
    {
        var validation = Validate(customer);
        if (validation != null) return (false, validation);

        _repository.Insert(customer);
        return (true, null);
    }

    public (bool Success, string? Error) Update(Customer customer)
    {
        var validation = Validate(customer);
        if (validation != null) return (false, validation);

        if (_repository.GetById(customer.CustomerId) == null)
            return (false, "Customer not found.");

        _repository.Update(customer);
        return (true, null);
    }

    public void Delete(int id) => _repository.Delete(id);

    private static string? Validate(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.Name))
            return "Customer name is required.";
        if (!string.IsNullOrWhiteSpace(customer.Email) && !customer.Email.Contains('@'))
            return "Email address looks invalid.";
        return null;
    }
}
