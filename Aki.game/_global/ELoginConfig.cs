public enum ELoginConfig
{
	KcpConnectTimeoutMsPerTry = 3000,
	KcpConnectRetryCount = 1,
	ConnectGateWayRetryCount = 3,
	GetGameServerTokenTimeout = 13000,
	GetGlobalSdkTokenTimeout = GetGameServerTokenTimeout,
	ProtoKeyRequestTimeoutMs = KcpConnectTimeoutMsPerTry,
	CreateCharacterRequestTimeoutMs = GetGameServerTokenTimeout,
	EnterGameRequestTimeoutMs = GetGameServerTokenTimeout,
	LoginRequestTimeoutMs = GetGameServerTokenTimeout
}
