namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetGlobalTimeScaleT
{
	public ETimeScaleType Type { get; set; }

	public TSetGlobalTimeScaleUnion Config { get; set; }

	public ISetGlobalTimeScaleT()
	{
		Type = ETimeScaleType.Global;
		Config = null;
	}
}
