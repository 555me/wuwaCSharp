using Aki.Config;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDangoMatchState : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("State"));
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData == null)
		{
			return false;
		}
		RacingBetsLegMatchData curLegMatchData = racingBetsSeasonData.GetCurLegMatchData();
		if (curLegMatchData == null)
		{
			return false;
		}
		return curLegMatchData.GetLegMatchState() == (ERacingBetsLegMatchState)num;
	}
}
