using NovoDwarf.FS.Files;
using NovoDwarf.FS.Streams;
using Xunit;

namespace NovoDwarf.FS.Tests;

public sealed class FileSystemTests
{
    [Fact]
    public async Task WriteAndReadBytesRoundTrips()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
      
        try
        {
            var appender = new DefaultFileAppender();
            await appender.AppendAllBytesAsync(path, new byte[] { 1, 2 });
            appender.AppendAllBytes(path, [3]);

            Assert.Equal(new byte[] { 1, 2, 3 }, await File.ReadAllBytesAsync(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void DisposingStreamDisposesOwnedStream()
    {
        var inner = new MemoryStream();
        var stream = new FileSystemStream(inner);

        stream.Dispose();

        Assert.False(inner.CanRead);
    }
}
