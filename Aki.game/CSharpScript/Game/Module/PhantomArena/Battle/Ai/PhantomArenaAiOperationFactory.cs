using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public class PhantomArenaAiOperationFactory
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EPhantomArenaAiOperationType, Func<object, NpcAiOperation>> AiOperationMap = new Dictionary<EPhantomArenaAiOperationType, Func<object, NpcAiOperation>>
	{
		{
			EPhantomArenaAiOperationType.SettingCard,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new SettingCardOperation((NpcPhantomBattleEnterSlotInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.EvolveCard,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new EvolveCardOperation((NpcPhantomBattleEvolveInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.ChangeCard,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new ChangeCardOperation((NpcPhantomBattleSlotInsteadInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.UseCardSkill,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new UseCardSkillOperation((NpcPhantomBattleCardSkillInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.UseRoleSkill,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new UseRoleSkillOperation((NpcPhantomBattleCardRoleSkillInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.AddBuff,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new AddBuffOperation((PhantomBattleBuffTriggerInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.BackToLibrary,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new BackToLibraryOperation((NpcPhantomBattleBackCardLibrary)param);
			}
		},
		{
			EPhantomArenaAiOperationType.SkillTrigger,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new SkillTriggerOperation((PhantomBattleSkillTriggerInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.GamerStatus,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new GamerStatusOperation((NpcPhantomBattleGamerStatusInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.CardAttr,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new CardAttrOperation((NpcPhantomBattleCardAttrInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.DiscardCard,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new DiscardCardOperation((NpcPhantomBattleDiscardInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.FourCostTask,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new FourCostTaskOperation((NpcPhantomFourCTaskDealCardInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.LeaveSlot,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new LeaveSlotOperation((NpcPhantomLeaveSlot)param);
			}
		},
		{
			EPhantomArenaAiOperationType.BackSlotCardLibrary,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new BackSlotCardLibraryOperation((NpcPhantomBattleBackSlotCardLibrary)param);
			}
		},
		{
			EPhantomArenaAiOperationType.ReserveCard,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new ReserveCardOperation((NpcPhantomBattleReserveCardInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.NpcCardUpdate,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new NpcCardUpdateOperation((PhantomBattleNpcCardUpdateInfo)param);
			}
		},
		{
			EPhantomArenaAiOperationType.ClickCardSkill,
			(object param) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected Obj, but got Unknown
				return new ClickCardSkillOperation((NpcPhantomBattleCardDurableSkillInfo)param);
			}
		}
	};

	public static NpcAiOperation GetAiOperation(EPhantomArenaAiOperationType type, object param)
	{
		if (!AiOperationMap.ContainsKey(type))
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)10, "Ai操作类型不存在!代码未进行注册", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			throw new Exception($"未注册的Buff类型: {type}");
		}
		return AiOperationMap[type](param);
	}
}
