public interface ISurvivorsEvolveViewInfo
{
	ESurvivorsRogueItemType SourceType { get; }

	int SourceId { get; }

	string TitleId { get; }

	int EvolveId { get; }

	ESurvivorsRogueItemType? BondType { get; }

	int? BondId { get; }

	bool? PlayTween { get; }

	int[]? WeaponEvolveIds { get; }
}
