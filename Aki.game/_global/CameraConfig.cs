using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

public class CameraConfig
{
	public EFightCameraType Type;

	public Nullable Tag;

	public bool PcValid;

	public bool MobileValid;

	public int Priority;

	public bool EnableModifyCamera;

	public bool EnableAdjustCamera;

	public bool EnableAutoCamera;

	public bool EnableFocusCamera;

	public bool EnableSidestepCamera;

	public bool EnableClimbCamera;

	public bool EnableDiveCamera;

	public float FadeInTime;

	public CurveBase FadeInCurve;

	public float FadeOutTime;

	public CurveBase FadeOutCurve;

	public bool IsOpenMainLoop;

	public string[] LockOnParts;

	public Dictionary<EFightCameraDefault, float> DefaultConfig;

	public Dictionary<EFightCameraDefault, CurveBase> DefaultCurveConfig;

	public Dictionary<int, float> AdjustConfig;

	public Dictionary<int, CurveBase> CurveAdjustConfig;

	public Dictionary<int, float> AutoConfig;

	public Dictionary<int, CurveBase> CurveAutoConfig;

	public Dictionary<int, float> FocusConfig;

	public Dictionary<int, CurveBase> CurveFocusConfig;

	public Dictionary<int, float> InputConfig;

	public Dictionary<int, CurveBase> CurveInputConfig;

	public Dictionary<int, float> ModifyConfig;

	public Dictionary<int, CurveBase> CurveModifyConfig;

	public Dictionary<int, float> GuideConfig;

	public Dictionary<int, CurveBase> CurveGuideConfig;

	public Dictionary<int, float> ExploreConfig;

	public Dictionary<int, CurveBase> CurveExploreConfig;

	public Dictionary<int, float> DialogueConfig;

	public Dictionary<int, CurveBase> CurveDialogueConfig;

	public Dictionary<int, float> ClimbConfig;

	public Dictionary<int, CurveBase> CurveClimbConfig;

	public Dictionary<int, float> DiveConfig;

	public Dictionary<int, CurveBase> CurveDiveConfig;

	public Dictionary<int, float> SidestepConfig;

	public Dictionary<int, CurveBase> CurveSidestepConfig;

	public Dictionary<EFightCameraVehicle, float> VehicleConfig;

	public Dictionary<EFightCameraVehicle, CurveBase> VehicleCurveConfig;

	public Dictionary<int, float> GravityConfig;

	public Dictionary<int, CurveBase> GravityCurveConfig = new Dictionary<int, CurveBase>();

	public bool IsResetDefaultConfig;

	public bool IsResetCameraLock;

	public bool IsUniqueFade;

	public FName CameraArmLocationSocketName = FNameUtil.EMPTY;

	public EFightCameraSocketOverrideType CameraArmLocationSocketOverrideType;

