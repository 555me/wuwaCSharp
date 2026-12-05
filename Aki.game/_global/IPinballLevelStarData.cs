public interface IPinballLevelStarData
{
	int ConditionId { get; set; }

	bool Passed { get; set; }

	string? ConfigConditionDesc { get; set; }

	int? ConfigTargetValue { get; set; }
}
