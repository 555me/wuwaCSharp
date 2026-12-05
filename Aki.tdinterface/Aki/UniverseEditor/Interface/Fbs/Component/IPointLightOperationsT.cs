namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointLightOperationsT
{
	public IEntityMatchT Match { get; set; }

	public string SwitchToTargetState { get; set; }

	public IPointLightOperationsT()
	{
		Match = null;
		SwitchToTargetState = null;
	}
}
