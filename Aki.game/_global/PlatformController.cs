using System;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Typing;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class PlatformController : ControllerBase
{
	private static PlatformController? _Instance;

	public static PlatformController Instance => _Instance;

	protected override bool OnInit()
	{
		ControlScreenSaver(state: false);
		InitDeviceInfo();
		BindInput();
		return true;
	}

	protected override bool OnClear()
	{
		UnBindInput();
		return true;
	}

	private void BindInput()
	{
		InputDistributeController.Instance.BindAxis("MouseMove", OnMouseAxisInput);
	}

	private void UnBindInput()
	{
		InputDistributeController.Instance.UnBindAxis("MouseMove", OnMouseAxisInput);
	}

	private void OnMouseAxisInput(string axisName, float value, InputIdentification _)
	{
		if (value != 0f && !Info.Instance.IsInKeyBoard() && !CloudGameManager.Instance.IsCloudGame)
		{
			Info.Instance.SwitchInputControllerType((EInputControllerType)1, "MouseAxisInput");
		}
	}

	private void InitDeviceInfo()
	{
		if (!Info.Instance.IsPcPlatform())
		{
			PlatformModel.Instance.RefreshPlatformByDevice("InitDeviceInfo");
		}
	}

	public void ControlScreenSaver(bool state)
	{
		Log.Instance.Info((ELogModule)139, (ELogAuthor)28, "控制屏幕", new ReadOnlySpan<(string, object)>(("state", (object)state)));
		UKismetSystemLibrary.ControlScreensaver(state);
	}

	public void SendClientBasicInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		ClientBasicInfoRequest val = new ClientBasicInfoRequest();
		ClientBasicInfo val2 = (val.ClientBasicInfo = PackageClientBasicInfo());
		Net.Instance.Call((ERequestMessageId)23592, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		if (val2 != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("CPU", val2.CPU);
			buffer[1] = ("DeviceId", val2.DeviceId);
			buffer[2] = ("Model", val2.Model);
			buffer[3] = ("NetStatus", val2.NetStatus);
			buffer[4] = ("Platform", val2.Platform);
			instance.Info((ELogModule)139, (ELogAuthor)28, "客户端上报一些设备基础信息", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public ClientBasicInfo PackageClientBasicInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected I4, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected I4, but got Unknown
		ClientBasicInfo val = new ClientBasicInfo();
		val.NetStatus = PlatformModel.Instance.GetNetStatus();
		val.Platform = KuroApplication.IniPlatformName();
		FBasicInfo basicInfo = KuroSdkModel.Instance.GetBasicInfo();
		val.CPU = ((basicInfo != null) ? basicInfo.CPUModelName : null) ?? string.Empty;
		val.DeviceId = ((basicInfo != null) ? basicInfo.DeviceId : null) ?? string.Empty;
		val.Model = ((basicInfo != null) ? basicInfo.ModelName : null) ?? string.Empty;
		val.DistinctId = UThinkingAnalytics.GetDeviceId(0);
		val.Language = LanguageSystem.Instance.GetLanguageDefineByCode(LanguageSystem.Instance.PackageLanguage).LanguageType;
		val.PkgId = KuroSdkController.Instance.GetPackageId() ?? string.Empty;
		if (CloudGameManager.Instance.IsCloudGame)
		{
			val.ServerTag = CloudGameManagerLauncher.Instance.ServerTag;
		}
		string macAddress = UKuroStaticLibrary.GetMacAddress();
		if (!StringUtils.IsEmpty(macAddress))
		{
			val.MacAddress = macAddress;
		}
		PresetProperties presetProperties = LogReportModel.Instance.GetPresetProperties();
		val.SystemLanguage = presetProperties.system_language;
		val.OSVersion = presetProperties.os_version;
		val.DeviceId2ShuShu = presetProperties.device_id;
		val.ScreenHeight = (int.TryParse(presetProperties.screen_height, out var result) ? result : 0);
		val.ScreenWidth = (int.TryParse(presetProperties.screen_width, out var result2) ? result2 : 0);
		val.DeviceInfo = LoginModel.Instance.DeviceInfo() ?? string.Empty;
		val.DriverDate = LoginModel.Instance.DriverDate() ?? string.Empty;
		val.ClientVersion = BaseConfigController.Instance.GetVersionString();
		int num = (int)HotFixManager.LocalResourceQualityTier;
		if (num == 0)
		{
			num = (int)HotFixManager.GetLocalResourceQualityTier();
		}
		val.QualityVersion = num;
		return val;
	}

	public static PlatformController GetOrCreateInstance()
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
		_Instance = new PlatformController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlatformController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
