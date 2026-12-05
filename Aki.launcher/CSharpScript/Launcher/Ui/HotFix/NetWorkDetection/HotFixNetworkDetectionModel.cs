using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.NetworkDetection;
using CSharpScript.Launcher.Platform.PlatformSdk;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;

public class HotFixNetworkDetectionModel : Singleton
{
	private const string SEASERVER = "SEA";

	private List<ILoginServersData>? LoginServerData;

	public ILoginServersData? CurrentUiSelectSeverData;

	public ILoginServersData? CurrentSelectServerData;

	private double LastDoubleCheckTime;

	private static HotFixNetworkDetectionModel? _instance;

	public static HotFixNetworkDetectionModel Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HotFixNetworkDetectionModel();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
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
			for (int i = 0; i < loginServers.Count; i++)
			{
				ILoginServersData loginServersData = loginServers[i];
				if (loginServersData.Region == null || loginServersData.Region.Length == 0)
				{
					continue;
				}
				LauncherServerLimitConfig serverLimitConfig = LauncherConfigLib.Instance.GetServerLimitConfig(loginServersData.Region);
				if (serverLimitConfig == null || sdkCountry == null || sdkCountry.Length <= 0)
				{
					continue;
				}
				string[] array = (serverLimitConfig.CountryCodes ?? "").Split(',');
				bool flag = false;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].Trim() == sdkCountry)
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
			if (list.Count == 0)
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
		List<ILoginServersData> list2 = new List<ILoginServersData>();
		for (int l = 0; l < loginServers.Count; l++)
		{
			list2.Add(loginServers[l]);
		}
		LoginServerData = list2;
		return LoginServerData;
	}

	public List<IHotFixNetworkDetectSelectData> GetLoginServersLayoutItemData()
	{
		List<ILoginServersData> loginServersByClientRegion = GetLoginServersByClientRegion();
		List<IHotFixNetworkDetectSelectData> list = new List<IHotFixNetworkDetectSelectData>();
		for (int i = 0; i < loginServersByClientRegion.Count; i++)
		{
			ILoginServersData loginServersData = loginServersByClientRegion[i];
			HotFixNetworkDetectSelectData item = new HotFixNetworkDetectSelectData
			{
				LoginServersData = loginServersData
			};
			list.Add(item);
		}
		return list;
	}

	public List<IHotFixNetworkDetectionLayoutItemData> GetNetworkDetectionLayoutItemData()
	{
		List<IHotFixNetworkDetectionLayoutItemData> list = new List<IHotFixNetworkDetectionLayoutItemData>();
		List<INetworkDetectionEntry> detectionDataList = LauncherNetworkDetectionModel.GetDetectionDataList();
		for (int i = 0; i < detectionDataList.Count; i++)
		{
			INetworkDetectionEntry entryData = detectionDataList[i];
			HotFixNetworkDetectionLayoutItemData item = new HotFixNetworkDetectionLayoutItemData
			{
				EntryData = entryData,
				Proceed = false
			};
			list.Add(item);
		}
		return list;
	}

	public bool NeedInterruptDetectionDoubleCheckTips()
	{
		if ((double)((float)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 0.001f) - LastDoubleCheckTime >= 5.0)
		{
			return true;
		}
		return false;
	}

	public void ConfirmInterruptDetection()
	{
		float num = (float)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 0.001f;
		LastDoubleCheckTime = num;
	}

	public void ResetInterruptDetectionCheckTime()
	{
		LastDoubleCheckTime = 0.0;
	}

	public string GetFinalErrorCodeString(IReadOnlyList<IHotFixNetworkDetectionLayoutItemData> datas)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < datas.Count; i++)
		{
			IHotFixNetworkDetectionLayoutItemData hotFixNetworkDetectionLayoutItemData = datas[i];
			if (hotFixNetworkDetectionLayoutItemData.ErrorCodeText != null && hotFixNetworkDetectionLayoutItemData.ErrorCodeText != "")
			{
				list.Add(hotFixNetworkDetectionLayoutItemData.ErrorCodeText);
			}
		}
		return string.Join("\n", list);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HotFixNetworkDetectionModel? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HotFixNetworkDetectionModel()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
