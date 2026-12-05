public class FloroRanchSelectRaceData
{
	public int RaceId { get; set; }

	public FloroRanchSubDungeonData SubDungeonData { get; set; }

	public EFloroRanchActivityDataType ActivityDataType { get; set; }

	public FloroRanchSelectRaceData(int raceId, FloroRanchSubDungeonData subDungeonData, EFloroRanchActivityDataType activityDataType)
	{
		RaceId = raceId;
		SubDungeonData = subDungeonData;
		ActivityDataType = activityDataType;
	}
}
