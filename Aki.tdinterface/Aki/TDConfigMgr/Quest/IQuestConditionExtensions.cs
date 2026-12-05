using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public static class IQuestConditionExtensions
{
	public static IReadOnlyList<object> GetConditions(this IQuestCondition p)
	{
		if (!(p is ICheckEntityStateQuestCondition checkEntityStateQuestCondition))
		{
			if (!(p is IDetectCombatState2Condition detectCombatState2Condition))
			{
				if (!(p is ICompareVarConditionInChildQuest compareVarConditionInChildQuest))
				{
					if (p is ICompareActorVar compareActorVar)
					{
						return compareActorVar.Conditions;
					}
					throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Conditions的字段失败");
				}
				return compareVarConditionInChildQuest.Conditions;
			}
			return detectCombatState2Condition.Conditions;
		}
		return checkEntityStateQuestCondition.Conditions;
	}

	public static IReadOnlyList<ISpecificMonsterDeadPosition> GetSpecificMonsterDeadPositions(this IQuestCondition p)
	{
		if (!(p is IKillChildQuestCondition killChildQuestCondition))
		{
			if (p is IMonsterCreatorQuestCondition monsterCreatorQuestCondition)
			{
				return monsterCreatorQuestCondition.SpecificMonsterDeadPositions;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的SpecificMonsterDeadPositions的字段失败");
		}
		return killChildQuestCondition.SpecificMonsterDeadPositions;
	}
}
