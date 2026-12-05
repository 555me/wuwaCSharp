namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityOwnerQuestT
{
	public EEntityOwnerType Type { get; set; }

	public int QuestId { get; set; }

	public IEntityOwnerQuestT()
	{
		Type = EEntityOwnerType.Quest;
		QuestId = 0;
	}
}
