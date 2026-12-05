using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckEnemyBuff : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs == null || eventArgs.Length == 0)
		{
			return false;
		}
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("BuffId"));
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的BuffId参数不符合条件类型{ELevelGeneralCondition.CheckEnemyBuff}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!(eventArgs[0] is IReadOnlyList<int> readOnlyList))
		{
			object obj = eventArgs[0];
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ConditionId", inConditionInfo.Id);
			buffer[1] = ("ArgType", (obj == null) ? "null" : (obj.GetType().FullName ?? "null"));
			instance.Error((ELogModule)120, (ELogAuthor)16, "事件参数类型错误，期望 IReadOnlyList<int>", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		foreach (int item in readOnlyList)
		{
			Entity val = EntitySystem.Instance.Get(item);
			if (((val == null) ? ((int?)null) : val.GetComponent<CharacterBuffComponent>()?.GetBuffTotalStackById(num)).GetValueOrDefault() > 0)
			{
				return true;
			}
		}
		return false;
	}
}
