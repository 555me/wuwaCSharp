using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.CreatureTools;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckEntityCommonTagBySelf : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		ConditionExParamsCheckEntityCommonTagBySelf conditionExParamsCheckEntityCommonTagBySelf = LevelConditionCenter.Instance.GetConditionExParams(inConditionInfo.Id) as ConditionExParamsCheckEntityCommonTagBySelf;
		if (conditionExParamsCheckEntityCommonTagBySelf == null)
		{
			if (inConditionInfo.LimitParamsLength == 0)
			{
				return false;
			}
			string limitParams = inConditionInfo.GetLimitParams("EntityCommonTag");
			if (limitParams == null)
			{
				return false;
			}
			string[] array = limitParams.Split('-');
			conditionExParamsCheckEntityCommonTagBySelf = new ConditionExParamsCheckEntityCommonTagBySelf
			{
				TagIds = new List<int>()
			};
			string[] array2 = array;
			foreach (string text in array2)
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(text);
				conditionExParamsCheckEntityCommonTagBySelf.TagIds.Add(tagIdByName);
			}
			LevelConditionCenter.Instance.SetConditionExParams(inConditionInfo.Id, conditionExParamsCheckEntityCommonTagBySelf);
		}
		if (conditionExParamsCheckEntityCommonTagBySelf.TagIds != null && conditionExParamsCheckEntityCommonTagBySelf.TagIds.Count > 0)
		{
			if (!(inTrigger is IBPI_CreatureInterface_C iBPI_CreatureInterface_C))
			{
				return false;
			}
			Entity val = EntitySystem.Instance.Get(iBPI_CreatureInterface_C.GetEntityId());
			if (val == null)
			{
				return false;
			}
			LevelTagComponent component = val.GetComponent<LevelTagComponent>();
			if (component == null)
			{
				return false;
			}
			foreach (int tagId in conditionExParamsCheckEntityCommonTagBySelf.TagIds)
			{
				if (!component.HasTag(tagId))
				{
					return false;
				}
			}
		}
		return true;
	}
}
