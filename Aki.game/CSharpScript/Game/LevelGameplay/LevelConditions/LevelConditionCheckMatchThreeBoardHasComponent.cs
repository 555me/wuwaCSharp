using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckMatchThreeBoardHasComponent : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ComponentType");
		if (limitParams == null)
		{
			return false;
		}
		MatchThreePresenter currentPresenter = MatchThreeController.Instance.CurrentPresenter;
		if (currentPresenter == null)
		{
			return false;
		}
		if (int.TryParse(limitParams, out var result) && currentPresenter.Board.HasPieceWithComponentType((EPieceComponentType)result))
		{
			return true;
		}
		return false;
	}
}
