using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckExploreSkillFlag : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)96, "LevelConditionCheckExploreSkillFlag配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("SkillId"));
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)96, $"配置错误！条件{inConditionInfo.Id}的SkillId应该是数字", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		bool flag = int.Parse(inConditionInfo.GetLimitParams("Value")) != 0;
		return ExploreSkillFlagModel.Instance.GetExploreSkillFlagEnable((EExploreSkillType)num) == flag;
	}
}
