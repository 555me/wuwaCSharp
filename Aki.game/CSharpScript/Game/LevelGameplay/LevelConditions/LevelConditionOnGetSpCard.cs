using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnGetSpCard : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs.Length == 0 || !(eventArgs[0] is IReadOnlyList<int> readOnlyList))
		{
			return false;
		}
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			int cardId = readOnlyList[i];
			PhantomCardData phantomCardData = PhantomArenaBattleModel.Instance.OwnData?.GetHandCardDataByCardId(cardId);
			if (phantomCardData != null && phantomCardData.IsFourCost)
			{
				return true;
			}
		}
		return false;
	}
}
