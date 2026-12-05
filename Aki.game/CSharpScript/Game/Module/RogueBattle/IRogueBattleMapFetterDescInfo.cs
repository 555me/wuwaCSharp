namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleMapFetterDescInfo
{
	string TextId { get; set; }

	string? Param { get; set; }

	bool IsReached { get; set; }

	ERogueResBondEffectType EffectType { get; set; }
}
