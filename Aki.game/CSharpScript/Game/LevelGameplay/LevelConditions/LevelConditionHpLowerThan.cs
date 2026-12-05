using System;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionHpLowerThan : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (!float.TryParse(inConditionInfo.GetLimitParams("Hp"), out var result) || result == 0f)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的Hp参数不符合条件类型{ELevelGeneralCondition.HpLowerThan}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			return false;
		}
		float? num = ((Entity)getCurrentEntity.Entity).GetComponent<BaseAttributeComponent>()?.GetCurrentValue((EAttributeType)3);
		float? num2 = ((Entity)getCurrentEntity.Entity).GetComponent<BaseAttributeComponent>()?.GetCurrentValue((EAttributeType)2);
		if (!num.HasValue || !num2.HasValue)
		{
			return false;
		}
		return num.Value / num2.Value < result / 10000f;
	}
}
