using Aki.Protocol;
using UnrealEngine;

public class OtherScenePlayerData
{
	public int PlayerId;

	public int MapId;

	public int Area;

	public Vector? Location;

	public OtherScenePlayerData(int playerId, int mapId, Vector? location, int areaId)
	{
		PlayerId = playerId;
		MapId = mapId;
		Location = Vector.Create((IVector)(object)location);
		Area = areaId;
	}

	public void SetLocation(Vector? location)
	{
		Vector? location2 = Location;
		if (location2 != null)
		{
			location2.Set(location?.X ?? 0.0, location?.Y ?? 0.0, location?.Z ?? 0.0);
		}
	}
}
