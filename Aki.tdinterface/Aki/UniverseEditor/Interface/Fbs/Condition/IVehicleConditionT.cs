namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IVehicleConditionT
{
	public EVehicleConditionType Type { get; set; }

	public IVehicleConditionT()
	{
		Type = EVehicleConditionType.UsingVehicle;
	}
}
