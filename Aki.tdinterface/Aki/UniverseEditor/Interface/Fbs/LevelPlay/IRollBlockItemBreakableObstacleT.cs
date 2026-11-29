namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockItemBreakableObstacleT
{
	public ERollBlockItemType Type { get; set; }

	public int Key { get; set; }

	public IRollBlockPathT Path { get; set; }

	public IRollBlockItemBreakableObstacleT()
	{
		Type = ERollBlockItemType.BreakableObstacle;
		Key = 0;
		Path = null;
	}
}
