using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionFunctionUnlock : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("FunctionId"), out var result) || result == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的FunctionId参数不符合条件类型{ELevelGeneralCondition.FunctionUnlock}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (eventArgs != null && eventArgs.Length != 0)
		{
			int num = (int)eventArgs[0];
			if ((bool)eventArgs[1])
			{
				return num == result;
			}
			return false;
		}
		return FunctionModel.Instance.IsOpen(result);
	}
}
