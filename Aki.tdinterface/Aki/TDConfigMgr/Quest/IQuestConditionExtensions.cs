using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public static class IQuestConditionExtensions
{
	public static IReadOnlyList<object> GetConditions(this IQuestCondition p)
	{
		if (!(p is ICheckEntityStateQuestCondition checkEntityStateQuestCondition))
		{
			if (!(p is ICompareActorVar compareActorVar))
			{
				if (!(p is ICompareVarConditionInChildQuest compareVarConditionInChildQuest))
				{
					if (p is IDetectCombatState2Condition detectCombatState2Condition)
					{
						return detectCombatState2Condition.Conditions;
					}
					throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Conditions的字段失败");
				}
				return compareVarConditionInChildQuest.Conditions;
			}
			return compareActorVar.Conditions;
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
