public class EntityVehicleInfo
{
	public long EntityCreatureId;

	public long VehicleCreatureId;

	public int Seat = -1;

	public ELeaveVehicleType ExitType;

	public EntityVehicleInfo DeepCopy()
	{
		return new EntityVehicleInfo
		{
			EntityCreatureId = EntityCreatureId,
			VehicleCreatureId = VehicleCreatureId,
			Seat = Seat
		};
	}

	public virtual bool Equals(EntityVehicleInfo info)
	{
		if (EntityCreatureId == info.EntityCreatureId && VehicleCreatureId == info.VehicleCreatureId)
		{
			return Seat == info.Seat;
		}
		return false;
	}
}
