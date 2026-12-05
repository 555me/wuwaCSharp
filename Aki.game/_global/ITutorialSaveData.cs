public interface ITutorialSaveData
{
	int TimeStamp { get; set; }

	int TutorialId { get; set; }

	bool HasRedDot { get; set; }

	bool IsExcludedFromWiki { get; set; }
}
