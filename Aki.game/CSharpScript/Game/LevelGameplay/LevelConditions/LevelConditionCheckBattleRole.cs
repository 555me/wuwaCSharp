using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckBattleRole : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("RoleId");
		if (limitParams == null)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的RoleId参数不符合条件类型{ELevelGeneralCondition.CheckBattleRole}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int num = int.Parse(limitParams);
		int? battleTeamFirstRoleId = RoleModel.Instance.GetBattleTeamFirstRoleId();
		string limitParams2 = inConditionInfo.GetLimitParams("Slot");
		if (limitParams2 == null)
		{
			return battleTeamFirstRoleId == num;
		}
		int result = 0;
		bool flag = int.TryParse(limitParams2, out result);
		if (result <= 0 || result > 4 || !flag)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的Slot参数不符合条件类型{ELevelGeneralCondition.CheckBattleRole}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem == null)
		{
			return false;
		}
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
		int num2 = -1;
		for (int i = 0; i < teamNormalRoleItems.Count; i++)
		{
			if (teamNormalRoleItems[i] == getCurrentTeamItem)
			{
				num2 = i + 1;
				break;
			}
		}
		if (battleTeamFirstRoleId == num)
		{
			return result == num2;
		}
		return false;
	}
}
