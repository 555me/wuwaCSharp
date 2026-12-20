using System;
using UnrealEngine;

namespace Aki.Core.Net.Channel;

public sealed class TcpChannel : INetChannel
{
	public readonly UKuroTcpClient TcpClient = new UKuroTcpClient();

	private bool Discarded;

	public string Name => "TCP";

	public bool IsTickDrivenOutside
	{
		get
		{
			return TcpClient.IsTickDrivenOutside;
		}
		set
		{
			TcpClient.IsTickDrivenOutside = value;
		}
	}

	public bool UseNewResolveIp
	{
		get
		{
			return TcpClient.UseNewResolveIp;
		}
		set
		{
			TcpClient.UseNewResolveIp = value;
		}
	}

	public bool IsMultiThreaded
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool OpenSendVerify
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public void TickOutside(float deltaSeconds)
	{
		TcpClient.TickOutside(deltaSeconds);
	}

	public void Connect(string addr, int port)
	{
		TcpClient.Connect(addr, port);
	}

	public void SetMtu(int mtu)
	{
	}

	public void SetSegmentSize(int segmentSize)
	{
	}

	public void SetWndSize(int sndWnd, int rcvWnd)
	{
	}

	public void SetNoDelay(int noDelay, int interval, int resend, int nc)
	{
	}

	public void SetStream(bool stream)
	{
	}

	public string GetDebugString(in FArrayBuffer buffer, string separator, short msgId, int seqNo)
	{
		return string.Empty;
	}

	public bool SendM(sbyte msgType, int seqNo, short rpcId, short msgId, in FArrayBuffer buffer)
	{
		return TcpClient.SendM(msgType, seqNo, rpcId, msgId, ref buffer);
	}

	public bool SetK(byte type, in FArrayBuffer key)
	{
		return TcpClient.SetK(type, ref key);
	}

	public void SetEnType(byte type, short msgId)
	{
		TcpClient.SetEnType(type, msgId);
	}

	public void Disconnect()
	{
		Discarded = true;
		TcpClient.Disconnect();
	}

	public bool IsConnected()
	{
		return TcpClient.IsConnected();
	}

	public void Bind(INetChannelEvents events)
	{
		TcpClient.OnConnected.Add((Action)(() =>
		{
			if (!Discarded)
			{
				events.OnTcpConnected();
			}
		}));
		TcpClient.OnConnectFailed.Add((Action)(() =>
		{
			if (!Discarded)
			{
				events.OnConnectFailed();
			}
		}));
		TcpClient.OnRecResp.Bind((Action<int, short, ushort, FArrayBuffer>)((int seqNo, short rpcId, ushort messageId, FArrayBuffer message) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!Discarded)
			{
				events.OnRecResp(seqNo, rpcId, messageId, message);
			}
		}));
		TcpClient.OnRecException.Bind((Action<int, short, uint, FArrayBuffer>)((int seqNo, short rpcId, uint errorCode, FArrayBuffer message) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!Discarded)
			{
				events.OnRecException(seqNo, rpcId, errorCode, message);
			}
		}));
		TcpClient.OnRecPush.Bind((Action<int, ushort, FArrayBuffer>)((int seqNo, ushort messageId, FArrayBuffer message) =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (!Discarded)
			{
				events.OnRecPush(seqNo, messageId, message);
			}
		}));
		TcpClient.OnRecTcpException.Bind((Action<uint>)((uint errorCode) =>
		{
			if (!Discarded)
			{
				events.OnTcpException(errorCode);
			}
		}));
	}

	public TcpChannel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}

	string INetChannel.GetDebugString(in FArrayBuffer buffer, string separator, short msgId, int seqNo)
	{
		return GetDebugString(in buffer, separator, msgId, seqNo);
	}

	bool INetChannel.SendM(sbyte msgType, int seqNo, short rpcId, short msgId, in FArrayBuffer buffer)
	{
		return SendM(msgType, seqNo, rpcId, msgId, in buffer);
	}

	bool INetChannel.SetK(byte type, in FArrayBuffer key)
	{
		return SetK(type, in key);
	}
}
