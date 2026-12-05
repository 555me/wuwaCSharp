using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionFightWithMonster : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs != null && eventArgs.Length == 0)
		{
			return false;
		}
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("MonsterId");
		if (limitParams == null)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的MonsterId参数不符合条件类型{ELevelGeneralCondition.FightWithMonster}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return (string)eventArgs[0] == limitParams;
	}
}
