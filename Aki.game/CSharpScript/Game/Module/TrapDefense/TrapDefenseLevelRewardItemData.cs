namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseLevelRewardItemData : ITrapDefenseLevelRewardItemData
{
	public ETrapDefenseLevelRewardItemType ItemType { get; set; }

	public string TypeNameKey { get; set; } = "";

	public TrapDefenseLevelData LevelData { get; set; }
}
