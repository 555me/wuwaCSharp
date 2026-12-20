using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionSlotOfCurrentRole : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("Slot"), out var result) || result == 0 || result > 4)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的Slot参数不符合条件类型{ELevelGeneralCondition.SlotOfCurrentRole}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null)
		{
			return false;
		}
		int num = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true).IndexOf(getCurrentTeamItem) + 1;
		return result == num;
	}
}
