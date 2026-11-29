using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface IElementalFieldBlockTarget
{
	Func<UPrimitiveComponent?, bool> IsBlockTarget { get; set; }

	ECollisionChannel TargetChannel { get; set; }
}
