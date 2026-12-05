namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IShowUiAllT
{
	public EShowUiType Type { get; set; }

	public IShowUiAllT()
	{
		Type = EShowUiType.All;
	}
}
