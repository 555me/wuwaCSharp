public class SurvivorsRogueCardBaseData : ISurvivorsRogueCardBase
{
	public ESurvivorsRogueItemType Type { get; set; }

	public int Id { get; set; }

	public int? IncId { get; set; }

	public int Index { get; set; }

	public int QualityId { get; set; }

	public string? TitleId { get; set; }

	public string? TitleText { get; set; }

	public string DescId { get; set; } = "";

	public string[]? DescParams { get; set; }

	public bool? TagVisible { get; set; }

	public string? TagId { get; set; }

	public string[]? TagParams { get; set; }

	public bool? UseToggle { get; set; }

	public bool? IsLevelUp { get; set; }

	public bool? NeedLock { get; set; }

	public bool? LockState { get; set; }

	public int? Cost { get; set; }

	public bool? CostEnoughCheck { get; set; }
}
