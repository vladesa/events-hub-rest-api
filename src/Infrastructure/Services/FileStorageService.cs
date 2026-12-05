using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class FileStorageService(ILogger<FileStorageService> logger) : IFileStorage
{
    public Task UploadAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        logger.LogInformation("Storing file at path: {Path}", path);
        return Task.CompletedTask;
    }
}