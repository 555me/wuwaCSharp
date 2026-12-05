namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRogueRandomEventT
{
	public EShowUiType Type { get; set; }

	public IRogueRandomEventT()
	{
		Type = EShowUiType.All;
	}
}
