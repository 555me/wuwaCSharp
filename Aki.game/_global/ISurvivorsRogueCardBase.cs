public interface ISurvivorsRogueCardBase
{
	ESurvivorsRogueItemType Type { get; }

	int Id { get; }

	int? IncId { get; }

	int Index { get; }

	int QualityId { get; }

	string? TitleId { get; }

	string? TitleText { get; }

	string DescId { get; }

	string[]? DescParams { get; }

	bool? TagVisible { get; }

	string? TagId { get; }

	string[]? TagParams { get; }

	bool? UseToggle { get; }

	bool? IsLevelUp { get; }

	bool? NeedLock { get; }

	bool? LockState { get; }

	int? Cost { get; }

	bool? CostEnoughCheck { get; }
}
