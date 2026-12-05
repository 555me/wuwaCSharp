namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUiAnimConfigT
{
	public string UiStartAnimName { get; set; }

	public string UiEndAnimName { get; set; }

	public IUiAnimConfigT()
	{
		UiStartAnimName = null;
		UiEndAnimName = null;
	}
}
