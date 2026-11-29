using System;
using Aki.Config;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionHarmonyQte : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		if (eventArgs != null && eventArgs.Length == 0)
		{
			return false;
		}
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("ElementType"), out var result) || result == 0 || result >= 7)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的ElementType参数不符合条件类型{ELevelGeneralCondition.HarmonyQte}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Entity val = (Entity)eventArgs[0];
		Entity val2 = (Entity)eventArgs[1];
		EElementType? eElementType = val.GetComponent<RoleElementComponent>()?.RoleElementType;
		EElementType? eElementType2 = val2.GetComponent<RoleElementComponent>()?.RoleElementType;
		EElementType num = (int)eElementType.Value * 10 + eElementType2.Value;
		int num2 = (int)((int)eElementType2.Value * 10 + eElementType.Value);
		if (num != (EElementType)result)
		{
			return num2 == result;
		}
		return true;
	}
}
