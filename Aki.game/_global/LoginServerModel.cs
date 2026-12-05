using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Server;
using UnrealEngine;

[Model(0)]
public class LoginServerModel : ModelBase
{
	private const string DEFAULTSERVERREGION = "America";

	private const string SEASERVER = "SEA";

	private const string CNSERVERNAME = "Default";

	public const int DEFAULTPING = 9999;

	private readonly Dictionary<string, LoginPlayerInfo> CurrentLoginPlayerInfoMap = new Dictionary<string, LoginPlayerInfo>();

	private readonly Dictionary<ILoginServersData, float> RegionPingMap = new Dictionary<ILoginServersData, float>();

	public ILoginServersData? OnBeginSuggestServerData;

	public ILoginServersData? CurrentSelectServerData;

	public ILoginServersData? CurrentUiSelectSeverData;

	private List<ILoginServersData>? LoginServerData;

	public string OnlyRegion = string.Empty;

	private bool TrySetRegionState;

	private static LoginServerModel? _Instance;

	public static LoginServerModel Instance => _Instance;

	public string GetCurrentSelectPayServerName()
	{
		string publicValue = BaseConfigController.Instance.GetPublicValue("SdkArea");
		publicValue = ((!(publicValue != "CN") || CurrentSelectServerData == null) ? "Default" : CurrentSelectServerData.Region);
		if (StringUtils.IsEmpty(publicValue))
		{
			publicValue = "Default";
		}
		return publicValue;
	}

	public string GetCurrentSelectServerIp()
	{
		if (!KuroSdkController.Instance.CanUseSdk() && !PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return LoginModel.Instance.GetServerIp() ?? string.Empty;
		}
		if (LoginController.Instance.IsGlobalSdkLoginMode())
		{
			if (CurrentSelectServerData == null)
			{
				return string.Empty;
			}
			return CurrentSelectServerData.ip;
		}
		List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
		if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
		{
			return loginServersByClientRegion[0].ip;
		}
		Log.Instance.Info((ELogModule)55, (ELogAuthor)28, "当前没有服务器，请检查CDN配置", default(ReadOnlySpan<(string, object)>));
		return string.Empty;
	}

	public string GetCurrentSelectServerRegion()
	{
		if (LoginController.Instance.IsGlobalSdkLoginMode())
		{
			if (CurrentSelectServerData == null)
			{
				return string.Empty;
			}
			return CurrentSelectServerData.Region;
		}
		List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
		if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
		{
			return loginServersByClientRegion[0].Region;
		}
		return string.Empty;
	}

	public List<string> GetCurrentServerLoginUrl()
	{
		if (LoginController.Instance.IsGlobalSdkLoginMode())
		{
			if (CurrentSelectServerData == null)
			{
				return new List<string>();
			}
			return CurrentSelectServerData.LoginUrl;
		}
		List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
		if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
		{
			return loginServersByClientRegion[0].LoginUrl;
		}
		Log.Instance.Info((ELogModule)55, (ELogAuthor)22, "当前没有服务器，请检查CDN配置", default(ReadOnlySpan<(string, object)>));
		return new List<string>();
	}

	public string GetCurrentServerLoginUrlByIndex(int index)
	{
		List<string> currentServerLoginUrl = GetCurrentServerLoginUrl();
		if (currentServerLoginUrl != null && currentServerLoginUrl.Count > 0)
		{
			if (index >= currentServerLoginUrl.Count)
			{
				return currentServerLoginUrl[0];
			}
			return currentServerLoginUrl[index];
		}
		Log.Instance.Info((ELogModule)55, (ELogAuthor)22, "没有可选的LoginUrl", default(ReadOnlySpan<(string, object)>));
		return string.Empty;
	}

	public string GetCurrentSelectServerName()
	{
		if (LoginController.Instance.IsGlobalSdkLoginMode())
		{
			if (CurrentSelectServerData == null)
			{
				return string.Empty;
			}
			return CurrentSelectServerData.name;
		}
		List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
		if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
		{
			return loginServersByClientRegion[0].name;
		}
		Log.Instance.Info((ELogModule)55, (ELogAuthor)28, "当前没有服务器，请检查CDN配置", default(ReadOnlySpan<(string, object)>));
		return string.Empty;
	}

	public string GetCurrentLoginServerId()
	{
		if (!KuroSdkController.Instance.CanUseSdk() && !PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return LoginModel.Instance.GetServerId() ?? string.Empty;
		}
		if (LoginController.Instance.IsGlobalSdkLoginMode())
		{
			if (CurrentSelectServerData == null)
			{
				return "0";
			}
			return CurrentSelectServerData.id;
		}
		List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
		if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
		{
			return loginServersByClientRegion[0].id;
		}
		Log.Instance.Info((ELogModule)55, (ELogAuthor)28, "当前没有服务器，请检查CDN配置", default(ReadOnlySpan<(string, object)>));
		return "0";
	}

