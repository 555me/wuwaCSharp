namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseSelectBranchData : ITrapDefenseSelectBranchData
{
	public bool IsInDungeon { get; set; }

	public TrapDefenseBuildingDevelopItemData Data { get; set; }
}
