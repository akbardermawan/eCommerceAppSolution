
using eCommerceApp.Application.Services.Interfaces.Logging;
using Microsoft.Extensions.Logging;

namespace eCommerceApp.Infrastructure.Services
{
    internal class SerilogLoggerAdapter<T>(ILogger<T> logger) : IAppLogger<T>
    {
        public void LogError(Exception es, string message)
        {
          logger.LogError(es, message);
        }

        public void LogInformation(string message)
        {
           logger.LogInformation(message);
        }

        public void LogWarning(string message)
        {
            logger?.LogWarning(message);
        }
    }
}
