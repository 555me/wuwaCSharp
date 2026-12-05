using System;
using System.Diagnostics;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Core.Common;

public class Info : Singleton
{
	public static Func<bool> IsCloudGameHook;

	public static Func<string> CloudGamePlatformHook;

	private UGameInstance GameInstanceInternal;

	public readonly string Version = "1.0.0";

	public EEnvironment Environment;

	public readonly bool EnableForceTick;

	private bool IsInCgInternal;

	public bool UseFastInputCallback = true;

	public bool AxisInputOptimize = true;

	private bool IsInSimulateInEditorInternal;

	private bool IsLowMemoryDeviceInternal;

	public const bool IsPlayInEditor = false;

	public const bool IsBuildShipping = true;

	public const bool IsBuildTest = false;

	public const bool IsBuildDevelopmentOrDebug = false;

	private ESourcePlatformType PlatformTypeInternal;

	private EInputControllerType InputControllerTypeInternal;

	private EInputControllerMainType InputControllerMainTypeInternal;

	private EOperationType OperationTypeInternal;

	public bool IsGmLockGamepad;

	private TInputTypeChange? InputTypeChangeFunc;

	private TShowTypeChange? ShowTypeChangeFunc;

	private TInputMainTypeChange? InputMainTypeChangeFunc;

	private static Info? _instance;

	public UGameInstance GameInstance => GameInstanceInternal;

	public UWorld? World
	{
		get
		{
			UGameInstance gameInstanceInternal = GameInstanceInternal;
			return ((gameInstanceInternal != null) ? UObjectExtensions.GetWorld((UObject)(object)gameInstanceInternal) : null) ?? null;
		}
	}

	public bool IsLowMemoryDevice => IsLowMemoryDeviceInternal;

	public bool IsApplicationLowMemoryDevice
	{
		get
		{
			if (!IsLowMemoryDeviceInternal)
			{
				return PlatformTypeInternal == ESourcePlatformType.XboxOne;
			}
			return true;
		}
	}

	public ESourcePlatformType PlatformType => PlatformTypeInternal;

	public EInputControllerType InputControllerType => InputControllerTypeInternal;

	public EInputControllerMainType InputControllerMainType
	{
		get
		{
			return InputControllerMainTypeInternal;
		}
		set
		{
			if (UKuroVariableFunctionLibrary.HasIntValue("InputControllerMainType"))
			{
				UKuroVariableFunctionLibrary.RemoveIntValue("InputControllerMainType");
			}
			UKuroVariableFunctionLibrary.SetIntValue("InputControllerMainType", (int)value);
			InputControllerMainTypeInternal = value;
		}
	}

	public EOperationType OperationType => OperationTypeInternal;

	public static Info Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Info();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize(UGameInstance gameInstance)
	{
		GameInstanceInternal = gameInstance;
		Environment = EEnvironment.UE4;
		IsLowMemoryDeviceInternal = UKuroStaticLibrary.IsLowMemoryDevice();
		IsInCgInternal = false;
		IsInSimulateInEditorInternal = false;
		InitializePlatformType();
		InitCloudGame(CloudGamePlatformHook?.Invoke() ?? string.Empty);
	}

	public bool IsGameRunning()
	{
		return Environment == EEnvironment.UE4;
	}

	public bool IsInCg()
	{
		return IsInCgInternal;
	}

	public void SetInCg(bool value)
	{
		if (IsInCgInternal != value)
		{
			IsInCgInternal = value;
			UKuroEffectSystemFunctionLibrary.OnIsInEditorTickChange(IsInEditorTick());
		}
	}

	public bool IsInEditorTick()
	{
		if (!IsInSimulateInEditorInternal)
		{
			return IsInCgInternal;
		}
		return true;
	}

