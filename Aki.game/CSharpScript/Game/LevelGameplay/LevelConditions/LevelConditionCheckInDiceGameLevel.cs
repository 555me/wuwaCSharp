using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInDiceGameLevel : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("LevelIds");
		if (string.IsNullOrWhiteSpace(limitParams))
		{
			return false;
		}
		int num = CreatureModel.Instance?.GetInstanceId() ?? 0;
		if (num <= 0 || !DiceGameConfig.Instance.GetDungeon(num).HasValue)
		{
			return false;
		}
		string[] array = limitParams.Split('-');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && result == num)
			{
				return true;
			}
		}
		return false;
	}
}
