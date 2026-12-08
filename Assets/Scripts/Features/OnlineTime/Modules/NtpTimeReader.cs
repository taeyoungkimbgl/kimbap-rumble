using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Scripts.Features.OnlineTime.Modules
{
    public class NtpTimeReader
    {
        const string NtpHost = "time.google.com";
        const int NtpPort = 123;
        const int RequestTimeoutMs = 3000;
        const int PacketLength = 48;
        const int OriginateOffset = 24;
        const int TransmitOffset = 40;
        const int TimestampLength = 8;
        const int EraReferenceYear = 2026;

        static readonly DateTimeOffset NtpEpoch = new(1900, 1, 1, 0, 0, 0, TimeSpan.Zero);
        static readonly DateTimeOffset EraReferenceUtc = new(EraReferenceYear, 1, 1, 0, 0, 0, TimeSpan.Zero);

        public async Task<(DateTimeOffset Utc, double MonotonicSeconds)> GetOnlineUtcAsync(
            CancellationToken cancellationToken)
        {
            var elapsed = Stopwatch.StartNew();
            using var deadlineLifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var deadline = Task.Delay(RequestTimeoutMs, deadlineLifetime.Token);

            try
            {
                var addresses = await AwaitNetworkAsync(Dns.GetHostAddressesAsync(NtpHost), deadline)
                    .ConfigureAwait(false);
                var address = Array.Find(addresses, candidate =>
                    (candidate.AddressFamily == AddressFamily.InterNetwork && Socket.OSSupportsIPv4)
                    || (candidate.AddressFamily == AddressFamily.InterNetworkV6 && Socket.OSSupportsIPv6));
                if (address == null)
                    throw new SocketException((int)SocketError.HostNotFound);

                using var client = new UdpClient(address.AddressFamily);
                // A connected UDP socket only accepts replies from this endpoint.
                client.Connect(new IPEndPoint(address, NtpPort));
                var request = CreateRequest();
                CheckDeadline(elapsed, cancellationToken);
                await AwaitNetworkAsync(client.SendAsync(request, request.Length), deadline).ConfigureAwait(false);
                var reply = await AwaitNetworkAsync(client.ReceiveAsync(), deadline).ConfigureAwait(false);
                var receivedAt = GetMonotonicSeconds();
                var utc = ReadReplyUtc(request, reply.Buffer);
                CheckDeadline(elapsed, cancellationToken);
                return (utc, receivedAt);
            }
            finally
            {
                deadlineLifetime.Cancel();
            }
        }

        static async Task<T> AwaitNetworkAsync<T>(Task<T> operation, Task deadline)
        {
            if (await Task.WhenAny(operation, deadline).ConfigureAwait(false) == operation)
                return await operation.ConfigureAwait(false);

            // DNS and socket operations can finish after their caller has stopped waiting.
            _ = operation.ContinueWith(failed => { _ = failed.Exception; }, CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
            await deadline.ConfigureAwait(false);
            throw new TimeoutException("NTP request exceeded 3 seconds.");
        }

        static void CheckDeadline(Stopwatch elapsed, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (elapsed.ElapsedMilliseconds >= RequestTimeoutMs)
                throw new TimeoutException("NTP request exceeded 3 seconds.");
        }

        static byte[] CreateRequest()
        {
            var request = new byte[PacketLength];
            request[0] = (4 << 3) | 3; // Version 4, client mode.
            var transmit = request.AsSpan(TransmitOffset, TimestampLength);
            do
            {
                RandomNumberGenerator.Fill(transmit);
            }
            while (BinaryPrimitives.ReadUInt64BigEndian(transmit) == 0);

            return request;
        }

        static DateTimeOffset ReadReplyUtc(byte[] request, byte[] reply)
        {
            if (reply.Length < PacketLength)
                throw new InvalidDataException("NTP reply was shorter than 48 bytes.");

            var version = (reply[0] >> 3) & 7;
            var mode = reply[0] & 7;
            var leap = reply[0] >> 6;
            var stratum = reply[1];
            if ((version != 3 && version != 4) || mode != 4)
                throw new InvalidDataException("NTP reply had an invalid version or mode.");
            if (leap == 3 || stratum < 1 || stratum > 15)
                throw new InvalidDataException("NTP reply did not contain a synchronized server time.");
            if (!reply.AsSpan(OriginateOffset, TimestampLength)
                .SequenceEqual(request.AsSpan(TransmitOffset, TimestampLength)))
                throw new InvalidDataException("NTP reply did not match this request.");

            var transmit = BinaryPrimitives.ReadUInt64BigEndian(reply.AsSpan(TransmitOffset, TimestampLength));
            if (transmit == 0)
                throw new InvalidDataException("NTP reply contained a zero transmit timestamp.");

            // A signed difference on the wire timestamp selects the era closest to the reference.
            var reference = (ulong)(EraReferenceUtc - NtpEpoch).TotalSeconds << 32;
            var offset = unchecked((long)(transmit - reference));
            var wholeSeconds = offset >> 32;
            var fraction = offset & uint.MaxValue;
            var fractionTicks = (fraction * TimeSpan.TicksPerSecond) >> 32;
            return EraReferenceUtc.AddTicks(wholeSeconds * TimeSpan.TicksPerSecond + fractionTicks);
        }

        public double GetMonotonicSeconds()
        {
            return Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
        }
    }
}
