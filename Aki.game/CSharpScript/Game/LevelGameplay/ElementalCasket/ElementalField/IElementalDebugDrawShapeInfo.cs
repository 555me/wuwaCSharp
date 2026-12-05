using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface IElementalDebugDrawShapeInfo
{
	UObject Shape { get; set; }

	EElementalFieldDebugShapeRole Role { get; set; }
}
