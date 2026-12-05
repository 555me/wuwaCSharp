using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionTargetTagCheck : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("CreatureGen");
		string limitParams2 = inConditionInfo.GetLimitParams("Tag");
		string limitParams3 = inConditionInfo.GetLimitParams("CheckTag");
		if (limitParams == null || limitParams2 == null || limitParams3 == null)
		{
			return false;
		}
		string limitParams4 = inConditionInfo.GetLimitParams("MatchAll");
		string limitParams5 = inConditionInfo.GetLimitParams("Negative");
		long ownerId = UKismetStringLibrary.Conv_StringToInt64(limitParams);
		List<EntityHandle> outEntities = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesWithOwnerId(ownerId, ref outEntities);
		if (outEntities.Count == 0)
		{
			return false;
		}
		bool num = limitParams4 != null && limitParams4 == "1";
		bool flag = limitParams5 != null && limitParams5 == "1";
		bool flag2 = false;
		if (num)
		{
			for (int i = 0; i < outEntities.Count; i++)
			{
				CreatureDataComponent component = ((Entity)outEntities[i].Entity).GetComponent<CreatureDataComponent>();
				if (!component.ContainsTag(limitParams2))
				{
					return flag2;
				}
				flag2 = component.ContainsTag(limitParams3);
				if (flag & flag2)
				{
					return false;
				}
				if (!flag2)
				{
					return flag2;
				}
			}
			return flag2;
		}
		for (int j = 0; j < outEntities.Count; j++)
		{
			CreatureDataComponent component2 = ((Entity)outEntities[j].Entity).GetComponent<CreatureDataComponent>();
			if (component2.ContainsTag(limitParams2))
			{
				flag2 = component2.ContainsTag(limitParams3);
				if (flag && !flag2)
				{
					return true;
				}
				if (flag2)
				{
					return flag2;
				}
			}
		}
		return false;
	}
}
