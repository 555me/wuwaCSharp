using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

namespace CSharpScript.Launcher.InputDevice;

public class InputDevice : Singleton
{
	public const string DualSenseWirelessController = "1356_3302";

	public const string DualSenseEdgeWirelessController = "1356_3570";

	public const string DualShock4_Cuhzct1x = "1356_1476";

	public const string DualShock4_Cuhzct2x = "1356_2508";

	public const string XboxController = "1118_2834";

	public const string XboxEliteSeries2Controller = "1118_2816";

	public const string XboxOneController2015 = "1118_733";

	public const string XboxOneWirelessController = "1118_736";

	public const string XboxOneEliteController = "1118_739";

	public const string XboxOneController = "1118_746";

	public const string XboxOneSController = "1118_765";

	public const string XboxWirelessAdapterForWindows = "1118_766";

	public const string BackboneOne = "13706_770";

	public const string NsPro = "1406_8201";

	public const string RazerDefault = "5426_*";

	public const string RazerWolverineV2Pro = "5426_4112";

	public const string RazerRaijuTournament = "5426_4103";

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, EInputControllerType> deviceIdMap;

	private EInputControllerType TypeInternal;

	private readonly HashSet<Action<EInputControllerType, EInputControllerType>> InputChangeDelegateSet = new HashSet<Action<EInputControllerType, EInputControllerType>>();

	private static InputDevice? _instance;

