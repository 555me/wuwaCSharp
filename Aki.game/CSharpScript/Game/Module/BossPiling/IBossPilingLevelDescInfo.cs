namespace CSharpScript.Game.Module.BossPiling;

public interface IBossPilingLevelDescInfo
{
	bool IsFirstLevel { get; set; }

	int LevelId { get; set; }

	string LevelMechanism { get; set; }

	string MonsterDesc { get; set; }

	string LevelDesc { get; set; }
}
