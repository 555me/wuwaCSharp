namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ILevelPlayAreaConflictSelectorT
{
	public EAreaConflictSelector Type { get; set; }

	public int Id { get; set; }

	public bool CheckEnterArea { get; set; }

	public ILevelPlayAreaConflictSelectorT()
	{
		Type = EAreaConflictSelector.Quest;
		Id = 0;
		CheckEnterArea = false;
	}
}
