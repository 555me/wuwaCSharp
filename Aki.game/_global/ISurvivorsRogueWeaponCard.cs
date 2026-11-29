public interface ISurvivorsRogueWeaponCard : ISurvivorsRogueCardBase
{
	new ESurvivorsRogueItemType Type { get; }

	new int Id { get; }

	int? PropertyId { get; }

	int? LvUpCount { get; }

	bool? WeaponBondInfo { get; }
}
