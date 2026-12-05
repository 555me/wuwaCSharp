namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IAreaConflictSelectorT
{
	public EAreaConflictSelector Type { get; set; }

	public IAreaConflictSelectorT()
	{
		Type = EAreaConflictSelector.Quest;
	}
}
