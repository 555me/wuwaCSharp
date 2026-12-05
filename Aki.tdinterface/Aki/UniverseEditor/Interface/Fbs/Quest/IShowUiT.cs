namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IShowUiT
{
	public EShowUiType Type { get; set; }

	public IShowUiT()
	{
		Type = EShowUiType.All;
	}
}
