public interface ILordGymDifficultySelectViewParam
{
	int LordEntranceSetId { get; set; }

	int LordEntranceId { get; set; }

	bool IsPlaySpecialSequence { get; set; }

	int DefaultLordId { get; set; }
}
