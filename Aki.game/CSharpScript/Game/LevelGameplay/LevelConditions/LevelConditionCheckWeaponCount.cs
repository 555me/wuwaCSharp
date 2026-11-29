using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckWeaponCount : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Level");
		if (limitParams == null)
		{
			return false;
		}
		string limitParams2 = inConditionInfo.GetLimitParams("Type");
		if (limitParams2 == null)
		{
			return false;
		}
		string limitParams3 = inConditionInfo.GetLimitParams("Quality");
		if (limitParams3 == null)
		{
			return false;
		}
		string limitParams4 = inConditionInfo.GetLimitParams("Op");
		return CheckCompareValue(limitParams4, InventoryModel.Instance.GetAllWeaponItemDataByQualityAndType(int.Parse(limitParams3), int.Parse(limitParams2)).Count, int.Parse(limitParams));
	}
}
