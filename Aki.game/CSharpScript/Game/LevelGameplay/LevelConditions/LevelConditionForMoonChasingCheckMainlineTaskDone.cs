using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionForMoonChasingCheckMainlineTaskDone : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		string limitParams = inConditionInfo.GetLimitParams("MainLineId");
		if (limitParams == null)
		{
			return false;
		}
		return (int)MoonChasingTaskModel.Instance.GetMainLineState(int.Parse(limitParams)) == 3;
	}
}
