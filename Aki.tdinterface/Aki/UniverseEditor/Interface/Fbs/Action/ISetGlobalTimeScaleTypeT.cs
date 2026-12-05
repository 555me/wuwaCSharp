namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetGlobalTimeScaleTypeT
{
	public ESetTimeScaleType Type { get; set; }

	public ISetGlobalTimeScaleTypeT()
	{
		Type = ESetTimeScaleType.Open;
	}
}
