using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

[Model(0)]
public class PlatformModel : ModelBase
{
	public bool LastGamepadAttachedState;

	private bool lightBarResidentOn;

	private bool padColorApplied;

	private static PlatformModel? _Instance;

	public static PlatformModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		Info.Instance.SetInputTypeChangeFunc((TInputTypeChange)InputTypeChangeFunc);
		Info.Instance.SetShowTypeChangeFunc((TShowTypeChange)ShowTypeChangeFunc);
		Info.Instance.SetInputMainTypeChangeFunc((TInputMainTypeChange)InputMainTypeChangeFunc);
		NotifyAudioStateChange();
		NotifyCppInputControllerChange();
		EventSystem.Instance.Add(EEventName.InitializeLguiEventSystemActor, (Action)OnNotifyCppInputControllerChange);
		EventSystem.Instance.Add<bool, int, int>(EEventName.ControllerConnectChange, OnControllerConnectChange);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDoneRefreshLightBar);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.InitializeLguiEventSystemActor, (Action)OnNotifyCppInputControllerChange);
		EventSystem.Instance.Remove(EEventName.ControllerConnectChange, (Delegate)new Action<bool, int, int>(OnControllerConnectChange));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDoneRefreshLightBar);
		lightBarResidentOn = false;
		padColorApplied = false;
		Info.Instance.ClearInputTypeChangeFunc();
		Info.Instance.ClearShowTypeChangeFunc();
		Info.Instance.ClearInputMainTypeChangeFunc();
		return true;
	}

	private void InputTypeChangeFunc(EInputControllerType last, EInputControllerType now)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		NotifyAudioStateChange();
		NotifyCppInputControllerChange();
		if (Info.Instance.CheckIsPsGamepad(now))
		{
			UKuroAudioStatics.SetDualSenseSpeakerRouteEnabled(true);
		}
		else
		{
			UKuroAudioStatics.SetDualSenseSpeakerRouteEnabled(false);
		}
		EventSystem.Instance.Emit<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, last, now);
	}

	private void ShowTypeChangeFunc(EOperationType last, EOperationType now)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit<EOperationType, EOperationType>(EEventName.ShowTypeChange, last, now);
	}

	private void InputMainTypeChangeFunc(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)last == 3 && (int)now != 3)
		{
			InputSettingsManager.Instance.FlushPendingBindingType();
		}
		EventSystem.Instance.Emit<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, last, now);
	}

	private void OnNotifyCppInputControllerChange()
	{
		NotifyCppInputControllerChange();
	}

	private void NotifyAudioStateChange()
	{
		if (Info.Instance.IsInGamepad())
		{
			AudioSystem.Instance.SetState("input_controller_type", "gamepad", true);
		}
		else if (Info.Instance.IsInKeyBoard())
		{
			AudioSystem.Instance.SetState("input_controller_type", "Keyboard", true);
		}
		else
		{
			AudioSystem.Instance.SetState("input_controller_type", "touch", true);
		}
	}

	private void NotifyCppInputControllerChange()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		EInputKeyType currentInputKeyType = (EInputKeyType)0;
		if (Info.Instance.IsInKeyBoard())
		{
			currentInputKeyType = (EInputKeyType)1;
		}
		else if (Info.Instance.IsInGamepad())
		{
			currentInputKeyType = (EInputKeyType)2;
		}
		else if (Info.Instance.IsInTouch())
		{
			currentInputKeyType = (EInputKeyType)3;
		}
		TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
		if (lguiEventSystemActor != null && ((UnrealObject)lguiEventSystemActor).IsValid())
		{
			lguiEventSystemActor.SetCurrentInputKeyType(currentInputKeyType);
		}
		ABasePlayerController.SetUseSonyGamepadState(Info.Instance.IsPsGamepad());
		ABasePlayerController.SetUseGamepadState(Info.Instance.IsInGamepad());
	}

	private EInputControllerType GetCurrentPcDeviceInputController()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		TArray<FRegisteredDeviceInfo> registeredDevices = URawInputFunctionLibrary.GetRegisteredDevices();
		if (registeredDevices == null || registeredDevices.Num() == 0)
		{
			Log.Instance.Info((ELogModule)142, (ELogAuthor)82, "RegisteredDevices为空", default(ReadOnlySpan<(string, object)>));
			return (EInputControllerType)0;
		}
		FRegisteredDeviceInfo val = registeredDevices.Get(0);
		string key = $"{val.VendorID}_{val.ProductID}";
		if (!PlatformDefine.DeviceIdMap.TryGetValue(key, out var value))
		{
			return (EInputControllerType)2;
		}
		return value;
	}

	public bool HasPsGamepadConnected()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		TArray<FRegisteredDeviceInfo> registeredDevices = URawInputFunctionLibrary.GetRegisteredDevices();
		if (registeredDevices == null)
		{
			return false;
		}
		for (int i = 0; i < registeredDevices.Num(); i++)
		{
			FRegisteredDeviceInfo val = registeredDevices.Get(i);
			string key = $"{val.VendorID}_{val.ProductID}";
			if (PlatformDefine.DeviceIdMap.TryGetValue(key, out var value) && Info.Instance.CheckIsPsGamepad(value))
			{
				return true;
			}
		}
		return false;
	}

	private void OnControllerConnectChange(bool bIsConnected, int platformUserId, int controllerId)
	{
		RefreshLightBarByConnection();
	}

	private void OnWorldDoneRefreshLightBar()
	{
		RefreshLightBarByConnection();
	}

	private void RefreshLightBarByConnection()
	{
		if (!HasPsGamepadConnected())
		{
			if (lightBarResidentOn || padColorApplied)
			{
				lightBarResidentOn = false;
				padColorApplied = false;
				GamepadController.Instance.ClearLightBar();
				UTriggerEffectBPLibrary.ResetPadColor((APlayerController)(object)Global.CharacterController);
			}
		}
		else
		{
			ApplyLightBarOn();
		}
	}

	private void ApplyLightBarOn()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (!padColorApplied && Global.CharacterController != null)
		{
			UTriggerEffectBPLibrary.SetPadColor((APlayerController)(object)Global.CharacterController, FColor.FromHex("#0000FF"));
			padColorApplied = true;
		}
		if (!lightBarResidentOn)
		{
			lightBarResidentOn = GamepadController.Instance.SetLightBar("Normal");
		}
	}

	private EInputControllerType GetCurrentMacDeviceInputController()
	{
		string currentActiveGamepadName = UKismetSystemLibrary.GetCurrentActiveGamepadName();
		if (!currentActiveGamepadName.Contains("xbox"))
		{
			if (!currentActiveGamepadName.Contains("ps4"))
			{
				if (!currentActiveGamepadName.Contains("ps5"))
				{
					if (!currentActiveGamepadName.Contains("nspro"))
					{
						return (EInputControllerType)2;
					}
					return (EInputControllerType)7;
				}
				return (EInputControllerType)4;
			}
			return (EInputControllerType)3;
		}
		return (EInputControllerType)2;
	}

	private EInputControllerType GetCurrentCloudGamePadInputType()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ICloudGamePadInfo cloudGamePadInfo = CloudGameManager.Instance.CloudGamePadInfo;
		if (cloudGamePadInfo == null)
		{
			return (EInputControllerType)0;
		}
		int vendorId = cloudGamePadInfo.VendorId;
		int productId = cloudGamePadInfo.ProductId;
		string key = $"{vendorId}_{productId}";
		if (PlatformDefine.DeviceIdMap.TryGetValue(key, out var value))
		{
			return value;
		}
		return (EInputControllerType)2;
	}

	private void HandlePressAnyKeyInMobile(FKey key)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (IsKeyFromGamepadKey(((object)key.KeyName/*cast due to constrained. prefix*/).ToString()))
		{
			EInputControllerType currentDeviceInputController = GetCurrentDeviceInputController();
			if ((int)currentDeviceInputController != 0)
			{
				MobileSwitchInputController.Instance.SwitchToGamepad(currentDeviceInputController, "PressAnyKey");
			}
			else
			{
				Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "有手柄按钮输入但是识别不到对应的手柄设备", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void HandlePressAnyKeyInNotMobile(FKey key)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (UKismetInputLibrary.Key_IsGamepadKey(ref key))
		{
			if (!RefreshPlatformByDevice("PressAnyKey"))
			{
				Info.Instance.SwitchInputControllerType((EInputControllerType)2, "PressAnyKey");
			}
		}
		else if (UKismetInputLibrary.Key_IsKeyboardKey(ref key) || UKismetInputLibrary.Key_IsMouseButton(ref key))
		{
			Info.Instance.SwitchInputControllerType((EInputControllerType)1, "PressAnyKey");
		}
		else
		{
			Log instance = Log.Instance;
			(string, object) reference = ("key", ((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
			instance.Info((ELogModule)142, (ELogAuthor)88, "HandlePressAnyKeyInNotMobile:Touch", new ReadOnlySpan<(string, object)>(in reference));
			Info.Instance.SwitchInputControllerType((EInputControllerType)5, "PressAnyKey");
		}
	}

	public void OnPressAnyKey(FKey key)
	{
		if (Info.Instance.IsMobileInputModel())
		{
			HandlePressAnyKeyInMobile(key);
		}
		else
		{
			HandlePressAnyKeyInNotMobile(key);
		}
	}

	public bool RefreshPlatformByDevice(string reason)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsPs5Platform())
		{
			Info.Instance.SwitchInputControllerType((EInputControllerType)4, reason);
			return true;
		}
		if (CloudGameManager.Instance.IsCloudGame)
		{
			EInputControllerType currentCloudGamePadInputType = GetCurrentCloudGamePadInputType();
			if ((int)currentCloudGamePadInputType != 0)
			{
				Info.Instance.SwitchInputControllerType(currentCloudGamePadInputType, reason);
				return true;
			}
			return false;
		}
		if (Info.Instance.IsWindowsPlatform())
		{
			EInputControllerType currentPcDeviceInputController = GetCurrentPcDeviceInputController();
			if ((int)currentPcDeviceInputController != 0)
			{
				Info.Instance.SwitchInputControllerType(currentPcDeviceInputController, reason);
				return true;
			}
		}
		if (Info.Instance.IsMacPlatform())
		{
			EInputControllerType currentMacDeviceInputController = GetCurrentMacDeviceInputController();
			if ((int)currentMacDeviceInputController != 0)
			{
				Info.Instance.SwitchInputControllerType(currentMacDeviceInputController, reason);
				return true;
			}
		}
		return false;
	}

	public NetStatusType GetNetStatus()
	{
		if (Info.Instance.IsMobilePlatform())
		{
			if (!UMobilePatchingLibrary.HasActiveWiFiConnection())
			{
				if (UKuroLauncherLibrary.GetNetworkConnectionType() != 3)
				{
					return (NetStatusType)3;
				}
				return (NetStatusType)1;
			}
			return (NetStatusType)0;
		}
		if (!Info.Instance.IsPcOrGamepadPlatform())
		{
			return (NetStatusType)3;
		}
		return (NetStatusType)2;
	}

	public bool IsKeyFromGamepadKey(string keyName)
	{
		if (keyName.Contains("Android") || keyName.Contains("OpenHarmony"))
		{
			return false;
		}
		return InputSettings.Instance.IsGamepadKey(keyName);
	}

	public EInputControllerType GetCurrentDeviceInputController()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		if (Platform.Instance.IsPcPlatform())
		{
			if (CloudGameManager.Instance.IsCloudGame)
			{
				return GetCloudGameInputController();
			}
			return GetCurrentPcDeviceInputController();
		}
		string currentActiveGamepadName = UKismetSystemLibrary.GetCurrentActiveGamepadName();
		Log.Instance.Info((ELogModule)251, (ELogAuthor)10, "当前激活的手柄", new ReadOnlySpan<(string, object)>(("设备名", (object)currentActiveGamepadName)));
		if (Platform.Instance.IsAndroidPlatform())
		{
			if (currentActiveGamepadName == "None")
			{
				return (EInputControllerType)0;
			}
			if (PlatformDefine.DeviceIdMap.TryGetValue(currentActiveGamepadName, out var value))
			{
				return value;
			}
			foreach (KeyValuePair<string, EInputControllerType> item in PlatformDefine.DeviceIdMap)
			{
				int num = item.Key.IndexOfAny(new char[2] { '*', '_' });
				if (num > 0)
				{
					string value2 = item.Key.Substring(0, num);
					if (currentActiveGamepadName.StartsWith(value2))
					{
						return item.Value;
					}
				}
			}
			return (EInputControllerType)2;
		}
		if (Platform.Instance.IsIOSPlatform())
		{
			if (!(currentActiveGamepadName == "None"))
			{
				if (!currentActiveGamepadName.Contains("Xbox"))
				{
					if (!currentActiveGamepadName.Contains("DualShock"))
					{
						if (!currentActiveGamepadName.Contains("BackBoneOne"))
						{
							if (!currentActiveGamepadName.Contains("nspro"))
							{
								return (EInputControllerType)2;
							}
							return (EInputControllerType)7;
						}
						return (EInputControllerType)6;
					}
					return (EInputControllerType)4;
				}
				return (EInputControllerType)2;
			}
			return (EInputControllerType)0;
		}
		if (Platform.Instance.IsOpenHarmonyPlatform())
		{
			return GetOpenHarmonyDeviceInputController(currentActiveGamepadName);
		}
		return (EInputControllerType)0;
	}

	private EInputControllerType GetOpenHarmonyDeviceInputController(string deviceName)
	{
		if (!(deviceName == "None") && !(deviceName == ""))
		{
			if (!deviceName.Contains("Pro Controller"))
			{
				if (!deviceName.Contains("Backbone"))
				{
					if (!deviceName.Contains("PS5") && !deviceName.Contains("DualSense"))
					{
						if (!deviceName.Contains("PS4"))
						{
							return (EInputControllerType)2;
						}
						return (EInputControllerType)3;
					}
					return (EInputControllerType)4;
				}
				return (EInputControllerType)6;
			}
			return (EInputControllerType)7;
		}
		return (EInputControllerType)0;
	}

	public bool IsGamepadAttached()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (Platform.Instance.IsPcPlatform())
		{
			if (!string.IsNullOrEmpty(Platform.Instance.CloudGamePlatform))
			{
				return (int)GetCurrentCloudGamePadInputType() > 0;
			}
			return (int)GetCurrentPcDeviceInputController() > 0;
		}
		return UKismetSystemLibrary.IsGamepadAttached();
	}

	public EInputControllerType GetCloudGameInputController()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		EInputControllerType currentCloudGamePadInputType = GetCurrentCloudGamePadInputType();
		if ((int)currentCloudGamePadInputType != 0)
		{
			return currentCloudGamePadInputType;
		}
		if (!(Platform.Instance.CloudGamePlatform == ECloudGamePlatformExtensions.ToEnumString((ECloudGamePlatform)2)) && !(Platform.Instance.CloudGamePlatform == ECloudGamePlatformExtensions.ToEnumString((ECloudGamePlatform)3)))
		{
			return (EInputControllerType)5;
		}
		return (EInputControllerType)1;
	}

	public static PlatformModel GetOrCreateInstance()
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
		_Instance = new PlatformModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlatformModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