	public List<ILoginServersData> GetLoginServersByClientRegion()
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (LoginServerData != null)
		{
			return LoginServerData;
		}
		List<ILoginServersData> list = BaseConfigController.Instance.GetLoginServers() ?? new List<ILoginServersData>();
		List<ILoginServersData> list2 = new List<ILoginServersData>();
		foreach (ILoginServersData item in list)
		{
			if (OnlyRegion != string.Empty)
			{
				if (item.Region == OnlyRegion)
				{
					list2.Add(item);
				}
			}
			else
			{
				list2.Add(item);
			}
		}
		if (PlatformSdkManagerNew.Instance.GetPlatformSdk().BlockServerArea())
		{
			LoginServerData = new List<ILoginServersData>();
			string sdkCountry = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetSdkCountry();
			Log.Instance.Info((ELogModule)55, (ELogAuthor)28, "锁区", new ReadOnlySpan<(string, object)>(("currentCountryCode", (object)sdkCountry)));
			foreach (ILoginServersData item2 in list2)
			{
				if (string.IsNullOrEmpty(item2.Region))
				{
					continue;
				}
				Nullable serverLimitConfig = LoginConfig.Instance.GetServerLimitConfig(item2.Region);
				if (serverLimitConfig.HasValue && !string.IsNullOrEmpty(sdkCountry))
				{
					ServerLimit value = serverLimitConfig.Value;
					if (value.CountryCodes.Contains(sdkCountry))
					{
						LoginServerData.Add(item2);
					}
				}
			}
			if (LoginServerData.Count == 0)
			{
				foreach (ILoginServersData item3 in list2)
				{
					if (item3.Region == "SEA")
					{
						LoginServerData.Add(item3);
						break;
					}
				}
			}
			return LoginServerData;
		}
		LoginServerData = list2;
		return LoginServerData;
	}

	public void SelectCurrentSelectServerByServerId(string serverIp, string serverId)
	{
		LoginModel.Instance.SetServerIp(serverIp, 1);
		List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
		if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
		{
			foreach (ILoginServersData item in loginServersByClientRegion)
			{
				if (item.id == serverId)
				{
					CurrentSelectServerData = item;
					break;
				}
			}
		}
		LoginModel.Instance.SetServerId(serverId);
		LoginModel.Instance.SetServerName((CurrentSelectServerData != null) ? CurrentSelectServerData.name : string.Empty);
		Log.Instance.Info((ELogModule)55, (ELogAuthor)28, "选择服务器", new ReadOnlySpan<(string, object)>(("serverId", (object)serverId)));
	}

	public bool IsFirstLogin(string sdkUid)
	{
		Dictionary<string, RegionAndIpSt> global = LocalStorage.GetGlobal<Dictionary<string, RegionAndIpSt>>(ELocalStorageGlobalKey.SdkLastTimeLoginData);
		if (global != null && global.ContainsKey(sdkUid))
		{
			return false;
		}
		return true;
	}

	public RegionAndIpSt? LastTimeLoginData(string sdkUid)
	{
		Dictionary<string, RegionAndIpSt> global = LocalStorage.GetGlobal<Dictionary<string, RegionAndIpSt>>(ELocalStorageGlobalKey.SdkLastTimeLoginData);
		if (global != null && global.ContainsKey(sdkUid))
		{
			return global.GetValueOrDefault(sdkUid);
		}
		return null;
	}

	public void SaveFirstLogin(string sdkUid, ILoginServersData data)
	{
		Dictionary<string, RegionAndIpSt> global = LocalStorage.GetGlobal<Dictionary<string, RegionAndIpSt>>(ELocalStorageGlobalKey.SdkLastTimeLoginData);
		Dictionary<string, RegionAndIpSt> dictionary = new Dictionary<string, RegionAndIpSt>();
		if (global != null)
		{
			foreach (KeyValuePair<string, RegionAndIpSt> item in global)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		RegionAndIpSt regionAndIpSt = new RegionAndIpSt();
		regionAndIpSt.Phrase(data.Region, data.ip);
		dictionary[sdkUid] = regionAndIpSt;
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.SdkLastTimeLoginData, dictionary);
	}

	public void AddRegionPingValue(ILoginServersData data, float ping)
	{
		RegionPingMap[data] = ping;
	}

	public void RefreshIpPing(string ipAddress, float time)
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (list[i].PingUrl == ipAddress)
			{
				RegionPingMap[list[i]] = time * 1000f;
			}
		}
	}

	public LoginPlayerInfo? GetPlayerLoginInfo(string sdkUid)
	{
		if (CurrentLoginPlayerInfoMap.TryGetValue(sdkUid, out LoginPlayerInfo value))
		{
			return value;
		}
		return null;
	}

	public void SetPlayerLoginInfo(string sdkUid, LoginPlayerInfo data)
	{
		CurrentLoginPlayerInfoMap[sdkUid] = data;
	}

	private ILoginServersData? FindRegionServerData(RegionAndIpSt data)
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (list[i].Region == data.Region)
			{
				return list[i];
			}
		}
		return null;
	}

	public void InitSuggestData(string sdkUid, Action<ILoginServersData?> callBack)
	{
		if (LauncherServer.Instance.CacheSuggestLoginServerData.GetValueOrDefault(sdkUid) != null)
		{
			ILoginServersData valueOrDefault = LauncherServer.Instance.CacheSuggestLoginServerData.GetValueOrDefault(sdkUid);
			if (OnlyRegion == string.Empty || valueOrDefault?.Region == OnlyRegion)
			{
				CurrentSelectServerData = valueOrDefault;
				callBack(valueOrDefault);
				LauncherServer.Instance.CacheSuggestLoginServerData.Remove(sdkUid);
				OnBeginSuggestServerData = CurrentSelectServerData;
				return;
			}
			LauncherServer.Instance.CacheSuggestLoginServerData.Remove(sdkUid);
		}
		CurrentSelectServerData = null;
		if (OnlyRegion != string.Empty)
		{
			List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
			if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
			{
				OnBeginSuggestServerData = loginServersByClientRegion[0];
				CurrentSelectServerData = loginServersByClientRegion[0];
			}
			callBack?.Invoke(CurrentSelectServerData);
			return;
		}
		RegionAndIpSt suggestServerData = GetSuggestServerData(sdkUid);
		CurrentSelectServerData = FindRegionServerData(suggestServerData);
		OnBeginSuggestServerData = CurrentSelectServerData;
		if (OnBeginSuggestServerData == null)
		{
			List<ILoginServersData> loginServersByClientRegion2 = GetLoginServersByClientRegion();
			if (loginServersByClientRegion2 != null && loginServersByClientRegion2.Count > 0)
			{
				OnBeginSuggestServerData = loginServersByClientRegion2[0];
				CurrentSelectServerData = loginServersByClientRegion2[0];
			}
		}
		callBack?.Invoke(CurrentSelectServerData);
	}

	private RegionAndIpSt GetSuggestServerData(string sdkUid)
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		LoginPlayerInfo playerLoginInfo = GetPlayerLoginInfo(sdkUid);
		if (playerLoginInfo == null)
		{
			RegionAndIpSt regionAndIpSt = LastTimeLoginData(sdkUid);
			if (regionAndIpSt != null)
			{
				return regionAndIpSt;
			}
			return GetPingMiniData("America");
		}
		string text = string.Empty;
		if (playerLoginInfo.UserInfos != null && playerLoginInfo.UserInfos.Count > 0)
		{
			int lastOnlineTime = playerLoginInfo.UserInfos[0].LastOnlineTime;
			text = playerLoginInfo.UserInfos[0].Region;
			int count2 = playerLoginInfo.UserInfos.Count;
			for (int i = 0; i < count2; i++)
			{
				if (playerLoginInfo.UserInfos[i].LastOnlineTime > lastOnlineTime)
				{
					text = playerLoginInfo.UserInfos[i].Region;
					lastOnlineTime = playerLoginInfo.UserInfos[i].LastOnlineTime;
				}
			}
		}
		if (text != string.Empty)
		{
			ILoginServersData val = FindRegionData(text);
			if (val != null)
			{
				RegionAndIpSt regionAndIpSt2 = new RegionAndIpSt();
				regionAndIpSt2.Phrase(val.Region, val.ip);
				return regionAndIpSt2;
			}
		}
		string recommendRegion = playerLoginInfo.RecommendRegion;
		for (int j = 0; j < count; j++)
		{
			if (list[j].Region == recommendRegion)
			{
				if (CheckIfAllServerPingHigh())
				{
					RegionAndIpSt regionAndIpSt3 = new RegionAndIpSt();
					regionAndIpSt3.Phrase(list[j].Region, list[j].ip);
					return regionAndIpSt3;
				}
				float num = RegionPingMap[list[j]];
				if (num != 0f && num > 100f)
				{
					return GetPingMiniData("America");
				}
				RegionAndIpSt regionAndIpSt4 = new RegionAndIpSt();
				regionAndIpSt4.Phrase(list[j].Region, list[j].ip);
				return regionAndIpSt4;
			}
		}
		return GetPingMiniData("America");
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
			float num = RegionPingMap[list[i]];
			if (num != 0f && num < 100f)
			{
				return false;
			}
		}
		return true;
	}

	private RegionAndIpSt GetPingMiniData(string defaultServerRegion)
	{
		List<ILoginServersData> list = new List<ILoginServersData>(RegionPingMap.Keys);
		int count = list.Count;
		float num = 9999f;
		string ip = string.Empty;
		RegionAndIpSt regionAndIpSt = new RegionAndIpSt();
		for (int i = 0; i < count; i++)
		{
			if (num > RegionPingMap[list[i]])
			{
				num = RegionPingMap[list[i]];
				regionAndIpSt.Phrase(list[i].Region, list[i].ip);
			}
			if (list[i].Region == defaultServerRegion)
			{
				ip = list[i].ip;
			}
		}
		if (StringUtils.IsEmpty(regionAndIpSt.Ip))
		{
			regionAndIpSt.Phrase(defaultServerRegion, ip);
		}
		return regionAndIpSt;
	}

	public int GetLoginLevel(string sdkUid, string region)
	{
		LoginPlayerInfo playerLoginInfo = GetPlayerLoginInfo(sdkUid);
		if (playerLoginInfo != null)
		{
			int num = ((playerLoginInfo.UserInfos != null) ? playerLoginInfo.UserInfos.Count : 0);
			for (int i = 0; i < num; i++)
			{
				if (playerLoginInfo.UserInfos[i] != null && playerLoginInfo.UserInfos[i].Region == region)
				{
					return playerLoginInfo.UserInfos[i].Level;
				}
			}
			return 0;
		}
		return GetLocalRegionLevel(sdkUid, region);
	}

	private int GetLocalRegionLevel(string sdkUid, string region)
	{
		Dictionary<string, LocalPlayerIpLevelData[]> global = LocalStorage.GetGlobal<Dictionary<string, LocalPlayerIpLevelData[]>>(ELocalStorageGlobalKey.SdkLevelData);
		if (global != null && global.ContainsKey(sdkUid))
		{
			LocalPlayerIpLevelData[] valueOrDefault = global.GetValueOrDefault(sdkUid);
			int num = valueOrDefault.Length;
			for (int i = 0; i < num; i++)
			{
				if (valueOrDefault[i].Region == region)
				{
					return valueOrDefault[i].Level;
				}
			}
			return 0;
		}
		return 0;
	}

	public string GetCurrentArea()
	{
		string[] array = UKuroStaticLibrary.GetCultureRegion().Split('-');
		int num = array.Length;
		if (num > 1)
		{
			if (!(array[num - 1] == string.Empty))
			{
				return array[num - 1];
			}
			return "US";
		}
		return "US";
	}

	public void SaveLocalRegionLevel(string sdkUid, string region, int level)
	{
		Dictionary<string, LocalPlayerIpLevelData[]> global = LocalStorage.GetGlobal<Dictionary<string, LocalPlayerIpLevelData[]>>(ELocalStorageGlobalKey.SdkLevelData);
		Dictionary<string, LocalPlayerIpLevelData[]> dictionary = new Dictionary<string, LocalPlayerIpLevelData[]>();
		if (global != null)
		{
			foreach (KeyValuePair<string, LocalPlayerIpLevelData[]> item in global)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		if (!dictionary.TryGetValue(sdkUid, out var value))
		{
			value = new LocalPlayerIpLevelData[0];
		}
		int num = value.Length;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			if (value[i].Region == region)
			{
				value[i].Level = level;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			value = new List<LocalPlayerIpLevelData>(value)
			{
				new LocalPlayerIpLevelData
				{
					Region = region,
					Level = level
				}
			}.ToArray();
		}
		dictionary[sdkUid] = value;
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.SdkLevelData, dictionary);
	}

	public void SetOnlyRegion(string region)
	{
		OnlyRegion = region;
		LoginServerData = null;
		TrySetRegionState = true;
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "GetOnlyRegionInfo", new ReadOnlySpan<(string, object)>(("region", (object)region)));
	}

	public bool GetIfSetOnlyRegion()
	{
		return TrySetRegionState;
	}

	public static LoginServerModel GetOrCreateInstance()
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
		_Instance = new LoginServerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoginServerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
