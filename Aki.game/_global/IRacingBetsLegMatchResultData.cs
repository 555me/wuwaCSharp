public interface IRacingBetsLegMatchResultData
{
	int DangoId { get; set; }

	int Rank { get; set; }

	bool HasAdvanced { get; set; }

	ERacingBetsLegMatchType LegMatchType { get; set; }

	bool IsChampion { get; set; }

	ERacingBetsLegMatchResultType ResultShowType { get; set; }

	string AdvancedNextMatchName { get; set; }

	string LoserNextMatchName { get; set; }
}
