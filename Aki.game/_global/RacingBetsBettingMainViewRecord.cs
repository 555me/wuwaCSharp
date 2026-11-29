using System.Collections.Generic;

public class RacingBetsBettingMainViewRecord : IRacingBetsBettingMainViewRecord
{
	public int SeasonId { get; set; }

	public List<int> EnteredLegMatchIds { get; set; }
}
