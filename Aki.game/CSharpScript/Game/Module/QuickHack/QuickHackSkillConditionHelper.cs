using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillConditionHelper
{
	private readonly Dictionary<EQuickHackSkillCondition, IQuickHackSkillCondition> ConditionMap = new Dictionary<EQuickHackSkillCondition, IQuickHackSkillCondition>
	{
		{
			EQuickHackSkillCondition.CheckTargetTypeMatch,
			new QuickHackSkillCheckTargetMatch()
		},
		{
			EQuickHackSkillCondition.CheckRamEnough,
			new QuickHackSkillCheckRamEnough()
		},
		{
			EQuickHackSkillCondition.CheckUsageCountEnough,
			new QuickHackSkillCheckUsageCountEnough()
		},
		{
			EQuickHackSkillCondition.CheckAnyMonsterTypeMatch,
			new QuickHackSkillCheckAnyMonsterTypeMatch()
		},
		{
			EQuickHackSkillCondition.CheckAnySceneItemCanHack,
			new QuickHackSkillCheckAnySceneItemCanHack()
		},
		{
			EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill,
			new QuickHackSkillCheckAnyTargetNotBeenUsedSkill()
		}
	};

	private readonly Dictionary<EQuickHackSkillCondition, List<EEventName>> ConditionEventMap = new Dictionary<EQuickHackSkillCondition, List<EEventName>>
	{
		{
			EQuickHackSkillCondition.CheckTargetTypeMatch,
			new List<EEventName> { EEventName.OnQuickHackTargetChange }
		},
		{
			EQuickHackSkillCondition.CheckRamEnough,
			new List<EEventName> { EEventName.OnQuickHackCurrentRamChange }
		},
		{
			EQuickHackSkillCondition.CheckAnyMonsterTypeMatch,
			new List<EEventName> { EEventName.OnQuickHackTargetChange }
		},
		{
			EQuickHackSkillCondition.CheckAnySceneItemCanHack,
			new List<EEventName>
			{
				EEventName.OnQuickHackTargetChange,
				EEventName.OnQuickHackSceneItemStateChange
			}
		},
		{
			EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill,
			new List<EEventName>
			{
				EEventName.OnQuickHackTargetChange,
				EEventName.OnQuickHackCurrentRamChange
			}
		}
	};

	private readonly Dictionary<EQuickHackTargetType, List<EQuickHackSkillCondition>> TargetExtraConditionsMap = new Dictionary<EQuickHackTargetType, List<EQuickHackSkillCondition>>
	{
		{
			EQuickHackTargetType.EnemyMonster,
			new List<EQuickHackSkillCondition>
			{
				EQuickHackSkillCondition.CheckAnyMonsterTypeMatch,
				EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill
			}
		},
		{
			EQuickHackTargetType.SceneItem,
			new List<EQuickHackSkillCondition>
			{
				EQuickHackSkillCondition.CheckAnySceneItemCanHack,
				EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill
			}
		},
		{
			EQuickHackTargetType.OwnerSelf,
			new List<EQuickHackSkillCondition> { EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill }
		}
	};

	public QuickHackSkillConditionResult CheckConditions(IEnumerable<QuickHackConditionInfo> conditionTypes, QuickHackSkillInstance skill, EQuickHackTargetType? hackType, IEnumerable<EntityHandle>? targets)
	{
		foreach (QuickHackConditionInfo conditionType in conditionTypes)
		{
			EQuickHackSkillCondition type = conditionType.Type;
			if (ConditionMap.TryGetValue(type, out IQuickHackSkillCondition value) && !value.Check(skill, hackType, targets, conditionType.ExtraParams))
			{
				return new QuickHackSkillConditionResult(isSuccess: false, type);
			}
		}
		return new QuickHackSkillConditionResult(isSuccess: true, null);
	}

	public void RegisterConditionsListener(IEnumerable<EQuickHackSkillCondition> conditionTypes, GenericEventHandler onReceiveEvent)
	{
		foreach (EQuickHackSkillCondition conditionType in conditionTypes)
		{
			if (!ConditionEventMap.TryGetValue(conditionType, out List<EEventName> value))
			{
				continue;
			}
			foreach (EEventName item in value)
			{
				if (!EventSystem.Instance.Has(item, (Delegate)(object)onReceiveEvent))
				{
					EventSystem.Instance.Add(item, onReceiveEvent);
				}
			}
		}
	}

	public void UnRegisterConditionsListener(IEnumerable<EQuickHackSkillCondition> conditionTypes, GenericEventHandler onReceiveEvent)
	{
		foreach (EQuickHackSkillCondition conditionType in conditionTypes)
		{
			if (!ConditionEventMap.TryGetValue(conditionType, out List<EEventName> value))
			{
				continue;
			}
			foreach (EEventName item in value)
			{
				if (EventSystem.Instance.Has(item, (Delegate)(object)onReceiveEvent))
				{
					EventSystem.Instance.Remove(item, onReceiveEvent);
				}
			}
		}
	}

	public List<EQuickHackSkillCondition>? GetTargetExtraConditions(EQuickHackTargetType type)
	{
		TargetExtraConditionsMap.TryGetValue(type, out List<EQuickHackSkillCondition> value);
		return value;
	}
}
