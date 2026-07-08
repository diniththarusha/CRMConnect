using CRMConnect.Data;
using CRMConnect.Models;

namespace CRMConnect.Services;

public class SalesActivityService
{
    private readonly SalesActivityRepository _repository;

    public SalesActivityService(SalesActivityRepository repository)
    {
        _repository = repository;
    }

    public List<SalesActivity> GetAll() => _repository.GetAll();
    public List<SalesActivity> GetByCustomerId(int customerId) => _repository.GetByCustomerId(customerId);
    public SalesActivity? GetById(int id) => _repository.GetById(id);

    public (bool Success, string? Error) Create(SalesActivity activity)
    {
        var error = Validate(activity);
        if (error != null) return (false, error);
        _repository.Insert(activity);
        return (true, null);
    }

    public (bool Success, string? Error) Update(SalesActivity activity)
    {
        var error = Validate(activity);
        if (error != null) return (false, error);
        if (_repository.GetById(activity.ActivityId) == null) return (false, "Activity not found.");
        _repository.Update(activity);
        return (true, null);
    }

    public void Delete(int id) => _repository.Delete(id);

    private static string? Validate(SalesActivity activity)
    {
        if (activity.CustomerId <= 0) return "Please select a customer.";
        if (activity.RepId <= 0) return "Please select a sales rep.";
        var validStages = new[] { "Lead", "Negotiation", "Closed" };
        if (!validStages.Contains(activity.Stage)) return "Invalid stage selected.";
        if (activity.ActivityValue is < 0) return "Deal value cannot be negative.";
        return null;
    }
}
