namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleMapFetterInfo
{
	int ConfigId { get; set; }

	int Level { get; set; }

	bool IsReached { get; set; }
}
