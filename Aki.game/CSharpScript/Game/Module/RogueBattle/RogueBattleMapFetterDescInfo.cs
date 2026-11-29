namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapFetterDescInfo : IRogueBattleMapFetterDescInfo
{
	public string TextId { get; set; } = string.Empty;

	public string? Param { get; set; }

	public bool IsReached { get; set; }

	public ERogueResBondEffectType EffectType { get; set; }
}
