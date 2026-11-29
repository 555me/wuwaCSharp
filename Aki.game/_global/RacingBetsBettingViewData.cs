using System.Collections.Generic;

public class RacingBetsBettingViewData : IRacingBetsBettingViewData
{
	public int SelectDangoId { get; set; }

	public RacingBetsLegMatchData LegMatchData { get; set; }

	public List<TsUiSceneDangoActor> DangoActorList { get; set; }
}