	private void InitializePlatformType()
	{
		switch (KuroApplication.IniPlatformName())
		{
		case "IOS":
			PlatformTypeInternal = ESourcePlatformType.IOS;
			break;
		case "Android":
			PlatformTypeInternal = ESourcePlatformType.Android;
			break;
		case "Windows":
			PlatformTypeInternal = ESourcePlatformType.Windows;
			break;
		case "Mac":
			PlatformTypeInternal = ESourcePlatformType.Mac;
			break;
		case "Linux":
			PlatformTypeInternal = ESourcePlatformType.Linux;
			break;
		case "XboxOne":
			PlatformTypeInternal = ESourcePlatformType.XboxOne;
			break;
		case "PS4":
			PlatformTypeInternal = ESourcePlatformType.PS4;
			break;
		case "PS5":
			PlatformTypeInternal = ESourcePlatformType.PS5;
			break;
		case "XSX":
			PlatformTypeInternal = ESourcePlatformType.XSX;
			break;
		case "WinGDK":
			PlatformTypeInternal = ESourcePlatformType.WinGDK;
			break;
		case "OpenHarmony":
			PlatformTypeInternal = ESourcePlatformType.OpenHarmony;
			break;
		default:
			PlatformTypeInternal = ESourcePlatformType.None;
			break;
		}
		Log.Instance.Info((ELogModule)139, (ELogAuthor)25, "初始化平台类型", ("PlatformType", (object)PlatformTypeInternal));
		if (InfoDefine.DefaultPlatformAndInputControllerMap.TryGetValue(PlatformTypeInternal, out var value))
		{
			SwitchInputControllerType(value, "InitializePlatformType");
		}
		else
		{
			Log.Instance.Error((ELogModule)139, (ELogAuthor)10, "找不到平台默认对应的输入类型", ("PlatformType", (object)PlatformTypeInternal));
		}
	}

	private void InitCloudGame(string platform)
	{
		Func<bool> isCloudGameHook = IsCloudGameHook;
		if (isCloudGameHook != null && isCloudGameHook())
		{
			switch (platform)
			{
			case "Android":
			case "IOS":
				SwitchInputControllerType(EInputControllerType.Touch, "InitCloudGame Mobile");
				break;
			case "Mac":
			case "Windows":
				SwitchInputControllerType(EInputControllerType.Keyboard, "InitCloudGame Desktop");
				break;
			}
		}
	}

