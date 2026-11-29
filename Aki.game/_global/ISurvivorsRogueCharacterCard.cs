public interface ISurvivorsRogueCharacterCard : ISurvivorsRogueCardBase
{
	new ESurvivorsRogueItemType Type { get; }

	new int Id { get; }

	int? PropertyId { get; }

	int? LvUpCount { get; }
}
