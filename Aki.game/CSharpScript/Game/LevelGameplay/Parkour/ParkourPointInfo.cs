namespace CSharpScript.Game.LevelGamePlay.Parkour;

public class ParkourPointInfo
{
	public TsParkourCheckPoint? Point;

	public bool IsRecycled;

	public ParkourPointInfo(TsParkourCheckPoint point)
	{
		Point = point;
		IsRecycled = false;
	}
}
