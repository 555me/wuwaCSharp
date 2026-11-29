public class PinballLevelStarData : IPinballLevelStarData
{
	public int ConditionId { get; set; }

	public bool Passed { get; set; }

	public string? ConfigConditionDesc { get; set; }

	public int? ConfigTargetValue { get; set; }
}
