namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IInformationViewConfigT
{
	public TInformationViewUnion InformationView { get; set; }

	public IInformationViewConfigT()
	{
		InformationView = null;
	}
}
