using Microsoft.Win32.SafeHandles;
using UnityAsset.NET.FileSystem;

namespace UnityCN_Helper;

public sealed class DirectFileInfo : IVirtualFileInfo, IDisposable
{
    private readonly Lock _gate = new();
    private SafeFileHandle? _handle;
    private bool _disposed;

    public string Path { get; }
    public string Name { get; }
    public long Length { get; }
    public FileType FileType { get; set; }

    public SafeFileHandle Handle
    {
        get
        {
            lock (_gate)
            {
                ThrowIfDisposed();
                return _handle ??= File.OpenHandle(Path, FileMode.Open, FileAccess.Read, FileShare.Read);
            }
        }
    }

    public DirectFileInfo(string path)
    {
        Path = path;
        Name = System.IO.Path.GetFileName(path);
        Length = new FileInfo(path).Length;
        FileType = FileType.BundleFile;
    }

    public IVirtualFile GetFile()
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            return new DirectFile(Handle, 0, Length);
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true;
            _handle?.Dispose();
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(Path);
    }
}