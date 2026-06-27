using System.Threading;
using System.Threading.Tasks;

namespace backend.Application.Interfaces;

public interface IActivityLogService
{
    Task LogAsync(string action, string details, string? userId = null, CancellationToken cancellationToken = default);
}
