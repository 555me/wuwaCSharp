using Aki.Config;
using CSharpScript.Game.Module.MapRogue;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckGridHasExplored : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("GridIndex");
		int index = ((limitParams != null) ? int.Parse(limitParams) : 0);
		return MapRogueModel.Instance.GameInfo?.MapGrids[index]?.IsExplore == true;
	}
}
