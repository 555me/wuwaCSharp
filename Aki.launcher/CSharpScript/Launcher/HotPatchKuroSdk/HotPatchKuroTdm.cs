using System;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public static class HotPatchKuroTdm
{
	private const string GLOBALROUTORADDRESS = "https://sg.tdatamaster.com:8013/tdm/v1/route";

	private const string ROUTORADDRESS = "https://hc.tdm.qq.com:8013/tdm/v2/route";

	public static bool IfCanUseTdm()
	{
		if (UKuroStaticLibrary.IsModuleLoaded("KuroTDM"))
		{
			return true;
		}
		return false;
	}

	public static void Init()
	{
		if (!IfCanUseTdm())
		{
			LauncherLog.Instance.Info("不可使用tdm 初始化失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool flag = BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
		if (!flag && UKuroLauncherLibrary.IsFirstIntoLauncher())
		{
			if (CSharpScript.Launcher.Platform.Platform.Instance.IsIOSPlatform())
			{
				UTDMStaticLibrary.RegisterLifeCycle();
			}
			string key = "TDMAppId";
			string key2 = "TDMAppKey";
			string text = "kuro";
			if (HotPatchKuroSdk.Instance.CanUseSdk())
			{
				text = UKuroSDKManager.GetPackageId();
			}
			string publicValue = BaseConfigController.Instance.GetPublicValue(key);
			string publicValue2 = BaseConfigController.Instance.GetPublicValue(key2);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("appIdValue", publicValue);
			buffer[1] = ("appChannelValue", text);
			buffer[2] = ("appKeyValue", publicValue2);
			instance.Info("Init TDMParam", buffer);
			LauncherLog.Instance.Info("SetRouterAddress", default(ReadOnlySpan<(string, object)>));
			if (flag)
			{
				UTDMStaticLibrary.SetRouterAddress(false, "https://sg.tdatamaster.com:8013/tdm/v1/route");
				LauncherLog.Instance.Info("SetRouterAddress", ("GLOBALROUTORADDRESS", (object)"https://sg.tdatamaster.com:8013/tdm/v1/route"));
			}
			else
			{
				UTDMStaticLibrary.SetRouterAddress(false, "https://hc.tdm.qq.com:8013/tdm/v2/route");
				LauncherLog.Instance.Info("SetRouterAddress", ("ROUTORADDRESS", (object)"https://hc.tdm.qq.com:8013/tdm/v2/route"));
			}
			UTDMStaticLibrary.Initialize(publicValue, text, publicValue2);
			string publicValue3 = BaseConfigController.Instance.GetPublicValue("TDMUrl");
			if (publicValue3 != "Default")
			{
				LauncherLog.Instance.Info("tdm 链接", ("targetUrl", (object)publicValue3));
				UTDMStaticLibrary.SetRouterAddress(false, publicValue3);
			}
			LauncherLog.Instance.Info("GetDeviceInfo", default(ReadOnlySpan<(string, object)>));
			string deviceInfo = UTDMStaticLibrary.GetDeviceInfo();
			LauncherLog.Instance.Info("TDM deviceInfo", ("deviceInfo", (object)deviceInfo));
		}
	}
}
