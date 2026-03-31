# TalkTO - Network Connectivity Tester

TalkTO is a modern, lightweight C# Windows Forms application designed to test and monitor network connectivity between two computers. It uses a bidirectional "keepalive" ping-pong protocol to visualize real-time message confirmation across a network.

![TalkTO Logo](icon2.ico)

## 🚀 Key Features

*   **Bidirectional Keepalive**: Real-time message exchange between two instances of the app.
*   **Dual-Stack Binding**: Supports both IPv4 and IPv6 for modern network environments.
*   **Visual Confirmation**:
    *   🔴 **Red Text**: Messages sent but not yet acknowledged by the remote peer.
    *   🟢 **Green Text**: Messages successfully confirmed by the remote peer.
*   **Status Indicators**: Instant feedback on connection states (Disconnected, Listening, Connected).
*   **Standalone Build**: Single-executable publish that runs without requiring a .NET installation on the target machine.

## 🛠️ How it Works

1.  **Peer-to-Peer Loop**: When Computer A connects to Computer B, it sends the first message.
2.  **Acknowledgment**: Computer B receives the message, logs it, and sends back an `ACK` (Acknowledgment).
3.  **Green Light**: Once Computer A receives the `ACK`, it updates the original message text to green.
4.  **Ping-Pong Sequence**: To ensure full connectivity, Computer B then waits 1 second and sends its own message back to Computer A, starting the cycle anew.

## 💻 Build & Publish

### Prerequisites
*   [.NET SDK 10.0](https://dotnet.microsoft.com/download) (or latest)

### Commands

To build the project for debugging:
```powershell
dotnet build TalkTO\TalkTO.csproj
```

To **Publish** as a single-file executable (includes all dependencies):
```powershell
dotnet publish TalkTO\TalkTO.csproj -c Release /p:PublishProfile=TalkTO\Properties\PublishProfiles\FolderProfile.pubxml
```
*The output will be generated in `TalkTO\bin\Publish\TalkTO.exe`.*

## 🚦 Quick Start

1.  **Computer A (Host)**: 
    *   Enter a port (default: 5000).
    *   Click **Start Listening**.
2.  **Computer B (Client)**: 
    *   Enter the IP Address of Computer A.
    *   Enter the same port.
    *   Click **Connect**.
3.  **Monitor**: Watch the log box for incoming and outgoing heartbeats.

---
Developed by **Laboratory 404**