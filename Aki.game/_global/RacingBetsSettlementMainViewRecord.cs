using System.Collections.Generic;

public class RacingBetsSettlementMainViewRecord : IRacingBetsSettlementMainViewRecord
{
	public int SeasonId { get; set; }

	public List<int> ViewedLegMatchIds { get; set; }
}
