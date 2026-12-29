using System.IO.MemoryMappedFiles;
using Microsoft.Win32.SafeHandles;
using SmartPackager.Compatible;

namespace SmartPackager.Documents;

// Never expose a span backed by the mapping to a caller. A stack lease pins the
// view even if Dispose runs during a stream callback or an exception unwinds.
internal sealed class DocumentSource : IDisposable
{
    private readonly ReadOnlyMemory<byte> bytes;
    private readonly MemoryMappedViewAccessor? view;
    private bool disposed;

    internal DocumentSource(ReadOnlyMemory<byte> bytes, DocumentLimits limits)
    {
        limits.Check(bytes.Length);
        this.bytes = bytes;
    }

    internal DocumentSource(string path, DocumentLimits limits)
    {
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        long length = file.Length;
        limits.Check(length);
        if (length < 8) throw new InvalidDataException("Truncated document header.");
        using var mapping = MemoryMappedFile.CreateFromFile(file, null, 0, MemoryMappedFileAccess.Read,
            HandleInheritability.None, true);
        view = mapping.CreateViewAccessor(0, length, MemoryMappedFileAccess.Read);
    }

    internal Lease Acquire()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        return view == null ? new(bytes.Span) : new(view);
    }

    public void Dispose()
    {
        disposed = true;
        view?.Dispose();
    }

    internal readonly ref struct Lease
    {
        private readonly SafeMemoryMappedViewHandle? handle;
        internal readonly ReadOnlySpan<byte> Bytes;
        internal Lease(ReadOnlySpan<byte> bytes) => Bytes = bytes;
        internal unsafe Lease(MemoryMappedViewAccessor view)
        {
            int length = checked((int)view.Capacity);
            long offset = view.PointerOffset;
            handle = view.SafeMemoryMappedViewHandle;
            byte* pointer = null;
            handle.AcquirePointer(ref pointer);
            Bytes = new(pointer + offset, length);
        }
        public void Dispose() => handle?.ReleasePointer();
    }
}
