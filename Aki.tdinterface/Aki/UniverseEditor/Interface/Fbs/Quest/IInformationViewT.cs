namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IInformationViewT
{
	public EShowUiType Type { get; set; }

	public int InformationViewId { get; set; }

	public IInformationViewT()
	{
		Type = EShowUiType.All;
		InformationViewId = 0;
	}
}
