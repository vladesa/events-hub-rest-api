namespace Application.Common.Interfaces.Services;

public interface IFileStorage
{
    Task UploadAsync(string path, Stream content, CancellationToken cancellationToken);
}