	public static InputDevice Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InputDevice();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		switch (CSharpScript.Launcher.Platform.Platform.Instance.Type)
		{
		case EPlatformType.Android:
		case EPlatformType.IOS:
		case EPlatformType.OpenHarmony:
			TypeInternal = EInputControllerType.Touch;
			break;
		case EPlatformType.Linux:
		case EPlatformType.Mac:
		case EPlatformType.Windows:
			TypeInternal = EInputControllerType.Keyboard;
			break;
		case EPlatformType.XboxOne:
			TypeInternal = EInputControllerType.XboxOne;
			break;
		case EPlatformType.PS4:
			TypeInternal = EInputControllerType.PS4;
			break;
		case EPlatformType.PS5:
			TypeInternal = EInputControllerType.PS5;
			break;
		default:
			TypeInternal = EInputControllerType.Keyboard;
			break;
		}
		LauncherLog.Instance.Info("[PlatformSdkNew]初始化输入类型", ("PlatformType", (object)TypeInternal));
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsPcPlatform())
		{
			RefreshPlatformByDevice();
		}
	}

	private void SetInputControllerType(EInputControllerType inputControllerType)
	{
		if (TypeInternal == inputControllerType)
		{
			return;
		}
		EInputControllerType typeInternal = TypeInternal;
		TypeInternal = inputControllerType;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("lastInputController", typeInternal);
		buffer[1] = ("InputController", TypeInternal);
		instance.Info("[PlatformSdkNew]设置输入方式", buffer);
		foreach (Action<EInputControllerType, EInputControllerType> item in InputChangeDelegateSet)
		{
			item(typeInternal, inputControllerType);
		}
	}

	private EInputControllerType? GetCurrentDeviceInputController()
	{
		TArray<FRegisteredDeviceInfo> registeredDevices = URawInputFunctionLibrary.GetRegisteredDevices();
		if (registeredDevices == null || registeredDevices.Num() == 0)
		{
			return null;
		}
		for (int i = 0; i < registeredDevices.Num(); i++)
		{
			FRegisteredDeviceInfo val = registeredDevices.Get(i);
			int vendorID = val.VendorID;
			int productID = val.ProductID;
			string text = $"{vendorID}_{productID}";
			if (deviceIdMap.TryGetValue(text, out var value))
			{
				return value;
			}
			foreach (KeyValuePair<string, EInputControllerType> item in deviceIdMap)
			{
				int num = item.Key.IndexOf("_*", StringComparison.Ordinal);
				if (num > 0 && num == item.Key.Length - 2)
				{
					string value2 = item.Key.Substring(0, num);
					if (text.StartsWith(value2))
					{
						return item.Value;
					}
				}
			}
		}
		return EInputControllerType.XboxOne;
	}

	private bool RefreshPlatformByDevice()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
		{
			SwitchInputControllerType(EInputControllerType.PS5);
			return true;
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsPcPlatform())
		{
			EInputControllerType? currentDeviceInputController = GetCurrentDeviceInputController();
			if (currentDeviceInputController.HasValue)
			{
				SwitchInputControllerType(currentDeviceInputController.Value);
				return true;
			}
		}
		string currentActiveGamepadName = UKismetSystemLibrary.GetCurrentActiveGamepadName();
		LauncherLog.Instance.Info("[PlatformSdkNew]当前激活的手柄", ("设备名", (object)currentActiveGamepadName));
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform())
		{
			if (currentActiveGamepadName == "None")
			{
				return false;
			}
			if (deviceIdMap.TryGetValue(currentActiveGamepadName, out var value))
			{
				SwitchInputControllerType(value);
				return true;
			}
			foreach (KeyValuePair<string, EInputControllerType> item in deviceIdMap)
			{
				int num = item.Key.IndexOf("_*", StringComparison.Ordinal);
				if (num > 0 && num == item.Key.Length - 2)
				{
					string value2 = item.Key.Substring(0, num);
					if (currentActiveGamepadName.StartsWith(value2))
					{
						SwitchInputControllerType(item.Value);
						return true;
					}
				}
			}
			return false;
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsIOSPlatform())
		{
			if (currentActiveGamepadName == "None")
			{
				return false;
			}
			if (currentActiveGamepadName.Contains("Xbox"))
			{
				SwitchInputControllerType(EInputControllerType.XboxOne);
				return true;
			}
			if (currentActiveGamepadName.Contains("DualShock"))
			{
				SwitchInputControllerType(EInputControllerType.PS5);
				return true;
			}
			if (currentActiveGamepadName.Contains("BackBoneOne"))
			{
				SwitchInputControllerType(EInputControllerType.BackBone);
				return true;
			}
			if (currentActiveGamepadName.Contains("nspro"))
			{
				SwitchInputControllerType(EInputControllerType.NsPro);
				return true;
			}
			return false;
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			if (currentActiveGamepadName == "None")
			{
				return false;
			}
			if (currentActiveGamepadName.Contains("Pro Controller"))
			{
				SwitchInputControllerType(EInputControllerType.NsPro);
				return true;
			}
			if (currentActiveGamepadName.Contains("Backbone"))
			{
				SwitchInputControllerType(EInputControllerType.BackBone);
				return true;
			}
			if (currentActiveGamepadName.Contains("PS5") || currentActiveGamepadName.Contains("DualSense"))
			{
				SwitchInputControllerType(EInputControllerType.PS5);
				return true;
			}
			if (currentActiveGamepadName.Contains("PS4"))
			{
				SwitchInputControllerType(EInputControllerType.PS4);
				return true;
			}
			SwitchInputControllerType(EInputControllerType.XboxOne);
			return true;
		}
		return false;
	}

	private void SwitchInputControllerType(EInputControllerType inputControllerType)
	{
		SetInputControllerType(inputControllerType);
	}

	public void SwitchInputControllerTypeByKey(FKey key)
	{
		if (UKismetInputLibrary.Key_IsGamepadKey(ref key))
		{
			if (!RefreshPlatformByDevice())
			{
				SwitchInputControllerType(EInputControllerType.XboxOne);
			}
		}
		else if (UKismetInputLibrary.Key_IsKeyboardKey(ref key) || UKismetInputLibrary.Key_IsMouseButton(ref key))
		{
			SwitchInputControllerType(EInputControllerType.Keyboard);
		}
		else
		{
			SwitchInputControllerType(EInputControllerType.Touch);
		}
	}

	public void SwitchInputControllerTypeByMouseMove()
	{
		SwitchInputControllerType(EInputControllerType.Keyboard);
	}

	public void RegisterInputChangeDelegate(Action<EInputControllerType, EInputControllerType> inputChangeDelegate)
	{
		InputChangeDelegateSet.Add(inputChangeDelegate);
	}

	public void UnRegisterInputChangeDelegate(Action<EInputControllerType, EInputControllerType> inputChangeDelegate)
	{
		InputChangeDelegateSet.Remove(inputChangeDelegate);
	}

	public bool IsInKeyBoard()
	{
		return TypeInternal == EInputControllerType.Keyboard;
	}

	public bool IsInTouch()
	{
		return TypeInternal == EInputControllerType.Touch;
	}

	public bool IsInGamepad()
	{
		if (!IsPsGamepad() && !IsXboxGamepad() && !IsBackBoneGamepad())
		{
			return IsNsProGamepad();
		}
		return true;
	}

	public bool IsPsGamepad()
	{
		if (TypeInternal != EInputControllerType.PS4)
		{
			return TypeInternal == EInputControllerType.PS5;
		}
		return true;
	}

	public bool IsXboxGamepad()
	{
		return TypeInternal == EInputControllerType.XboxOne;
	}

	public bool IsBackBoneGamepad()
	{
		return TypeInternal == EInputControllerType.BackBone;
	}

	public bool IsNsProGamepad()
	{
		return TypeInternal == EInputControllerType.NsPro;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		InputDevice? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static InputDevice()
	{
		deviceIdMap = new Dictionary<string, EInputControllerType>
		{
			["1356_3302"] = EInputControllerType.PS4,
			["1356_3570"] = EInputControllerType.PS4,
			["1356_1476"] = EInputControllerType.PS4,
			["1356_2508"] = EInputControllerType.PS4,
			["1118_2834"] = EInputControllerType.XboxOne,
			["1118_2816"] = EInputControllerType.XboxOne,
			["1118_733"] = EInputControllerType.XboxOne,
			["1118_736"] = EInputControllerType.XboxOne,
			["1118_739"] = EInputControllerType.XboxOne,
			["1118_746"] = EInputControllerType.XboxOne,
			["1118_765"] = EInputControllerType.XboxOne,
			["1118_766"] = EInputControllerType.XboxOne,
			["13706_770"] = EInputControllerType.BackBone,
			["1406_8201"] = EInputControllerType.NsPro,
			["5426_*"] = EInputControllerType.XboxOne,
			["5426_4112"] = EInputControllerType.PS5,
			["5426_4103"] = EInputControllerType.PS5
		};
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
