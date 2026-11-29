using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public interface ITowerDefenseEventSpecialCellInfo : ITowerDefenseEventSpecialCellBaseInfo, ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	string? GridId { get; set; }

	Vector2D Coords { get; set; }

	void UpdateTransform(FVectorDouble position, FRotator rotation);
}
