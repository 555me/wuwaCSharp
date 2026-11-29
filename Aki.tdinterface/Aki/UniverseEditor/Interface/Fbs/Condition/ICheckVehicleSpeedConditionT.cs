namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckVehicleSpeedConditionT
{
	public EVehicleConditionType Type { get; set; }

	public ECompare CompareType { get; set; }

	public float Speed { get; set; }

	public ICheckVehicleSpeedConditionT()
	{
		Type = EVehicleConditionType.UsingVehicle;
		CompareType = ECompare.Eq;
		Speed = 0f;
	}
}
