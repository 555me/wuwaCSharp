namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsUsingVehicleT
{
	public EVehicleConditionType Type { get; set; }

	public int TargetVehicle { get; set; }

	public EVehicleSeat Seat { get; set; }

	public bool CheckIsBeingUsed { get; set; }

	public byte NullMask { get; set; }

	public ICheckIsUsingVehicleT()
	{
		Type = EVehicleConditionType.UsingVehicle;
		TargetVehicle = 0;
		Seat = EVehicleSeat.Seat0;
		CheckIsBeingUsed = false;
		NullMask = 0;
	}
}
