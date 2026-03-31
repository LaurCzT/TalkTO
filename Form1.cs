using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace TalkTO;

public partial class Form1 : Form
{
    private TcpListener? _listener;
    private TcpClient? _client;
    private NetworkStream? _stream;
    private StreamWriter? _writer;
    private StreamReader? _reader;
    private bool _isConnected = false;
    private bool _isListening = false;
    private int _msgCounter = 0;
    private System.Threading.CancellationTokenSource? _cts;

    public Form1()
    {
        InitializeComponent();
    }

    private void btnListen_Click(object sender, EventArgs e)
    {
        if (_isListening)
        {
            StopAll();
            return;
        }

        int port = (int)nudPort.Value;
        try
        {
            _listener = new TcpListener(IPAddress.IPv6Any, port);
            _listener.Server.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, false);
            _listener.Start();
            _isListening = true;
            btnListen.Text = "Stop Listening";
            Log("System", $"Listening on port {port}...", Color.Cyan);
            UpdateStatus("Listening...", Color.Yellow);

            _cts = new System.Threading.CancellationTokenSource();
            Task.Run(() => AcceptClients(_cts.Token));
        }
        catch (Exception ex)
        {
            Log("Error", $"Could not start listener: {ex.Message}", Color.Red);
        }
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        if (_isConnected)
        {
            StopAll();
            return;
        }

        string ip = txtRemoteIp.Text;
        int port = (int)nudPort.Value;

        try
        {
            UpdateStatus("Connecting...", Color.Yellow);
            Log("System", $"Connecting to {ip}:{port}...", Color.Cyan);

            _client = new TcpClient();
            await _client.ConnectAsync(ip, port);

            SetupConnection(_client);
        }
        catch (Exception ex)
        {
            Log("Error", $"Connection failed: {ex.Message}", Color.Red);
            UpdateStatus("Disconnected", Color.FromArgb(255, 128, 128));
        }
    }

    private async Task AcceptClients(System.Threading.CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                if (_listener == null) break;
                TcpClient client = await _listener.AcceptTcpClientAsync(token);

                Invoke(() => SetupConnection(client));
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                    LogUI("Error", $"Accept error: {ex.Message}", Color.Red);
            }
        }
    }

    private void SetupConnection(TcpClient client)
    {
        _client = client;
        _stream = _client.GetStream();
        _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };
        _reader = new StreamReader(_stream, Encoding.UTF8);
        _isConnected = true;
        _msgCounter = 0;

        btnConnect.Text = "Disconnect";
        btnListen.Text = "Stop Listening";
        UpdateStatus("Connected", Color.SpringGreen);
        Log("System", "Connection established!", Color.SpringGreen);

        SendNewMessage();

        _cts ??= new System.Threading.CancellationTokenSource();
        Task.Run(() => ReadLoop(_cts.Token));
    }

    private async Task ReadLoop(System.Threading.CancellationToken token)
    {
        while (!token.IsCancellationRequested && _isConnected)
        {
            try
            {
                if (_reader == null) break;
                string? line = await _reader.ReadLineAsync(token);
                if (line == null)
                {
                    Invoke(() => Disconnect("Remote closed connection"));
                    break;
                }

                ProcessIncoming(line);
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                    Invoke(() => Disconnect($"Read Error: {ex.Message}"));
                break;
            }
        }
    }

    private void ProcessIncoming(string data)
    {
        if (string.IsNullOrWhiteSpace(data)) return;

        try
        {
            var parts = data.Split('|', 3);
            if (parts.Length < 2) return;

            string type = parts[0];
            if (!int.TryParse(parts[1], out int id)) return;
            string content = parts.Length > 2 ? parts[2] : "";

            if (type == "MSG")
            {
                LogUI("RECEIVED", $"ID:{id} - {content}", Color.Gainsboro);
                SendLine($"ACK|{id}|{content}");
                LogUI("CONFIRM", $"Sent confirmation for ID:{id}", Color.Gray);

                Task.Delay(1000).ContinueWith(_ =>
                {
                    if (_isConnected) Invoke(() => SendNewMessage());
                });
            }
            else if (type == "ACK")
            {
                LogUI("ACKNOWLEDGED", $"Remote confirmed message ID:{id}", Color.SpringGreen);
                MarkConfirmed(id);
            }
        }
        catch (Exception ex)
        {
            LogUI("Error", $"Process error: {ex.Message}", Color.Orange);
        }
    }

    private void MarkConfirmed(int id)
    {
        Invoke(() =>
        {
            string searchTag = $"SENT: ID:{id}";
            int index = rtbLog.Find(searchTag, RichTextBoxFinds.None);

            if (index != -1)
            {
                int originalSelection = rtbLog.SelectionStart;
                int originalLength = rtbLog.SelectionLength;

                int lineIndex = rtbLog.GetLineFromCharIndex(index);
                int lineStart = rtbLog.GetFirstCharIndexFromLine(lineIndex);

                // Find end of line or end of text
                int lineEnd = rtbLog.Text.IndexOf('\n', index);
                if (lineEnd == -1) lineEnd = rtbLog.TextLength;

                rtbLog.Select(lineStart, lineEnd - lineStart);
                rtbLog.SelectionColor = Color.SpringGreen;

                rtbLog.Select(originalSelection, originalLength);
                rtbLog.ScrollToCaret();
            }
        });
    }

    private void tmrKeepAlive_Tick(object sender, EventArgs e)
    {
        if (!_isConnected) tmrKeepAlive.Stop();
    }

    private void SendNewMessage()
    {
        if (!_isConnected) return;

        _msgCounter++;
        string content = $"Keepalive_{_msgCounter}";

        Log("SENT", $"ID:{_msgCounter} - {content}", Color.FromArgb(255, 128, 128));
        SendLine($"MSG|{_msgCounter}|{content}");
    }

    private void SendLine(string line)
    {
        try
        {
            _writer?.WriteLine(line);
        }
        catch (Exception ex)
        {
            Disconnect($"Send Error: {ex.Message}");
        }
    }

    private void UpdateStatus(string text, Color color)
    {
        lblStatus.Text = $"Status: {text}";
        lblStatus.ForeColor = color;
    }

    private void Log(string tag, string message, Color color)
    {
        if (rtbLog.IsDisposed) return;

        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        rtbLog.AppendText($"[{timestamp}] ");

        rtbLog.SelectionStart = rtbLog.TextLength;
        rtbLog.SelectionColor = color;
        rtbLog.AppendText($"{tag}: {message}\n");

        rtbLog.ScrollToCaret();
    }

    private void LogUI(string tag, string message, Color color)
    {
        if (this.IsDisposed) return;
        Invoke(() => Log(tag, message, color));
    }

    private void Disconnect(string reason)
    {
        LogUI("System", $"Disconnected: {reason}", Color.Orange);
        StopAll();
    }

    private void StopAll()
    {
        _isConnected = false;
        _isListening = false;
        tmrKeepAlive.Stop();
        _cts?.Cancel();

        try { _writer?.Dispose(); } catch { }
        try { _reader?.Dispose(); } catch { }
        try { _stream?.Dispose(); } catch { }
        try { _client?.Dispose(); } catch { }
        try { _listener?.Stop(); } catch { }

        btnConnect.Text = "Connect";
        btnListen.Text = "Start Listening";
        UpdateStatus("Disconnected", Color.FromArgb(255, 128, 128));
    }

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        // Replace the URL with the one you want
        string url = "https://www.github.com/LaurCzT/TalkTO";

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true // This is the magic line that makes it open the browser
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unable to open link: " + ex.Message);
        }
    }
}
