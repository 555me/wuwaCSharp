using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.NPC.Tuanzi.CommonConfig;
using UnrealEngine;

public class DangoGlobalConfig
{
	public BP_DangoGlobalConfig_C? ConfigAsset;

	public Nullable AttachSocketName;

	public int StackInterval;

	public int MoveStartingTime;

	public int MoveTime;

	public int MoveTotalTime;

	public int MoveRotateSpeed;

	public int MoveBaseHeightOffset;

	public int MaxRiseHeightEdge;

	public int MaxFallHeightEdge;

	public UCurveFloat? MoveRiseCurve;

	public UCurveFloat? MoveFallCurve;

	public UCurveFloat? BlankHoleFallCurve;

	public int BeforeMoveCameraTriggerDistance;

	public int BeforeMoveCameraArmLength;

	public float BeforeMoveCameraBlendTimeCloseMin;

	public float BeforeMoveCameraBlendTimeCloseMax;

	public int BeforeMoveCameraCloseDistanceEdgeMin;

	public int BeforeMoveCameraCloseDistanceEdgeMax;

	public int BeforeMoveCameraFarDistance;

	public float BeforeMoveCameraBlendTimeFar;

	public float BeforeMoveCameraFov;

	public CurveBase? BeforeMoveCameraCurve;

	public int MovingCameraArmLength;

	public float MovingCameraBlendTime;

	public float MovingCameraFov;

	public CurveBase? MovingCameraCurve;

	private readonly Dictionary<EDangoPerformType, DangoPerformConfig> PerformConfigMap = new Dictionary<EDangoPerformType, DangoPerformConfig>();

