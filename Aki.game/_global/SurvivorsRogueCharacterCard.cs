public class SurvivorsRogueCharacterCard : SurvivorsRogueCardBaseData, ISurvivorsRogueCharacterCard, ISurvivorsRogueCardBase
{
	public int? PropertyId { get; set; }

	public int? LvUpCount { get; set; }

	public SurvivorsRogueCharacterCard()
	{
		Type = ESurvivorsRogueItemType.Character;
	}
}
