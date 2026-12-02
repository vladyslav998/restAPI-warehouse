using Application.Common;
using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace Infrastructure.Persistence.Services;

public sealed class LocalFileStorage(IOptions<ApplicationSettings> options) : IFileStorage
{
    private readonly string _rootPath = Path.GetFullPath(options.Value.StorageRootPath);

    public async Task SaveAsync(
        string relativePath,
        Stream content,
        CancellationToken cancellationToken)
    {
        var fullPath = ResolvePath(relativePath);
        var directory = Path.GetDirectoryName(fullPath)
            ?? throw new InvalidOperationException("The upload directory is invalid.");
        Directory.CreateDirectory(directory);

        await using var file = new FileStream(
            fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            bufferSize: 81920, useAsync: true);
        await content.CopyToAsync(file, cancellationToken);
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var fullPath = ResolvePath(relativePath);
        if (File.Exists(fullPath)) File.Delete(fullPath);
        return Task.CompletedTask;
    }

    private string ResolvePath(string relativePath)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath));
        var rootWithSeparator = _rootPath.EndsWith(Path.DirectorySeparatorChar)
            ? _rootPath
            : _rootPath + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(rootWithSeparator, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The requested file path is outside the storage directory.");
        }
        return fullPath;
    }
}
