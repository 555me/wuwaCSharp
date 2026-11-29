using System.Collections.Generic;

public interface IRacingBetsBettingMainViewRecord
{
	int SeasonId { get; set; }

	List<int> EnteredLegMatchIds { get; set; }
}
