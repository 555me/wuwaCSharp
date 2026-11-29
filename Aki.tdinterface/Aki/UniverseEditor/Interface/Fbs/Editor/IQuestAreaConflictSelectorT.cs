namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IQuestAreaConflictSelectorT
{
	public EAreaConflictSelector Type { get; set; }

	public int Id { get; set; }

	public IQuestAreaConflictSelectorT()
	{
		Type = EAreaConflictSelector.Quest;
		Id = 0;
	}
}
