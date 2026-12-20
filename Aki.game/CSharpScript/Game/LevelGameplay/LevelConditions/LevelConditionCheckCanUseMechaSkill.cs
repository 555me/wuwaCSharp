using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCanUseMechaSkill : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("CheckValue");
		if (string.IsNullOrEmpty(limitParams))
		{
			Log.Instance.Warn((ELogModule)123, (ELogAuthor)114, "[CheckCanUseMechaSkill]未配置CheckValue参数", new ReadOnlySpan<(string, object)>(("条件Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("SkillId"), out var result))
		{
			Log.Instance.Warn((ELogModule)123, (ELogAuthor)114, "[CheckCanUseMechaSkill]SkillId参数未配置或非法", new ReadOnlySpan<(string, object)>(("条件Id", (object)inConditionInfo.Id)));
			return false;
		}
		bool flag = limitParams == "1";
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentTeamItem?.EntityHandle?.Entity;
		bool flag2 = worldEntity != null && InputFunctionVisionSkill1.CanUseMechaSkillPreInteract((Entity)(object)worldEntity, result);
		return flag == flag2;
	}
}
