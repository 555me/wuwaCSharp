using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public interface ITowerDefenseEventTrapInfo : ITowerDefenseEventTrapBaseInfo, ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	string? GridId { get; set; }

	Vector2D Coords { get; set; }

	void UpdateTransform(FVectorDouble position, FRotator rotation);
}
