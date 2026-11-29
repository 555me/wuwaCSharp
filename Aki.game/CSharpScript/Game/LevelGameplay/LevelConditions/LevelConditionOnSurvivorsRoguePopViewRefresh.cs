using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnSurvivorsRoguePopViewRefresh : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int num = (int)eventArgs[0];
		int num2 = int.Parse(inConditionInfo.GetLimitParams("Type"));
		int num3 = int.Parse(inConditionInfo.GetLimitParams("LevelId"));
		int curLevelId = SurvivorsRogueModel.Instance.CurLevelId;
		if (num == num2)
		{
			if (num3 != 0)
			{
				return num3 == curLevelId;
			}
			return true;
		}
		return false;
	}
}
