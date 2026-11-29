namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IUnlockQuestT
{
	public EGmCommand Type { get; set; }

	public int QuestId { get; set; }

	public IUnlockQuestT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		QuestId = 0;
	}
}
