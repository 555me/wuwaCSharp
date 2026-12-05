using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnHonamiStoryLifeSupportChange : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		float num = (float)eventArgs[0];
		float num2 = (float)eventArgs[1];
		string limitParams = inConditionInfo.GetLimitParams("CheckLower");
		if (limitParams == null)
		{
			return false;
		}
		if (limitParams == "TRUE")
		{
			return num2 < num;
		}
		string limitParams2 = inConditionInfo.GetLimitParams("CheckPercent");
		if (limitParams2 == null)
		{
			return false;
		}
		if (float.TryParse(limitParams2, out var result))
		{
			float max = FormationAttributeController.Instance.GetMax(EFormationAttributeId.HonamiStoryLifeSupport);
			return num2 / max * 100f < result;
		}
		return false;
	}
}
