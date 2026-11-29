public class SurvivorsRogueItemCard : SurvivorsRogueCardBaseData, ISurvivorsRogueItemCard, ISurvivorsRogueCardBase, ISurvivorsHandbookItemDataBase
{
	public bool? IsNew { get; set; }

	public SurvivorsRogueItemCard()
	{
		Type = ESurvivorsRogueItemType.Normal;
	}
}
