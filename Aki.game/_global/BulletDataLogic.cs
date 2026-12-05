using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataLogic
{
	public readonly BulletLogicType_C? Data;

	private string? ComponentNameInternal;

	private bool ComponentNameInit;

	private EBulletHitDirectionType? HitDirectionTypeInternal;

	private bool? DestroyOnHitCharacterInternal;

	private bool? DestroyOnHitObstacleInternal;

	private Nullable ProfileNameInternal;

	private bool ProfileNameInit;

	private EBulletType? TypeInternal;

	private bool? InteractWithWaterInternal;

	private bool? InteractWithAirWallInternal;

	private int? ReboundChannelInternal;

	private bool? CanCounterAttackInternal;

	private bool? CounterAttackIgnoreAngleInternal;

	private bool? CounterAttackIgnoreDistanceInternal;

	private bool? CanBreakWindupAttackInternal;

	private bool? CanVisionCounterAttackInternal;

	private bool? CanDodgeInternal;

	private bool? DestroyOnCountZeroInternal;

	private int[]? PresentTagIdsInternal;

	private bool PresetTagInit;

	private bool? IgnoreWaterInternal;

	private bool? DestroyOnFrozenInternal;

	public string ComponentName
	{
		get
		{
			if (!ComponentNameInit)
			{
				ComponentNameInit = true;
				ComponentNameInternal = Data.只碰撞胶囊体;
			}
			return ComponentNameInternal;
		}
	}

	public EBulletHitDirectionType HitDirectionType
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!HitDirectionTypeInternal.HasValue)
			{
				HitDirectionTypeInternal = (EBulletHitDirectionType)TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletHitDirectionType>.op_Implicit(Data.子弹受击类型角度判断);
			}
			return HitDirectionTypeInternal.Value;
		}
	}

	public bool DestroyOnHitCharacter
	{
		get
		{
			if (!DestroyOnHitCharacterInternal.HasValue)
			{
				DestroyOnHitCharacterInternal = Data.子弹碰撞单位销毁;
			}
			return DestroyOnHitCharacterInternal.Value;
		}
	}

	public bool DestroyOnHitObstacle
	{
		get
		{
			if (!DestroyOnHitObstacleInternal.HasValue)
			{
				DestroyOnHitObstacleInternal = Data.子弹碰撞障碍销毁;
			}
			return DestroyOnHitObstacleInternal.Value;
		}
	}

	public FName ProfileName
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!ProfileNameInit)
			{
				ProfileNameInit = true;
				ProfileNameInternal = Data.子弹碰撞预设;
			}
			return ProfileNameInternal.Value;
		}
	}

	public EBulletType Type
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!TypeInternal.HasValue)
			{
				TypeInternal = (EBulletType)TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletType>.op_Implicit(Data.子弹类型);
			}
			return TypeInternal.Value;
		}
	}

	public bool InteractWithWater
	{
		get
		{
			if (!InteractWithWaterInternal.HasValue)
			{
				InteractWithWaterInternal = Data.开启水面交互;
			}
			return InteractWithWaterInternal.Value;
		}
	}

	public bool InteractWithAirWall
	{
		get
		{
			if (!InteractWithAirWallInternal.HasValue)
			{
				InteractWithAirWallInternal = Data.开启空气墙交互;
			}
			return InteractWithAirWallInternal.Value;
		}
	}

	public int ReboundChannel
	{
		get
		{
			if (!ReboundChannelInternal.HasValue)
			{
				ReboundChannelInternal = Data.弹反通道;
			}
			return ReboundChannelInternal.Value;
		}
	}

	public bool CanCounterAttack
	{
		get
		{
			if (!CanCounterAttackInternal.HasValue)
			{
				CanCounterAttackInternal = Data.是否可以触发拼刀;
			}
			return CanCounterAttackInternal.Value;
		}
	}

	public bool CounterAttackIgnoreAngle
	{
		get
		{
			if (!CounterAttackIgnoreAngleInternal.HasValue)
			{
				CounterAttackIgnoreAngleInternal = Data.拼刀忽略角度;
			}
			return CounterAttackIgnoreAngleInternal.Value;
		}
	}

	public bool CounterAttackIgnoreDist
	{
		get
		{
			if (!CounterAttackIgnoreDistanceInternal.HasValue)
			{
				CounterAttackIgnoreDistanceInternal = Data.拼刀忽略距离;
			}
			return CounterAttackIgnoreDistanceInternal.Value;
		}
	}

	public bool CanBreakWindupAttack
	{
		get
		{
			if (!CanBreakWindupAttackInternal.HasValue)
			{
				CanBreakWindupAttackInternal = Data.触发前摇拼刀;
			}
			return CanBreakWindupAttackInternal.Value;
		}
	}

	public bool CanVisionCounterAttack
	{
		get
		{
			if (!CanVisionCounterAttackInternal.HasValue)
			{
				CanVisionCounterAttackInternal = Data.是否可以触发对策;
			}
			return CanVisionCounterAttackInternal.Value;
		}
	}

	public bool CanDodge
	{
		get
		{
			if (!CanDodgeInternal.HasValue)
			{
				CanDodgeInternal = Data.是否可以触发极限闪避;
			}
			return CanDodgeInternal.Value;
		}
	}

	public bool DestroyOnCountZero
	{
		get
		{
			if (!DestroyOnCountZeroInternal.HasValue)
			{
				DestroyOnCountZeroInternal = Data.次数为0时销毁;
			}
			return DestroyOnCountZeroInternal.Value;
		}
	}

	public int[] PresentTagIds
	{
		get
		{
			InitPresetTag();
			return PresentTagIdsInternal;
		}
	}

	public bool IgnoreWater
	{
		get
		{
			if (!IgnoreWaterInternal.HasValue)
			{
				IgnoreWaterInternal = Data.忽略水体;
			}
			return IgnoreWaterInternal.Value;
		}
	}

	public bool DestroyOnFrozen
	{
		get
		{
			if (!DestroyOnFrozenInternal.HasValue)
			{
				DestroyOnFrozenInternal = Data.冰冻时销毁;
			}
			return DestroyOnFrozenInternal.Value;
		}
	}

	private void InitPresetTag()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (PresetTagInit)
		{
			return;
		}
		PresetTagInit = true;
		List<int> list = new List<int>();
		TArray<FGameplayTag> gameplayTags = Data.预设标签.GameplayTags;
		int num = gameplayTags.Num();
		for (int i = 0; i < num; i++)
		{
			if (gameplayTags.IsValidIndex(i))
			{
				FGameplayTag val = gameplayTags.Get(i);
				if (!val.TagName.IsNone())
				{
					list.Add(GameplayTagExtensions.TagId(val));
				}
			}
		}
		PresentTagIdsInternal = list.ToArray();
	}

	public BulletDataLogic(TSoftObjectPtr<BulletLogicType_C> data)
	{
		string text = ((FSoftObjectPtr)data).ToAssetPathName();
		Data = ResourceSystem.Instance.Load<BulletLogicType_C>(text, "js_undefined");
		_ = Data;
	}

	public void Preload()
	{
		InitPresetTag();
	}
}
