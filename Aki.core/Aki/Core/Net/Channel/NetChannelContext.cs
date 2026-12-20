using UnrealEngine;

namespace Aki.Core.Net.Channel;

public sealed class NetChannelContext
{
	private const int KCP_MTU = 1000;

	private const int KCP_HEAD_SIZE = 24;

	private const int KCP_WND_RCV = 127;

	private const int KCP_SEGMENT_SIZE = 123952;

	private const int KCP_SEND_WINDOW = 256;

	private const int KCP_RECEIVE_WINDOW = 256;

	private const int KCP_NO_DELAY = 1;

	private const int KCP_INTERVAL = 10;

	private const int KCP_RESEND = 2;

	private const int KCP_NC = 1;

	private const bool KCP_STREAM = true;

	private const byte RSA_ENCRYPT_TYPE = 2;

	private readonly INetChannelEvents Events;

	private INetChannel? CurrentChannel;

	private bool TickDrivenOutside;

	private bool MultiThreaded;

	private bool UseNewResolveIpValue = true;

	private bool OpenSendVerifyValue;

	public INetChannel? Current => CurrentChannel;

	public bool IsTickDrivenOutside
	{
		get
		{
			return TickDrivenOutside;
		}
		set
		{
			TickDrivenOutside = value;
			if (CurrentChannel != null)
			{
				CurrentChannel.IsTickDrivenOutside = value;
			}
		}
	}

	public bool IsMultiThreaded
	{
		get
		{
			return MultiThreaded;
		}
		set
		{
			MultiThreaded = value;
			if (CurrentChannel != null)
			{
				CurrentChannel.IsMultiThreaded = value;
			}
		}
	}

	public bool UseNewResolveIp
	{
		get
		{
			return UseNewResolveIpValue;
		}
		set
		{
			UseNewResolveIpValue = value;
			if (CurrentChannel != null)
			{
				CurrentChannel.UseNewResolveIp = value;
			}
		}
	}

	public bool OpenSendVerify
	{
		get
		{
			return OpenSendVerifyValue;
		}
		set
		{
			OpenSendVerifyValue = value;
			if (CurrentChannel != null)
			{
				CurrentChannel.OpenSendVerify = value;
			}
		}
	}

	public NetChannelContext(INetChannelEvents events)
	{
		Events = events;
	}

	public void TickOutside(float deltaSeconds)
	{
		CurrentChannel?.TickOutside(deltaSeconds);
	}

	public void SwitchToKcp()
	{
		SetCurrent(new KcpChannel());
	}

	public void SwitchToTcp()
	{
		SetCurrent(new TcpChannel());
	}

	public void Connect(string addr, int port)
	{
		CurrentChannel?.Connect(addr, port);
	}

	public string GetDebugString(in FArrayBuffer buffer, string separator, short msgId, int seqNo)
	{
		INetChannel currentChannel = CurrentChannel;
		if (currentChannel != null)
		{
			return currentChannel.GetDebugString(in buffer, separator, msgId, seqNo);
		}
		return string.Empty;
	}

	public bool SendM(sbyte msgType, int seqNo, short rpcId, short msgId, in FArrayBuffer buffer)
	{
		return CurrentChannel?.SendM(msgType, seqNo, rpcId, msgId, in buffer) ?? false;
	}

	public bool SetK(byte type, in FArrayBuffer key)
	{
		return CurrentChannel?.SetK(type, in key) ?? false;
	}

	public void Disconnect()
	{
		CurrentChannel?.Disconnect();
	}

	private void SetCurrent(INetChannel channel)
	{
		CurrentChannel?.Disconnect();
		CurrentChannel = channel;
		ApplySettings(CurrentChannel);
		CurrentChannel.Bind(Events);
	}

	private void ApplySettings(INetChannel channel)
	{
		channel.IsTickDrivenOutside = TickDrivenOutside;
		channel.IsMultiThreaded = MultiThreaded;
		channel.UseNewResolveIp = UseNewResolveIpValue;
		channel.OpenSendVerify = OpenSendVerifyValue;
		channel.SetMtu(1000);
		channel.SetSegmentSize(123952);
		channel.SetWndSize(256, 256);
		channel.SetNoDelay(1, 10, 2, 1);
		channel.SetStream(stream: true);
		channel.SetEnType(2, 111);
		channel.SetEnType(2, 112);
	}
}
