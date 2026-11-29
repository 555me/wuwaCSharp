using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataMove
{
	private readonly SReBulletDataMove Data;

	private EInitialVelocityDirection? InitVelocityDirStandardInternal;

	private bool? InitVelocityKeepUpInternal;

	private string? InitVelocityDirParamInternal;

	private Rotator? InitVelocityRotInternal;

	private Vector? InitVelocityDirRandomInternal;

	private float? UpDownAngleLimitInternal;

	private EBulletFollowType? FollowTypeInternal;

	private bool? IsLockScaleInternal;

	private bool? IsDetachOnSkillEndInternal;

	private float? SpeedInternal;

	private UCurveFloat? SpeedCurveInternal;

	private bool SpeedCurveInit;

	private Vector? FollowSkeletonRotLimitInternal;

	private Vector[]? TrackParamsInternal;

	private UCurveVector[]? TrackCurvesInternal;

	private EBulletTarget? TrackTargetInternal;

	private string? TrackTargetBlackboardKeyInternal;

	private EMoveTrajectory? TrajectoryInternal;

	private Nullable BoneNameInternal;

	private string? BoneNameStringInternal;

	private string? SkeletonComponentNameInternal;

	private Dictionary<EBulletBeginVelocityLimit, float>? BeginVelocityLimitMapInternal;

	private EBulletDestOffset? DestOffsetForwardInternal;

	private Vector? DestOffsetInternal;

	private string? TrackTargetBoneInternal;

	private bool? DestroyOnReachDestInternal;

	public EInitialVelocityDirection InitVelocityDirStandard
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!InitVelocityDirStandardInternal.HasValue)
			{
				InitVelocityDirStandardInternal = TEnumAsByte<EInitialVelocityDirection>.op_Implicit(Data.出生初速度方向基准);
			}
			return InitVelocityDirStandardInternal.Value;
		}
	}

	public bool InitVelocityKeepUp
	{
		get
		{
			if (!InitVelocityKeepUpInternal.HasValue)
			{
				InitVelocityKeepUpInternal = Data.初速度仅Z轴朝向;
			}
			return InitVelocityKeepUpInternal.Value;
		}
	}

	public string InitVelocityDirParam
	{
		get
		{
			if (InitVelocityDirParamInternal == null)
			{
				InitVelocityDirParamInternal = Data.出生初速度方向基准参数;
			}
			return InitVelocityDirParamInternal;
		}
	}

	public Rotator InitVelocityRot
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (InitVelocityRotInternal == null)
			{
				InitVelocityRotInternal = Rotator.Create((IRotator)(object)Data.初速度偏移方向);
			}
			return InitVelocityRotInternal;
		}
	}

	public Vector InitVelocityDirRandom
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (InitVelocityDirRandomInternal == null)
			{
				InitVelocityDirRandomInternal = Vector.Create((IVector)(object)Data.初速度方向随机);
			}
			return InitVelocityDirRandomInternal;
		}
	}

	public float UpDownAngleLimit
	{
		get
		{
			if (!UpDownAngleLimitInternal.HasValue)
			{
				UpDownAngleLimitInternal = Data.发射上下角度限制;
			}
			return UpDownAngleLimitInternal.Value;
		}
	}

	public EBulletFollowType FollowType
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!FollowTypeInternal.HasValue)
			{
				FollowTypeInternal = TEnumAsByte<EBulletFollowType>.op_Implicit(Data.子弹跟随类型);
			}
			return FollowTypeInternal.Value;
		}
	}

	public bool IsLockScale
	{
		get
		{
			if (!IsLockScaleInternal.HasValue)
			{
				IsLockScaleInternal = Data.是否锁定缩放;
			}
			return IsLockScaleInternal.Value;
		}
	}

	public bool IsDetachOnSkillEnd
	{
		get
		{
			if (!IsDetachOnSkillEndInternal.HasValue)
			{
				IsDetachOnSkillEndInternal = Data.技能结束解除跟随骨骼;
			}
			return IsDetachOnSkillEndInternal.Value;
		}
	}

	public float Speed
	{
		get
		{
			if (!SpeedInternal.HasValue)
			{
				SpeedInternal = Data.移动速度;
			}
			return SpeedInternal.Value;
		}
	}

	public UCurveFloat SpeedCurve
	{
		get
		{
			if (!SpeedCurveInit)
			{
				SpeedCurveInit = true;
				SpeedCurveInternal = Data.移动速度曲线;
			}
			return SpeedCurveInternal;
		}
	}

	public Vector FollowSkeletonRotLimit
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (FollowSkeletonRotLimitInternal == null)
			{
				FollowSkeletonRotLimitInternal = Vector.Create((IVector)(object)Data.跟随骨骼限制旋转);
			}
			return FollowSkeletonRotLimitInternal;
		}
	}

	public Vector[] TrackParams
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			if (TrackParamsInternal == null)
			{
				TArray<FVector> 运动轨迹参数数据 = Data.运动轨迹参数数据;
				int num = 运动轨迹参数数据.Num();
				TrackParamsInternal = new Vector[num];
				for (int i = 0; i < num; i++)
				{
					FVector val = 运动轨迹参数数据.Get(i);
					TrackParamsInternal[i] = Vector.Create((IVector)(object)val);
				}
			}
			return TrackParamsInternal;
		}
	}

	public UCurveVector[] TrackCurves
	{
		get
		{
			if (TrackCurvesInternal == null)
			{
				TArray<UCurveVector> 运动轨迹参数曲线 = Data.运动轨迹参数曲线;
				int num = 运动轨迹参数曲线.Num();
				TrackCurvesInternal = new UCurveVector[num];
				for (int i = 0; i < num; i++)
				{
					TrackCurvesInternal[i] = 运动轨迹参数曲线.Get(i);
				}
			}
			return TrackCurvesInternal;
		}
	}

	public EBulletTarget TrackTarget
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!TrackTargetInternal.HasValue)
			{
				TrackTargetInternal = (EBulletTarget)TEnumAsByte<EBulletTarget>.op_Implicit(Data.运动轨迹参数目标);
			}
			return TrackTargetInternal.Value;
		}
	}

	public string TrackTargetBlackboardKey
	{
		get
		{
			if (TrackTargetBlackboardKeyInternal == null)
			{
				TrackTargetBlackboardKeyInternal = Data.运动轨迹目标黑板Key值;
			}
			return TrackTargetBlackboardKeyInternal;
		}
	}

	public EMoveTrajectory Trajectory
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!TrajectoryInternal.HasValue)
			{
				TrajectoryInternal = (EMoveTrajectory)TEnumAsByte<EMoveTrajectory>.op_Implicit(Data.运动轨迹类型);
			}
			return TrajectoryInternal.Value;
		}
	}

	public FName BoneName
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!BoneNameInternal.HasValue)
			{
				BoneNameInternal = Data.骨骼名字;
			}
			return BoneNameInternal.Value;
		}
	}

	public string BoneNameString
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (BoneNameStringInternal == null)
			{
				BoneNameStringInternal = ((object)BoneName/*cast due to constrained. prefix*/).ToString();
			}
			return BoneNameStringInternal;
		}
	}

	public string SkeletonComponentName
	{
		get
		{
			if (SkeletonComponentNameInternal == null)
			{
				SkeletonComponentNameInternal = Data.骨骼网格体名字;
			}
			return SkeletonComponentNameInternal;
		}
	}

	public Dictionary<EBulletBeginVelocityLimit, float> BeginVelocityLimitMap
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if (BeginVelocityLimitMapInternal == null)
			{
				TMap<TEnumAsByte<EBulletBeginVelocityLimit>, float> 初速度角度限制 = Data.初速度角度限制;
				BeginVelocityLimitMapInternal = new Dictionary<EBulletBeginVelocityLimit, float>();
				Enumerator<TEnumAsByte<EBulletBeginVelocityLimit>, float> enumerator = 初速度角度限制.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						var (val2, value) = enumerator.Current;
						BeginVelocityLimitMapInternal.Add(TEnumAsByte<EBulletBeginVelocityLimit>.op_Implicit(val2), value);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			return BeginVelocityLimitMapInternal;
		}
	}

	public EBulletDestOffset DestOffsetForward
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!DestOffsetForwardInternal.HasValue)
			{
				DestOffsetForwardInternal = TEnumAsByte<EBulletDestOffset>.op_Implicit(Data.终点偏移基准朝向);
			}
			return DestOffsetForwardInternal.Value;
		}
	}

	public Vector DestOffset
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (DestOffsetInternal == null)
			{
				DestOffsetInternal = Vector.Create((IVector)(object)Data.终点偏移);
			}
			return DestOffsetInternal;
		}
	}

	public string TrackTargetBone
	{
		get
		{
			if (TrackTargetBoneInternal == null)
			{
				TrackTargetBoneInternal = Data.运动轨迹目标骨骼;
			}
			return TrackTargetBoneInternal;
		}
	}

	public bool DestroyOnReachDest
	{
		get
		{
			if (!DestroyOnReachDestInternal.HasValue)
			{
				DestroyOnReachDestInternal = Data.DestroyOnReachDest;
			}
			return DestroyOnReachDestInternal.Value;
		}
	}

	public BulletDataMove(SReBulletDataMove data)
	{
		Data = data;
	}

	public bool Preload()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		_ = InitVelocityDirStandard;
		_ = InitVelocityDirParam;
		_ = InitVelocityRot;
		_ = FollowType;
		_ = Speed;
		_ = SpeedCurve;
		_ = TrackParams;
		_ = TrackCurves;
		_ = TrackTarget;
		_ = Trajectory;
		_ = BoneName;
		_ = SkeletonComponentName;
		_ = UpDownAngleLimit;
		_ = IsLockScale;
		_ = BeginVelocityLimitMap;
		return true;
	}
}
