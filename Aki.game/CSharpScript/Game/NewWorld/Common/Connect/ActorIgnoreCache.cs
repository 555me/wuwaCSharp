using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Connect;

internal sealed class ActorIgnoreCache
{
	public Entity? Entity;

	public readonly List<AActor> Actors = new List<AActor>();

	public bool Ready;
}