	public CameraConfig(SCameraConfig config)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		Type = TEnumAsByte<EFightCameraType>.op_Implicit(config.Type);
		Tag = ((config.Tag.TagName == FName.NAME_None) ? ((Nullable)null) : new Nullable(config.Tag));
		PcValid = config.PC生效;
		MobileValid = config.手机生效;
		Priority = config.优先级;
		EnableModifyCamera = config.启用Modify镜头;
		EnableAdjustCamera = config.启用技能修正镜头;
		EnableAutoCamera = config.启用自动镜头;
		EnableFocusCamera = config.启用锁定镜头;
		EnableSidestepCamera = config.启用移动自动镜头;
		EnableClimbCamera = config.启用攀爬镜头;
		EnableDiveCamera = config.启用潜水镜头;
		FadeInTime = config.淡入时间;
		FadeInCurve = CurveUtils.CreateCurveByStruct(config.淡入曲线);
		FadeOutTime = config.淡出时间;
		FadeOutCurve = CurveUtils.CreateCurveByStruct(config.淡出曲线);
		LockOnParts = FightCameraLogicComponent.TArrayToArray<string>(config.锁定点名称);
		DefaultConfig = FightCameraLogicComponent.TMapToMap<EFightCameraDefault>(config.基础);
		DefaultCurveConfig = FightCameraLogicComponent.TMapToCurveMap<EFightCameraDefault>(config.基础曲线配置);
		AdjustConfig = LoadConfigMap<EFightCameraAdjust>(config.技能修正);
		CurveAdjustConfig = LoadCurveConfigMap<EFightCameraAdjust>(config.技能修正曲线配置);
		AutoConfig = LoadConfigMap<EFightCameraAuto>(config.自动镜头);
		CurveAutoConfig = LoadCurveConfigMap<EFightCameraAuto>(config.自动镜头曲线配置);
		FocusConfig = LoadConfigMap<EFightCameraFocus>(config.锁定镜头);
		CurveFocusConfig = LoadCurveConfigMap<EFightCameraFocus>(config.锁定镜头曲线配置);
		InputConfig = LoadConfigMap<EFightCameraInput>(config.镜头输入);
		CurveInputConfig = LoadCurveConfigMap<EFightCameraInput>(config.镜头输入曲线配置);
		ModifyConfig = LoadConfigMap<EFightCameraModify>(config.Modify镜头);
		CurveModifyConfig = LoadCurveConfigMap<EFightCameraModify>(config.Modify镜头曲线配置);
		GuideConfig = LoadConfigMap<EFightCameraGuide>(config.引导镜头);
		CurveGuideConfig = LoadCurveConfigMap<EFightCameraGuide>(config.引导镜头曲线配置);
		ExploreConfig = LoadConfigMap<EFightCameraExplore>(config.跑图镜头);
		CurveExploreConfig = LoadCurveConfigMap<EFightCameraExplore>(config.跑图镜头曲线配置);
		DialogueConfig = LoadConfigMap<EFightCameraDialogue>(config.对话镜头);
		CurveDialogueConfig = LoadCurveConfigMap<EFightCameraDialogue>(config.对话镜头曲线配置);
		ClimbConfig = LoadConfigMap<EFightCameraClimb>(config.攀爬镜头);
		CurveClimbConfig = LoadCurveConfigMap<EFightCameraClimb>(config.攀爬镜头曲线配置);
		DiveConfig = LoadConfigMap<EFightCameraDive>(config.潜水镜头);
		CurveDiveConfig = LoadCurveConfigMap<EFightCameraDive>(config.潜水镜头曲线配置);
		SidestepConfig = LoadConfigMap<EFightCameraSidestep>(config.移动自动镜头);
		CurveSidestepConfig = LoadCurveConfigMap<EFightCameraSidestep>(config.移动自动镜头曲线配置);
		VehicleConfig = FightCameraLogicComponent.TMapToMap<EFightCameraVehicle>(config.载具镜头);
		VehicleCurveConfig = FightCameraLogicComponent.TMapToCurveMap<EFightCameraVehicle>(config.载具镜头曲线配置);
		GravityConfig = LoadConfigMap<EFightCameraGravity>(config.镜头重力);
		IsOpenMainLoop = config.是否开启主镜头缓入缓出;
		IsResetDefaultConfig = config.是否重置默认配置;
		IsResetCameraLock = config.是否重置镜头锁定;
		IsUniqueFade = config.是否独立过渡时间;
		CameraArmLocationSocketName = config.主控角色骨骼;
		CameraArmLocationSocketOverrideType = TEnumAsByte<EFightCameraSocketOverrideType>.op_Implicit(config.主控角色骨骼覆盖方式);
	}

	private static Dictionary<int, float>? LoadConfigMap<TEnum>(TMap<TEnumAsByte<TEnum>, float> source) where TEnum : struct, Enum
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int num = source.Num();
		if (num < 0)
		{
			return null;
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>(num);
		Enumerator<TEnumAsByte<TEnum>, float> enumerator = source.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val2, value) = enumerator.Current;
				dictionary[Convert.ToInt32(TEnumAsByte<TEnum>.op_Implicit(val2))] = value;
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private static Dictionary<int, CurveBase>? LoadCurveConfigMap<TEnum>(TMap<TEnumAsByte<TEnum>, SBaseCurve> source) where TEnum : struct, Enum
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int num = source.Num();
		if (num < 0)
		{
			return null;
		}
		Dictionary<int, CurveBase> dictionary = new Dictionary<int, CurveBase>(num);
		Enumerator<TEnumAsByte<TEnum>, SBaseCurve> enumerator = source.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val2, curveStruct) = enumerator.Current;
				dictionary[Convert.ToInt32(TEnumAsByte<TEnum>.op_Implicit(val2))] = CurveUtils.CreateCurveByStruct(curveStruct);
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
