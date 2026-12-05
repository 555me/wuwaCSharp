namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISkiConfigTypeT
{
	public ESkiConfig Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public ISkiConfigTypeT()
	{
		Type = ESkiConfig.Open;
		Target = null;
	}
}
