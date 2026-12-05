using System;
using CSharpScript.Game.Common;
using UnrealEngine;

[Model(0)]
public class AntiCheatModel : ModelBase
{
	private const string BUNDLE_DATA_EVENT_ID = "8";

	private const string HEARTBEAT_DATA_EVENT_ID = "9";

	private string Version = "";

	private string BundleId = "";

	private int HeartbeatExceptionCount;

	private static AntiCheatModel? _Instance;

	public static AntiCheatModel Instance => _Instance;

	public string GetVersion()
	{
		return Version;
	}

	public string GetBundleId()
	{
		return BundleId;
	}

	protected override bool OnInit()
	{
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		Version = LocalStorage.GetDeviceSaved(ELocalStorageDeviceKey.PatchVersion, appVersion);
		BundleId = UKismetSystemLibrary.GetGameBundleId();
		return true;
	}

	public static AntiCheatBundleData GetBundleData()
	{
		AntiCheatBundleData antiCheatBundleData = new AntiCheatBundleData
		{
			event_id = "8"
		};
		string unique_id = LoginModel.Instance.GetAccount();
		if (KuroSdkController.Instance.CanUseSdk())
		{
			unique_id = LoginModel.Instance.GetSdkLoginConfig().Uid;
		}
		antiCheatBundleData.unique_id = unique_id;
		antiCheatBundleData.s_bundle_id = Instance.GetBundleId();
		antiCheatBundleData.s_version = Instance.GetVersion();
		return antiCheatBundleData;
	}

	public void ResetHeartbeatException()
	{
		HeartbeatExceptionCount = 0;
	}

	public void HitHeartbeatException()
	{
		HeartbeatExceptionCount++;
	}

	public int GetHeartbeatException()
	{
		return HeartbeatExceptionCount;
	}

	public bool HasHeartbeatException()
	{
		return HeartbeatExceptionCount > 0;
	}

	public AntiCheatHeartbeatData GetHeartbeatData()
	{
		AntiCheatHeartbeatData antiCheatHeartbeatData = new AntiCheatHeartbeatData
		{
			event_id = "9"
		};
		string unique_id = LoginModel.Instance.GetAccount();
		if (KuroSdkController.Instance.CanUseSdk())
		{
			unique_id = LoginModel.Instance.GetSdkLoginConfig().Uid;
		}
		antiCheatHeartbeatData.unique_id = unique_id;
		antiCheatHeartbeatData.i_exception_count = HeartbeatExceptionCount;
		return antiCheatHeartbeatData;
	}

	public static AntiCheatModel GetOrCreateInstance()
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
		_Instance = new AntiCheatModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AntiCheatModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
