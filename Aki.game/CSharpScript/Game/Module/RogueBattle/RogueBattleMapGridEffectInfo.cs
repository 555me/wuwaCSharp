namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapGridEffectInfo : IRogueBattleMapGridEffectInfo
{
	public string TagKey { get; set; } = string.Empty;

	public int Count { get; set; }

	public bool IsRatio { get; set; }

	public string Icon { get; set; } = string.Empty;
}
