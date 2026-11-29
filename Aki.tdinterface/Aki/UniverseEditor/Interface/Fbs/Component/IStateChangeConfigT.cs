namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateChangeConfigT
{
	public string RefreshState { get; set; }

	public string SubDestroyState { get; set; }

	public IStateChangeConfigT()
	{
		RefreshState = null;
		SubDestroyState = null;
	}
}
