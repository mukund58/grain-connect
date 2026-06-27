using System.Threading;
using System.Threading.Tasks;
using backend.Application.Interfaces;
using backend.Domain.Entities;

namespace backend.Application.Services;

public class ActivityLogService : IActivityLogService
{
    private readonly IActivityLogRepository _activityLogRepository;
    private readonly IAppDbContext _dbContext;

    public ActivityLogService(IActivityLogRepository activityLogRepository, IAppDbContext dbContext)
    {
        _activityLogRepository = activityLogRepository;
        _dbContext = dbContext;
    }

    public async Task LogAsync(string action, string details, string? userId = null, CancellationToken cancellationToken = default)
    {
        var log = new ActivityLog
        {
            Action = action,
            Details = details,
            UserId = userId
        };

        _activityLogRepository.Add(log);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
