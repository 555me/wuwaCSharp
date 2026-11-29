public class SurvivorsRogueWeaponCard : SurvivorsRogueCardBaseData, ISurvivorsRogueWeaponCard, ISurvivorsRogueCardBase
{
	public int? PropertyId { get; set; }

	public int? LvUpCount { get; set; }

	public bool? WeaponBondInfo { get; set; }

	public SurvivorsRogueWeaponCard()
	{
		Type = ESurvivorsRogueItemType.Weapon;
	}
}
