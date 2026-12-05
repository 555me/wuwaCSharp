using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckMatchThreeSmallSkillCharged : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		MatchThreePresenter currentPresenter = MatchThreeController.Instance.CurrentPresenter;
		if (currentPresenter == null)
		{
			return false;
		}
		IReadOnlyList<SkillPointDisplayData> readOnlyList = currentPresenter.CollectSkillPoints();
		if (readOnlyList.Count == 0)
		{
			return false;
		}
		return readOnlyList[0].Charged;
	}
}
