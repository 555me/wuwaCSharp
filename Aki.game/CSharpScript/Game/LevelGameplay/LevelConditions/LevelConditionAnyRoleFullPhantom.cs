using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionAnyRoleFullPhantom : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("CheckValue");
		if (limitParams == null)
		{
			return false;
		}
		bool flag = limitParams == "TRUE";
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			PhantomRoleEquipmentData battleDataById = PhantomBattleModel.Instance.GetBattleDataById(teamItem.GetConfigId);
			if (battleDataById == null || !battleDataById.CheckHasEmpty())
			{
				return flag;
			}
		}
		return !flag;
	}
}
