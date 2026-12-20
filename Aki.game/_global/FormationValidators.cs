using System;
using System.Collections.Generic;
using Aki.Protocol.Summon;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;

public static class FormationValidators
{
	private const string FORBIDDEN_STAT_TIPS = "EditBattleTeamForbitState";

	private const string FORBIDDEN_IN_FIGHT_TIPS = "ForbiddenActionInFight";

	private const string PHANTOM_TEAM_TIPS = "PhantomFormationEnterFormationTip";

	private const string TRIAL_ROLE_LIMIT_PROMPT = "TrialRoleTeamLimit";

	private const int ELEVATOR_BUFF_ID = 90003001;

	public const int FORMATION_ID_NONE = 0;

	[StaticVariableRuleIgnore]
	private static readonly TRuleResult Pass = new TRuleResult
	{
		Pass = true
	};

	[StaticVariableRuleIgnore]
	public static readonly FormationRuleChain CanOpenFormationViewChain = new FormationRuleChain(new Func<TRuleResult>[21]
	{
		RuleFunctionOpen, RuleNotLockByBehaviorTree, RuleNotPhantomTeam, RuleEntityValid, RuleTeamNotDead, RuleTagComponentExists, RuleBuffComponentExists, RuleNotOnVehicle, RuleNotOnMecha, RuleNotInRoleTrial,
		RuleNotInWater, RuleNotInBattleBubble, RuleNotDrowning, RuleNotInAir, RuleNotInFight, RuleNotClimbing, RuleNotPhantomTransformedInAir, RuleCanSwitchRole, RuleNotInElevator, RuleNotWalkingOnWater,
		RuleInBattleGroup
	});

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EOpenViewBlockReason, IBlockReasonEffect> BlockReasonEffects = new Dictionary<EOpenViewBlockReason, IBlockReasonEffect>
	{
		{
			EOpenViewBlockReason.FunctionNotOpen,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,未满足开启条件",
				LogOnly = true
			}
		},
		{
			EOpenViewBlockReason.LockByBehaviorTree,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,行为树锁定中",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.InPhantomTeam,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前编队为声骸编队,无法打开",
				TipsId = "PhantomFormationEnterFormationTip"
			}
		},
		{
			EOpenViewBlockReason.EntityInvalid,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前实体不存在",
				LogOnly = true
			}
		},
		{
			EOpenViewBlockReason.Dead,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前编队已死亡",
				LogOnly = true
			}
		},
		{
			EOpenViewBlockReason.TagComponentMissing,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前实体的 TagComponent 不存在",
				LogOnly = true
			}
		},
		{
			EOpenViewBlockReason.BuffComponentMissing,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前实体的 CharacterBuffComponent 不存在",
				LogOnly = true
			}
		},
		{
			EOpenViewBlockReason.OnVehicle,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色在载具上",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.OnMecha,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前主控为机甲",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.InRoleTrial,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,有试用角色无法打开",
				TipsId = "EditBattleTeamForbitState",
				PromptCode = "TrialRoleTeamLimit"
			}
		},
		{
			EOpenViewBlockReason.InWater,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色正在水中",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.InBattleBubble,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色处于水下战斗区域内部",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.Drowning,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色正在播放溺水",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.InAir,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色处于空中",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.InFight,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色在战斗中",
				TipsId = "ForbiddenActionInFight"
			}
		},
		{
			EOpenViewBlockReason.Climbing,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色处于攀爬中",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.CannotSwitchRole,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色不能切人",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.PhantomTransformedInAir,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色为声骸变身状态且处于空中",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.InElevator,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色在电梯中",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.WalkingOnWater,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,当前角色在水面上行走",
				TipsId = "EditBattleTeamForbitState"
			}
		},
		{
			EOpenViewBlockReason.NotBattleGroup,
			new IBlockReasonEffect
			{
				LogMessage = "打开编队按钮时,在非战斗编队中无法打开",
				LogOnly = true
			}
		}
	};

	private static TRuleResult Fail(EOpenViewBlockReason reason)
	{
		return new TRuleResult
		{
			Pass = false,
			Reason = reason
		};
	}

	private static bool HasTag(int tagId)
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		return ((BaseTagComponent)obj)?.HasTag(tagId) ?? false;
	}

	private static TRuleResult RuleFunctionOpen()
	{
		if (!FunctionModel.Instance.IsOpen(EFunctionType.FormatTeam))
		{
			return Fail(EOpenViewBlockReason.FunctionNotOpen);
		}
		return Pass;
	}

	private static TRuleResult RuleNotLockByBehaviorTree()
	{
		if (!FunctionModel.Instance.IsLockByBehaviorTree(10007))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.LockByBehaviorTree);
	}

	private static TRuleResult RuleNotPhantomTeam()
	{
		if (!SceneTeamModel.Instance.IsPhantomTeam)
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.InPhantomTeam);
	}

	private static TRuleResult RuleEntityValid()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return Fail(EOpenViewBlockReason.EntityInvalid);
		}
		return Pass;
	}

	private static TRuleResult RuleTeamNotDead()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (SceneTeamModel.Instance.GetCurrentGroupLivingState(playerId) != ETeamLivingState.Dead)
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.Dead);
	}

	private static TRuleResult RuleTagComponentExists()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		if (obj == null || !((EntityComponent)obj).Valid)
		{
			return Fail(EOpenViewBlockReason.TagComponentMissing);
		}
		return Pass;
	}

	private static TRuleResult RuleBuffComponentExists()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
		}
		if (obj == null || !((EntityComponent)obj).Valid)
		{
			return Fail(EOpenViewBlockReason.BuffComponentMissing);
		}
		return Pass;
	}

	private static TRuleResult RuleNotOnVehicle()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<RoleDriveVehicleComponent>() : null);
		}
		if (obj == null || !((CharacterDriveVehicleComponent)obj).IsOnVehicle)
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.OnVehicle);
	}

	private static TRuleResult RuleNotOnMecha()
	{
		if (!MechaFunctionUtils.CurrentIsOnMecha())
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.OnMecha);
	}

	private static TRuleResult RuleNotInRoleTrial()
	{
		if (!RoleController.Instance.IsInRoleTrial())
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.InRoleTrial);
	}

	private static TRuleResult RuleNotInWater()
	{
		if (!HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.InWater);
	}

	private static TRuleResult RuleNotInBattleBubble()
	{
		if (!HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.处于区域内部"]))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.InBattleBubble);
	}

	private static TRuleResult RuleNotDrowning()
	{
		if (!HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.Drowning);
	}

	private static TRuleResult RuleNotInAir()
	{
		if (!HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.InAir);
	}

	private static TRuleResult RuleNotInFight()
	{
		if (!HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.InFight);
	}

	private static TRuleResult RuleNotClimbing()
	{
		if (!HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.Climbing);
	}

	private static TRuleResult RuleCanSwitchRole()
	{
		if (!HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.CannotSwitchRole);
	}

	private static TRuleResult RuleNotPhantomTransformedInAir()
	{
		if (!HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"]))
		{
			return Pass;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			return Pass;
		}
		EntityHandle? summonedEntity = PhantomUtil.GetSummonedEntity((Entity)(object)worldEntity, (ESummonType)1);
		object obj;
		if (summonedEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = summonedEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		if (obj == null || !((BaseTagComponent)obj).HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.PhantomTransformedInAir);
	}

	private static TRuleResult RuleNotInElevator()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
		}
		if ((((BaseBuffComponent)obj)?.GetBuffTotalStackById(90003001L, false) ?? 0) <= 0)
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.InElevator);
	}

	private static TRuleResult RuleNotWalkingOnWater()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterWalkOnWaterComponent>() : null);
		}
		CharacterWalkOnWaterComponent characterWalkOnWaterComponent = (CharacterWalkOnWaterComponent)obj;
		if (characterWalkOnWaterComponent == null || characterWalkOnWaterComponent.WalkOnWaterStage <= EWalkOnWaterStage.None)
		{
			return Pass;
		}
		return Fail(EOpenViewBlockReason.WalkingOnWater);
	}

	private static TRuleResult RuleInBattleGroup()
	{
		if (SceneTeamModel.Instance.CurrentGroupType != ETeamGroupType.Battle)
		{
			return Fail(EOpenViewBlockReason.NotBattleGroup);
		}
		return Pass;
	}

	public static void ApplyOpenViewBlockReason(EOpenViewBlockReason reason)
	{
		if (reason == EOpenViewBlockReason.None)
		{
			return;
		}
		if (!BlockReasonEffects.TryGetValue(reason, out IBlockReasonEffect value))
		{
			Log.Instance.Warn((ELogModule)45, (ELogAuthor)108, "[FormationValidators] 未配置阻断副作用:{Reason}", new ReadOnlySpan<(string, object)>(("{Reason}", (object)reason.ToString())));
			return;
		}
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, value.LogMessage, default(ReadOnlySpan<(string, object)>));
		if (value.TipsId != null)
		{
			ScrollingTipsController.Instance.ShowTipsById(value.TipsId);
		}
		if (value.PromptCode != null)
		{
			GenericPromptController.Instance.ShowPromptByCode(value.PromptCode);
		}
	}
}
