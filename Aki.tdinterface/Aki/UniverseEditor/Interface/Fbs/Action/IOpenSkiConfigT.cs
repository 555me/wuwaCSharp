namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenSkiConfigT
{
	public ESkiConfig Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public string SkiConfig { get; set; }

	public IOpenSkiConfigT()
	{
		Type = ESkiConfig.Open;
		Target = null;
		SkiConfig = null;
	}
}
