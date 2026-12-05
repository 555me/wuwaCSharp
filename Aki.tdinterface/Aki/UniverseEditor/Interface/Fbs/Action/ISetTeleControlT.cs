namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetTeleControlT
{
	public TSetTeleControlConfigUnion Config { get; set; }

	public ISetTeleControlT()
	{
		Config = null;
	}
}