	public void SetInputControllerType(EInputControllerType inputController, string reason)
	{
		if (InputControllerTypeInternal != inputController)
		{
			if (inputController == EInputControllerType.Keyboard && InputControllerTypeInternal == EInputControllerType.Touch)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("lastInputController", InputControllerTypeInternal);
				buffer[1] = ("inputController", inputController);
				instance.Error((ELogModule)139, (ELogAuthor)10, "[PlatformDebug]从Touch输入方式切换成了键鼠的输入方式", buffer);
			}
			EInputControllerType inputControllerTypeInternal = InputControllerTypeInternal;
			InputControllerTypeInternal = inputController;
			SetInputControllerMainType();
			InputTypeChangeFunc?.Invoke(inputControllerTypeInternal, InputControllerTypeInternal);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("lastInputController", inputControllerTypeInternal);
			buffer2[1] = ("InputController", InputControllerTypeInternal);
			buffer2[2] = ("Reason", reason);
			instance2.Info((ELogModule)139, (ELogAuthor)16, "设置输入方式", buffer2);
		}
	}

	private void SetShowType(EInputControllerType inputController)
	{
		EOperationType eOperationType = InfoDefine.ShowTypeAndInputControllerMap[inputController];
		if (eOperationType != OperationTypeInternal)
		{
			EOperationType operationTypeInternal = OperationTypeInternal;
			OperationTypeInternal = eOperationType;
			ShowTypeChangeFunc?.Invoke(operationTypeInternal, eOperationType);
		}
	}

	private void SetInputControllerMainType()
	{
		EInputControllerMainType eInputControllerMainType = InfoDefine.InputControllerMainTypeMap[InputControllerTypeInternal];
		if (eInputControllerMainType != InputControllerMainTypeInternal)
		{
			EInputControllerMainType inputControllerMainTypeInternal = InputControllerMainTypeInternal;
			InputControllerMainType = eInputControllerMainType;
			InputMainTypeChangeFunc?.Invoke(inputControllerMainTypeInternal, eInputControllerMainType);
		}
	}

	public bool IsPcOrGamepadPlatform()
	{
		if (!IsPcPlatform())
		{
			return IsGamepadPlatform();
		}
		return true;
	}

	public bool IsPcPlatform()
	{
		if (PlatformTypeInternal != ESourcePlatformType.Windows && PlatformTypeInternal != ESourcePlatformType.Mac && PlatformTypeInternal != ESourcePlatformType.Linux)
		{
			return PlatformTypeInternal == ESourcePlatformType.WinGDK;
		}
		return true;
	}

	public bool IsXboxPlatform()
	{
		if (PlatformTypeInternal != ESourcePlatformType.XboxOne && PlatformTypeInternal != ESourcePlatformType.XSX)
		{
			return PlatformTypeInternal == ESourcePlatformType.WinGDK;
		}
		return true;
	}

	public bool IsXSXPlatform()
	{
		return PlatformTypeInternal == ESourcePlatformType.XSX;
	}

	public bool IsWinGDKPlatform()
	{
		return PlatformTypeInternal == ESourcePlatformType.WinGDK;
	}

	public bool IsHomeConsolePlatform()
	{
		if (!IsPs5Platform())
		{
			return IsXboxPlatform();
		}
		return true;
	}

	public bool IsMobilePlatform()
	{
		if (PlatformTypeInternal != ESourcePlatformType.IOS && PlatformTypeInternal != ESourcePlatformType.Android)
		{
			return PlatformTypeInternal == ESourcePlatformType.OpenHarmony;
		}
		return true;
	}

	public bool IsIosPlatform()
	{
		return PlatformTypeInternal == ESourcePlatformType.IOS;
	}

	public bool IsGamepadPlatform()
	{
		if (PlatformTypeInternal != ESourcePlatformType.XboxOne && PlatformTypeInternal != ESourcePlatformType.XSX && PlatformTypeInternal != ESourcePlatformType.PS4)
		{
			return PlatformTypeInternal == ESourcePlatformType.PS5;
		}
		return true;
	}

	public bool IsPs5Platform()
	{
		return PlatformTypeInternal == ESourcePlatformType.PS5;
	}

	public bool IsMacPlatform()
	{
		return PlatformTypeInternal == ESourcePlatformType.Mac;
	}

	public bool IsWindowsPlatform()
	{
		if (PlatformTypeInternal != ESourcePlatformType.Windows)
		{
			return IsWinGDKPlatform();
		}
		return true;
	}

	public bool IsWindowsOnlyPlatform()
	{
		return PlatformTypeInternal == ESourcePlatformType.Windows;
	}

	public bool IsAndroidPlatform()
	{
		return PlatformTypeInternal == ESourcePlatformType.Android;
	}

	public bool IsOpenHarmonyPlatform()
	{
		return PlatformTypeInternal == ESourcePlatformType.OpenHarmony;
	}

	public bool IsInKeyBoard()
	{
		return InputControllerMainType == EInputControllerMainType.Keyboard;
	}

	public bool IsInTouch()
	{
		return InputControllerMainType == EInputControllerMainType.Touch;
	}

	public bool IsInGamepad()
	{
		return InputControllerMainType == EInputControllerMainType.Gamepad;
	}

	public bool IsXboxGamepad()
	{
		if (IsInGamepad())
		{
			return InputControllerType == EInputControllerType.XboxOne;
		}
		return false;
	}

	public bool IsPsGamepad()
	{
		if (IsInGamepad())
		{
			if (InputControllerType != EInputControllerType.PS4)
			{
				return InputControllerType == EInputControllerType.PS5;
			}
			return true;
		}
		return false;
	}

	public bool IsBackBoneGamepad()
	{
		if (IsInGamepad())
		{
			return InputControllerType == EInputControllerType.BackBone;
		}
		return false;
	}

	public bool IsNsProGamepad()
	{
		if (IsInGamepad())
		{
			return InputControllerType == EInputControllerType.NsPro;
		}
		return false;
	}

	public bool CheckIsBackBoneGamepad(EInputControllerType type)
	{
		return type == EInputControllerType.BackBone;
	}

	public bool CheckIsNsProGamepad(EInputControllerType type)
	{
		return type == EInputControllerType.NsPro;
	}

	public bool CheckIsPsGamepad(EInputControllerType type)
	{
		if (type != EInputControllerType.PS4)
		{
			return type == EInputControllerType.PS5;
		}
		return true;
	}

	public bool IsMobileInputModel()
	{
		if (IsMobilePlatform())
		{
			return true;
		}
		if (PlatformTypeInternal == ESourcePlatformType.Windows)
		{
			Func<bool> isCloudGameHook = IsCloudGameHook;
			if (isCloudGameHook != null && isCloudGameHook() && (CloudGamePlatformHook?.Invoke() == "Android" || CloudGamePlatformHook?.Invoke() == "IOS"))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPcInputModel()
	{
		if (PlatformTypeInternal == ESourcePlatformType.Mac || PlatformTypeInternal == ESourcePlatformType.Linux || PlatformTypeInternal == ESourcePlatformType.WinGDK)
		{
			return true;
		}
		if (PlatformTypeInternal == ESourcePlatformType.Windows)
		{
			Func<bool> isCloudGameHook = IsCloudGameHook;
			if (isCloudGameHook != null && isCloudGameHook() && CloudGamePlatformHook?.Invoke() != "Mac" && CloudGamePlatformHook?.Invoke() != "Windows")
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void SwitchInputControllerType(EInputControllerType inputControllerType, string reason)
	{
		if (inputControllerType == EInputControllerType.None)
		{
			Log.Instance.Info((ELogModule)139, (ELogAuthor)10, "传入了EInputControllerType.None类型", ("Reason", (object)reason));
		}
		else if (!IsGmLockGamepad && (!IsMobileInputModel() || inputControllerType != EInputControllerType.Keyboard) && (!IsPcInputModel() || inputControllerType != EInputControllerType.Touch))
		{
			SetInputControllerType(inputControllerType, reason);
			SetShowType(inputControllerType);
		}
	}

	[Conditional("DEBUG")]
	public void GmSwitchInputControllerType(EInputControllerType inputControllerType, string reason)
	{
	}

	public void SetInputTypeChangeFunc(TInputTypeChange func)
	{
		InputTypeChangeFunc = func;
	}

	public void ClearInputTypeChangeFunc()
	{
		InputTypeChangeFunc = null;
	}

	public void SetShowTypeChangeFunc(TShowTypeChange func)
	{
		ShowTypeChangeFunc = func;
	}

	public void ClearShowTypeChangeFunc()
	{
		ShowTypeChangeFunc = null;
	}

	public void SetInputMainTypeChangeFunc(TInputMainTypeChange func)
	{
		InputMainTypeChangeFunc = func;
	}

	public void ClearInputMainTypeChangeFunc()
	{
		InputMainTypeChangeFunc = null;
	}

	public static void CreateStaticDefaultValue()
	{
		OnCreateStaticDefaultValue();
	}

	public static void ResetStaticDefaultValue()
	{
		Info? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
		OnResetStaticDefaultValue();
	}

	private static void OnCreateStaticDefaultValue()
	{
	}

	private static void OnResetStaticDefaultValue()
	{
		IsCloudGameHook = null;
		CloudGamePlatformHook = null;
	}

	static Info()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
