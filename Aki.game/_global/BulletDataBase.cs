using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataBase
{
	private readonly SReBulletDataBase Data;

	private bool? IgnoreGradientInternal;

	private Vector? CenterOffsetInternal;

	private long? DamageIdInternal;

	private bool InitedMultiDamageId;

	private long[]? MultiDamageIdInternal;

	private bool? EnablePartHitAudioInternal;

	private bool? IntervalAfterHitInternal;

	private float? IntervalInternal;

	private bool? ShareCounterInternal;

	private Vector? BornPositionInternal;

	private EPositionStandard? BornPositionStandardInternal;

	private Vector? BornPositionRandomInternal;

	private Vector? SizeInternal;

	public bool IsOversizeForTrace;

	private Rotator? RotatorInternal;

	private int? VictimCountInternal;

	private int HitConditionTagIdInternal;

	private bool HitConditionTagInit;

	private int? HitTypeInternal;

	private bool DaHitTypePresetInit;

	private FName DaHitTypePresetInternal = FName.NAME_None;

	public int? BulletCamp;

	private EBulletRelativeDir? RelativeDirectionInternal;

	private EBulletShape? ShapeInternal;

	private Rotator? AttackDirectionInternal;

	private int TagIdInternal;

	private bool TagInit;

	private int[]? BornRequireTagIdsInternal;

	private int[]? BornForbidTagIdsInternal;

	private bool BornTagInit;

	private bool HitEffectWeaknessInit;

	private Nullable HitEffectWeaknessInternal;

	private bool MultiHitEffectWeaknessInit;

	private FName[]? MultiHitEffectWeaknessInternal;

	private int? HitCountMaxInternal;

	private bool? DestroyOnSkillEndInternal;

	private float? DurationInternal;

	private bool BlackboardKeyInit;

	private string? BlackboardKeyInternal;

	private bool? ContinuesCollisionInternal;

	private bool? StickGroundInternal;

	private bool? StickWaterInternal;

	private bool? NotFollowMovePlatformInternal;

	private float? StickTraceLenInternal;

	private float? StickGroundAngleLimitInternal;

	private int? HitCountPerVictimInternal;

	private Dictionary<EBulletBaseSpecificParam, string>? SpecialParamsInternal;

	private float? CollisionActiveDelayInternal;

	private float? CollisionActiveDurationInternal;

	private EBulletSyncTypeTs? SyncTypeInternal;

	private bool BeHitEffectInit;

	private Nullable BeHitEffectInternal;

	private bool MultiBeHitEffectInit;

	private FName[]? MultiBeHitEffectInternal;

	private Vector? BornDistLimitInternal;

	private int BanHitTagIdInternal;

	private bool BanHitTagInit;

	private bool? DebugShowProgressInternal;

	private bool? BigRangeHitSceneItemInternal;

	private int? HitActorTypeInternal;

	private int? BigRangeSearchTypeInternal;

	private bool? IsRandomVictimInternal;

	public bool IgnoreGradient
	{
		get
		{
			if (!IgnoreGradientInternal.HasValue)
			{
				IgnoreGradientInternal = Data.不适配坡度;
			}
			return IgnoreGradientInternal.Value;
		}
	}

	public Vector CenterOffset
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (CenterOffsetInternal == null)
			{
				CenterOffsetInternal = Vector.Create((IVector)(object)Data.中心位置偏移);
			}
			return CenterOffsetInternal;
		}
	}

	public long DamageId
	{
		get
		{
			if (!DamageIdInternal.HasValue)
			{
				DamageIdInternal = Data.伤害ID;
			}
			return DamageIdInternal.Value;
		}
	}

	public long[]? MultiDamageId
	{
		get
		{
			if (!InitedMultiDamageId)
			{
				InitedMultiDamageId = true;
				TArray<long> 多伤害ID = Data.多伤害ID;
				int num = 多伤害ID.Num();
				if (num > 0)
				{
					MultiDamageIdInternal = new long[num];
					for (int i = 0; i < num; i++)
					{
						MultiDamageIdInternal[i] = 多伤害ID.Get(i);
					}
				}
			}
			return MultiDamageIdInternal;
		}
	}

	public bool EnablePartHitAudio
	{
		get
		{
			if (!EnablePartHitAudioInternal.HasValue)
			{
				EnablePartHitAudioInternal = Data.是否响应材质受击音效;
			}
			return EnablePartHitAudioInternal.Value;
		}
	}

	public bool IntervalAfterHit
	{
		get
		{
			if (!IntervalAfterHitInternal.HasValue)
			{
				IntervalAfterHitInternal = Data.作用间隔基于个体;
			}
			return IntervalAfterHitInternal.Value;
		}
	}

	public float Interval
	{
		get
		{
			if (!IntervalInternal.HasValue)
			{
				IntervalInternal = Data.作用间隔;
			}
			return IntervalInternal.Value;
		}
	}

	public bool ShareCounter
	{
		get
		{
			if (!ShareCounterInternal.HasValue)
			{
				ShareCounterInternal = Data.共享父子弹次数;
			}
			return ShareCounterInternal.Value;
		}
	}

	public Vector BornPosition
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (BornPositionInternal == null)
			{
				BornPositionInternal = Vector.Create((IVector)(object)Data.出生位置偏移);
			}
			return BornPositionInternal;
		}
	}

	public EPositionStandard BornPositionStandard
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!BornPositionStandardInternal.HasValue)
			{
				BornPositionStandardInternal = (EPositionStandard)TEnumAsByte<EPositionStandard>.op_Implicit(Data.出生位置基准);
			}
			return BornPositionStandardInternal.Value;
		}
	}

	public Vector BornPositionRandom
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (BornPositionRandomInternal == null)
			{
				BornPositionRandomInternal = Vector.Create((IVector)(object)Data.出生位置随机);
			}
			return BornPositionRandomInternal;
		}
	}

	public Vector Size
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (SizeInternal == null)
			{
				SizeInternal = Vector.Create((IVector)(object)Data.初始大小);
			}
			return SizeInternal;
		}
	}

	public Rotator Rotator
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (RotatorInternal == null)
			{
				RotatorInternal = Rotator.Create((IRotator)(object)Data.初始旋转);
			}
			return RotatorInternal;
		}
	}

	public int VictimCount
	{
		get
		{
			if (!VictimCountInternal.HasValue)
			{
				VictimCountInternal = Data.命中个数;
			}
			return VictimCountInternal.Value;
		}
	}

	public int HitConditionTagId
	{
		get
		{
			InitHitConditionTag();
			return HitConditionTagIdInternal;
		}
	}

	public int HitType
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!HitTypeInternal.HasValue)
			{
				HitTypeInternal = TEnumAsByte<EHitType>.op_Implicit(Data.命中判定类型);
			}
			return HitTypeInternal.Value;
		}
	}

	public FName DaHitTypePreset
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			InitBulletCamp();
			return DaHitTypePresetInternal;
		}
	}

	public EBulletRelativeDir RelativeDirection
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!RelativeDirectionInternal.HasValue)
			{
				RelativeDirectionInternal = (EBulletRelativeDir)TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletRelativeDir>.op_Implicit(Data.子弹受击方向);
			}
			return RelativeDirectionInternal.Value;
		}
	}

	public EBulletShape Shape
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!ShapeInternal.HasValue)
			{
				ShapeInternal = (EBulletShape)TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletShape>.op_Implicit(Data.子弹形状);
			}
			return ShapeInternal.Value;
		}
	}

	public Rotator AttackDirection
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (AttackDirectionInternal == null)
			{
				AttackDirectionInternal = Rotator.Create((IRotator)(object)Data.子弹攻击方向);
			}
			return AttackDirectionInternal;
		}
	}

	public int TagId
	{
		get
		{
			InitTag();
			return TagIdInternal;
		}
	}

	public int[] BornRequireTagIds
	{
		get
		{
			InitBornTag();
			return BornRequireTagIdsInternal;
		}
	}

	public int[] BornForbidTagIds
	{
		get
		{
			InitBornTag();
			return BornForbidTagIdsInternal;
		}
	}

	public FName HitEffectWeakness
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!HitEffectWeaknessInit)
			{
				HitEffectWeaknessInit = true;
				HitEffectWeaknessInternal = Data.弱点被击效果;
			}
			return HitEffectWeaknessInternal.Value;
		}
	}

	public FName[]? MultiHitEffectWeakness
	{
		get
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			if (!MultiHitEffectWeaknessInit)
			{
				MultiHitEffectWeaknessInit = true;
				TArray<FName> 多弱点被击效果 = Data.多弱点被击效果;
				int num = 多弱点被击效果.Num();
				if (num > 0)
				{
					MultiHitEffectWeaknessInternal = new FName[num];
					for (int i = 0; i < num; i++)
					{
						MultiHitEffectWeaknessInternal[i] = 多弱点被击效果.Get(i);
					}
				}
			}
			return MultiHitEffectWeaknessInternal;
		}
	}

	public int HitCountMax
	{
		get
		{
			if (!HitCountMaxInternal.HasValue)
			{
				HitCountMaxInternal = Data.总作用次数限制;
			}
			return HitCountMaxInternal.Value;
		}
	}

	public bool DestroyOnSkillEnd
	{
		get
		{
			if (!DestroyOnSkillEndInternal.HasValue)
			{
				DestroyOnSkillEndInternal = Data.技能结束是否销毁子弹;
			}
			return DestroyOnSkillEndInternal.Value;
		}
	}

	public float Duration
	{
		get
		{
			if (!DurationInternal.HasValue)
			{
				DurationInternal = Data.持续时间;
			}
			return DurationInternal.Value;
		}
	}

	public string BlackboardKey
	{
		get
		{
			if (!BlackboardKeyInit)
			{
				BlackboardKeyInit = true;
				BlackboardKeyInternal = Data.攻击者黑板Key值;
			}
			return BlackboardKeyInternal;
		}
	}

	public bool ContinuesCollision
	{
		get
		{
			if (!ContinuesCollisionInternal.HasValue)
			{
				ContinuesCollisionInternal = Data.是否持续碰撞;
			}
			return ContinuesCollisionInternal.Value;
		}
	}

	public bool StickGround
	{
		get
		{
			if (!StickGroundInternal.HasValue)
			{
				StickGroundInternal = Data.是否贴地子弹;
			}
			return StickGroundInternal.Value;
		}
	}

	public bool StickWater
	{
		get
		{
			if (!StickWaterInternal.HasValue)
			{
				StickWaterInternal = Data.是否贴水面;
			}
			return StickWaterInternal.Value;
		}
	}

	public bool NotFollowMovePlatform
	{
		get
		{
			if (!NotFollowMovePlatformInternal.HasValue)
			{
				NotFollowMovePlatformInternal = Data.不跟随移动平台;
			}
			return NotFollowMovePlatformInternal.Value;
		}
	}

	public float StickTraceLen
	{
		get
		{
			if (!StickTraceLenInternal.HasValue)
			{
				StickTraceLenInternal = Data.贴地探测距离;
			}
			return StickTraceLenInternal.Value;
		}
	}

	public float StickGroundAngleLimit
	{
		get
		{
			if (!StickGroundAngleLimitInternal.HasValue)
			{
				StickGroundAngleLimitInternal = Data.贴地角度限制;
			}
			return StickGroundAngleLimitInternal.Value;
		}
	}

	public int HitCountPerVictim
	{
		get
		{
			if (!HitCountPerVictimInternal.HasValue)
			{
				HitCountPerVictimInternal = Data.每个单位总作用次数;
			}
			return HitCountPerVictimInternal.Value;
		}
	}

	public Dictionary<EBulletBaseSpecificParam, string> SpecialParams
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if (SpecialParamsInternal == null)
			{
				SpecialParamsInternal = new Dictionary<EBulletBaseSpecificParam, string>();
				Enumerator<TEnumAsByte<EBulletBaseSpecificParam>, string> enumerator = Data.特殊参数.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						var (val2, value) = enumerator.Current;
						SpecialParamsInternal.Add(TEnumAsByte<EBulletBaseSpecificParam>.op_Implicit(val2), value);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			return SpecialParamsInternal;
		}
	}

	public float CollisionActiveDelay
	{
		get
		{
			if (!CollisionActiveDelayInternal.HasValue)
			{
				CollisionActiveDelayInternal = Data.碰撞判定延迟;
			}
			return CollisionActiveDelayInternal.Value;
		}
	}

	public float CollisionActiveDuration
	{
		get
		{
			if (!CollisionActiveDurationInternal.HasValue)
			{
				CollisionActiveDurationInternal = Data.碰撞判定时长;
			}
			return CollisionActiveDurationInternal.Value;
		}
	}

	public EBulletSyncTypeTs SyncType
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!SyncTypeInternal.HasValue)
			{
				SyncTypeInternal = (EBulletSyncTypeTs)TEnumAsByte<AkiClient.Game.Aki.Core.Fight.EBulletSyncType>.op_Implicit(Data.网络同步类型);
			}
			return SyncTypeInternal.Value;
		}
	}

	public FName BeHitEffect
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!BeHitEffectInit)
			{
				BeHitEffectInit = true;
				BeHitEffectInternal = Data.被击效果;
			}
			return BeHitEffectInternal.Value;
		}
	}

	public FName[]? MultiBeHitEffect
	{
		get
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			if (!MultiBeHitEffectInit)
			{
				MultiBeHitEffectInit = true;
				TArray<FName> 多被击效果 = Data.多被击效果;
				int num = 多被击效果.Num();
				if (num > 0)
				{
					MultiBeHitEffectInternal = new FName[num];
					for (int i = 0; i < num; i++)
					{
						MultiBeHitEffectInternal[i] = 多被击效果.Get(i);
					}
				}
			}
			return MultiBeHitEffectInternal;
		}
	}

	public Vector BornDistLimit
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (BornDistLimitInternal == null)
			{
				BornDistLimitInternal = Vector.Create((IVector)(object)Data.限制生成距离);
			}
			return BornDistLimitInternal;
		}
	}

	public int BanHitTagId
	{
		get
		{
			InitBanHitTag();
			return BanHitTagIdInternal;
		}
	}

	public bool DebugShowProgress
	{
		get
		{
			if (!DebugShowProgressInternal.HasValue)
			{
				DebugShowProgressInternal = Data.Debug显示子弹进度;
			}
			return DebugShowProgressInternal.Value;
		}
	}

	public bool BigRangeHitSceneItem
	{
		get
		{
			if (!BigRangeHitSceneItemInternal.HasValue)
			{
				BigRangeHitSceneItemInternal = Data.大范围子弹对场景物件生效;
			}
			return BigRangeHitSceneItemInternal.Value;
		}
	}

	public int HitActorType
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!HitActorTypeInternal.HasValue)
			{
				HitActorTypeInternal = TEnumAsByte<EHitActorType>.op_Implicit(Data.命中实体类型);
			}
			return HitActorTypeInternal.Value;
		}
	}

	public int BigRangeSearchType
	{
		get
		{
			if (!BigRangeSearchTypeInternal.HasValue)
			{
				BigRangeSearchTypeInternal = Data.大范围子弹检测方式;
			}
			return BigRangeSearchTypeInternal.Value;
		}
	}

	public bool IsRandomVictim
	{
		get
		{
			if (!IsRandomVictimInternal.HasValue)
			{
				IsRandomVictimInternal = Data.IsRandomVictim;
			}
			return IsRandomVictimInternal.Value;
		}
	}

	private void InitHitConditionTag()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!HitConditionTagInit)
		{
			HitConditionTagInit = true;
			FGameplayTag 命中判定Tag = Data.命中判定Tag;
			if (!命中判定Tag.TagName.IsNone())
			{
				HitConditionTagIdInternal = GameplayTagExtensions.TagId(命中判定Tag);
			}
			else
			{
				HitConditionTagIdInternal = 0;
			}
		}
	}

	private void InitBulletCamp()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!DaHitTypePresetInit)
		{
			DaHitTypePresetInit = true;
			DaHitTypePresetInternal = ((FSoftObjectPtr)Data.命中判定类型预设).GetAssetPathName();
			if (DaHitTypePresetInternal != FName.NAME_None)
			{
				BulletCamp = ResourceSystem.Instance.Load<BulletCampType_C>(((object)DaHitTypePresetInternal/*cast due to constrained. prefix*/).ToString(), "js_undefined")?.阵营;
			}
		}
	}

	private void InitTag()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!TagInit)
		{
			TagInit = true;
			FGameplayTag 子弹标签 = Data.子弹标签;
			if (!子弹标签.TagName.IsNone())
			{
				TagIdInternal = GameplayTagExtensions.TagId(子弹标签);
			}
			else
			{
				TagIdInternal = 0;
			}
		}
	}

	private void InitBornTag()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (BornTagInit)
		{
			return;
		}
		BornTagInit = true;
		TArray<FGameplayTag> gameplayTags = Data.子弹禁止生成Tag.GameplayTags;
		int num = gameplayTags.Num();
		if (num > 0)
		{
			BornForbidTagIdsInternal = new int[num];
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				int num3 = GameplayTagExtensions.TagId(gameplayTags.Get(i));
				if (num3 != 0)
				{
					BornForbidTagIdsInternal[num2++] = num3;
				}
			}
			if (num2 < num)
			{
				Array.Resize(ref BornForbidTagIdsInternal, num2);
			}
		}
		TArray<FGameplayTag> gameplayTags2 = Data.子弹允许生成Tag.GameplayTags;
		int num4 = gameplayTags2.Num();
		if (num4 <= 0)
		{
			return;
		}
		BornRequireTagIdsInternal = new int[num4];
		int num5 = 0;
		for (int j = 0; j < num4; j++)
		{
			int num6 = GameplayTagExtensions.TagId(gameplayTags2.Get(j));
			if (num6 != 0)
			{
				BornRequireTagIdsInternal[num5++] = num6;
			}
		}
		if (num5 < num4)
		{
			Array.Resize(ref BornRequireTagIdsInternal, num5);
		}
	}

	private void InitBanHitTag()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!BanHitTagInit)
		{
			BanHitTagInit = true;
			FGameplayTag 禁止命中Tag = Data.禁止命中Tag;
			if (!禁止命中Tag.TagName.IsNone())
			{
				BanHitTagIdInternal = GameplayTagExtensions.TagId(禁止命中Tag);
			}
			else
			{
				BanHitTagIdInternal = 0;
			}
		}
	}

	public BulletDataBase(SReBulletDataBase data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
	}

	public bool Preload()
	{
		InitBulletCamp();
		InitBornTag();
		InitHitConditionTag();
		InitBanHitTag();
		_ = CenterOffset;
		_ = Interval;
		_ = ShareCounter;
		_ = BornPosition;
		_ = BornPositionStandard;
		_ = BornPositionRandom;
		_ = Size;
		_ = Rotator;
		_ = HitType;
		_ = Shape;
		_ = TagId;
		_ = Duration;
		_ = CollisionActiveDelay;
		_ = CollisionActiveDuration;
		_ = SyncType;
		_ = BornDistLimit;
		_ = HitActorType;
		return true;
	}
}
