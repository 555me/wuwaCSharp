namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyQuestT
{
	public int QuestId { get; set; }

	public bool IsDestroy { get; set; }

	public byte NullMask { get; set; }

	public IDestroyQuestT()
	{
		QuestId = 0;
		IsDestroy = false;
		NullMask = 0;
	}
}
