namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckVehicleTriggerAngleConditionT
{
	public EVehicleConditionType Type { get; set; }

	public float HorizontalAngle { get; set; }

	public float VerticalAngle { get; set; }

	public ICheckVehicleTriggerAngleConditionT()
	{
		Type = EVehicleConditionType.UsingVehicle;
		HorizontalAngle = 0f;
		VerticalAngle = 0f;
	}
}
