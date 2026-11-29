namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseSkiConfigT
{
	public ESkiConfig Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public ICloseSkiConfigT()
	{
		Type = ESkiConfig.Open;
		Target = null;
	}
}
