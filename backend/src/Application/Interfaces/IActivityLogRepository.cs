using System.Threading;
using System.Threading.Tasks;
using backend.Domain.Entities;

namespace backend.Application.Interfaces;

public interface IActivityLogRepository
{
    void Add(ActivityLog activityLog);
}
