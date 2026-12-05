using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnMonsterNumReachLimit : LevelConditionBase
{
	private const int BATTLE_CARD_NUM_LIMIT = 4;

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		return (PhantomArenaBattleModel.Instance.OwnData?.GetBattleCardDataList()?.Count).GetValueOrDefault() >= 4;
	}
}
