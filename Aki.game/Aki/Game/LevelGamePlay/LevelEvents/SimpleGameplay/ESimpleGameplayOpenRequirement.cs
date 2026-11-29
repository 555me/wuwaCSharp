using System;

namespace Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay;

[Flags]
public enum ESimpleGameplayOpenRequirement
{
	None = 0,
	Entity = 1,
	BindCreatureData = 3,
	BindSelfEvents = 4
}
