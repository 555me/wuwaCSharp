using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnDangoBrawlHasCombinableItem : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ActivityId");
		if (limitParams == null)
		{
			return false;
		}
		if (!(ActivityModel.Instance.GetActivityById(int.Parse(limitParams)) is ActivityDangoBrawlData actData))
		{
			return false;
		}
		return DangoBrawlCombineUtil.GetCombineDataListAll(actData, new EDragSourceKind[2]
		{
			EDragSourceKind.Bag,
			EDragSourceKind.Bench
		}).Length != 0;
	}
}
