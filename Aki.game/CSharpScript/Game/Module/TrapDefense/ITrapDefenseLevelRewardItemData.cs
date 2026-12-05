namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseLevelRewardItemData
{
	ETrapDefenseLevelRewardItemType ItemType { get; }

	string TypeNameKey { get; }

	TrapDefenseLevelData LevelData { get; }
}
