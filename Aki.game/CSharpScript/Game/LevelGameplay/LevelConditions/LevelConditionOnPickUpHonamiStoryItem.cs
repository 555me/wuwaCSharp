using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnPickUpHonamiStoryItem : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("HighPrice");
		if (limitParams == null)
		{
			return true;
		}
		if (float.TryParse(limitParams, out var result))
		{
			return (float)((HonamiStoryItemDataBase)eventArgs[0]).GetSellPrice() >= result;
		}
		return false;
	}
}
