using UnrealEngine;

namespace Aki.Core.Net.Channel;

public interface INetChannel
{
	string Name { get; }

	bool IsTickDrivenOutside { get; set; }

	bool IsMultiThreaded { get; set; }

	bool UseNewResolveIp { get; set; }

	bool OpenSendVerify { get; set; }

	void TickOutside(float deltaSeconds);

	void Connect(string addr, int port);

	void SetMtu(int mtu);

	void SetSegmentSize(int segmentSize);

	void SetWndSize(int sndWnd, int rcvWnd);

	void SetNoDelay(int noDelay, int interval, int resend, int nc);

	void SetStream(bool stream);

	string GetDebugString(in FArrayBuffer buffer, string separator, short msgId, int seqNo);

	bool SendM(sbyte msgType, int seqNo, short rpcId, short msgId, in FArrayBuffer buffer);

	bool SetK(byte type, in FArrayBuffer key);

	void SetEnType(byte type, short msgId);

	void Disconnect();

	void Bind(INetChannelEvents events);
}
