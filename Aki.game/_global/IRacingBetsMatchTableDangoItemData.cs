public interface IRacingBetsMatchTableDangoItemData
{
	int DangoId { get; set; }

	bool IsNeedCheer { get; set; }

	bool IsMatchFinished { get; set; }

	bool IsPromote { get; set; }

	bool IsNeedPlayLevelSequence { get; set; }

	bool IsCurMatch { get; set; }
}
