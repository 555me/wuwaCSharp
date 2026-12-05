using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Menu.SubViews;
using CSharpScript.Game.Module.Menu.SubViews.EyeProtect;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.PackageUpdate;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu;

[Controller(0)]
public class MenuController : UiControllerBase
{
	private const int SettingLogDefaultValue = 99999;

	private const int REPORT_IMAGE_QUALITY_VALUE_FOR_CUSTOM = 99;

	public readonly Dictionary<EUiViewName, Action> OpenViewFuncMap = new Dictionary<EUiViewName, Action>();

	private static MenuController? _Instance;

	private HashSet<EFunction> MakeImageQualityCustomSet => MenuDefine.makeImageQualityCustomSet;

	public static MenuController Instance => _Instance;

	protected override bool OnInit()
	{
		RegisterOpenViewFunc();
		InitGamepadConnect();
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool, int, int>(EEventName.ControllerConnectChange, ControllerConnectChange);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, HandleInputControllerChange);
		EventSystem.Instance.Add<bool>(EEventName.OnSdkFocusStateChange, TrySwitchTouchInputByDisconnectGamepad);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)HandleWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ControllerConnectChange, (Delegate)new Action<bool, int, int>(ControllerConnectChange));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(HandleInputControllerChange));
		EventSystem.Instance.Remove(EEventName.OnSdkFocusStateChange, (Delegate)new Action<bool>(TrySwitchTouchInputByDisconnectGamepad));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)HandleWorldDone);
	}

	private void ControllerConnectChange(bool bIsConnected, int platformUserId, int controllerId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("bIsConnected", bIsConnected);
		buffer[1] = ("platformUserId", platformUserId);
		buffer[2] = ("controllerId", controllerId);
		instance.Info((ELogModule)248, (ELogAuthor)10, "刷新手柄连接状态", (ReadOnlySpan<(string, object)>)buffer);
		RefreshGamepadConnect();
	}

	private void HandleInputControllerChange(EInputControllerType eInputControllerType, EInputControllerType inputControllerType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad())
		{
			LocalStorage.SetGlobal<EInputControllerType>(ELocalStorageGlobalKey.LastGamepadEnum, Info.Instance.InputControllerType);
		}
	}

	private void TrySwitchTouchInputByDisconnectGamepad(bool sdkGetFocusState)
	{
		if (!sdkGetFocusState)
		{
			RefreshGamepadConnect();
		}
	}

	private void HandleWorldDone()
	{
		EyeProtectController.Instance.ApplyEyeProtectSetting();
		FilterSettingController.Instance.ApplyFilterSetting();
		GameSettingsUtils.ApplyImageDisplayMode(GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.ImageDisplayMode));
	}

	public void CloseAllFilter()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Tonemapper.BrightnessAndTextureDisable 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.BlueLightFilter.Disable 1", (APlayerController)null);
	}

	public void OpenAllFilter()
	{
		GameSettingsUtils.ApplyImageDisplayMode(GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.ImageDisplayMode));
	}

	public void HandleFireSaveMenuChange(MenuData menuData, float value)
	{
		EFunction functionId = menuData.FunctionId;
		int targetValue = (int)value;
		bool flag = NeedRedMagicFpsConfirmBox(targetValue);
		if (functionId == EFunction.IMAGEQUALITY)
		{
			MenuModel.Instance.IsImageQualityCustom = false;
		}
		else if (MakeImageQualityCustomSet.Contains(functionId) && (!Info.Instance.IsMobilePlatform() || !MenuDefine.mobileQualityUnRelativeSet.Contains(functionId)))
		{
			MenuModel.Instance.IsImageQualityCustom = true;
		}
		if (menuData.IsDataCache)
		{
			MenuModel.Instance.AddDataToTempCache(functionId, value);
		}
		else
		{
			GameSettingsManager.Instance.HandleNumericValueChange(functionId, value, EGameSettingsApplyReason.WhenUi);
		}
		HandleAffectedMenuData(menuData);
		RefreshAffectedMenuDataEnable(menuData);
		ShowMenuTips(menuData, value);
		if (MenuDefine.noticeConfigSet.Contains(functionId))
		{
			if (functionId == EFunction.HIGHESTFPS)
			{
				EventSystem.Instance.Emit(EEventName.ConfigLoadChange, !flag);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.ConfigLoadChange, p1: true);
			}
		}
		MenuModel.Instance.IsEdited = true;
	}

	private void HandleRaytracingMenuData(int rayTracingCurrentValue)
	{
		if (GameSettingsManager.Instance.IsValid(EFunction.RayTracedGI))
		{
			MenuModel.Instance.AddDataToTempOrSetValue(EFunction.RayTracedGI, (rayTracingCurrentValue > 0) ? 1 : 0);
		}
		else
		{
			GameSettingsManager.Instance.ForceSaveValue(EFunction.RayTracedGI, (rayTracingCurrentValue > 0) ? 1 : 0);
		}
		if (GameSettingsManager.Instance.IsValid(EFunction.RayTracedReflection))
		{
			MenuModel.Instance.AddDataToTempOrSetValue(EFunction.RayTracedReflection, (rayTracingCurrentValue > 0) ? 1 : 0);
		}
		else
		{
			GameSettingsManager.Instance.ForceSaveValue(EFunction.RayTracedReflection, (rayTracingCurrentValue > 0) ? 1 : 0);
		}
		if (GameSettingsManager.Instance.IsValid(EFunction.RayTracedShadow))
		{
			MenuModel.Instance.AddDataToTempOrSetValue(EFunction.RayTracedShadow, (rayTracingCurrentValue > 0) ? 1 : 0);
		}
		else
		{
			GameSettingsManager.Instance.ForceSaveValue(EFunction.RayTracedShadow, (rayTracingCurrentValue > 0) ? 1 : 0);
		}
	}

	private void HandleAffectedMenuData(MenuData menuData)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		MenuModel instance = MenuModel.Instance;
		EFunction functionId = menuData.FunctionId;
		if (functionId == EFunction.IMAGEQUALITY)
		{
			int? dataCacheOrCurValue = instance.GetDataCacheOrCurValue(functionId);
			if (!dataCacheOrCurValue.HasValue)
			{
				return;
			}
			Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature((EGameQualitySettingLevel)dataCacheOrCurValue.Value);
			if (deviceRenderFeature.HasValue)
			{
				foreach (KeyValuePair<EFunction, int> item in GameSettingsDeviceRender.Instance.GetOtherChangedValue(deviceRenderFeature.Value))
				{
					EFunction key = item.Key;
					int value = item.Value;
					if ((key == EFunction.MOBILERESOLUTION && !Info.Instance.IsMobilePlatform()) || (key == EFunction.PCVSYNC && !Info.Instance.IsPcOrGamepadPlatform()) || (key == EFunction.NPCDENSITY && UKuroStaticLibrary.IsLowMemoryDevice()) || key == EFunction.RayTracing)
					{
						continue;
					}
					EFunction eFunction = key;
					int num = value;
					if (key == EFunction.SUPERRESOLUTION && Info.Instance.IsPcPlatform())
					{
						EFunction superResolutionId = key;
						(superResolutionId, eFunction, num) = GameSettingsDeviceRender.Instance.MapSuperResolutionRecommendValue(superResolutionId, eFunction, num);
						MenuModel.Instance.AddDataToTempCache(superResolutionId, 1f);
						MenuData menuDataByFunctionId = MenuModel.Instance.GetMenuDataByFunctionId((int)superResolutionId);
						if (menuDataByFunctionId != null)
						{
							RefreshAffectedMenuDataEnable(menuDataByFunctionId);
						}
					}
					MenuModel.Instance.AddDataToTempCache(eFunction, num);
					MenuData menuDataByFunctionId2 = MenuModel.Instance.GetMenuDataByFunctionId((int)eFunction);
					if (menuDataByFunctionId2 != null)
					{
						RefreshAffectedMenuDataEnable(menuDataByFunctionId2);
					}
				}
				foreach (var (eFunction3, value2) in GameSettingsDeviceRender.Instance.GetOtherChangedFloatValue(deviceRenderFeature.Value))
				{
					if (GameSettingsManager.Instance.ValidApplyConfigMap.ContainsKey(eFunction3))
					{
						instance.AddDataToTempCache(eFunction3, value2);
						MenuData menuDataByFunctionId3 = instance.GetMenuDataByFunctionId((int)eFunction3);
						if (menuDataByFunctionId3 != null)
						{
							RefreshAffectedMenuDataEnable(menuDataByFunctionId3);
						}
					}
				}
			}
		}
		if (MakeImageQualityCustomSet.Contains(functionId))
		{
			EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.IMAGEQUALITY);
		}
		if (functionId == EFunction.RayTracing)
		{
			int? dataCacheOrCurValue2 = instance.GetDataCacheOrCurValue(EFunction.RayTracing);
			if (dataCacheOrCurValue2.HasValue && MenuModel.Instance.NeedRayTracingSubChange)
			{
				HandleRaytracingMenuData(dataCacheOrCurValue2.Value);
			}
		}
		if (functionId == EFunction.NVIDIADLSS)
		{
			int? dataCacheOrCurValue3 = instance.GetDataCacheOrCurValue(functionId);
			if (dataCacheOrCurValue3.HasValue && dataCacheOrCurValue3.Value == 0)
			{
				MenuModel.Instance.AddDataToTempCache(EFunction.NVIDIADLSSFG, 0f);
			}
		}
		if (functionId == EFunction.JoystickMode || functionId == EFunction.MotorMobileButtonLayout)
		{
			int? dataCacheOrCurValue4 = instance.GetDataCacheOrCurValue(EFunction.MotorMobileButtonLayout);
			int? dataCacheOrCurValue5 = instance.GetDataCacheOrCurValue(EFunction.JoystickMode);
			if (dataCacheOrCurValue4.HasValue && dataCacheOrCurValue4.Value == 0 && dataCacheOrCurValue5.HasValue)
			{
				GameSettingsManager.Instance.HandleValueChange(EFunction.MotorIsDynamicJoystick, dataCacheOrCurValue5.Value, EGameSettingsApplyReason.WhenUi);
			}
		}
		float? dataCacheOrCurValueFloat = instance.GetDataCacheOrCurValueFloat(functionId);
		if (!dataCacheOrCurValueFloat.HasValue || !menuData.CanAffectedFunction(dataCacheOrCurValueFloat.Value))
		{
			return;
		}
		foreach (KeyValuePair<int, int> item2 in menuData.AffectedFunction)
		{
			int key2 = item2.Key;
			int value3 = item2.Value;
			if (GameSettingsManager.Instance.ValidApplyConfigMap.ContainsKey((EFunction)key2))
			{
				MenuModel.Instance.AddDataToTempCache((EFunction)key2, value3);
			}
		}
	}

	private void RefreshAffectedMenuDataEnable(MenuData menuData)
	{
		if (menuData.FunctionId == EFunction.ImageDisplayMode)
		{
			EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.Filter);
			EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.EyeProtection);
		}
		if (menuData.HasDisableFunction())
		{
			int[] disableFunction = menuData.DisableFunction;
			foreach (int p in disableFunction)
			{
				EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, (EFunction)p);
			}
		}
	}

	private void ShowMenuTips(MenuData menuData, float value)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		switch (menuData.FunctionId)
		{
		case EFunction.DISPLAYMODE:
		case EFunction.RESOLUTION:
		case EFunction.NVIDIADLSSFG:
		{
			if (!GameSettingsDeviceRender.Instance.IsNvidia4060())
			{
				break;
			}
			MenuModel instance = MenuModel.Instance;
			int? dataCacheOrCurValue = instance.GetDataCacheOrCurValue(EFunction.DISPLAYMODE);
			int? dataCacheOrCurValue2 = instance.GetDataCacheOrCurValue(EFunction.RESOLUTION);
			int? dataCacheOrCurValue3 = instance.GetDataCacheOrCurValue(EFunction.NVIDIADLSSFG);
			if (dataCacheOrCurValue.HasValue && dataCacheOrCurValue2.HasValue && dataCacheOrCurValue3.HasValue)
			{
				int index = ((dataCacheOrCurValue.Value != 0) ? dataCacheOrCurValue2.Value : 0);
				FIntPoint resolutionByList = GameSettingsDeviceRender.Instance.GetResolutionByList(index);
				if (dataCacheOrCurValue3.Value > 0 && resolutionByList.X >= 3840 && resolutionByList.Y >= 2160)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Change4KWarning_Text");
				}
			}
			break;
		}
		case EFunction.RayTracing:
			if (value > 0f && GameSettingsDeviceRender.Instance.IsDriverNeedUpdateForRayTracing())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("UpdateGraphicsCardDriver_Text");
			}
			break;
		default:
		{
			int num = (int)value;
			if ((float)num == value && menuData.ValueTipsMap.TryGetValue(num, out string value2))
			{
				GenericPromptController.Instance.ShowPromptByCode(value2);
			}
			break;
		}
		}
	}

	private void InitGamepadConnect()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsMobileInputModel())
		{
			bool flag = PlatformModel.Instance.IsGamepadAttached();
			GameSettingsManager.Instance.HandleValueChange(EFunction.MobileGamepadMode, flag ? 1 : 0, EGameSettingsApplyReason.WhenUi);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("isGamepadAttach", flag);
			buffer[1] = ("MobileGamepadMode", GameSettingsManager.Instance.GetCurrentValue(EFunction.MobileGamepadMode));
			instance.Info((ELogModule)248, (ELogAuthor)10, "初始化手柄连接状态", (ReadOnlySpan<(string, object)>)buffer);
			if (flag)
			{
				EInputControllerType currentDeviceInputController = PlatformModel.Instance.GetCurrentDeviceInputController();
				Info.Instance.SwitchInputControllerType(currentDeviceInputController, "InitGamepadConnect");
				LocalStorage.SetGlobal<EInputControllerType>(ELocalStorageGlobalKey.LastGamepadEnum, Info.Instance.InputControllerType);
			}
			PlatformModel.Instance.LastGamepadAttachedState = flag;
		}
	}

	public void RefreshGamepadConnect()
	{
		if (!Info.Instance.IsMobileInputModel())
		{
			return;
		}
		bool flag = PlatformModel.Instance.IsGamepadAttached();
		bool lastGamepadAttachedState = PlatformModel.Instance.LastGamepadAttachedState;
		GameSettingsManager.Instance.HandleValueChange(EFunction.MobileGamepadMode, flag ? 1 : 0, EGameSettingsApplyReason.WhenUi);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("isGamepadAttach", flag);
		buffer[1] = ("lastState", lastGamepadAttachedState);
		buffer[2] = ("MobileGamepadMode", GameSettingsManager.Instance.GetCurrentValue(EFunction.MobileGamepadMode));
		instance.Info((ELogModule)248, (ELogAuthor)10, "刷新手柄连接状态", (ReadOnlySpan<(string, object)>)buffer);
		if (!flag & lastGamepadAttachedState)
		{
			Log.Instance.Info((ELogModule)248, (ELogAuthor)10, "手柄重置回触屏模式,手柄断联", default(ReadOnlySpan<(string, object)>));
			if (MobileSwitchInputController.Instance.SwitchToTouchByDisconnectGamepad())
			{
				PlatformModel.Instance.LastGamepadAttachedState = flag;
			}
		}
		else
		{
			PlatformModel.Instance.LastGamepadAttachedState = flag;
		}
	}

	public List<int> GetMainTypeList(TMenuItemFilter? filter = null)
	{
		int[] mainTypeList = MenuModel.Instance.GetMainTypeList(filter);
		List<int> list = new List<int>();
		for (int i = 0; i < mainTypeList.Length; i++)
		{
			list.Add(mainTypeList[i]);
		}
		return list;
	}

	public MainType GetTargetMainInfo(int typeId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return MenuModel.Instance.GetTargetMainInfo(typeId).Value;
	}

	public List<MenuData> GetTargetBaseConfigData(int mainType, TMenuItemFilter? filter = null)
	{
		return MenuModel.Instance.GetTargetConfigData(mainType, filter) ?? new List<MenuData>();
	}

	public int GetTargetConfig(EFunction functionId)
	{
		int? dataCacheOrCurValue = MenuModel.Instance.GetDataCacheOrCurValue(functionId);
		if (!dataCacheOrCurValue.HasValue)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)65, "Menu中获取选项值失败，返回缺省值0", new ReadOnlySpan<(string, object)>(("functionId", (object)functionId)));
			return 0;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("functionId", functionId);
		buffer[1] = ("result", dataCacheOrCurValue);
		instance.Info((ELogModule)126, (ELogAuthor)65, "Menu中获取选项值", (ReadOnlySpan<(string, object)>)buffer);
		return dataCacheOrCurValue.Value;
	}

	public float GetTargetConfigFloat(EFunction functionId)
	{
		float? dataCacheOrCurValueFloat = MenuModel.Instance.GetDataCacheOrCurValueFloat(functionId);
		if (!dataCacheOrCurValueFloat.HasValue)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)96, "Menu中获取小数选项值失败，返回缺省值0", new ReadOnlySpan<(string, object)>(("functionId", (object)functionId)));
			return 0f;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("functionId", functionId);
		buffer[1] = ("result", dataCacheOrCurValueFloat);
		instance.Info((ELogModule)126, (ELogAuthor)96, "Menu中获取小数选项值", (ReadOnlySpan<(string, object)>)buffer);
		return dataCacheOrCurValueFloat.Value;
	}

	private string GetCurrentResolutionString()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsMobilePlatform())
		{
			return GetTargetConfig(EFunction.MOBILERESOLUTION).ToString();
		}
		int targetConfig = GetTargetConfig(EFunction.RESOLUTION);
		return ((object)GameSettingsDeviceRender.Instance.GetResolutionByList(targetConfig)/*cast due to constrained. prefix*/).ToString();
	}

	private float GetFilterSettingLogValue(float[]? values, EFilterSettingValueIndex valueIndex)
	{
		if (values == null)
		{
			return -1f;
		}
		if ((int)valueIndex >= values.Length)
		{
			return -1f;
		}
		return values[(int)valueIndex];
	}

	public void ReportSettingMenuLogEvent()
	{
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Expected I4, but got Unknown
		Log.Instance.Info((ELogModule)126, (ELogAuthor)65, "上报设置系统埋点数据[Start]", default(ReadOnlySpan<(string, object)>));
		SettingMenuLogEvent settingMenuLogEvent = new SettingMenuLogEvent();
		settingMenuLogEvent.i_image_quality = (MenuModel.Instance.IsImageQualityCustom ? 99 : GetTargetConfig(EFunction.IMAGEQUALITY));
		settingMenuLogEvent.i_display_mode = GetTargetConfig(EFunction.DISPLAYMODE);
		settingMenuLogEvent.s_resolution = GetCurrentResolutionString();
		settingMenuLogEvent.i_brightness = GetTargetConfig(EFunction.BRIGHTNESS);
		settingMenuLogEvent.i_highest_fps = GetTargetConfig(EFunction.HIGHESTFPS);
		settingMenuLogEvent.i_shadow_quality = GetTargetConfig(EFunction.SHADOWQUALITY);
		settingMenuLogEvent.i_niagara_quality = GetTargetConfig(EFunction.NIAGARAQUALITY);
		settingMenuLogEvent.i_fsr = GetTargetConfig(EFunction.FSR);
		settingMenuLogEvent.i_image_detail = GetTargetConfig(EFunction.IMAGEDETAIL);
		settingMenuLogEvent.i_scene_ao = GetTargetConfig(EFunction.SCENEAO);
		settingMenuLogEvent.i_volume_Fog = GetTargetConfig(EFunction.VOLUMEFOG);
		settingMenuLogEvent.i_volume_light = GetTargetConfig(EFunction.VOLUMELIGHT);
		settingMenuLogEvent.i_motion_blur = GetTargetConfig(EFunction.MOTIONBLUR);
		settingMenuLogEvent.i_anti_aliasing = GetTargetConfig(EFunction.ANTIALISING);
		settingMenuLogEvent.i_pcv_sync = GetTargetConfig(EFunction.PCVSYNC);
		settingMenuLogEvent.i_horizontal_view_sensitivity = GetTargetConfig(EFunction.HorizontalViewSensitivity);
		settingMenuLogEvent.i_vertical_view_sensitivity = GetTargetConfig(EFunction.VerticalViewSensitivity);
		settingMenuLogEvent.i_aim_horizontal_view_sensitivity = GetTargetConfig(EFunction.AimHorizontalViewSensitivity);
		settingMenuLogEvent.i_aim_vertical_view_sensitivity = GetTargetConfig(EFunction.AimVerticalViewSensitivity);
		settingMenuLogEvent.f_camera_shake_strength = GetTargetConfigFloat(EFunction.CameraShakeStrength);
		settingMenuLogEvent.i_common_spring_arm_length = GetTargetConfig(EFunction.CommonSpringArmLength);
		settingMenuLogEvent.i_fight_spring_arm_length = GetTargetConfig(EFunction.FightSpringArmLength);
		settingMenuLogEvent.i_reset_focus_enable = GetTargetConfig(EFunction.ResetFocusEnable);
		settingMenuLogEvent.i_side_step_camera_enable = GetTargetConfig(EFunction.IsSidestepCameraEnable);
		settingMenuLogEvent.i_soft_lock_camera_enable = GetTargetConfig(EFunction.IsSoftLockCameraEnable);
		settingMenuLogEvent.i_joystick_shake_strength = GetTargetConfig(EFunction.JoystickShakeStrength);
		settingMenuLogEvent.i_joystick_shake_type = GetTargetConfig(EFunction.JoystickShakeType);
		settingMenuLogEvent.f_walk_or_run_rate = GetTargetConfigFloat(EFunction.WalkOrRunRate);
		settingMenuLogEvent.i_advice_setting = GetTargetConfig(EFunction.ADVICESETTING);
		settingMenuLogEvent.i_enemy_id = GetTargetConfig(EFunction.SkillLockEnemyMode);
		settingMenuLogEvent.i_crowd_density = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.NPCDENSITY);
		settingMenuLogEvent.i_hit_material_effects = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EnemyHitDisplayMode);
		settingMenuLogEvent.i_auto_adjust = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.AutoAdjustImageQuality);
		settingMenuLogEvent.i_damage_numbers = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.ShowDamage);
		settingMenuLogEvent.i_fluttering_animation = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.DynamicBones);
		settingMenuLogEvent.i_cinematic_quality = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.FlowAdaptation);
		settingMenuLogEvent.i_teammate_effects = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.TeammateFx);
		settingMenuLogEvent.i_injury_effects = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.SkinDamageMode);
		settingMenuLogEvent.i_environment_interaction = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.WaterInteract);
		settingMenuLogEvent.i_foliage_blur = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.VegetationDither);
		settingMenuLogEvent.i_auto_exposure = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.AutoExposure);
		settingMenuLogEvent.i_hdr = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.HDR);
		settingMenuLogEvent.i_ui_Brightness = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.UiBrightness);
		settingMenuLogEvent.i_peak_Brightness = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.PeakBrightness);
		int global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.FilterSettingId, -1);
		Dictionary<int, float[]> global2 = LocalStorage.GetGlobal<Dictionary<int, float[]>>(ELocalStorageGlobalKey.FilterSettingValues);
		float[] value = null;
		global2?.TryGetValue(global, out value);
		settingMenuLogEvent.i_filter_list = $"id:{global}-intense:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Intensity)}-x:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Horizontal)}-y:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Vertical)}-SharpenIntensity:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.SharpenIntensity)}-Brightness:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Brightness)}-Contrast:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Contrast)}-ColorTemperature:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.ColorTemperature)}-Saturation:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Saturation)}-Bloom:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Bloom)}-Gamma:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Gamma)}-ShadowIntensity:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.ShadowIntensity)}-NoiseIntensity:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.NoiseIntensity)}-Halation:{GetFilterSettingLogValue(value, EFilterSettingValueIndex.Halation)}";
		settingMenuLogEvent.i_image_mode = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.ImageDisplayMode);
		settingMenuLogEvent.eyeprotect_mode = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EyeProtectionMode);
		if (settingMenuLogEvent.eyeprotect_mode == 2)
		{
			settingMenuLogEvent.eyeprotect_list = $"temp:{GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.EyeProtectionTemp)}-strength:{GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.EyeProtectionStrength)}-brightness:{GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.EyeProtectionBrightness)}-texture:{GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.EyeProtectionTexture)}";
		}
		settingMenuLogEvent.i_recommend_config = ((MenuModel.Instance != null && MenuModel.Instance.HasApplyRecommendData) ? 1 : 0);
		int currentValueSafely = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.AnisoLevel, 99999);
		settingMenuLogEvent.anisotropic_sampling = currentValueSafely;
		settingMenuLogEvent.render_distance = 99999;
		settingMenuLogEvent.f_wp_loadingRangeScale = GetTargetConfigFloat(EFunction.LOADINGRANGESCALELEVEL);
		if (GameSettingsDeviceRender.Instance.IsDlssGpuDevice())
		{
			int currentValueSafely2 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.NVIDIADLSS, 99999);
			settingMenuLogEvent.dlss = currentValueSafely2;
		}
		if (GameSettingsDeviceRender.Instance.IsFsrDevice())
		{
			int currentValueSafely3 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.FSR3, 99999);
			settingMenuLogEvent.fsr = currentValueSafely3;
		}
		if (GameSettingsDeviceRender.Instance.IsXess2Supported())
		{
			int currentValueSafely4 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.XESS2, 99999);
			settingMenuLogEvent.xess = currentValueSafely4;
		}
		if (GameSettingsDeviceRender.Instance.IsDlssGpuDevice())
		{
			int currentValueSafely5 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.NVIDIADLSSQUALITY, 99999);
			settingMenuLogEvent.super_resolution = currentValueSafely5;
		}
		else if (GameSettingsDeviceRender.Instance.IsFsrDevice())
		{
			int currentValueSafely6 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.FSR3_QUALITY, 99999);
			settingMenuLogEvent.super_resolution = currentValueSafely6;
		}
		else if (GameSettingsDeviceRender.Instance.IsXess2Supported())
		{
			int currentValueSafely7 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.XESS2_QUALITY, 99999);
			settingMenuLogEvent.super_resolution = currentValueSafely7;
		}
		if ((int)UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingSupportedType() == 0)
		{
			int currentValueSafely8 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.RayTracing, 99999);
			int currentValueSafely9 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.RayTracedReflection, 99999);
			int currentValueSafely10 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.RayTracedGI, 99999);
			int currentValueSafely11 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.RayTracedShadow, 99999);
			settingMenuLogEvent.ray_tracing = currentValueSafely8;
			settingMenuLogEvent.rt_reflection = currentValueSafely9;
			settingMenuLogEvent.rt_global_illumination = currentValueSafely10;
			settingMenuLogEvent.rt_shadow = currentValueSafely11;
		}
		if (Info.Instance.IsPcPlatform())
		{
			int currentValueSafely12 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.Vulkan, 99999);
			settingMenuLogEvent.vulkan = currentValueSafely12;
		}
		if (Info.Instance.IsPcPlatform())
		{
			if (GameSettingsDeviceRender.Instance.IsDlss3GpuDevice())
			{
				int currentValueSafely13 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.NVIDIADLSSFG, 99999);
				settingMenuLogEvent.pc_frame_interpolation = currentValueSafely13;
			}
			else if (GameSettingsDeviceRender.Instance.IsFsrDevice())
			{
				int currentValueSafely14 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.FSR3_FG, 99999);
				settingMenuLogEvent.pc_frame_interpolation = currentValueSafely14;
			}
			else if (GameSettingsDeviceRender.Instance.IsXeFGSupported())
			{
				int currentValueSafely15 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.XESS2_FG, 99999);
				settingMenuLogEvent.pc_frame_interpolation = currentValueSafely15;
			}
		}
		if (Info.Instance.IsMobilePlatform())
		{
			int currentValueSafely16 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.AdrenoFME, 99999);
			settingMenuLogEvent.mob_frame_interpolation = currentValueSafely16;
		}
		int currentValueSafely17 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.IRX, 99999);
		settingMenuLogEvent.self_dev_interpolation = currentValueSafely17;
		settingMenuLogEvent.game_language = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.TextLanguage) ?? 99999;
		settingMenuLogEvent.game_voice = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.VoiceLanguage) ?? 99999;
		settingMenuLogEvent.i_asset_grade = (int)HotFixManager.GetLocalResourceQualityTier();
		Log.Instance.Info((ELogModule)126, (ELogAuthor)65, "上报设置系统埋点数据[Data Collect Done]", default(ReadOnlySpan<(string, object)>));
		LogReportController.Instance.LogReport(settingMenuLogEvent);
	}

	public void BeforeViewClose()
	{
		GameSettingsManager.Instance.ReApply(EFunction.NVIDIADLSSQUALITY, EGameSettingsApplyReason.WhenUi);
		GameSettingsManager.SetIsUsingQualityPreset(!MenuModel.Instance.IsImageQualityCustom);
	}

	private void RegisterOpenViewFunc()
	{
		OpenViewFuncMap[EUiViewName.LogUploadView] = OpenLogUploadView;
		OpenViewFuncMap[EUiViewName.CdKeyInputView] = OpenCdKeyInputView;
		OpenViewFuncMap[EUiViewName.MobileSwitchInputView] = OpenMobileSwitchInputView;
		OpenViewFuncMap[EUiViewName.SubPackageDownLoadView] = OpenResDownLoadView;
		OpenViewFuncMap[EUiViewName.SubPackageDownLoadClearTipsView] = OpenSubPackageDownLoadClearTipsView;
		OpenViewFuncMap[EUiViewName.FilterSettingView] = OpenFilterSettingView;
		OpenViewFuncMap[EUiViewName.EyeProtectView] = OpenEyeProtectView;
		OpenViewFuncMap[EUiViewName.VersionCheckView] = OpenVersionCheckView;
	}

	private void OpenLogUploadView()
	{
		LogUploadOpenParam param = new LogUploadOpenParam
		{
			OpenSourceType = EKuroSdkOpenCustomerServerType.Setting,
			AutoStartUpload = false
		};
		UiManager.Instance.OpenView(EUiViewName.LogUploadView, param);
	}

	private void OpenCdKeyInputView()
	{
		CommonInputViewController.Instance.OpenCdKeyInputView();
	}

	private void OpenVersionCheckView()
	{
		PackageUpdateController.Instance.TryOpenParallelPackageUpdateUrl();
	}

	private void OpenMobileSwitchInputView()
	{
		MobileSwitchInputController.Instance.SwitchToGamepadByMenuSetting();
	}

	private void OpenResDownLoadView()
	{
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Download_BanDownloadSystem");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.SubPackageDownLoadView);
		}
	}

	private void OpenSubPackageDownLoadClearTipsView()
	{
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Download_BanCleanSystem");
		}
		else if (GameModeModel.Instance.IsMulti)
		{
			SubPackageDownLoadModel.Instance.OpenMultiBanCleanConfirm();
		}
		else if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			UiManager.Instance.OpenView(EUiViewName.SubPackageDownLoadMobileClearPopView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.SubPackageDownLoadClearTipsView);
		}
	}

	public bool IsInputControllerTypeIncludeKey(EInputControllerType inputControllerType, string keyName)
	{
		switch (inputControllerType)
		{
		case EInputControllerType.Keyboard:
			if (!InputSettings.Instance.IsKeyboardKey(keyName))
			{
				return InputSettings.Instance.IsMouseButton(keyName);
			}
			return true;
		case EInputControllerType.Gamepad:
			return InputSettings.Instance.IsGamepadKey(keyName);
		default:
			return false;
		}
	}

	public void OpenChangeLockView()
	{
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding("锁定目标");
		if (actionBinding != null)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			actionBinding.GetPcKeyNameList(list);
			actionBinding.GetGamepadKeyNameList(list2);
			string keyName = list[0];
			string keyName2 = list2[0];
			string keyIconPath = InputSettings.Instance.GetKeyIconPath(keyName);
			string keyIconPath2 = InputSettings.Instance.GetKeyIconPath(keyName2);
			ChangeKeyModeRow changeKeyModeRow = new ChangeKeyModeRow();
			changeKeyModeRow.RowSpriteResourceId = "SP_SwitchType1";
			changeKeyModeRow.DescriptionA = "LockEnemyModeText_1";
			ChangeKeyModeRow changeKeyModeRow2 = changeKeyModeRow;
			object[] descriptionParametersA = new string[1] { "<texture=" + keyIconPath + "/>" };
			changeKeyModeRow2.DescriptionParametersA = descriptionParametersA;
			changeKeyModeRow.DescriptionB = "LockEnemyModeText_3";
			ChangeKeyModeRow changeKeyModeRow3 = changeKeyModeRow;
			descriptionParametersA = new string[1] { "<texture=" + keyIconPath + "/>" };
			changeKeyModeRow3.DescriptionParametersB = descriptionParametersA;
			ChangeKeyModeRow changeKeyModeRow4 = changeKeyModeRow;
			changeKeyModeRow = new ChangeKeyModeRow();
			changeKeyModeRow.RowSpriteResourceId = "SP_SwitchType2";
			changeKeyModeRow.DescriptionA = "LockEnemyModeText_2";
			ChangeKeyModeRow changeKeyModeRow5 = changeKeyModeRow;
			descriptionParametersA = new string[1] { "<texture=" + keyIconPath + "/>" };
			changeKeyModeRow5.DescriptionParametersA = descriptionParametersA;
			changeKeyModeRow.DescriptionB = "LockEnemyModeText_4";
			ChangeKeyModeRow changeKeyModeRow6 = changeKeyModeRow;
			changeKeyModeRow = new ChangeKeyModeRow();
			changeKeyModeRow.RowSpriteResourceId = "SP_SwitchType1";
			changeKeyModeRow.DescriptionA = "LockEnemyModeText_1";
			ChangeKeyModeRow changeKeyModeRow7 = changeKeyModeRow;
			descriptionParametersA = new string[1] { "<texture=" + keyIconPath2 + "/>" };
			changeKeyModeRow7.DescriptionParametersA = descriptionParametersA;
			changeKeyModeRow.DescriptionB = "LockEnemyModeText_3";
			ChangeKeyModeRow changeKeyModeRow8 = changeKeyModeRow;
			descriptionParametersA = new string[1] { "<texture=" + keyIconPath2 + "/>" };
			changeKeyModeRow8.DescriptionParametersB = descriptionParametersA;
			ChangeKeyModeRow changeKeyModeRow9 = changeKeyModeRow;
			changeKeyModeRow = new ChangeKeyModeRow();
			changeKeyModeRow.RowSpriteResourceId = "SP_SwitchType2";
			changeKeyModeRow.DescriptionA = "LockEnemyModeText_2";
			ChangeKeyModeRow changeKeyModeRow10 = changeKeyModeRow;
			descriptionParametersA = new string[1] { "<texture=" + keyIconPath2 + "/>" };
			changeKeyModeRow10.DescriptionParametersA = descriptionParametersA;
			changeKeyModeRow.DescriptionB = "LockEnemyModeText_6";
			ChangeKeyModeRow changeKeyModeRow11 = changeKeyModeRow;
			int valueOrDefault = GameSettingsManager.Instance.GetCurrentValue(EFunction.KeyboardLockEnemyMode).GetValueOrDefault();
			int valueOrDefault2 = GameSettingsManager.Instance.GetCurrentValue(EFunction.GamepadLockEnemyMode).GetValueOrDefault();
			ChangeKeyModeGroup changeKeyModeGroup = new ChangeKeyModeGroup();
			changeKeyModeGroup.GroupName = "LockEnemyModeType_1";
			changeKeyModeGroup.DefaultKeyModeRowIndex = valueOrDefault;
			ChangeKeyModeGroup changeKeyModeGroup2 = changeKeyModeGroup;
			IChangeKeyModeRow[] changeKeyModeRowList = new ChangeKeyModeRow[2] { changeKeyModeRow4, changeKeyModeRow6 };
			changeKeyModeGroup2.ChangeKeyModeRowList = changeKeyModeRowList;
			ChangeKeyModeGroup changeKeyModeGroup3 = changeKeyModeGroup;
			changeKeyModeGroup = new ChangeKeyModeGroup();
			changeKeyModeGroup.GroupName = "LockEnemyModeType_2";
			changeKeyModeGroup.DefaultKeyModeRowIndex = valueOrDefault2;
			ChangeKeyModeGroup changeKeyModeGroup4 = changeKeyModeGroup;
			changeKeyModeRowList = new ChangeKeyModeRow[2] { changeKeyModeRow9, changeKeyModeRow11 };
			changeKeyModeGroup4.ChangeKeyModeRowList = changeKeyModeRowList;
			ChangeKeyModeGroup changeKeyModeGroup5 = changeKeyModeGroup;
			ChangeKeyMode changeKeyMode = new ChangeKeyMode();
			changeKeyMode.TitleName = "LockEnemyModeTitle";
			changeKeyMode.DefaultGroupIndex = ((MenuModel.Instance.KeySettingInputControllerType == EInputControllerType.Gamepad) ? 1 : 0);
			IChangeKeyModeGroup[] changeKeyModeGroupList = new ChangeKeyModeGroup[2] { changeKeyModeGroup3, changeKeyModeGroup5 };
			changeKeyMode.ChangeKeyModeGroupList = changeKeyModeGroupList;
			changeKeyMode.OnConfirmCallback = OnChangeLockEnemyMode;
			ChangeKeyMode param = changeKeyMode;
			UiManager.Instance.OpenView(EUiViewName.ChangeModeTipsView, param);
		}
	}

	private void OnChangeLockEnemyMode(Dictionary<int, int> editRowIndexMap)
	{
		foreach (KeyValuePair<int, int> item in editRowIndexMap)
		{
			int key = item.Key;
			int value = item.Value;
			switch (key)
			{
			case 0:
				GameSettingsManager.Instance.HandleValueChange(EFunction.KeyboardLockEnemyMode, value, EGameSettingsApplyReason.WhenUi);
				break;
			case 1:
				GameSettingsManager.Instance.HandleValueChange(EFunction.GamepadLockEnemyMode, value, EGameSettingsApplyReason.WhenUi);
				break;
			}
		}
	}

	public void OpenImageOverloadConfirmBox()
	{
		int? dataCacheOrCurValue = MenuModel.Instance.GetDataCacheOrCurValue(EFunction.AutoAdjustImageQuality);
		if (dataCacheOrCurValue.HasValue)
		{
			if (dataCacheOrCurValue.Value == 1)
			{
				OpenImageQualityOverloadConfirmBox();
			}
			else
			{
				OpenImageQualityAdjustConfirmBox();
			}
		}
	}

	private void OpenImageQualityAdjustConfirmBox()
	{
		bool imageQualityAdjustEnable = false;
		Action<bool> toggleFunction = (bool isSelectOn) =>
		{
			imageQualityAdjustEnable = isSelectOn;
		};
		Action value = () =>
		{
			GameSettingsManager.Instance.HandleValueChange(EFunction.AutoAdjustImageQuality, imageQualityAdjustEnable ? 1 : 0, EGameSettingsApplyReason.WhenUi);
		};
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ImageQualityAdjustConfirm);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = ConfigMultiTextLang.GetLocalTextNew("MenuConfig_145_Set_Tips", (string)null) ?? "";
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.SetToggleFunction(toggleFunction);
		confirmBoxDataNew.FunctionMap.Add(2, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void OpenImageQualityOverloadConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PictureConfigOverload);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void OpenFilterSettingView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(FilterSettingController.Instance.TryOpenExternalPreparedAsync());
	}

	public void OpenEyeProtectView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(EyeProtectController.Instance.OpenEyeProtectView());
	}

	public bool NeedRedMagicFpsConfirmBox(int targetValue)
	{
		if (GameSettingsDeviceRender.Instance.IsRedMagic() && targetValue == 2)
		{
			return MenuModel.Instance.GetDataCacheOrCurValue(EFunction.Vulkan) == 0;
		}
		return false;
	}

	public static MenuController GetOrCreateInstance()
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
		_Instance = new MenuController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MenuController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
