using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class FieldEntry
{
	public required EntityHandle Owner;

	public required UKuroFastCollisionShapeComponent Shape;

	public required Dictionary<EntityHandle, HashSet<UObject>> Overlaps;
}
