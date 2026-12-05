namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScaleConfigT
{
	public bool IgnoreGlobalTimeScale { get; set; }

	public ITimeScaleConfigT()
	{
		IgnoreGlobalTimeScale = false;
	}
}
