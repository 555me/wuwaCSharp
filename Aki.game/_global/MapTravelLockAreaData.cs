public class MapTravelLockAreaData
{
	public int AreaId { get; }

	public int ConditionGroupId { get; set; }

	public int JumpId { get; set; }

	public MapTravelLockAreaData(int areaId)
	{
		AreaId = areaId;
	}
}
