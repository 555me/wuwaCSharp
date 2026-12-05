using Aki.Config;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDangoMatchFinalEnd : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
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
		bool flag = RacingBetsModel.Instance.IsFinalLegMatch(curLegMatchData.Id);
		bool flag2 = curLegMatchData.GetLegMatchState() == ERacingBetsLegMatchState.EndOfMatch;
		return flag & flag2;
	}
}
