public class SurvivorsEvolveViewInfo : ISurvivorsEvolveViewInfo
{
	public ESurvivorsRogueItemType SourceType { get; set; }

	public int SourceId { get; set; }

	public string TitleId { get; set; } = "";

	public int EvolveId { get; set; }

	public ESurvivorsRogueItemType? BondType { get; set; }

	public int? BondId { get; set; }

	public bool? PlayTween { get; set; }

	public int[]? WeaponEvolveIds { get; set; }
}
