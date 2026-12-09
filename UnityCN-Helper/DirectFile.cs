using Microsoft.Win32.SafeHandles;
using UnityAsset.NET.FileSystem;

namespace UnityCN_Helper;

public sealed class DirectFile : IVirtualFile
{
    private readonly SafeFileHandle _handle;
    private readonly long _start;
    private long _position;

    public DirectFile(SafeFileHandle handle, long start, long length)
    {
        if (start < 0 || length < 0 || start > long.MaxValue - length)
            throw new ArgumentOutOfRangeException(nameof(length));
        _handle = handle;
        _start = start;
        Length = length;
    }

    public long Length { get; }

    public long Position
    {
        get { ThrowIfDisposed(); return _position; }
        set
        {
            ThrowIfDisposed();
            if (value < 0 || value > Length)
                throw new ArgumentOutOfRangeException(nameof(value));
            _position = value;
        }
    }

    public uint Read(Span<byte> buffer, uint offset, uint count)
    {
        ThrowIfDisposed();
        if (offset > (uint)buffer.Length || count > (uint)buffer.Length - offset)
            throw new ArgumentOutOfRangeException(nameof(count));
        var available = (int)Math.Min((long)count, Length - _position);
        if (available == 0)
            return 0;
        var read = RandomAccess.Read(_handle, buffer.Slice((int)offset, available), _start + _position);
        _position += read;
        return (uint)read;
    }

    private void ThrowIfDisposed()
        => ObjectDisposedException.ThrowIf(_handle.IsClosed, this);
}