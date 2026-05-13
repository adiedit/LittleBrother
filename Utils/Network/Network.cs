using Crypto;
using System.Buffers.Text;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Network
{
    public class Net
    {
        private Socket sock;
        private MessageFormating MF = new MessageFormating();
        private SymmetricKey Skey;

        // Bytes received from the socket that belong to the NEXT message.
        // TCP coalescing can deliver multiple logical messages in one Receive call;
        // this buffer holds the overflow so nothing is lost.
        private readonly List<byte> _recvLeftover = new();

        public SymmetricKey GetSymmetricKey() => Skey;
        public void SetSymmetricKey(SymmetricKey key) => Skey = key;

        public Net()
        {
            sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }
        public Net(Socket socket) { sock = socket; }
        public Net(Socket socket, byte[] key) { sock = socket; Skey = new SymmetricKey(key); }
        public Net(Socket socket, SymmetricKey skey) { sock = socket; Skey = skey; }

        public byte[] ReceiveMessageToBytes(int size = 1024)
        {
            byte[] buffer = new byte[size];
            int received = sock.Receive(buffer, 0, buffer.Length, 0);
            Array.Resize(ref buffer, received);
            return buffer;
        }

        public string ReceiveMessageToString(int size = 8192)
        {
            try
            {
                byte[] suffixBytes = Encoding.UTF8.GetBytes(Protocol.PrefixSuffix.MessageSuffix);

                // Start with any bytes left over from a previous over-read
                var buf = new List<byte>(_recvLeftover);
                _recvLeftover.Clear();

                byte[] temp = new byte[size];

                while (true)
                {
                    // Search for the suffix in what we have so far
                    byte[] current = buf.ToArray();
                    int suffixPos = FindBytePattern(current, 0, current.Length, suffixBytes);
                    if (suffixPos != -1)
                    {
                        int messageEnd = suffixPos + suffixBytes.Length;

                        // Everything after the suffix belongs to the next message
                        if (messageEnd < current.Length)
                            _recvLeftover.AddRange(current[messageEnd..]);

                        return Encoding.UTF8.GetString(current, 0, messageEnd);
                    }

                    // Need more data from the socket
                    int received = sock.Receive(temp, 0, temp.Length, SocketFlags.None);
                    if (received == 0) break;
                    buf.AddRange(temp[..received]);
                }

                return Encoding.UTF8.GetString(buf.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error receiving message: {ex.Message}");
                return string.Empty;
            }
        }

        public string ReceiveDecryptedMessageToString(int size = 8192)
        {
            string MSG = ReceiveMessageToString(size);
            if (MF.CheckIfMessageIsValid(MSG))
                return Encoding.UTF8.GetString(Skey.DecryptWithBase64(MF.ConvertToReadableMessage(MSG)));

            Console.WriteLine($"Invalid Message Received! Length={MSG.Length}, Preview='{(MSG.Length > 60 ? MSG[..60] : MSG)}'");
            return string.Empty;
        }

        public byte[] ReceiveDecryptedMessageToBytes(int size = 8192)
        {
            string MSG = ReceiveMessageToString(size);
            if (MF.CheckIfMessageIsValid(MSG))
                return Skey.DecryptWithBase64(MF.ConvertToReadableMessage(MSG));

            Console.WriteLine($"Invalid Message Received! Length={MSG.Length}");
            return null;
        }

        private static int FindBytePattern(byte[] buffer, int offset, int length, byte[] pattern)
        {
            int patLen = pattern.Length;
            int limit = offset + length - patLen;
            for (int i = offset; i <= limit; i++)
            {
                if (buffer[i] != pattern[0]) continue;
                bool match = true;
                for (int j = 1; j < patLen; j++)
                    if (buffer[i + j] != pattern[j]) { match = false; break; }
                if (match) return i;
            }
            return -1;
        }

        private static readonly byte[] HeavyTransferEndMarker = { 0x00, 0x01, 0x02, 0x01, 0x00 };

        public void SendHeavyEncryptedMessageFromBytes(byte[] data)
        {
            if (data == null) { SendEncryptedStringToServer("0"); return; }

            const int ProgressInterval = 1024 * 1024;
            byte[] endMarker = HeavyTransferEndMarker;
            int endMarkerLen = endMarker.Length;
            int maxWire = Protocol.Settings.NetworkSettings.MaxChunkSize;

            int envelopeOverhead = Encoding.UTF8.GetByteCount(MF.ConvertToServerReadableMessage(string.Empty));
            int maxBase64Chars = maxWire - envelopeOverhead - endMarkerLen;
            int plaintextChunkSize = (maxBase64Chars * 3 / 4 / 3) * 3;

            if (plaintextChunkSize <= 0)
                throw new InvalidOperationException(
                    $"MaxChunkSize ({maxWire}) is too small. " +
                    $"envelopeOverhead={envelopeOverhead}, endMarkerLen={endMarkerLen}, " +
                    $"maxBase64Chars={maxBase64Chars}");

            // 1. Size header
            SendEncryptedStringToServer(data.Length.ToString());
            Console.WriteLine($"[TX] Sent size header: {data.Length}");

            // 2. Chunk loop
            int offset = 0, lastProgress = 0;
            while (offset < data.Length)
            {
                int currentChunkSize = Math.Min(plaintextChunkSize, data.Length - offset);
                byte[] chunk = new byte[currentChunkSize];
                Buffer.BlockCopy(data, offset, chunk, 0, currentChunkSize);

                string encryptedBase64 = Skey.EncryptWithBase64(chunk);
                string envelope = MF.ConvertToServerReadableMessage(encryptedBase64);
                byte[] envelopeBytes = Encoding.UTF8.GetBytes(envelope);

                byte[] packet = new byte[envelopeBytes.Length + endMarkerLen];
                Buffer.BlockCopy(envelopeBytes, 0, packet, 0, envelopeBytes.Length);
                Buffer.BlockCopy(endMarker, 0, packet, envelopeBytes.Length, endMarkerLen);
                sock.Send(packet);

                offset += currentChunkSize;
                if (offset - lastProgress >= ProgressInterval)
                {
                    lastProgress = offset;
                    Console.WriteLine($"[TX] {offset:N0} / {data.Length:N0} bytes ({offset * 100.0 / data.Length:F1}%)");
                }
            }
            Console.WriteLine($"[TX] Done — {data.Length:N0} bytes.");
        }

        public byte[] ReceiveHeavyDecryptedMessageToBytes()
        {
            const int StallTimeoutMs = 30_000;
            const int MaxBufferBacklog = 1024 * 1024 * 16;

            // Declared at method scope so the finally block can access them for the
            // leftover-bytes fix (bytes over-read beyond the last chunk marker must be
            // preserved in _recvLeftover for the next ReceiveMessageToString call).
            byte[] ring = new byte[MaxBufferBacklog];
            int ringStart = 0;
            int ringEnd = 0;
            int previousTimeout = sock.ReceiveTimeout;

            // ── Apply timeout BEFORE reading the size header ──────────────────
            // Previously the timeout was set AFTER ReceiveDecryptedMessageToString,
            // so a server that crashed mid-response (e.g. due to a null-postgres
            // exception in GetRuleHits) would leave the client hanging forever in
            // ReceiveMessageToString waiting for a size header that would never arrive.
            sock.ReceiveTimeout = StallTimeoutMs;

            try
            {
                // 1. Size header — timeout is now active for this read too
                string sizeStr = ReceiveDecryptedMessageToString(8192);
                Console.WriteLine($"[RX Heavy] Size header: '{sizeStr}'");

                if (!int.TryParse(sizeStr, out int expectedSize) || expectedSize < 0)
                    throw new InvalidDataException($"Invalid or missing size header: '{sizeStr}'");
                if (expectedSize == 0) return null;

                byte[] endMarker = HeavyTransferEndMarker;
                int endMarkerLen = endMarker.Length;
                int maxChunk = Protocol.Settings.NetworkSettings.MaxChunkSize;

                // Seed ring buffer with any bytes already over-read by ReceiveMessageToString
                if (_recvLeftover.Count > 0)
                {
                    byte[] seed = _recvLeftover.ToArray();
                    _recvLeftover.Clear();
                    Buffer.BlockCopy(seed, 0, ring, 0, seed.Length);
                    ringEnd = seed.Length;
                    Console.WriteLine($"[RX Heavy] Seeded {ringEnd} leftover bytes into ring");
                }

                using var output = new MemoryStream(expectedSize);
                int totalDecrypted = 0, lastProgress = 0;

                while (totalDecrypted < expectedSize)
                {
                    // Process every complete chunk already in the ring
                    while (true)
                    {
                        int markerPos = FindBytePattern(ring, ringStart, ringEnd - ringStart, endMarker);
                        if (markerPos == -1) break;

                        int payloadLen = markerPos - ringStart;
                        string chunkStr = Encoding.UTF8.GetString(ring, ringStart, payloadLen);
                        ringStart = markerPos + endMarkerLen;

                        try
                        {
                            if (!MF.CheckIfMessageIsValid(chunkStr))
                            {
                                Console.WriteLine($"[WARN] Invalid envelope (len={payloadLen}) — skipping.");
                                continue;
                            }
                            byte[] decryptedChunk = Skey.DecryptWithBase64(MF.ConvertToReadableMessage(chunkStr));
                            output.Write(decryptedChunk, 0, decryptedChunk.Length);
                            totalDecrypted += decryptedChunk.Length;

                            if (totalDecrypted - lastProgress >= 1024 * 1024)
                            {
                                lastProgress = totalDecrypted;
                                Console.WriteLine($"[RX] {totalDecrypted:N0} / {expectedSize:N0} bytes ({totalDecrypted * 100.0 / expectedSize:F1}%)");
                            }
                        }
                        catch (CryptographicException ex)
                        {
                            Console.WriteLine($"[ERROR] Decrypt failed: {ex.Message}");
                        }

                        if (totalDecrypted >= expectedSize) break;
                    }

                    if (totalDecrypted >= expectedSize) break;

                    // Compact ring buffer if needed
                    int used = ringEnd - ringStart;
                    if (ringEnd > ring.Length - maxChunk)
                    {
                        Buffer.BlockCopy(ring, ringStart, ring, 0, used);
                        ringStart = 0;
                        ringEnd = used;
                    }

                    // Read more from socket
                    int received;
                    try
                    {
                        received = sock.Receive(ring, ringEnd,
                            Math.Min(maxChunk, ring.Length - ringEnd), SocketFlags.None);
                    }
                    catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
                    {
                        throw new TimeoutException(
                            $"Socket timed out after {StallTimeoutMs / 1000}s ({totalDecrypted}/{expectedSize} bytes).", ex);
                    }

                    if (received == 0)
                        throw new EndOfStreamException(
                            $"Connection closed after {totalDecrypted}/{expectedSize} bytes.");

                    ringEnd += received;
                }

                Console.WriteLine($"[RX] Transfer complete — {totalDecrypted:N0} bytes.");
                return output.ToArray();
            }
            finally
            {
                sock.ReceiveTimeout = previousTimeout;

                // Preserve any bytes over-read beyond the last chunk marker.
                // Without this, two consecutive ReceiveHeavyDecryptedMessageToBytes
                // calls (FetchOutputCounts: counts then rule-hits) silently drop the
                // size-header bytes of the second message, causing ReceiveMessageToString
                // to scan chunk data forever for the framing suffix and hold _netLock
                // indefinitely — every tab then shows "Loading..." permanently.
                int leftoverByteCount = ringEnd - ringStart;
                if (leftoverByteCount > 0)
                {
                    _recvLeftover.AddRange(new ArraySegment<byte>(ring, ringStart, leftoverByteCount));
                    Console.WriteLine($"[RX Heavy] Preserved {leftoverByteCount} leftover bytes for next receive.");
                }
            }
        }

        public void SendStringToServer(string message)
        {
            sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage(message)));
        }
        public void SendEncryptedStringToServer(string message)
        {
            SendStringToServer(Skey.EncryptWithBase64(Encoding.UTF8.GetBytes(message)));
        }
        public void SendEncryptedBytesToServer(byte[] message)
        {
            SendStringToServer(Skey.EncryptWithBase64(message));
        }
        public void SendEncryptedLenAndBytesToServer(byte[] message)
        {
            string str = Skey.EncryptWithBase64(message);
            SendEncryptedStringToServer($"{str.Length + 19}");
            SendStringToServer(str);
        }
        public void SendRawBytesToServer(byte[] message) { sock.Send(message); }
        public bool IsOnline() => sock.Connected;
        public void CloseConnection() { sock.Close(); }
    }

    public class MessageFormating
    {
        public string ConvertToServerReadableMessage(string message)
            => Protocol.PrefixSuffix.MessagePrefix + message + Protocol.PrefixSuffix.MessageSuffix;

        public string ConvertToReadableMessage(string message)
        {
            message = message[..^10];
            return message.Remove(0, 9);
        }

        public bool CheckIfMessageIsValid(string message)
            => message.StartsWith(Protocol.PrefixSuffix.MessagePrefix) &&
               message.EndsWith(Protocol.PrefixSuffix.MessageSuffix);
    }

    public class ClientRSA
    {
        private RSACryptoServiceProvider rsa;

        public ClientRSA(RSACryptoServiceProvider rsaa) { rsa = rsaa; }
        public ClientRSA() { rsa = new RSACryptoServiceProvider(2048); }

        public void MakeFolderForKeys(string directory)
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "server_public_key.pem"), GetPublicKey());
            File.WriteAllText(Path.Combine(directory, "server_private_key.pem"), GetPrivateKey());
        }

        public string GetPublicKey() => rsa.ExportSubjectPublicKeyInfoPem();
        public string GetPrivateKey() => rsa.ExportPkcs8PrivateKeyPem();

        public void SetPublicKey(string publickey) => rsa.ImportFromPem(publickey);
        public void SetPublicKeyFromFile(string filepath) => rsa.ImportFromPem(File.ReadAllText(filepath));
        public void SetPrivateKeyFromFile(string filepath) => rsa.ImportFromPem(File.ReadAllText(filepath));
        public void SetPrivateKey(string privatekey) => rsa.ImportFromPem(privatekey);

        public byte[] EncryptData(byte[] data) => rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1);
        public byte[] DecryptData(byte[] data) => rsa.Decrypt(data, RSAEncryptionPadding.Pkcs1);

        // ── Server-side key exchange ──────────────────────────────────────────
        public static byte[] ManageAndGetSymmetricKeyExchange(Socket sock)
        {
            byte[] res = null;
            ClientRSA clientRSA = new ClientRSA();
            Net net = new Net(sock);
            MessageFormating MF = new MessageFormating();

            string MSG = net.ReceiveMessageToString();
            if (MF.CheckIfMessageIsValid(MSG))
            {
                Console.WriteLine("Client Sent Public Key");
                MSG = net.ReceiveMessageToString(2048);
                if (MF.CheckIfMessageIsValid(MSG))
                {
                    MSG = MF.ConvertToReadableMessage(MSG);
                    clientRSA.SetPublicKey(MSG);
                    SymmetricKey Skey = new SymmetricKey();
                    res = Skey.GetKey();
                    net.SetSymmetricKey(Skey);
                    Console.WriteLine("Generated Symmetric Key");
                    byte[] EncryptedSymmetricKey = clientRSA.EncryptData(Skey.GetKey());
                    net.SendStringToServer(Convert.ToBase64String(EncryptedSymmetricKey));
                    Console.WriteLine("Sent the Symmetric Key to Client");
                    MSG = net.ReceiveMessageToString();
                    if (MF.CheckIfMessageIsValid(MSG))
                    {
                        MSG = MF.ConvertToReadableMessage(MSG);
                        MSG = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MSG));
                        if (MSG == Protocol.FunctionalMessages.KeyExchange.GotSymmetricKey)
                        {
                            Console.WriteLine("Client confirmed receiving the Symmetric Key");
                            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.KeyExchange.VerifedSymmetricKey);
                            Console.WriteLine("Symmetric Key exchange was successful!");
                        }
                        else Console.WriteLine("ERR: the client's message is not correct");
                    }
                    else Console.WriteLine("ERR: didn't get the confirmation message from Client");
                }
                else Console.WriteLine("ERR: didn't get the Public Key from Client");
            }
            else { sock.Close(); Console.WriteLine("ERR: the agent didn't follow the little brother protocol"); }
            return res;
        }

        // ── Client-side key exchange ──────────────────────────────────────────
        public static byte[] GetSymmetricKeyFromServer(Socket sock)
        {
            Net net = new Net(sock);
            MessageFormating MF = new MessageFormating();
            ClientRSA clientRSA = new ClientRSA();

            net.SendStringToServer(Protocol.FunctionalMessages.KeyExchange.PublicKeySent);
            net.SendStringToServer(clientRSA.GetPublicKey());

            string SymmetricKeyText = net.ReceiveMessageToString();
            if (MF.CheckIfMessageIsValid(SymmetricKeyText))
            {
                SymmetricKeyText = MF.ConvertToReadableMessage(SymmetricKeyText);
                byte[] SymmetricKeyBytes = clientRSA.DecryptData(Convert.FromBase64String(SymmetricKeyText));
                SymmetricKey Skey = new SymmetricKey(SymmetricKeyBytes);
                Console.WriteLine("Got the Symmetric Key!!!");

                net.SendStringToServer(Skey.EncryptWithBase64(
                    Encoding.UTF8.GetBytes(Protocol.FunctionalMessages.KeyExchange.GotSymmetricKey)));
                Console.WriteLine("Sent the confirmation message!!!");

                string MSG = net.ReceiveMessageToString();
                Console.WriteLine(MSG);
                if (MF.CheckIfMessageIsValid(MSG))
                {
                    MSG = MF.ConvertToReadableMessage(MSG);
                    MSG = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MSG));
                    if (MSG == Protocol.FunctionalMessages.KeyExchange.VerifedSymmetricKey)
                    {
                        Console.WriteLine("Symmetric Key exchange was successful!");
                        return Skey.GetKey();
                    }
                    else Console.WriteLine("ERR: the server's message is not correct");
                }
                else Console.WriteLine("ERR: didn't get the verification message from Server");
            }
            else Console.WriteLine("ERR: didn't get the Symmetric key");
            return null;
        }
    }

    public class NetworkFunctions
    {
        public static void DownloadUpdate(Net net, string saveDirectory)
        {
            Directory.CreateDirectory(saveDirectory);

            string fileName = net.ReceiveDecryptedMessageToString();
            if (string.IsNullOrEmpty(fileName))
                throw new Exception("Failed to receive file name from server.");

            string savePath = Path.Combine(saveDirectory, fileName);
            Console.WriteLine($"Downloading update to: {savePath}");

            try
            {
                byte[] fileBytes = net.ReceiveHeavyDecryptedMessageToBytes();
                File.WriteAllBytes(savePath, fileBytes);
                Console.WriteLine($"File saved: {savePath} ({fileBytes.Length / 1024}KB)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Download error: {ex.Message}");
                if (File.Exists(savePath))
                {
                    try { File.Delete(savePath); Console.WriteLine("Deleted incomplete file."); }
                    catch { Console.WriteLine("Could not delete incomplete file."); }
                }
                throw;
            }
        }
    }
}