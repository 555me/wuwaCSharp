using System.Collections.Generic;

public interface IRacingBetsSettlementMainViewRecord
{
	int SeasonId { get; set; }

	List<int> ViewedLegMatchIds { get; set; }
}
