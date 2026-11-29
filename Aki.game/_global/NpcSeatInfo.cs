public class NpcSeatInfo
{
	public readonly int NpcEntityId;

	public readonly int Seat = -1;

	public ENpcVehicleRideState RideState = ENpcVehicleRideState.MoveToVehicle;

	public int? TargetSplinePbDataId;

	public NpcSeatInfo(int npcEntityId, int seat)
	{
		NpcEntityId = npcEntityId;
		Seat = seat;
	}
}
