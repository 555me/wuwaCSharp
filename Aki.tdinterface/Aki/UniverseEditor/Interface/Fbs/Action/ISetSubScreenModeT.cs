namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetSubScreenModeT
{
	public TSubScreenModeUnion Config { get; set; }

	public ISetSubScreenModeT()
	{
		Config = null;
	}
}
