using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;
using UnrealEngine;

[Controller(0)]
public class GameSettingsController : ControllerBase
{
	private TimerHandle? TimerId;

	private UKuroRenderQualityVolumeManager? KuroRenderQualityVolumeManager;

	private LauncherSdkBase? FoldStateSdk;

	public int KuroRenderQualityLocalIndex = -1;

	private bool IsRLGHighVideoMemoryPoolSizeApplied;

	private int LowVideoMemoryRayTracingOriginalPoolSize = -1;

	private static GameSettingsController? _Instance;

	public static GameSettingsController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)24, (ELogAuthor)41, "GameSettingsController-OnInit", default(ReadOnlySpan<(string, object)>));
		KuroRenderQualityLocalIndex = -1;
		AddEvents();
		UEngineSubsystem engineSubsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetEngineSubsystem(TSubclassOf<UEngineSubsystem>.op_Implicit(UKuroRenderQualityVolumeManager.StaticClass()));
		KuroRenderQualityVolumeManager = (UKuroRenderQualityVolumeManager?)(object)((engineSubsystem is UKuroRenderQualityVolumeManager) ? engineSubsystem : null);
		AddKuroRenderQualityVolumeEvents();
		return true;
	}

	protected override bool OnClear()
	{
		GameSettingsUtils.RestoreDistanceQualityDefaults();
		KuroRenderQualityLocalIndex = -1;
		RemoveEvents();
		RemoveKuroRenderQualityVolumeEvents();
		return true;
	}

	private void KuroRenderQualityVolumeReApplyGameSettings()
	{
		GameSettingsManager.Instance.ReApply(EFunction.NPCDENSITY, EGameSettingsApplyReason.AnyTime, isLog: false);
		GameSettingsManager.Instance.ReApply(EFunction.NVIDIADLSSQUALITY, EGameSettingsApplyReason.AnyTime, isLog: false);
		if (KuroRenderQualityLocalIndex >= 100 && KuroRenderQualityLocalIndex < 110)
		{
			if (Info.Instance.IsWindowsPlatform() && GameSettingsDeviceRender.Instance.DeviceVideoGbRam >= 7 && UKismetSystemLibrary.GetConsoleVariableIntValue("sg.TextureQuality") == 3)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Streaming.PoolSize 1350", (APlayerController)null);
				IsRLGHighVideoMemoryPoolSizeApplied = true;
				Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "[局部性能盒子-CS] 高显存提升池子", new ReadOnlySpan<(string, object)>(("PoolSize:", (object)1350)));
			}
		}
		else if (IsRLGHighVideoMemoryPoolSizeApplied)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Streaming.PoolSize 1000", (APlayerController)null);
			IsRLGHighVideoMemoryPoolSizeApplied = false;
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "[局部性能盒子-CS] 高显存恢复池子", new ReadOnlySpan<(string, object)>(("PoolSize:", (object)1000)));
		}
		if (!Info.Instance.IsWindowsPlatform())
		{
			return;
		}
		if (KuroRenderQualityLocalIndex >= 130 && KuroRenderQualityLocalIndex < 140 && UKuroStaticLibrary.GetVideoMemoryGB() < 9 && UKismetSystemLibrary.GetConsoleVariableIntValue("r.RayTracing.Enable") != 0)
		{
			if (LowVideoMemoryRayTracingOriginalPoolSize < 0)
			{
				LowVideoMemoryRayTracingOriginalPoolSize = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Streaming.PoolSize");
			}
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("r.Streaming.PoolSize", 800);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PoolSize:", 800);
			buffer[1] = ("OriginalPoolSize:", LowVideoMemoryRayTracingOriginalPoolSize);
			instance.Info((ELogModule)24, (ELogAuthor)93, "[局部性能盒子-CS] 低显存光追降低池子", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (LowVideoMemoryRayTracingOriginalPoolSize >= 0)
		{
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("r.Streaming.PoolSize", LowVideoMemoryRayTracingOriginalPoolSize);
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "[局部性能盒子-CS] 低显存光追恢复池子", new ReadOnlySpan<(string, object)>(("PoolSize:", (object)LowVideoMemoryRayTracingOriginalPoolSize)));
			LowVideoMemoryRayTracingOriginalPoolSize = -1;
		}
	}

	private void AddKuroRenderQualityVolumeEvents()
	{
		Action action = () =>
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "[局部性能盒子-CS] 进入盒子", default(ReadOnlySpan<(string, object)>));
		};
		KuroRenderQualityVolumeManager.OnEnterVolumeBlueprintEvent.Add(action);
		Action<int> action2 = (int localIndex) =>
		{
			KuroRenderQualityLocalIndex = localIndex;
			KuroRenderQualityVolumeReApplyGameSettings();
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "[局部性能盒子-CS] 盒子应用索引", new ReadOnlySpan<(string, object)>(("LocalIndex:", (object)localIndex)));
		};
		KuroRenderQualityVolumeManager.OnApplyKuroRenderLocalSettingsBlueprintEvent.Add(action2);
		Action action3 = () =>
		{
			KuroRenderQualityLocalIndex = -1;
			KuroRenderQualityVolumeReApplyGameSettings();
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "[局部性能盒子-CS] 离开盒子", default(ReadOnlySpan<(string, object)>));
		};
		KuroRenderQualityVolumeManager.OnLeaveVolumeBlueprintEvent.Add(action3);
	}

	private void RemoveKuroRenderQualityVolumeEvents()
	{
		((FMulticastScriptDelegate)KuroRenderQualityVolumeManager.OnEnterVolumeBlueprintEvent).Clear();
		((FMulticastScriptDelegate)KuroRenderQualityVolumeManager.OnApplyKuroRenderLocalSettingsBlueprintEvent).Clear();
		((FMulticastScriptDelegate)KuroRenderQualityVolumeManager.OnLeaveVolumeBlueprintEvent).Clear();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnStartLoadingState, (Action)OnOpenLoading);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnOpenLevel);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add(EEventName.OnSubLevelAdded, (Action)OnSubLevelAdded);
		EventSystem.Instance.Add(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		EventSystem.Instance.Add(EEventName.OnBeforeOpenLoginView, (Action)OnBeforeOpenLoginView);
		EventSystem.Instance.Add<bool>(EEventName.MechaFlyControlModeChangedByShortcut, OnMechaFlyControlModeChangedByShortcut);
		Application.Instance.AddWindowActivationHandler((Action<bool>)OnWindowActive);
		AddFoldStateChangeEvent();
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnStartLoadingState, (Action)OnOpenLoading);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnOpenLevel);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.OnSubLevelAdded, (Action)OnSubLevelAdded);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.OnBeforeOpenLoginView, (Action)OnBeforeOpenLoginView);
		EventSystem.Instance.Remove<bool>(EEventName.MechaFlyControlModeChangedByShortcut, OnMechaFlyControlModeChangedByShortcut);
		Application.Instance.RemoveWindowActivationHandler((Action<bool>)OnWindowActive);
		RemoveFoldStateChangeEvent();
	}

	private void OnMechaFlyControlModeChangedByShortcut(bool isFocusMode)
	{
		EFunction id = EFunction.MechaFlyDefaultControlMode;
		int num = ((!isFocusMode) ? 1 : 0);
		GameSettingsManager instance = GameSettingsManager.Instance;
		if (instance.GetCurrentValue(id, isLog: false) != num)
		{
			instance.HandleValueChange(id, num, EGameSettingsApplyReason.AnyTime);
		}
	}

	private void AddFoldStateChangeEvent()
	{
		if (Platform.Instance.IsOpenHarmonyPlatform() && !Platform.Instance.IsRedMagicDevice())
		{
			LauncherSdkBase val = LauncherSdk.Get();
			if (val.IsFoldableScreen())
			{
				FoldStateSdk = val;
				val.BindFoldStateChangeCallback((Action<bool>)OnFoldStateChanged);
				OnFoldStateChanged(val.IsScreenFolded());
			}
		}
	}

	private void RemoveFoldStateChangeEvent()
	{
		LauncherSdkBase? foldStateSdk = FoldStateSdk;
		if (foldStateSdk != null)
		{
			foldStateSdk.UnbindFoldStateChangeCallback((Action<bool>)OnFoldStateChanged);
		}
		FoldStateSdk = null;
	}

	private void OnFoldStateChanged(bool isFolded)
	{
		UWorld world = GlobalData.World;
		if (FoldStateSdk != null && world != null)
		{
			LauncherGameSettingLib.Instance.ApplyFoldStateMobileContentScaleFactor(world, isFolded);
		}
	}

	private void OnOpenLoading()
	{
		if (GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)65, "游戏设置已经初始化应用过", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)24, (ELogAuthor)41, "初始化-应用设置参数1111", default(ReadOnlySpan<(string, object)>));
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Streaming.FullyLoadUsedTextures 0", (APlayerController)null);
		if (UKuroStaticLibrary.IsLowMemoryDevice())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Streaming.RenderAssetMinKuroBoostFactor 0.1", (APlayerController)null);
		}
		GameSettingsManager.Instance.HandleInitDataOnOpenLoading();
		EventSystem.Instance.Emit(EEventName.AfterGameSettingsAppliedOnOpenLoading);
		GameSettingsDeviceRender.Instance.CancelAllPerformanceLimit();
		GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading = true;
		if (Info.Instance.IsAndroidPlatform() || Info.Instance.IsIosPlatform())
		{
			int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.NIAGARAQUALITY);
			if (currentValue.HasValue)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"fx.Niagara.RecordPlayerQuality {((currentValue.Value > 0) ? 1 : 0)}", (APlayerController)null);
			}
		}
	}

	private void OnOpenLevel()
	{
		if (!GameModeModel.Instance.UseWorldPartition)
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)60, "进入副本-调整渲染参数", default(ReadOnlySpan<(string, object)>));
			if (!Info.Instance.IsPcOrGamepadPlatform())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.EnableKuroSpotlightsShadow 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FogVisibilityCulling.Enable 0", (APlayerController)null);
			}
			GameSettingsLevelRender.Instance.SetLevelRenderSettings();
			ALandscapeProxy.SetKuroLandscapeFOVFactor(0f);
			UStreamableRenderAsset.SetKuroStreamingLevelState(1);
			RemoveTimer();
			AddTimer();
		}
		else
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)60, "进入大世界-调整渲染参数", default(ReadOnlySpan<(string, object)>));
			if (!Info.Instance.IsPcOrGamepadPlatform())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.EnableKuroSpotlightsShadow 0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FogVisibilityCulling.Enable 1", (APlayerController)null);
			}
			ALandscapeProxy.SetKuroLandscapeFOVFactor(-1f);
			UStreamableRenderAsset.SetKuroStreamingLevelState(0);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CacheWholeSceneShadows 1", (APlayerController)null);
			RemoveTimer();
		}
		GameSettingsManager.Instance.ReApply(EFunction.SCENEAO, EGameSettingsApplyReason.WhenLoading);
		GameSettingsManager.Instance.ReApply(EFunction.VegetationDither, EGameSettingsApplyReason.WhenLoading);
		GameSettingsUtils.ReApplyMaterialQualityLevel();
		GameSettingsManager.Instance.ReApply(EFunction.GamepadLeftStickDeadZone, EGameSettingsApplyReason.WhenLoading, isLog: false);
		GameSettingsManager.Instance.ReApply(EFunction.GamepadRightStickDeadZone, EGameSettingsApplyReason.WhenLoading, isLog: false);
		GameSettingsManager.Instance.ReApply(EFunction.GamepadLeftTriggerDeadZone, EGameSettingsApplyReason.WhenLoading, isLog: false);
		GameSettingsManager.Instance.ReApply(EFunction.GamepadRightTriggerDeadZone, EGameSettingsApplyReason.WhenLoading, isLog: false);
	}

	private void OnClearWorld()
	{
		KuroRenderQualityLocalIndex = -1;
		if (!GameModeModel.Instance.UseWorldPartition)
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)60, "退出副本-调整渲染参数", default(ReadOnlySpan<(string, object)>));
			GameSettingsLevelRender.Instance.RevertLevelRenderSetting();
			ALandscapeProxy.SetKuroLandscapeFOVFactor(-1f);
			UStreamableRenderAsset.SetKuroStreamingLevelState(0);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CacheWholeSceneShadows 1", (APlayerController)null);
			RemoveTimer();
		}
	}

	private void OnSubLevelAdded()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CacheWholeSceneShadows 0", (APlayerController)null);
		RemoveTimer();
		AddTimer();
	}

	private void OnTimer(float _)
	{
		TimerId = null;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CacheWholeSceneShadows 1", (APlayerController)null);
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)last == 2 || (int)now == 2)
		{
			GameSettingsUtils.RefreshViewRevertState(now);
		}
	}

	private void OnWindowActive(bool bIsActive)
	{
		if (GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.BackendVolume) == 1)
		{
			if (bIsActive)
			{
				AudioSystem.Instance.SetState("master_bus_by_focus_state", "none", true);
			}
			else
			{
				AudioSystem.Instance.SetState("master_bus_by_focus_state", "mute_all_sound", true);
			}
		}
	}

	public void OnGameUserSettingsUINeedsUpdate()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			OnUEGameUserSettingsUpdate();
		}), (Stat)null, (string)null);
	}

	public void OnUEGameUserSettingsUpdate()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		if (gameUserSettings != null)
		{
			int num = ((gameUserSettings.GetFullscreenMode() == TEnumAsByte<EWindowMode>.op_Implicit((EWindowMode)2)) ? 1 : 0);
			if (new int?(GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.DISPLAYMODE)) != num)
			{
				GameSettingsManager.Instance.HandleValueChange(EFunction.DISPLAYMODE, num, EGameSettingsApplyReason.AnyTime);
			}
			int? num2 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.RESOLUTION);
			int resolutionIndexByList = GameSettingsDeviceRender.Instance.GetResolutionIndexByList(gameUserSettings.GetScreenResolution());
			if (num2 != resolutionIndexByList)
			{
				GameSettingsManager.Instance.HandleValueChange(EFunction.RESOLUTION, resolutionIndexByList, EGameSettingsApplyReason.AnyTime);
			}
		}
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)OnTimer, 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveTimer()
	{
		if (TimerId != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(TimerId))
			{
				TimerSystem.GameplayTimeInstance.Remove(TimerId);
			}
			TimerId = null;
		}
	}

	private static void OnBeforeOpenLoginView()
	{
		Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "在打开登录界面之前-执行预设置逻辑", default(ReadOnlySpan<(string, object)>));
		if (Platform.Instance.IsCloudGame())
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "在云游戏平台下，执行预设置60FPS", default(ReadOnlySpan<(string, object)>));
			GameSettingsDeviceRender.Instance.ApplyFrameRate(60);
		}
		else
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "在非云游戏平台下，执行预设置FPS", default(ReadOnlySpan<(string, object)>));
			GameSettingsUtils.ApplyHighestFps(GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.HIGHESTFPS));
		}
	}

	public static GameSettingsController GetOrCreateInstance()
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
		_Instance = new GameSettingsController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GameSettingsController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
