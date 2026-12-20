using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckIsOnMecha : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("CheckValue");
		if (string.IsNullOrEmpty(limitParams))
		{
			Log.Instance.Warn((ELogModule)123, (ELogAuthor)114, "[CheckIsOnMecha]未配置CheckValue参数", new ReadOnlySpan<(string, object)>(("条件Id", (object)inConditionInfo.Id)));
			return false;
		}
		bool flag = limitParams == "1";
		bool flag2 = MechaFunctionHelper.CurrentIsOnMecha();
		return flag == flag2;
	}
}
