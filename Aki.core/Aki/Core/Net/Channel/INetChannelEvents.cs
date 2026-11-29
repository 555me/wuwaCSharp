using UnrealEngine;

namespace Aki.Core.Net.Channel;

public interface INetChannelEvents
{
	void OnConnectSuccess();

	void OnConnectFailed();

	void OnTcpConnected();

	void OnTcpException(uint errorCode);

	void OnRecResp(int seqNo, short rpcId, ushort messageId, FArrayBuffer message);

	void OnRecException(int seqNo, short rpcId, uint errorCode, FArrayBuffer message);

	void OnRecPush(int seqNo, ushort messageId, FArrayBuffer message);

	void OnError(int code1, int code2, int code3, int code4, int code5);
}
