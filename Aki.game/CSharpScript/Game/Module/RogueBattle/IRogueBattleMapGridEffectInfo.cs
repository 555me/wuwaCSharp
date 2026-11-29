namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleMapGridEffectInfo
{
	string TagKey { get; set; }

	int Count { get; set; }

	bool IsRatio { get; set; }

	string Icon { get; set; }
}
