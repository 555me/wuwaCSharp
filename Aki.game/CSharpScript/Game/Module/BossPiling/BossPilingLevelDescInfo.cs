namespace CSharpScript.Game.Module.BossPiling;

public class BossPilingLevelDescInfo : IBossPilingLevelDescInfo
{
	public bool IsFirstLevel { get; set; }

	public int LevelId { get; set; }

	public string LevelMechanism { get; set; }

	public string MonsterDesc { get; set; }

	public string LevelDesc { get; set; }
}
