namespace CSharpScript.Game.Module.RogueBattle;

public interface IRogueBattleMapAttrFettersInfo
{
	int ConfigId { get; set; }

	bool IsUnlock { get; set; }

	int Level { get; set; }

	bool? IsMaxLevel { get; set; }
}