	public static DangoGlobalConfig Create(BP_DangoGlobalConfig_C configAsset)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		DangoGlobalConfig dangoGlobalConfig = new DangoGlobalConfig();
		dangoGlobalConfig.ConfigAsset = configAsset;
		dangoGlobalConfig.AttachSocketName = configAsset.堆叠绑定骨骼名称;
		dangoGlobalConfig.StackInterval = configAsset.堆叠间隔;
		dangoGlobalConfig.MoveStartingTime = configAsset.跳跃前摇时间;
		dangoGlobalConfig.MoveTime = configAsset.跳跃移动时间;
		dangoGlobalConfig.MoveTotalTime = configAsset.跳跃前摇时间 + configAsset.跳跃移动时间 + configAsset.跳跃后摇时间;
		dangoGlobalConfig.MoveRotateSpeed = configAsset.跳跃旋转速度;
		dangoGlobalConfig.MoveBaseHeightOffset = configAsset.跳跃高度偏移基准;
		dangoGlobalConfig.MaxRiseHeightEdge = Math.Abs(configAsset.跳跃上升偏移曲线高度范围);
		dangoGlobalConfig.MaxFallHeightEdge = Math.Abs(configAsset.跳跃下降偏移曲线高度范围);
		dangoGlobalConfig.MoveRiseCurve = configAsset.跳跃上升偏移曲线;
		dangoGlobalConfig.MoveFallCurve = configAsset.跳跃下降偏移曲线;
		dangoGlobalConfig.BlankHoleFallCurve = configAsset.黑洞下降偏移曲线;
		dangoGlobalConfig.BeforeMoveCameraTriggerDistance = configAsset.跳跃前镜头死区距离基准;
		dangoGlobalConfig.BeforeMoveCameraArmLength = configAsset.跳跃前镜头臂长;
		FInt32Range 跳跃前镜头近距离追踪时间范围 = configAsset.跳跃前镜头近距离追踪时间范围;
		dangoGlobalConfig.BeforeMoveCameraBlendTimeCloseMin = (float)跳跃前镜头近距离追踪时间范围.LowerBound.Value * 0.001f;
		dangoGlobalConfig.BeforeMoveCameraBlendTimeCloseMax = (float)跳跃前镜头近距离追踪时间范围.UpperBound.Value * 0.001f;
		FInt32Range 跳跃前镜头近距离基准范围 = configAsset.跳跃前镜头近距离基准范围;
		dangoGlobalConfig.BeforeMoveCameraCloseDistanceEdgeMin = 跳跃前镜头近距离基准范围.LowerBound.Value;
		dangoGlobalConfig.BeforeMoveCameraCloseDistanceEdgeMax = 跳跃前镜头近距离基准范围.UpperBound.Value;
		dangoGlobalConfig.BeforeMoveCameraBlendTimeFar = (float)configAsset.跳跃前镜头远距离追踪时间 * 0.001f;
		dangoGlobalConfig.BeforeMoveCameraFarDistance = configAsset.跳跃前镜头远距离基准;
		dangoGlobalConfig.BeforeMoveCameraFov = configAsset.跳跃前镜头FOV;
		dangoGlobalConfig.BeforeMoveCameraCurve = CurveUtils.CreateCurveByStruct(configAsset.跳跃前镜头曲线);
		dangoGlobalConfig.MovingCameraArmLength = configAsset.跳跃中镜头臂长;
		dangoGlobalConfig.MovingCameraBlendTime = (float)configAsset.跳跃中镜头追踪时间 * 0.001f;
		dangoGlobalConfig.MovingCameraFov = configAsset.跳跃中镜头FOV;
		dangoGlobalConfig.MovingCameraCurve = CurveUtils.CreateCurveByStruct(configAsset.跳跃中镜头曲线);
		Enumerator<TEnumAsByte<EDangoPerformType>, SDangoPerformData> enumerator = configAsset.动作表现.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val2, sDangoPerformData2) = enumerator.Current;
				if ((UnrealScriptStructProxy)(object)sDangoPerformData2 == (UnrealScriptStructProxy)null)
				{
					continue;
				}
				DangoPerformConfig dangoPerformConfig = new DangoPerformConfig();
				dangoPerformConfig.ActionType = TEnumAsByte<EDangoActionPerformType>.op_Implicit(sDangoPerformData2.动画类型);
				dangoPerformConfig.ActionTargetType = TEnumAsByte<EDangoActionTargetType>.op_Implicit(sDangoPerformData2.动画目标类型);
				dangoPerformConfig.RecursionActionType = TEnumAsByte<EDangoActionPerformType>.op_Implicit(sDangoPerformData2.堆叠上方团子动画类型);
				dangoPerformConfig.Duration = sDangoPerformData2.持续时间;
				Enumerator<SDangoPerformEffectData> enumerator2 = sDangoPerformData2.特效列表.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						SDangoPerformEffectData current = enumerator2.Current;
						DangoPerformEffectConfig dangoPerformEffectConfig = new DangoPerformEffectConfig();
						dangoPerformEffectConfig.EffectPath = ((FSoftObjectPtr)current.特效路径).ToAssetPathName();
						dangoPerformEffectConfig.PerformLocationType = TEnumAsByte<EDangoPerformLocationType>.op_Implicit(current.特效位置类型);
						Vector locationOffset = dangoPerformEffectConfig.LocationOffset;
						FVector 位置偏移 = current.位置偏移;
						locationOffset.FromUeVector(ref 位置偏移);
						dangoPerformEffectConfig.DelayTime = current.释放延迟时间;
						if (!FNameUtil.IsNothing(current.骨骼名称))
						{
							dangoPerformEffectConfig.AttachSocket = current.骨骼名称;
						}
						dangoPerformConfig.EffectConfigList.Add(dangoPerformEffectConfig);
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
				dangoGlobalConfig.PerformConfigMap.Add(TEnumAsByte<EDangoPerformType>.op_Implicit(val2), dangoPerformConfig);
			}
			return dangoGlobalConfig;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public DangoPerformConfig? GetPerformConfig(EDangoPerformType type)
	{
		return PerformConfigMap.GetValueOrDefault(type);
	}
}
