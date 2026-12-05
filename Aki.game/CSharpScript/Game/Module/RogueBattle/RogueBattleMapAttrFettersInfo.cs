namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapAttrFettersInfo : IRogueBattleMapAttrFettersInfo
{
	public int ConfigId { get; set; }

	public bool IsUnlock { get; set; }

	public int Level { get; set; }

	public bool? IsMaxLevel { get; set; }
}
