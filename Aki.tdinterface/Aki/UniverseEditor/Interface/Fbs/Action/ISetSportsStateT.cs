namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetSportsStateT
{
	public TSportStateUnion Config { get; set; }

	public ISetSportsStateT()
	{
		Config = null;
	}
}
