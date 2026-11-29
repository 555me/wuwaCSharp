namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public interface ITowerDefenseEventSpecialCellBaseInfo : ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	int CellType { get; set; }

	Vector2D GridSize { get; set; }
}
