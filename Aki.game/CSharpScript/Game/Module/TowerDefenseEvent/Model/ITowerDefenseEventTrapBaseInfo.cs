namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public interface ITowerDefenseEventTrapBaseInfo : ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	int TrapId { get; set; }

	int Level { get; set; }

	int BranchId { get; set; }

	int DefaultCost { get; set; }

	int DeconstructReturn { get; set; }

	Vector2D GridSize { get; set; }

	ETowerDefenseEventTrapPlacementType PlacementType { get; set; }

	bool CanRotate { get; set; }

	int Degree { get; set; }
}
