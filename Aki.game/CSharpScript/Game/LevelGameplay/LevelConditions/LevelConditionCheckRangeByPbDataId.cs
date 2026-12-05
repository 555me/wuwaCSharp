using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckRangeByPbDataId : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs != null && eventArgs.Length == 0)
		{
			return false;
		}
		if (inConditionInfo.LimitParamsLength != 2)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)54, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("PbDataId");
		int num = (int)eventArgs[0];
		Entity val = EntitySystem.Instance.Get(num);
		int? num2 = ((val != null) ? val.GetComponent<CreatureDataComponent>() : null)?.GetPbDataId();
		if (num2 == 0 || num2 != int.Parse(limitParams))
		{
			return false;
		}
		if (Global.BaseCharacter == null)
		{
			return false;
		}
		if (Global.BaseCharacter.CharacterActorComponent == null)
		{
			return false;
		}
		return true;
	}
}
