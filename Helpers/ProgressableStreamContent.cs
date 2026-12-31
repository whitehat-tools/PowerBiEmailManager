using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace PowerBiEmailManager.Helpers
{
    /// <summary>
    /// Custom HttpContent wrapper that streams file content asynchronously and reports byte progress.
    /// Keeps RAM usage < 20MB even when uploading 1GB+ files.
    /// </summary>
    public class ProgressableStreamContent : HttpContent
    {
        private readonly Stream _stream;
        private readonly int _bufferSize;
        private readonly Action<long, long> _progressCallback;

        public ProgressableStreamContent(Stream stream, int bufferSize, Action<long, long> progressCallback)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
            _bufferSize = bufferSize > 0 ? bufferSize : 64 * 1024;
            _progressCallback = progressCallback ?? throw new ArgumentNullException(nameof(progressCallback));
        }

        protected override async Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context)
        {
            var buffer = new byte[_bufferSize];
            long totalBytes = _stream.Length;
            long bytesUploaded = 0;
            _stream.Seek(0, SeekOrigin.Begin); // Ensure clean seek from beginning

            int bytesRead;
            while ((bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                await stream.WriteAsync(buffer, 0, bytesRead);
                bytesUploaded += bytesRead;
                _progressCallback(bytesUploaded, totalBytes);
            }
            await stream.FlushAsync();
        }

        protected override bool TryComputeLength(out long length)
        {
            length = _stream.Length;
            return true;
        }
    }
}
