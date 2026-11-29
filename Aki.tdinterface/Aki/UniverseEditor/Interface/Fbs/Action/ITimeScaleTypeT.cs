namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITimeScaleTypeT
{
	public ETimeScaleType Type { get; set; }

	public ITimeScaleTypeT()
	{
		Type = ETimeScaleType.Global;
	}
}
