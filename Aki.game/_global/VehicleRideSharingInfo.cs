using Aki.Protocol;

public class VehicleRideSharingInfo
{
	public int PlayerId;

	public int RoleId;

	public long RoleCreatureId;

	public int Seat = -1;

	public VehicleRideSharingInfo(VehiclePassengerUpdateNotify data)
	{
		PlayerId = data.PlayerId;
		RoleId = data.RoleId;
		RoleCreatureId = data.EntityId;
		Seat = data.SeatId;
	}
}
