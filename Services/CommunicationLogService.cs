using CRMConnect.Data;
using CRMConnect.Models;

namespace CRMConnect.Services;

public class CommunicationLogService
{
    private readonly CommunicationLogRepository _repository;
    private static readonly string[] ValidTypes = { "Call", "Email", "Meeting" };

    public CommunicationLogService(CommunicationLogRepository repository)
    {
        _repository = repository;
    }

    public List<CommunicationLog> GetAll() => _repository.GetAll();
    public List<CommunicationLog> GetByCustomerId(int customerId) => _repository.GetByCustomerId(customerId);

    public (bool Success, string? Error) Create(CommunicationLog log)
    {
        if (log.CustomerId <= 0) return (false, "Please select a customer.");
        if (log.RepId <= 0) return (false, "Please select a rep.");
        if (!ValidTypes.Contains(log.LogType)) return (false, "Invalid communication type.");
        if (string.IsNullOrWhiteSpace(log.Summary)) return (false, "Please add a summary of the communication.");

        _repository.Insert(log);
        return (true, null);
    }

    public void Delete(int id) => _repository.Delete(id);
}
