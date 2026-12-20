using System;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public interface IDynamicRangeActorShape : IRangeActorShape
{
	void AttachRangeActorToParent(AActor? parent, bool resetPosition, Nullable socket);

	void DeactivateRangeActors();
}
