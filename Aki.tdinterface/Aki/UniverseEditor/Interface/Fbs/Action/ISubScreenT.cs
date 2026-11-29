namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenT
{
	public EScreenType Type { get; set; }

	public string SubScreenKey { get; set; }

	public ISubScreenT()
	{
		Type = EScreenType.Main;
		SubScreenKey = null;
	}
}
