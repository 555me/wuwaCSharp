using System;
using Aki.Protocol;
using UnrealEngine;

namespace Aki.Core.Net.Channel;

public sealed class KcpChannel : INetChannel
{
	public readonly UKuroKcpClient KcpClient;

	private bool Discarded;

	public string Name => "KCP";

	public bool IsTickDrivenOutside
	{
		get
		{
			return KcpClient.IsTickDrivenOutside;
		}
		set
		{
			KcpClient.IsTickDrivenOutside = value;
		}
	}

	public bool UseNewResolveIp
	{
		get
		{
			return KcpClient.UseNewResolveIp;
		}
		set
		{
			KcpClient.UseNewResolveIp = value;
		}
	}

	public bool IsMultiThreaded
	{
		get
		{
			return KcpClient.IsMultiThreaded;
		}
		set
		{
			KcpClient.IsMultiThreaded = value;
		}
	}

	public bool OpenSendVerify
	{
		get
		{
			return KcpClient.OpenSendVerify;
		}
		set
		{
			KcpClient.OpenSendVerify = value;
		}
	}

	public KcpChannel()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		KcpClient = new UKuroKcpClient();
	}

	public void TickOutside(float deltaSeconds)
	{
		KcpClient.TickOutside(deltaSeconds);
	}

	public void Connect(string addr, int port)
	{
		KcpClient.Connect(addr, port, NetInfo.Instance.DisableCrc);
	}

	public void SetMtu(int mtu)
	{
		KcpClient.SetKcpMtu(mtu);
	}

	public void SetSegmentSize(int segmentSize)
	{
		KcpClient.SetKcpSegmentSize(segmentSize);
	}

	public void SetWndSize(int sndWnd, int rcvWnd)
	{
		KcpClient.SetKcpWndSize(sndWnd, rcvWnd);
	}

	public void SetNoDelay(int noDelay, int interval, int resend, int nc)
	{
		KcpClient.SetKcpNoDelay(noDelay, interval, resend, nc);
	}

	public void SetStream(bool stream)
	{
		KcpClient.SetKcpStream(stream);
	}

	public string GetDebugString(in FArrayBuffer buffer, string separator, short msgId, int seqNo)
	{
		return KcpClient.GetDebugString(ref buffer, separator, msgId, seqNo);
	}

	public bool SendM(sbyte msgType, int seqNo, short rpcId, short msgId, in FArrayBuffer buffer)
	{
		return KcpClient.SendM(msgType, seqNo, rpcId, msgId, ref buffer, (NetDefine.ProtoConfig[(EMessageId)msgId] & 0x20) == 0);
	}

	public bool SetK(byte type, in FArrayBuffer key)
	{
		return KcpClient.SetK(type, ref key);
	}

	public void SetEnType(byte type, short msgId)
	{
		KcpClient.SetEnType(type, msgId);
	}

	public void Disconnect()
	{
		Discarded = true;
		KcpClient.Disconnect();
	}

	public void Bind(INetChannelEvents events)
	{
		KcpClient.OnConnectSuccess.Add((Action)(() =>
		{
			if (!Discarded)
			{
				events.OnConnectSuccess();
			}
		}));
		KcpClient.OnRecResp.Bind((Action<int, short, ushort, FArrayBuffer>)((int seqNo, short rpcId, ushort messageId, FArrayBuffer message) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!Discarded)
			{
				events.OnRecResp(seqNo, rpcId, messageId, message);
			}
		}));
		KcpClient.OnRecException.Bind((Action<int, short, uint, FArrayBuffer>)((int seqNo, short rpcId, uint errorCode, FArrayBuffer message) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!Discarded)
			{
				events.OnRecException(seqNo, rpcId, errorCode, message);
			}
		}));
		KcpClient.OnRecPush.Bind((Action<int, ushort, FArrayBuffer>)((int seqNo, ushort messageId, FArrayBuffer message) =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (!Discarded)
			{
				events.OnRecPush(seqNo, messageId, message);
			}
		}));
		KcpClient.OnError.Bind((Action<int, int, int, int, int>)((int code1, int code2, int code3, int code4, int code5) =>
		{
			if (!Discarded)
			{
				events.OnError(code1, code2, code3, code4, code5);
			}
		}));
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
