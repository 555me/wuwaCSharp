using System;
using CSharpScript.Launcher.BaseConfig;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformSdkManagerNew : Singleton
{
	private PlatformSdkNew PlatformSdk = new PlatformSdkNew();

	private static PlatformSdkManagerNew? _instance;

	public bool IsSdkOn
	{
		get
		{
			if (Platform.Instance.Type != EPlatformType.PS5)
			{
				return false;
			}
			return BaseConfigController.Instance.GetPublicValue("UseSDK") == "1";
		}
	}

	public bool IfNeedPlatformSdkConfig
	{
		get
		{
			if (Platform.Instance.Type != EPlatformType.PS5)
			{
				return false;
			}
			return BaseConfigController.Instance.GetPublicValue("UseSDK") == "1";
		}
	}

	public static PlatformSdkManagerNew Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PlatformSdkManagerNew();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool Initialize(UObject worldContext)
	{
		if (!IsSdkOn)
		{
			LauncherLog.Instance.Info("[PlatformSdkNew] PlatformSdkManagerNew.Initialize: 平台Sdk未开启", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		SwitchPlatformSdk();
		PlatformSdkConfig.Instance.Initialize();
		PlatformSdkServer.Instance.Initialize();
		if (!PlatformSdk.Initialize(worldContext))
		{
			return false;
		}
		return true;
	}

	public void UnInitialize()
	{
		PlatformSdk?.UnInitialize();
	}

	private void SwitchPlatformSdk()
	{
		LauncherLog.Instance.Info("当前平台", ("type", (object)Platform.Instance.Type));
		if (Platform.Instance.Type == EPlatformType.PS5)
		{
			PlatformSdk = new PlayStation5Sdk();
		}
	}

	public PlatformSdkNew GetPlatformSdk()
	{
		return PlatformSdk;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PlatformSdkManagerNew? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PlatformSdkManagerNew()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
