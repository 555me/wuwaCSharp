public class RacingBetsLegMatchResultData : IRacingBetsLegMatchResultData
{
	public int DangoId { get; set; }

	public int Rank { get; set; }

	public bool HasAdvanced { get; set; }

	public ERacingBetsLegMatchType LegMatchType { get; set; }

	public bool IsChampion { get; set; }

	public ERacingBetsLegMatchResultType ResultShowType { get; set; }

	public string AdvancedNextMatchName { get; set; }

	public string LoserNextMatchName { get; set; }
}
