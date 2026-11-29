namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHealthBarDisplayClientFunctionT
{
	public EEnableClientFunctionType Type { get; set; }

	public int EntityId { get; set; }

	public bool IsVisible { get; set; }

	public IHealthBarDisplayClientFunctionT()
	{
		Type = EEnableClientFunctionType.HealthBarDisplay;
		EntityId = 0;
		IsVisible = false;
	}
}
