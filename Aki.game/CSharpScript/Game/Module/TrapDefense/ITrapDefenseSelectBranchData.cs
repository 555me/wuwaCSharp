namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseSelectBranchData
{
	bool IsInDungeon { get; set; }

	TrapDefenseBuildingDevelopItemData Data { get; set; }
}
