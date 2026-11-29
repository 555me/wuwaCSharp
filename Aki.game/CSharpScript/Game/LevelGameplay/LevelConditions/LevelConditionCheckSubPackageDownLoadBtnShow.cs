using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckSubPackageDownLoadBtnShow : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		return SubPackageDownLoadModel.Instance?.NeedShowBattleViewButton() ?? false;
	}
}
