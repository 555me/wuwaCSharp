using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class DetectableEntry
{
	public required EntityHandle Owner;

	public required List<UObject> Shapes;
}
