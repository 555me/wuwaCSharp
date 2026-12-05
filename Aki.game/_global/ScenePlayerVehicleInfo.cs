public class ScenePlayerVehicleInfo : EntityVehicleInfo
{
	public int PlayerId;

	public new ScenePlayerVehicleInfo DeepCopy()
	{
		return new ScenePlayerVehicleInfo
		{
			PlayerId = PlayerId,
			EntityCreatureId = EntityCreatureId,
			VehicleCreatureId = VehicleCreatureId,
			Seat = Seat
		};
	}

	public override bool Equals(EntityVehicleInfo info)
	{
		if (info is ScenePlayerVehicleInfo scenePlayerVehicleInfo)
		{
			if (PlayerId == scenePlayerVehicleInfo.PlayerId)
			{
				return base.Equals(info);
			}
			return false;
		}
		return false;
	}
}
