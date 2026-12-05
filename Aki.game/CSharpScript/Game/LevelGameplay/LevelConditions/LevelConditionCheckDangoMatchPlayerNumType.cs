using Aki.Config;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDangoMatchPlayerNumType : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("Type"));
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
		ERacingBetsLegMatchState legMatchState = curLegMatchData.GetLegMatchState();
		return curLegMatchData.GetRacingBetsMainViewActorShowType(legMatchState) == (ERacingBetsMainViewShowType)num;
	}
}
