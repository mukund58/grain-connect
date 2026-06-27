using System.Threading;
using System.Threading.Tasks;
using backend.Application.Interfaces;
using backend.Domain.Entities;

namespace backend.Infrastructure.Repositories;

public class ActivityLogRepository : IActivityLogRepository
{
    private readonly IAppDbContext _dbContext;

    public ActivityLogRepository(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(ActivityLog activityLog)
    {
        _dbContext.ActivityLogs.Add(activityLog);
    }
}
