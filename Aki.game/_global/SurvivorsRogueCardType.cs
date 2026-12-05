public class SurvivorsRogueCardType : ISurvivorsRogueCardType
{
	public ISurvivorsRogueItemCard Normal { get; set; }

	public ISurvivorsRogueWeaponCard Weapon { get; set; }

	public ISurvivorsRogueCharacterCard Character { get; set; }
}
