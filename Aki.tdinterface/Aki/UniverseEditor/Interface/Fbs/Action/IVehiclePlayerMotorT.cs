namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehiclePlayerMotorT
{
	public ETargetVehicle Type { get; set; }

	public int SummonPositionEntityId { get; set; }

	public byte NullMask { get; set; }

	public IVehiclePlayerMotorT()
	{
		Type = ETargetVehicle.Current;
		SummonPositionEntityId = 0;
		NullMask = 0;
	}
}
