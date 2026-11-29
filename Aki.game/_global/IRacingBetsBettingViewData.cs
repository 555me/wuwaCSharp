using System.Collections.Generic;

public interface IRacingBetsBettingViewData
{
	int SelectDangoId { get; set; }

	RacingBetsLegMatchData LegMatchData { get; set; }

	List<TsUiSceneDangoActor> DangoActorList { get; set; }
}
