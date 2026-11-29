using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

public static class GrapplingHookPointDefine
{
	public const int HOOK_VISION_ID = 1001;

	public const int HOOK_MAX_SPEED = 3500;

	[StaticVariableRuleIgnore]
	public static readonly HashSet<int> UpdateTargetSkillIds = new HashSet<int>
	{
		1208713, 100020, 100021, 100022, 200004, 50170004, 501700042, 501700043, 501700044, 501700045,
		50170001, 501700011, 50180004, 210130, 100024, 200006, 5021005, 5021008, 5021009, 210032,
		210033, 210034, 210041, 800006, 210044, 5054010, 5045008, 210063, 71014501, 71014502
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EHookPointState, int> HookPointStateToTagMap = new Dictionary<EHookPointState, int>
	{
		{
			EHookPointState.Normal,
			GameplayTagDefine.EGameplayTagId["关卡.定点钩锁.常态"]
		},
		{
			EHookPointState.Interactive,
			GameplayTagDefine.EGameplayTagId["关卡.定点钩锁.可交互"]
		},
		{
			EHookPointState.NonInteractive,
			GameplayTagDefine.EGameplayTagId["关卡.定点钩锁.不可交互"]
		},
		{
			EHookPointState.Interacting,
			GameplayTagDefine.EGameplayTagId["关卡.定点钩锁.交互中"]
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EHookInteractType, int> NormalHookTagMap = new Dictionary<EHookInteractType, int>
	{
		{
			(EHookInteractType)0,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.定点钩索可用"]
		},
		{
			(EHookInteractType)2,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.岁光钩索可用"]
		},
		{
			(EHookInteractType)9,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.飞雷神可用"]
		},
		{
			(EHookInteractType)3,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.风筝钩索可用"]
		},
		{
			(EHookInteractType)4,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大布偶.跳跃可用"]
		},
		{
			(EHookInteractType)5,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大布偶.攀爬可用"]
		},
		{
			(EHookInteractType)1,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.移动钩锁可用"]
		},
		{
			(EHookInteractType)6,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.古英雄铠.变身可用标识"]
		},
		{
			(EHookInteractType)7,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.古英雄铠.变身可用标识"]
		},
		{
			(EHookInteractType)8,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.重力钩锁.可用"]
		},
		{
			(EHookInteractType)10,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.铁驭投掷.可用"]
		},
		{
			(EHookInteractType)12,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.索道.可用"]
		},
		{
			(EHookInteractType)14,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.定点钩索可用"]
		},
		{
			(EHookInteractType)11,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.日灵交互启动器.可用"]
		},
		{
			(EHookInteractType)15,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.空间站能量核心.可用"]
		},
		{
			(EHookInteractType)16,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.摩托弹射机关可用"]
		},
		{
			(EHookInteractType)17,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.小狐狸.跳跃可用"]
		},
		{
			(EHookInteractType)18,
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.水匣大武器可用"]
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EHookInteractType, int[]> MultipurposeHookTagMap = new Dictionary<EHookInteractType, int[]>
	{
		{
			(EHookInteractType)0,
			new int[2]
			{
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.定点钩索可用"],
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.摩托车.定点钩锁.可用"]
			}
		},
		{
			(EHookInteractType)12,
			new int[2]
			{
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.索道.可用"],
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.摩托车.索道.可用"]
			}
		},
		{
			(EHookInteractType)10,
			new int[2]
			{
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.铁驭投掷.可用"],
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.摩托车.铁驭投掷.可用"]
			}
		},
		{
			(EHookInteractType)14,
			new int[2]
			{
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.定点钩索可用"],
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.摩托车.拉取采集物.可用"]
			}
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly HashSet<EHookInteractType> MotorcycleDetectableHookType = new HashSet<EHookInteractType>
	{
		(EHookInteractType)12,
		(EHookInteractType)10,
		(EHookInteractType)14,
		(EHookInteractType)13
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EHookInteractType, Func<HookLockPoint?, bool>> MotorcycleDetectableHookCondition = new Dictionary<EHookInteractType, Func<HookLockPoint, bool>> { 
	{
		(EHookInteractType)3,
		(HookLockPoint? config) =>
		{
			if (config == null)
			{
				return false;
			}
			IMotorHookConfig motorHookConfig = config.MotorHookConfig;
			return ((motorHookConfig != null) ? motorHookConfig.AutoExit : ((bool?)null)) == true;
		}
	} };

	public static bool IsLegacyFixedPointHook(Nullable hookType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return hookType == (Nullable)0;
	}
}
