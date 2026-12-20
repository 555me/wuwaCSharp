using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckClientQuestNodeStatus : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected I4, but got Unknown
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("任务Id");
		string limitParams2 = inConditionInfo.GetLimitParams("步骤Id");
		string limitParams3 = inConditionInfo.GetLimitParams("状态");
		string text = inConditionInfo.GetLimitParamsOpe("状态") ?? "";
		if (limitParams == null || !int.TryParse(limitParams, out var result) || limitParams3 == null || !int.TryParse(limitParams3, out var result2) || limitParams2 == null || !int.TryParse(limitParams2, out var result3))
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不合法", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		int num = 0;
		Quest quest = QuestNewModel.Instance.GetQuest(result);
		if (quest == null)
		{
			num = (((int)QuestNewModel.Instance.GetQuestState(result) == 3) ? 4 : 0);
		}
		else
		{
			BehaviorNodeBase node = quest.GetNode(result3);
			if (node == null)
			{
				return false;
			}
			num = (int)node.Status;
		}
		if (text == null || text.Length != 0)
		{
			return text switch
			{
				"<" => result2 < num, 
				"<=" => result2 <= num, 
				">" => result2 > num, 
				">=" => result2 >= num, 
				"!=" => result2 != num, 
				_ => false, 
			};
		}
		return result2 == num;
	}
}
