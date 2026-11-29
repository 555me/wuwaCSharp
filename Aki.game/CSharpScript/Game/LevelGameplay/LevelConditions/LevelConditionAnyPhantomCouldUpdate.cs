using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionAnyPhantomCouldUpdate : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		foreach (KeyValuePair<int, PhantomBattleData> item in PhantomBattleModel.Instance.GetPhantomBattleDataMap())
		{
			if (!item.Value.IsMax() && PhantomBattleModel.Instance.GetExpMaterialList(item.Value.GetIncrId()).Length != 0)
			{
				return true;
			}
		}
		return false;
	}
}
