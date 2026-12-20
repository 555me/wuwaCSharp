using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckEnemyTag : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs == null || eventArgs.Length == 0)
		{
			return false;
		}
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Tag");
		if (limitParams == null)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的tag参数不符合条件类型{ELevelGeneralCondition.CheckEnemyTag}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!(eventArgs[0] is IReadOnlyList<int> readOnlyList))
		{
			object obj = eventArgs[0];
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ConditionId", inConditionInfo.Id);
			buffer[1] = ("ArgType", (obj == null) ? "null" : (obj.GetType().FullName ?? "null"));
			instance.Error((ELogModule)123, (ELogAuthor)16, "事件参数类型错误，期望 IReadOnlyList<int>", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		foreach (int item in readOnlyList)
		{
			Entity val = EntitySystem.Instance.Get(item);
			BaseTagComponent obj2 = ((val != null) ? val.GetComponent<BaseTagComponent>() : null);
			if (obj2 != null && obj2.HasTag(GameplayTagUtils.GetTagIdByName(limitParams)))
			{
				return true;
			}
		}
		return false;
	}
}
