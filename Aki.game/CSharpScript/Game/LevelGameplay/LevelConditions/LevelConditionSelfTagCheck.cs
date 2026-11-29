using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionSelfTagCheck : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (inConditionInfo.LimitParamsLength == 0 || inTrigger == null)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Tag");
		if (limitParams == null)
		{
			return false;
		}
		return inTrigger.Tags.Contains(FNameUtil.GetDynamicFName(limitParams).Value);
	}
}
