using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class ElementalFieldTarget
{
	public required EntityHandle Detectable { get; set; }

	public required List<UObject> Shapes { get; set; }
}
