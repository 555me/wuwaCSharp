public interface ISurvivorsRogueItemCard : ISurvivorsRogueCardBase
{
	new ESurvivorsRogueItemType Type { get; }

	new int Id { get; }

	bool? IsNew { get; }
}
