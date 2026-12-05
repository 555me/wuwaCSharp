using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionRolePhantomNum : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("RoleId"), out var result))
		{
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("Value"), out var result2))
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Op");
		if (limitParams == null)
		{
			return false;
		}
		if (result > 0)
		{
			return CheckRolePhantomNum(result, result2, limitParams);
		}
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			if (CheckRolePhantomNum(roleInstance.GetRoleId(), result2, limitParams))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckRolePhantomNum(int roleId, int targetValue, string op)
	{
		if (RoleModel.Instance.GetRoleInstanceById(roleId) == null)
		{
			return false;
		}
		return CheckCompareValue(op, PhantomBattleModel.Instance.GetBattleDataById(roleId).GetEquippedNum(), targetValue);
	}
}
