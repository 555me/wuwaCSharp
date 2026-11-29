namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableClientFunctionT
{
	public EEnableClientFunctionType Type { get; set; }

	public IEnableClientFunctionT()
	{
		Type = EEnableClientFunctionType.HealthBarDisplay;
	}
}
