using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Server.Struct;
using AkiClient.Game.Aki.UI.Module.Loading.View;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class LoginModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitAutoLoginPromise_003Ed__201 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool?> _003C_003Et__builder;

		public LoginModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginModel loginModel = _003C_003E4__this;
			bool? result2;
			try
			{
				bool? flag;
				Awaiter<bool> val;
				if (num != 0)
				{
					flag = null;
					if (loginModel.AutoLoginPromiseInternal == null)
					{
						goto IL_0090;
					}
					val = loginModel.AutoLoginPromiseInternal.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitAutoLoginPromise_003Ed__201>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				flag = result;
				goto IL_0090;
				IL_0090:
				loginModel.AutoLoginPromiseInternal = null;
				result2 = flag;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitLoginPromise_003Ed__195 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginModel loginModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (loginModel.LoginPromiseInternal == null)
					{
						goto IL_0079;
					}
					UniTask promise = loginModel.LoginPromiseInternal.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitLoginPromise_003Ed__195>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_0079;
				IL_0079:
				loginModel.LoginPromiseInternal = null;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string LOADING_WIDGET_KEY = "loading_widget";

	private const string BACK_TO_GAME_KEY = "back_to_game";

	public const string STREAM = "Stream";

	public const string STREAM_MAINLINE = "mainline";

	public const string DEFAULT_SERVER_IP = "127.0.0.1";

	public EBornMode BornMode = EBornMode.PlayLocationDefaultPlayerStart;

	public Vector? BornLocation;

	public string Platform = string.Empty;

	private List<LoginMapConfig>? SingleMapList;

	private List<LoginMapConfig>? MultiMapList;

	private List<ServerConfig>? ServerInfoList;

	private List<ServerData>? ServerDataList;

	private string? ServerCustomPort;

	private LoginDefine.ELoginStatus LoginStatus;

	private LoginDefine.ELoginStatus? LastFailStatus;

	private bool AutoOpenLoginView;

	private ReconnectInfo? ReconnectInfo;

	private string PlayerName = string.Empty;

	private LoginDefine.ELoginSex? PlayerSex;

	private bool HasCharacter;

	private bool IsNewAccountInternal;

	public bool SmokeTestReady;

	public string CurrentIdStr = string.Empty;

	public bool SdkAccountChangeNeedExitFlag;

	public string ThirdGameAutoLoginId = "-1";

	private int RpcInc;

	private readonly Dictionary<int, TimerHandle> HttpRpcMap = new Dictionary<int, TimerHandle>();

	private SdkLoginConfig? SdkLoginConfig;

	private SdkLoginConfig? LoginToGameServerSdkLoginConfig;

	private bool IfFirstTimeLogin;

	private double CreatePlayerTime;

	private int CreatePlayerId;

	private string? ServerIp;

	private string? ServerName;

	private string? ServerId = "0";

	private SdkLoginInfo? SdkLoginInfo;

	public string SdkAccessToken = string.Empty;

	public int SdkAccessTokenRunTime;

	public bool SdkAccessTokenCountingState;

	private LoginDefine.ESdkLoginState SdkLoginState;

	public LoginNotice? LoginNotice;

	private int PublicJsonVersionInternal;

	private string? SourceAccount;

	public LoginDefine.EAccountLoginMode SelectedAccountLoginMode;

	public double LoginTimeStamp;

	public double HealthTipTime;

	public string SelectedUdpHost = "";

	public bool UdpHostPickByDetection;

	public int ConnectFamily;

	public int UdpPort;

	public string ResolvedIp = "";

	public string PingResults = "";

	public string GarPingResults = "";

	private int PublicMiscVersionInternal;

	private int PublicUniverseEditorVersionInternal;

	private string? LauncherVersionInternal;

	private string? ResourceVersionInternal;

	private int? ServerUniverseEditorVersionInternal;

	private TimerHandle? VerifyVersionHandleInternal;

	private LogoutNotify? LogoutNotifyInternal;

	private readonly int MaxRecentlyAccountNumber = 10;

	private List<string>? RecentlyAccountList;

	private string? LoginTraceIdInternal;

	private CustomPromise? LoginPromiseInternal;

	private CustomPromise<bool>? AutoLoginPromiseInternal;

	public TimerHandle? AutoLoginTimerIdInternal;

	private string? CpuInfoInternal;

	private string? DeviceInfoInternal;

	private string? DriverDateInternal;

	private BackToGameData? BackToGameData;

	private int TryBackToGameFailCount;

	public readonly int TryBackToGameMaxCount = 5;

	private static LoginModel? _Instance;

	public bool IsNewAccount => IsNewAccountInternal;

	private int LoginFailCount
	{
		get
		{
			return LocalStorage.GetGlobal(ELocalStorageGlobalKey.LoginFailCount, 0);
		}
		set
		{
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.LoginFailCount, value);
		}
	}

	private double NextLoginTime
	{
		get
		{
			return LocalStorage.GetGlobal(ELocalStorageGlobalKey.NextLoginTime, 0.0);
		}
		set
		{
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.NextLoginTime, value);
		}
	}

	private double ResetLoginFailCountTime
	{
		get
		{
			return LocalStorage.GetGlobal(ELocalStorageGlobalKey.ResetLoginFailCountTime, 0.0);
		}
		set
		{
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.ResetLoginFailCountTime, value);
		}
	}

	public int PublicJsonVersion
	{
		get
		{
			return PublicJsonVersionInternal;
		}
		set
		{
			PublicJsonVersionInternal = value;
		}
	}

	public int PublicMiscVersion
	{
		get
		{
			return PublicMiscVersionInternal;
		}
		set
		{
			PublicMiscVersionInternal = value;
		}
	}

	public int PublicUniverseEditorVersion
	{
		get
		{
			return PublicUniverseEditorVersionInternal;
		}
		set
		{
			PublicUniverseEditorVersionInternal = value;
		}
	}

	public string? LauncherVersion
	{
		get
		{
			return LauncherVersionInternal;
		}
		set
		{
			LauncherVersionInternal = value;
		}
	}

	public string? ResourceVersion
	{
		get
		{
			return ResourceVersionInternal;
		}
		set
		{
			ResourceVersionInternal = value;
		}
	}

	public int? ServerUniverseEditorVersion
	{
		get
		{
			return ServerUniverseEditorVersionInternal;
		}
		set
		{
			ServerUniverseEditorVersionInternal = value;
		}
	}

	public TimerHandle? VerifyConfigVersionHandle
	{
		get
		{
			return VerifyVersionHandleInternal;
		}
		set
		{
			VerifyVersionHandleInternal = value;
		}
	}

	public LogoutNotify? LogoutNotify
	{
		get
		{
			return LogoutNotifyInternal;
		}
		set
		{
			LogoutNotifyInternal = value;
		}
	}

	public string? LoginTraceId
	{
		get
		{
			return LoginTraceIdInternal;
		}
		set
		{
			LoginTraceIdInternal = value;
			NetInfo.Instance.LoginTraceId = value;
		}
	}

	public TimerHandle? AutoLoginTimerId
	{
		get
		{
			return AutoLoginTimerIdInternal;
		}
		set
		{
			AutoLoginTimerIdInternal = value;
		}
	}

	public static LoginModel Instance => _Instance;

	public void ClearDetectionCache()
	{
		ConnectFamily = 0;
		UdpPort = 0;
		ResolvedIp = "";
		PingResults = "";
	}

	public static bool IsConfigVersionMismatch(string clientRawValue, int? serverValue)
	{
		if (int.TryParse(clientRawValue, out var result) && serverValue.HasValue)
		{
			return result != serverValue.Value;
		}
		return false;
	}

	protected override bool OnInit()
	{
		BornMode = EBornMode.PlayLocationDefaultPlayerStart;
		BornLocation = Vector.Create();
		LoginStatus = LoginDefine.ELoginStatus.Init;
		SdkLoginState = LoginDefine.ESdkLoginState.Logout;
		CpuInfoInternal = UKuroStaticLibrary.GetDeviceCPU();
		DeviceInfoInternal = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDeviceName();
		DriverDateInternal = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDriverDate();
		if (DriverDateInternal == null || DriverDateInternal.Length == 0)
		{
			DriverDateInternal = "Unknown";
		}
		HealthTipTime = ConfigCommonParamById.GetIntConfig("HealthTipTime").GetValueOrDefault();
		return true;
	}

	protected override bool OnClear()
	{
		LoginStatus = LoginDefine.ELoginStatus.Init;
		SelectedAccountLoginMode = LoginDefine.EAccountLoginMode.NewAccount;
		SdkLoginState = LoginDefine.ESdkLoginState.Logout;
		SingleMapList = new List<LoginMapConfig>();
		MultiMapList = new List<LoginMapConfig>();
		ServerInfoList = new List<ServerConfig>();
		ServerDataList = new List<ServerData>();
		LoginStatus = LoginDefine.ELoginStatus.Init;
		AutoOpenLoginView = false;
		PlayerName = string.Empty;
		PlayerSex = null;
		HasCharacter = false;
		LastFailStatus = null;
		PublicJsonVersionInternal = 0;
		PublicMiscVersionInternal = 0;
		PublicUniverseEditorVersionInternal = 0;
		LauncherVersionInternal = null;
		ResourceVersionInternal = null;
		ServerUniverseEditorVersionInternal = null;
		CpuInfoInternal = null;
		DeviceInfoInternal = null;
		DriverDateInternal = null;
		RpcInc = 0;
		HttpRpcMap.Clear();
		return true;
	}

	public void InitConfig()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (SingleMapList != null && MultiMapList != null && ServerInfoList != null)
		{
			return;
		}
		SingleMapList = new List<LoginMapConfig>();
		MultiMapList = new List<LoginMapConfig>();
		ServerInfoList = new List<ServerConfig>();
		ServerDataList = new List<ServerData>();
		IReadOnlyList<InstanceDungeon> allInstanceDungeon = LoginConfig.Instance.GetAllInstanceDungeon();
		if (allInstanceDungeon == null)
		{
			return;
		}
		foreach (InstanceDungeon item in allInstanceDungeon)
		{
			InstanceDungeon current = item;
			string text = LoginConfig.Instance.GetInstanceDungeonNameById(current.MapName);
			if (text == null)
			{
				text = string.Empty;
			}
			SingleMapList.Add(new LoginMapConfig(current.Id, text));
		}
	}

	public void AddServerInfoByCdn()
	{
		if (ServerInfoList == null)
		{
			return;
		}
		List<ILoginServersData> loginServersByClientRegion = LoginServerModel.Instance.GetLoginServersByClientRegion();
		if (loginServersByClientRegion == null)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)10, "拿不到CDN返回的服务器数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (loginServersByClientRegion.Count <= 0)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "CDN的服务器数据列表为空", default(ReadOnlySpan<(string, object)>));
		}
		foreach (ILoginServersData item in loginServersByClientRegion)
		{
			ServerConfig serverConfig = new ServerConfig(item.ip, "5500", item.name);
			ServerInfoList.Add(serverConfig);
			ServerDataList.Add(new ServerData(serverConfig));
		}
	}

	public void AddExtraServer()
	{
		TArray<string> val = UKuroStaticLibrary.LoadFileToStringArray(UBlueprintPathsLibrary.ProjectConfigDir() + "/ServerConfig.json");
		if (val.Num() > 0)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				ServerConfig item = Json.Parse<ServerConfig>(val.Get(i), (JsonSerializerOptions)null);
				ServerInfoList.Add(item);
			}
		}
	}

	public void AddServerInfos(ServerInfo[] serverInfoArray)
	{
		if (ServerInfoList == null)
		{
			return;
		}
		foreach (ServerInfo serverInfo in serverInfoArray)
		{
			if (serverInfo.package.HasValue)
			{
				ServerInfoList.Add(new ServerConfig(serverInfo.address, "5500", serverInfo.description, serverInfo.order.GetValueOrDefault()));
			}
		}
	}

	public void AddDataTableServers()
	{
		if (ServerInfoList == null || GlobalData.World == null)
		{
			return;
		}
		foreach (SServerInfo item in DataTableUtil.GetDataTableAllRow<SServerInfo>(EDataTable.ServerInfo))
		{
			ServerInfoList.Add(new ServerConfig(item.IP, item.Port, item.Name, item.Order));
		}
	}

	public void CleanConfig()
	{
		SingleMapList = null;
		MultiMapList = null;
		ServerInfoList = null;
		SdkLoginConfig = null;
		ServerDataList = null;
	}

	public void SetCreatePlayerTime(double time)
	{
		CreatePlayerTime = time;
	}

	public double GetCreatePlayerTime()
	{
		return CreatePlayerTime;
	}

	public void SetCreatePlayerId(int id)
	{
		CreatePlayerId = id;
	}

	public int GetCreatePlayerId()
	{
		return CreatePlayerId;
	}

	public string? GetServerIp()
	{
		return ServerIp;
	}

	public string? GetSourcePlayerAccount()
	{
		return SourceAccount;
	}

	public void SetServerIp(string serverIp, int reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("serverIp", serverIp);
		buffer[1] = ("reason", reason);
		instance.Info((ELogModule)57, (ELogAuthor)8, "保存服务器IP", (ReadOnlySpan<(string, object)>)buffer);
		ServerIp = serverIp;
	}

	public void TrySetCustomServerPort(string? port, int reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("port", port);
		buffer[1] = ("reason", reason);
		instance.Info((ELogModule)57, (ELogAuthor)8, "自定义服务器Port", (ReadOnlySpan<(string, object)>)buffer);
		ServerCustomPort = port;
	}

	public string TryGetRealServerPort()
	{
		string customServerPort = GetCustomServerPort();
		if (customServerPort != null)
		{
			ServerCustomPort = null;
			return customServerPort;
		}
		return GetServerPort();
	}

	public string? GetCustomServerPort()
	{
		return ServerCustomPort;
	}

	public string GetServerPort()
	{
		string result = "5500";
		string[] array = UKismetSystemLibrary.GetCommandLine().Split(' ');
		int num = Array.IndexOf(array, "-LocalGameServerStartPort");
		if (num == -1)
		{
			return result;
		}
		if (num + 1 >= array.Length)
		{
			return result;
		}
		if (!int.TryParse(array[num + 1], out var result2))
		{
			return result;
		}
		return (result2 + 1).ToString();
	}

	public string? GetServerName()
	{
		return ServerName;
	}

	public void SetServerName(string serverName)
	{
		ServerName = serverName;
		Log.Instance.Info((ELogModule)57, (ELogAuthor)28, "当前选择服务器Name", new ReadOnlySpan<(string, object)>(("serverId", (object)serverName)));
	}

	public string? GetServerId()
	{
		return ServerId;
	}

	public void SetServerId(string serverId)
	{
		ServerId = serverId;
		EventSystem.Instance.Emit(EEventName.OnSetLoginServerId);
		Log.Instance.Info((ELogModule)57, (ELogAuthor)28, "当前选择服务器Id", new ReadOnlySpan<(string, object)>(("serverId", (object)serverId)));
	}

	public int GetSingleMapId()
	{
		int global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.SingleMapId, -1);
		if (global != -1)
		{
			return global;
		}
		return 0;
	}

	public void SetSingleMapId(int singleMapId)
	{
		Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "保存单人副本id", new ReadOnlySpan<(string, object)>(("singleMapId", (object)singleMapId)));
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.SingleMapId, singleMapId);
	}

	public int GetMultiMapId()
	{
		int global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.MultiMapId, -1);
		if (global != -1)
		{
			return global;
		}
		return 0;
	}

	public void SetMultiMapId(int multiMapId)
	{
		Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "保存多人副本id", new ReadOnlySpan<(string, object)>(("multiMapId", (object)multiMapId)));
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.MultiMapId, multiMapId);
	}

	public string GetAccount()
	{
		return LocalStorage.GetGlobal(ELocalStorageGlobalKey.Account, string.Empty) ?? string.Empty;
	}

	public void SetAccount(string account)
	{
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.Account, account);
		AddRecentlyAccount(account);
		ThirdPartySdkManager.Instance.SetUserInfo(account);
	}

	public void SetSourceAccount(string account)
	{
		SourceAccount = account;
		Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "设置复制账号", new ReadOnlySpan<(string, object)>(("目标账号:", (object)account)));
	}

	public bool GetSelectBoxActive()
	{
		return LocalStorage.GetGlobal(ELocalStorageGlobalKey.SelectBoxActive, defaultValue: true);
	}

	public void SetSelectBoxActive(bool selectBoxActive)
	{
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.SelectBoxActive, selectBoxActive);
	}

	public bool GetAutoOpenLoginView()
	{
		return AutoOpenLoginView;
	}

	public void SetAutoOpenLoginView(bool ret)
	{
		AutoOpenLoginView = ret;
	}

	public LoginDefine.ELoginStatus GetLoginStatus()
	{
		return LoginStatus;
	}

	public LoginDefine.ELoginStatus? GetLastFailStatus()
	{
		return LastFailStatus;
	}

	public void SetLoginStatus(LoginDefine.ELoginStatus loginStatus, bool userLogout = false)
	{
		if (loginStatus != LoginStatus)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Before", LoginStatus.ToString());
			buffer[1] = ("After", loginStatus.ToString());
			instance.Info((ELogModule)57, (ELogAuthor)8, "LoginProcedure-登录状态变化", (ReadOnlySpan<(string, object)>)buffer);
			if (LoginStatus != LoginDefine.ELoginStatus.Init && loginStatus == LoginDefine.ELoginStatus.Init)
			{
				Log.Instance.Warn((ELogModule)57, (ELogAuthor)22, "LoginProcedure-登录失败", default(ReadOnlySpan<(string, object)>));
				Heartbeat.Instance.StopHeartBeat(HeartbeatDefine.EStopHeartbeat.LoginStatusInit);
				LastFailStatus = LoginStatus;
			}
			else
			{
				LastFailStatus = null;
			}
			LoginStatus = loginStatus;
			EventSystem.Instance.Emit(EEventName.LoginStatusChange);
		}
	}

	public bool IsLoginStatus(LoginDefine.ELoginStatus loginStatus)
	{
		return LoginStatus == loginStatus;
	}

	public void SetSdkLoginState(LoginDefine.ESdkLoginState state)
	{
		SdkLoginState = state;
		if (state == LoginDefine.ESdkLoginState.Logout)
		{
			if (SdkLoginConfig != null)
			{
				SetSdkLoginConfig(string.Empty, string.Empty, string.Empty);
			}
			ThirdGameAutoLoginId = "-1";
		}
	}

	public void SetSdkLoginInfo(string loginCode, string uid, string username)
	{
		if (SdkLoginInfo == null)
		{
			SdkLoginInfo = new SdkLoginInfo();
		}
		SdkLoginInfo.LoginCode = loginCode;
		SdkLoginInfo.Uid = uid;
		SdkLoginInfo.UserName = username;
	}

	public SdkLoginInfo? GetSdkLoginInfo()
	{
		return SdkLoginInfo;
	}

	public bool IsSdkLoggedIn()
	{
		return SdkLoginState == LoginDefine.ESdkLoginState.Login;
	}

	public bool IsSdkLoggingIn()
	{
		return SdkLoginState == LoginDefine.ESdkLoginState.LoggingIn;
	}

	public bool IsSdkLogout()
	{
		return SdkLoginState == LoginDefine.ESdkLoginState.Logout;
	}

	public List<LoginMapConfig>? GetSingleMapList()
	{
		return SingleMapList;
	}

	public int? GetSingleMapIp(int index)
	{
		if (SingleMapList != null && index < SingleMapList.Count)
		{
			return SingleMapList[index].MapId;
		}
		return null;
	}

	public List<ServerConfig>? GetServerInfoList()
	{
		if (ServerInfoList != null)
		{
			List<ServerConfig> list = new List<ServerConfig>(ServerInfoList);
			for (int i = 1; i < list.Count; i++)
			{
				ServerConfig serverConfig = list[i];
				int num = i - 1;
				while (num >= 0 && list[num].Order.CompareTo(serverConfig.Order) > 0)
				{
					list[num + 1] = list[num];
					num--;
				}
				list[num + 1] = serverConfig;
			}
			ServerInfoList = list;
		}
		return ServerInfoList;
	}

	public List<ServerData>? GetServerDataList()
	{
		return ServerDataList;
	}

	public ServerConfig? GetServerInfo(int index)
	{
		if (ServerInfoList != null && index < ServerInfoList.Count)
		{
			return ServerInfoList[index];
		}
		return null;
	}

	public bool HasReconnectInfo()
	{
		return ReconnectInfo != null;
	}

	public void SetReconnectInfo(string token, string host, int port)
	{
		ReconnectInfo = new ReconnectInfo(token, host, port);
	}

	public void SetReconnectToken(string token)
	{
		if (ReconnectInfo != null)
		{
			ReconnectInfo.Token = token;
		}
	}

	public string? GetReconnectToken()
	{
		if (ReconnectInfo == null)
		{
			return null;
		}
		return ReconnectInfo.Token;
	}

	public string? GetReconnectHost()
	{
		if (ReconnectInfo == null)
		{
			return null;
		}
		return ReconnectInfo.Host;
	}

	public int? GetReconnectPort()
	{
		if (ReconnectInfo == null)
		{
			return null;
		}
		return ReconnectInfo.Port;
	}

	public string? GetPlayerName()
	{
		return PlayerName;
	}

	public void SetPlayerName(string playerName)
	{
		PlayerName = playerName;
	}

	public int? GetPlayerSex()
	{
		if (!PlayerSex.HasValue)
		{
			return null;
		}
		return (int)PlayerSex.Value;
	}

	public void SetPlayerSex(LoginDefine.ELoginSex playerSex)
	{
		PlayerSex = playerSex;
	}

	public bool IsPlayerSexValid(int? playerSex)
	{
		int? num = playerSex;
		if (!playerSex.HasValue)
		{
			num = (PlayerSex.HasValue ? new int?((int)PlayerSex.Value) : ((int?)null));
		}
		if (num != 1 && num != 0)
		{
			return false;
		}
		return true;
	}

	public bool GetHasCharacter()
	{
		return HasCharacter;
	}

	public void SetHasCharacter(bool hasCharacter)
	{
		HasCharacter = hasCharacter;
	}

	public void SetIsNewAccount(bool isNewAccount)
	{
		IsNewAccountInternal = isNewAccount;
	}

	public void CleanCreateData()
	{
		HasCharacter = false;
		PlayerName = string.Empty;
		PlayerSex = null;
	}

	public int SetRpcHttp(Action callback, int timeoutMs)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		int rpcId = ++RpcInc;
		TimerHandle value = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			if (IsLoginStatus(LoginDefine.ELoginStatus.LoginHttp))
			{
				HttpRpcMap.Remove(rpcId);
				callback();
			}
		}), (float)timeoutMs, (Stat)null, (string)null, true, 1f);
		HttpRpcMap[rpcId] = value;
		return rpcId;
	}

	public bool CleanRpcHttp(int rpcId)
	{
		if (HttpRpcMap.TryGetValue(rpcId, out TimerHandle value))
		{
			TimerSystem.GameplayTimeInstance.Remove(value);
			HttpRpcMap.Remove(rpcId);
			return true;
		}
		return false;
	}

	public void AddLoginFailCount()
	{
		if (LoginFailCount == 0)
		{
			SetResetLoginFailCountTime(((double?)LoginConfig.Instance.GetLoginFailResetTime()).Value);
		}
		SetLoginFailCount(LoginFailCount + 1);
		SetNextLoginTime(new double?(LoginConfig.Instance.GetLoginFailParam(LoginFailCount)).Value);
	}

	public bool IsThisTimeCanLogin()
	{
		double num = (double)DateTimeOffset.Now.ToUnixTimeMilliseconds() * 0.001;
		if (LoginFailCount > 0)
		{
			int? loginFailResetTime = LoginConfig.Instance.GetLoginFailResetTime();
			if (num >= ResetLoginFailCountTime + ((double?)loginFailResetTime).Value)
			{
				CleanLoginFailCount(LoginDefine.ECleanFailCountWay.RefreshTime);
				return true;
			}
		}
		double? num2 = NextLoginTime + (double)LoginConfig.Instance.GetLoginFailParam(LoginFailCount);
		if (num >= num2.Value)
		{
			return true;
		}
		_ = DateTimeOffset.FromUnixTimeMilliseconds((long)(num2.Value * 1000.0)).DateTime;
		return false;
	}

	public void CleanLoginFailCount(LoginDefine.ECleanFailCountWay way)
	{
		SetLoginFailCount(0, isLog: false);
		SetNextLoginTime(0.0, isLog: false);
		SetResetLoginFailCountTime(0.0, isLog: false);
	}

	public void SetLoginFailCount(int count, bool isLog = true)
	{
		LoginFailCount = count;
	}

	private void SetNextLoginTime(double addTime, bool isLog = true)
	{
		NextLoginTime = (double)DateTimeOffset.Now.ToUnixTimeMilliseconds() * 0.001;
		if (isLog)
		{
			_ = DateTimeOffset.FromUnixTimeMilliseconds((long)((NextLoginTime + addTime) * 1000.0)).DateTime;
		}
	}

	private void SetResetLoginFailCountTime(double addTime, bool isLog = true)
	{
		ResetLoginFailCountTime = (double)DateTimeOffset.Now.ToUnixTimeMilliseconds() * 0.001;
		if (isLog)
		{
			_ = DateTimeOffset.FromUnixTimeMilliseconds((long)((ResetLoginFailCountTime + addTime) * 1000.0)).DateTime;
		}
	}

	public void FixLoginFailInfo()
	{
		double num = (double)DateTimeOffset.Now.ToUnixTimeMilliseconds() * 0.001;
		if (ResetLoginFailCountTime > num)
		{
			SetResetLoginFailCountTime(((double?)LoginConfig.Instance.GetLoginFailResetTime()).Value);
		}
		if (NextLoginTime > num)
		{
			SetNextLoginTime(new double?(LoginConfig.Instance.GetLoginFailParam(LoginFailCount)).Value);
		}
	}

	public void SetSdkLoginConfig(string uId, string userName, string token)
	{
		SdkLoginConfig = new SdkLoginConfig(uId, userName, token);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("uId", uId);
		buffer[1] = ("userName", userName);
		instance.Info((ELogModule)57, (ELogAuthor)28, "设置SDK登录配置", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool CheckLoginToGameServerSdkConfigIfSame()
	{
		if (SdkLoginConfig != null && LoginToGameServerSdkLoginConfig != null)
		{
			if (SdkLoginConfig.Uid != LoginToGameServerSdkLoginConfig.Uid || SdkLoginConfig.UserName != LoginToGameServerSdkLoginConfig.UserName || SdkLoginConfig.Token != LoginToGameServerSdkLoginConfig.Token)
			{
				SdkAccountChangeNeedExitFlag = true;
			}
			else
			{
				SdkAccountChangeNeedExitFlag = false;
			}
		}
		return SdkAccountChangeNeedExitFlag;
	}

	public void CacheCurrentSdkLoginConfig()
	{
		if (SdkLoginConfig != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("uId", SdkLoginConfig.Uid);
			buffer[1] = ("userName", SdkLoginConfig.UserName);
			instance.Info((ELogModule)57, (ELogAuthor)28, "缓存当前登录服务器SDK登录配置", (ReadOnlySpan<(string, object)>)buffer);
			LoginToGameServerSdkLoginConfig = new SdkLoginConfig(SdkLoginConfig.Uid, SdkLoginConfig.UserName, SdkLoginConfig.Token);
		}
		else
		{
			LoginToGameServerSdkLoginConfig = null;
		}
	}

	public SdkLoginConfig? GetSdkLoginConfig()
	{
		return SdkLoginConfig;
	}

	public string GetLoginUid()
	{
		if (!KuroSdkController.Instance.CanUseSdk() && !PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return GetAccount();
		}
		if (SdkLoginConfig == null)
		{
			return string.Empty;
		}
		return SdkLoginConfig.Uid;
	}

	public string GetLoginUserName()
	{
		if (SdkLoginConfig == null)
		{
			return string.Empty;
		}
		return SdkLoginConfig.UserName;
	}

	public string GetLoginUserNameWithUriEncode()
	{
		if (SdkLoginConfig == null)
		{
			return string.Empty;
		}
		return SdkLoginConfig.GetLoginUserNameWithUriEncode();
	}

	public string GetLoginToken()
	{
		if (SdkLoginConfig == null)
		{
			return string.Empty;
		}
		return SdkLoginConfig.Token;
	}

	public void SetTodayFirstTimeLogin(bool ret)
	{
		IfFirstTimeLogin = ret;
	}

	public bool GetTodayFirstTimeLogin()
	{
		return IfFirstTimeLogin;
	}

	public double GetLastLoginTime()
	{
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.LoginTime, 0.0);
	}

	public void SetLastLoginTime(double time)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.LoginTime, time);
	}

	public void AddRecentlyAccount(string name)
	{
		if (StringUtils.IsEmpty(name))
		{
			return;
		}
		if (RecentlyAccountList == null)
		{
			RecentlyAccountList = new List<string>();
		}
		while (RecentlyAccountList.Count >= MaxRecentlyAccountNumber)
		{
			RecentlyAccountList.RemoveAt(0);
		}
		int num = -1;
		for (int i = 0; i < RecentlyAccountList.Count; i++)
		{
			if (RecentlyAccountList[i] == name)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			RecentlyAccountList.RemoveAt(num);
		}
		RecentlyAccountList.Add(name);
	}

	public void InitRecentlyAccountList()
	{
		RecentlyAccountList = LocalStorage.GetGlobal<List<string>>(ELocalStorageGlobalKey.RecentlyAccountList);
		if (RecentlyAccountList == null)
		{
			RecentlyAccountList = new List<string>();
		}
	}

	public List<string>? GetRecentlyAccountList()
	{
		return RecentlyAccountList;
	}

	public void SaveRecentlyAccountList()
	{
		if (RecentlyAccountList != null)
		{
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.RecentlyAccountList, RecentlyAccountList);
		}
	}

	public void CreateLoginPromise()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		LoginPromiseInternal = new CustomPromise();
	}

	public void FinishLoginPromise()
	{
		CustomPromise? loginPromiseInternal = LoginPromiseInternal;
		if (loginPromiseInternal != null)
		{
			loginPromiseInternal.SetResult();
		}
	}

	[AsyncStateMachine(typeof(_003CWaitLoginPromise_003Ed__195))]
	public UniTask WaitLoginPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitLoginPromise_003Ed__195 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitLoginPromise_003Ed__195>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool HasLoginPromise()
	{
		return LoginPromiseInternal != null;
	}

	public void CreateAutoLoginPromise()
	{
		AutoLoginPromiseInternal = new CustomPromise<bool>();
	}

	public void ClearAutoLoginPromise()
	{
		AutoLoginPromiseInternal = null;
	}

	public void FinishAutoLoginPromise(bool value)
	{
		AutoLoginPromiseInternal.SetResult(value);
	}

	[AsyncStateMachine(typeof(_003CWaitAutoLoginPromise_003Ed__201))]
	public UniTask<bool?> WaitAutoLoginPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitAutoLoginPromise_003Ed__201 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool?>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitAutoLoginPromise_003Ed__201>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool HasAutoLoginPromise()
	{
		return AutoLoginPromiseInternal != null;
	}

	public void ClearAutoLoginTimerId()
	{
		if (AutoLoginTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(AutoLoginTimerId);
			AutoLoginTimerId = null;
		}
	}

	public string GetWaterMarkPath()
	{
		string text = UKuroLauncherLibrary.GameSavedDir() + "Logs/TmpData";
		if (Info.Instance.IsPs5Platform())
		{
			return text.ToLower();
		}
		return text;
	}

	public string? CpuInfo()
	{
		return CpuInfoInternal;
	}

	public string? DeviceInfo()
	{
		return DeviceInfoInternal;
	}

	public string? DriverDate()
	{
		return DriverDateInternal;
	}

	public bool HasBackToGameData()
	{
		if (BackToGameData != null)
		{
			return true;
		}
		return UKuroVariableFunctionLibrary.HasStringValue("back_to_game");
	}

	public bool SaveKuroVariableStringValue(string key, string jsonData)
	{
		if (!UKuroVariableFunctionLibrary.SetStringValue(key, jsonData))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("jsonData", jsonData);
			instance.Error((ELogModule)57, (ELogAuthor)28, "[BackToGame] SetStringValue失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	public bool SaveKuroVariableObject(string key, UObject? @object)
	{
		if (@object == null || !((UnrealObject)@object).IsValid())
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)28, "[BackToGame] SaveKuroVariableObject Object无效", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return false;
		}
		if (!UKuroVariableFunctionLibrary.SetObject(key, @object))
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)28, "[BackToGame] SetObject失败", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return false;
		}
		return true;
	}

	public bool SaveBackToGameData(BackToGameData data, bool reset = false)
	{
		string text = Json.Stringify((object)data, (JsonSerializerOptions)null);
		if (reset)
		{
			if (UKuroVariableFunctionLibrary.HasStringValue("back_to_game"))
			{
				UKuroVariableFunctionLibrary.RemoveStringValue("back_to_game");
			}
			if (UKuroVariableFunctionLibrary.HasObject("loading_widget"))
			{
				UKuroVariableFunctionLibrary.RemoveObject("loading_widget");
			}
		}
		if (data.LoadingWidget != null && ((UnrealObject)data.LoadingWidget).IsValid() && !SaveKuroVariableObject("loading_widget", (UObject?)(object)data.LoadingWidget))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("backToGame", text);
			buffer[1] = ("key", "loading_widget");
			instance.Error((ELogModule)57, (ELogAuthor)3, "[BackToGame] SetObject重复设置参数", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!SaveKuroVariableStringValue("back_to_game", text))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("backToGame", text);
			buffer2[1] = ("key", "back_to_game");
			instance2.Error((ELogModule)57, (ELogAuthor)3, "[BackToGame] SetStringValue重复设置参数", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		BackToGameData = data;
		return true;
	}

	public bool RemoveBackToGameData()
	{
		if (BackToGameData == null)
		{
			return true;
		}
		UKuroVariableFunctionLibrary.RemoveObject("loading_widget");
		if (!UKuroVariableFunctionLibrary.RemoveStringValue("back_to_game"))
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)3, "[BackToGame] RemoveStringValue失败", new ReadOnlySpan<(string, object)>(("key", (object)"back_to_game")));
			return false;
		}
		BackToGameData = null;
		TryBackToGameFailCount = 0;
		AudioSystem.Instance.SetState("reconnect_auto_login", "not_in_auto_login", true);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FEstimation.Enable 1", (APlayerController)null);
		return true;
	}

	public BackToGameData? GetBackToGameData()
	{
		if (BackToGameData != null)
		{
			return BackToGameData;
		}
		string empty = string.Empty;
		string text = empty;
		if (!UKuroVariableFunctionLibrary.GetStringValue("back_to_game", ref text))
		{
			return null;
		}
		empty = text;
		if (string.IsNullOrEmpty(empty))
		{
			return null;
		}
		BackToGameData backToGameData = Json.Parse<BackToGameData>(empty, (JsonSerializerOptions)null);
		UObject val = null;
		if (UKuroVariableFunctionLibrary.GetObject("loading_widget", ref val))
		{
			backToGameData.LoadingWidget = val as WBP_UILoading_C;
		}
		BackToGameData = backToGameData;
		return BackToGameData;
	}

	public int BackToGameFailCount()
	{
		return TryBackToGameFailCount;
	}

	public bool CheckBackToGameFailCount()
	{
		TryBackToGameFailCount++;
		if (TryBackToGameFailCount <= TryBackToGameMaxCount)
		{
			return true;
		}
		return false;
	}

	public static LoginModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LoginModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoginModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
