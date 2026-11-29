namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPermanentRogueUiT
{
	public EShowUiType Type { get; set; }

	public ERogueUiType UiType { get; set; }

	public int BindId { get; set; }

	public IPermanentRogueUiT()
	{
		Type = EShowUiType.All;
		UiType = ERogueUiType.None;
		BindId = 0;
	}
}
