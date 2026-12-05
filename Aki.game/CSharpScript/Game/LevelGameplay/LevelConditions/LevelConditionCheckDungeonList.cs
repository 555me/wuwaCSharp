using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDungeonList : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.ByteBuffer.Length == 0)
		{
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("DungeonListLength") ?? "0");
		for (int i = 0; i <= num; i++)
		{
			int num2 = int.Parse(inConditionInfo.GetLimitParams($"Dungeon{i}") ?? "0");
			int instanceId = CreatureModel.Instance.GetInstanceId();
			if (instanceId == 0 || num2 == 0)
			{
				return false;
			}
			if (instanceId == num2)
			{
				return true;
			}
		}
		return false;
	}
}
