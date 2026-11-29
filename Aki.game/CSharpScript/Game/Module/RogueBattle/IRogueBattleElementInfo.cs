namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleElementInfo
{
	int ElementId { get; set; }

	int Count { get; set; }

	bool IsPreview { get; set; }
}
