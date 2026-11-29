using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Server;

public class LauncherServer : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestGARInfo_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string url;

		public Action<LoginPlayerInfo?> callBack;

		public LauncherServer _003C_003E4__this;

		public ELoginGetPlayerInfoEnum loginType;

		public int currentTryCount;

		public string userId;

		public string userName;

		public string token;

		public string area;

		private long _003CgarUrlVersion_003E5__2;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LauncherServer launcherServer = _003C_003E4__this;
			try
			{
				Awaiter<IResponse> val;
				if (num != 0)
				{
					_003CgarUrlVersion_003E5__2 = BaseConfigController.Instance.GarUrlVersion;
					val = UrlPrefixHttpRequest.httpRequest(url).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CRequestGARInfo_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IResponse result = val.GetResult();
				BaseConfigController.Instance.SetGARRequestResult(result.Code == 200, _003CgarUrlVersion_003E5__2);
				if (result.Code == 200)
				{
					LoginPlayerInfo loginPlayerInfo = LauncherJson.Parse<LoginPlayerInfo>(result.Result);
					if (loginPlayerInfo == null)
					{
						callBack(null);
					}
					else
					{
						launcherServer.CacheLauncherServerGarMap[(int)loginType] = loginPlayerInfo;
						callBack(loginPlayerInfo);
					}
				}
				else if (currentTryCount >= 3)
				{
					callBack(null);
				}
				else
				{
					string gARUrl = launcherServer.GetGARUrl((int)loginType, userId, userName, token, area);
					if (gARUrl == null)
					{
						callBack(null);
					}
					else
					{
						LauncherLog.Instance.Warn("GAR请求失败，切换地址重试", ("url", (object)gARUrl));
						UniTaskExtensions.Forget(launcherServer.RequestGARInfo(loginType, userId, userName, token, area, gARUrl, callBack, currentTryCount + 1));
					}
				}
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

	private readonly Dictionary<int, LoginPlayerInfo> CacheLauncherServerGarMap = new Dictionary<int, LoginPlayerInfo>();

	private readonly Dictionary<ILoginServersData, int> RegionPingMap = new Dictionary<ILoginServersData, int>();

	private List<ILoginServersData>? LoginServerData;

	private int CurrentPingCount;

	private Action<string, float, int>? IcmpPingCallBack;

	public Dictionary<string, ILoginServersData> CacheSuggestLoginServerData = new Dictionary<string, ILoginServersData>();

	private static LauncherServer? _instance;

	public static LauncherServer Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherServer();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void PingAllRegion()
	{
		if (CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.CanUseSdk() && CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.GetIfGlobalSdk())
		{
			List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
			for (int i = 0; i < loginServersByClientRegion.Count; i++)
			{
				ILoginServersData key = loginServersByClientRegion[i];
				RegionPingMap[key] = 9999;
			}
			CurrentPingCount = 0;
			FPingCallExDelegate val = DelegateUtils.ToManualReleaseDelegate<FPingCallExDelegate>((Delegate)new Action<string, float, int>(IcmpCallBack));
			IcmpPingCallBack = IcmpCallBack;
			for (int j = 0; j < loginServersByClientRegion.Count; j++)
			{
				ILoginServersData loginServersData = loginServersByClientRegion[j];
				LauncherLog.Instance.Debug("尝试ping", ("ipAddress", (object)loginServersData.PingUrl));
				UKuroStaticLibrary.IcmpPing(loginServersData.PingUrl, 2f, ref val);
			}
		}
	}

	private void IcmpCallBack(string ipAddress, float time, int responseState)
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (list[i].PingUrl == ipAddress)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Region", list[i].Region);
				buffer[1] = ("time", time * 1000f);
				instance.Debug("RefreshIpPing", buffer);
				RegionPingMap[list[i]] = (int)(time * 1000f);
				break;
			}
		}
		CurrentPingCount++;
		if (CurrentPingCount == list.Count)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<string, float, int>(IcmpCallBack));
			IcmpPingCallBack = null;
		}
		LauncherLog instance2 = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("ipAddress", ipAddress);
		buffer2[1] = ("time", time);
		instance2.Debug("IcmpCallBack", buffer2);
	}

	public List<ILoginServersData> GetLoginServersByClientRegion()
	{
		if (LoginServerData != null)
		{
			return LoginServerData;
		}
		List<ILoginServersData> loginServers = BaseConfigController.Instance.GetLoginServers();
		if (PlatformSdkManagerNew.Instance.GetPlatformSdk().BlockServerArea())
		{
			List<ILoginServersData> list = new List<ILoginServersData>();
			string sdkCountry = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetSdkCountry();
			LauncherLog.Instance.Info("锁区", ("currentCountryCode", (object)sdkCountry));
			if (loginServers != null)
			{
				for (int i = 0; i < loginServers.Count; i++)
				{
					ILoginServersData loginServersData = loginServers[i];
					if (loginServersData.Region == null || loginServersData.Region.Length == 0)
					{
						continue;
					}
					string[] serverLimitConfig = LauncherServerDefine.Instance.GetServerLimitConfig(loginServersData.Region);
					if (serverLimitConfig == null || serverLimitConfig.Length == 0 || sdkCountry == null || sdkCountry.Length <= 0)
					{
						continue;
					}
					bool flag = false;
					for (int j = 0; j < serverLimitConfig.Length; j++)
					{
						if (serverLimitConfig[j] == sdkCountry)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						list.Add(loginServersData);
					}
				}
			}
			if (list.Count == 0 && loginServers != null)
			{
				for (int k = 0; k < loginServers.Count; k++)
				{
					ILoginServersData loginServersData2 = loginServers[k];
					if (loginServersData2.Region == "SEA")
					{
						list.Add(loginServersData2);
						break;
					}
				}
			}
			LoginServerData = list;
			return LoginServerData;
		}
		LoginServerData = ((loginServers != null) ? new List<ILoginServersData>(loginServers) : new List<ILoginServersData>());
		return LoginServerData;
	}

	public void RequestLoginPlayerInfo(ELoginGetPlayerInfoEnum loginType, string userId, string userName, string token, Action<LoginPlayerInfo?> callBack, int currentTryCount = 0)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (CacheLauncherServerGarMap.ContainsKey((int)loginType))
		{
			callBack(CacheLauncherServerGarMap[(int)loginType]);
			return;
		}
		string currentArea = GetCurrentArea();
		string gARUrl = GetGARUrl((int)loginType, userId, userName, token, currentArea);
		if (gARUrl == null)
		{
			LauncherLog.Instance.Info("GetGARUrl is null", default(ReadOnlySpan<(string, object)>));
			callBack(null);
		}
		else
		{
			LauncherLog.Instance.Info("GetLoginPlayerInfo", ("url", (object)gARUrl));
			UniTaskExtensions.Forget(RequestGARInfo(loginType, userId, userName, token, currentArea, gARUrl, callBack, currentTryCount));
		}
	}

	public string GetCurrentArea()
	{
		string[] array = UKuroStaticLibrary.GetCultureRegion().Split('-');
		int num = array.Length;
		if (num > 1)
		{
			if (array[num - 1].Length != 0)
			{
				return array[num - 1];
			}
			return "US";
		}
		return "US";
	}

	[AsyncStateMachine(typeof(_003CRequestGARInfo_003Ed__10))]
	private UniTask RequestGARInfo(ELoginGetPlayerInfoEnum loginType, string userId, string userName, string token, string area, string url, Action<LoginPlayerInfo?> callBack, int currentTryCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGARInfo_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.loginType = loginType;
		obj.userId = userId;
		obj.userName = userName;
		obj.token = token;
		obj.area = area;
		obj.url = url;
		obj.callBack = callBack;
		obj.currentTryCount = currentTryCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGARInfo_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string? GetGARUrl(int loginType, string userId, string userName, string token, string area)
	{
		string gARUrl = BaseConfigController.Instance.GetGARUrl();
		if (gARUrl == null)
		{
			return null;
		}
		return $"{gARUrl}/UserRegion/GetUserInfo?loginType={loginType}&userId={userId}&token={token}&area={area}&userName={userName}";
	}

	public void RequestSuggestServerData(string userId, string userName, string token, Action<ILoginServersData> callBack)
	{
		if (!CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.GetIfGlobalSdk())
		{
			ILoginServersData loginServersData = GetLoginServersByClientRegion()[0];
			CacheSuggestLoginServerData[userId] = loginServersData;
			callBack(loginServersData);
			return;
		}
		RequestLoginPlayerInfo(ELoginGetPlayerInfoEnum.SdkMode, userId, userName, token, (LoginPlayerInfo? data) =>
		{
			ILoginServersData loginServersData2 = GetSuggestServerData(userId, data);
			if (loginServersData2 == null)
			{
				List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
				LauncherLog.Instance.Debug("没有找到推荐服务器，使用默认服务器", default(ReadOnlySpan<(string, object)>));
				loginServersData2 = loginServersByClientRegion[0];
			}
			CacheSuggestLoginServerData[userId] = loginServersData2;
			callBack(loginServersData2);
		});
	}

	private ILoginServersData? GetSuggestServerData(string sdkUid, LoginPlayerInfo? playerLoginData)
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		LauncherLog.Instance.Debug("GetSuggestServerData", default(ReadOnlySpan<(string, object)>));
		if (playerLoginData == null)
		{
			string text = LastTimeLoginRegion(sdkUid);
			if (text != null)
			{
				LauncherLog.Instance.Debug("没有服务器信息拿本地登录信息", ("data", (object)text));
				return FindRegionData(text);
			}
			LauncherLog.Instance.Debug("没有拿到服务器推荐返回低Ping", default(ReadOnlySpan<(string, object)>));
			return FindRegionData(GetPingMiniRegion("America"));
		}
		string text2 = "";
		if (playerLoginData.UserInfos != null && playerLoginData.UserInfos.Count > 0)
		{
			long lastOnlineTime = playerLoginData.UserInfos[0].LastOnlineTime;
			text2 = playerLoginData.UserInfos[0].Region;
			int count2 = playerLoginData.UserInfos.Count;
			for (int i = 0; i < count2; i++)
			{
				if (playerLoginData.UserInfos[i].LastOnlineTime > lastOnlineTime)
				{
					text2 = playerLoginData.UserInfos[i].Region;
					lastOnlineTime = playerLoginData.UserInfos[i].LastOnlineTime;
				}
			}
		}
		if (text2 != null && text2.Length > 0)
		{
			ILoginServersData loginServersData = FindRegionData(text2);
			if (loginServersData != null)
			{
				LauncherLog.Instance.Debug("recommendRegion", ("recommendRegion", (object)text2));
				return loginServersData;
			}
		}
		string recommendRegion = playerLoginData.RecommendRegion;
		for (int j = 0; j < count; j++)
		{
			if (list[j].Region == recommendRegion)
			{
				if (CheckIfAllServerPingHigh())
				{
					LauncherLog.Instance.Debug("PingHigh", (list[j].Region, (object)list[j].ip));
					return list[j];
				}
				if (RegionPingMap.TryGetValue(list[j], out var value) && value > 100)
				{
					LauncherLog.Instance.Debug("this.RegionPingMap.get(keys[i]) > 100", default(ReadOnlySpan<(string, object)>));
					return FindRegionData(GetPingMiniRegion("America"));
				}
				LauncherLog.Instance.Debug("返回推荐", default(ReadOnlySpan<(string, object)>));
				return list[j];
			}
		}
		return FindRegionData(GetPingMiniRegion("America"));
	}

	private string? LastTimeLoginRegion(string sdkUid)
	{
		Dictionary<string, string> global = LauncherStorageLib.Instance.GetGlobal<Dictionary<string, string>>(ELauncherStorageGlobalKey.SdkLastTimeLoginRegion);
		if (global != null && global.ContainsKey(sdkUid))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("sdkId", sdkUid);
			buffer[1] = ("result?.get(sdkUid).Region", global[sdkUid]);
			instance.Debug("LastTimeLoginData", buffer);
			return global[sdkUid];
		}
		return null;
	}

	public void SaveLoginRegion(string sdkUid, string region)
	{
		Dictionary<string, string> global = LauncherStorageLib.Instance.GetGlobal<Dictionary<string, string>>(ELauncherStorageGlobalKey.SdkLastTimeLoginRegion);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (global != null)
		{
			foreach (KeyValuePair<string, string> item in global)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		dictionary[sdkUid] = region;
		LauncherStorageLib.Instance.SetGlobal(ELauncherStorageGlobalKey.SdkLastTimeLoginRegion, dictionary);
	}

	private ILoginServersData? FindRegionData(string region)
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (list[i].Region == region)
			{
				return list[i];
			}
		}
		return null;
	}

	private bool CheckIfAllServerPingHigh()
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (RegionPingMap.TryGetValue(list[i], out var value) && value < 100)
			{
				return false;
			}
		}
		return true;
	}

	private string GetPingMiniRegion(string defaultServerRegion)
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		int num = 9999;
		string text = "";
		for (int i = 0; i < count; i++)
		{
			LauncherLog instance = LauncherLog.Instance;
			(string, object) reference = ("ping", RegionPingMap[list[i]].ToString());
			instance.Debug("区域ping", new ReadOnlySpan<(string, object)>(in reference));
			if (num > RegionPingMap[list[i]])
			{
				num = RegionPingMap[list[i]];
				text = list[i].Region;
				LauncherLog.Instance.Debug("尝试选择低Ping", (list[i].Region, (object)num));
			}
		}
		if (text == null || text.Length == 0)
		{
			LauncherLog.Instance.Debug("找不到低ping，用默认服务器", default(ReadOnlySpan<(string, object)>));
			text = defaultServerRegion;
		}
		return text;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherServer? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherServer()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
