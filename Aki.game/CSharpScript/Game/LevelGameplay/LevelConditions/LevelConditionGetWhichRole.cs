using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionGetWhichRole : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("RoleCount"), out var result) || result == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的RoleCount参数不符合条件类型{ELevelGeneralCondition.GetWhichRole}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return RoleModel.Instance.GetRoleMap().Count == result;
	}
}
