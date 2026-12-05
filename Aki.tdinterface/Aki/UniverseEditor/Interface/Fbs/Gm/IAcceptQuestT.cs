namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IAcceptQuestT
{
	public EGmCommand Type { get; set; }

	public int QuestId { get; set; }

	public IAcceptQuestT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		QuestId = 0;
	}
}
