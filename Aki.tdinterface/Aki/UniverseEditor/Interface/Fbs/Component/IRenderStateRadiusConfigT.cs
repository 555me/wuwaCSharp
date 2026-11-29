namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenderStateRadiusConfigT
{
	public string State { get; set; }

	public float Radius { get; set; }

	public IRenderStateRadiusConfigT()
	{
		State = null;
		Radius = 0f;
	}
}
