using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnHandCardsShow : LevelConditionBase
{
	private const int BATTLE_CARD_NUM_LIMIT = 4;

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		return (bool)eventArgs[0];
	}
}
