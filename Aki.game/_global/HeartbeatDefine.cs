public class HeartbeatDefine
{
	public enum EBeginHeartbeat
	{
		GetLoginResponse,
		ReConnectSuccess
	}

	public enum EStopHeartbeat
	{
		LogoutNotify,
		BeforeGetToken,
		LoginStatusInit,
		BackLoginView,
		ReconnectStart,
		BackLoginAndEnterGame
	}

	public enum EHeartBeatType
	{
		NormalHeartBeat,
		BattleHeartBeat
	}

	public class EHeartbeatConfig
	{
		public const int NormalHeartbeatTimeoutMaxCount = 3;

		public const int NormalHeartbeatInterval = 7000;

		public const int NormalHeartbeatTimeout = 3000;

		public const int BattleHeartbeatTimeoutMaxCount = 3;

		public const int BattleHeartbeatInterval = 1000;

		public const int BattleHeartbeatTimeout = 900;
	}
}
