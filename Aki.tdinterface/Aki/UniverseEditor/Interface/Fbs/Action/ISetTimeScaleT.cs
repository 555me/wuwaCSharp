namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetTimeScaleT
{
	public ISetGlobalTimeScaleT Config { get; set; }

	public ISetTimeScaleT()
	{
		Config = null;
	}
}
