using Aki.Config;
using CSharpScript.Game.Guide.GroupInfo;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckGuideStatus : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("GuideGroupId");
		string limitParams2 = inConditionInfo.GetLimitParams("Status");
		string text = inConditionInfo.GetLimitParamsOpe("Status");
		if (limitParams == null || limitParams2 == null)
		{
			return false;
		}
		if (text == null)
		{
			text = "";
		}
		return GuideModel.Instance.CheckGroupStatus(int.Parse(limitParams), (EGuideGroupState)int.Parse(limitParams2), text);
	}
}
