namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFocusOnQuestMapMarkT
{
	public EMapMarkType Type { get; set; }

	public int QuestId { get; set; }

	public IFocusOnQuestMapMarkT()
	{
		Type = EMapMarkType.Custom;
		QuestId = 0;
	}
}
