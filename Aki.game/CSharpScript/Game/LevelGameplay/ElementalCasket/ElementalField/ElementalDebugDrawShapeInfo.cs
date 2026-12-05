using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class ElementalDebugDrawShapeInfo : IElementalDebugDrawShapeInfo
{
	public required UObject Shape { get; set; }

	public required EElementalFieldDebugShapeRole Role { get; set; }
}
