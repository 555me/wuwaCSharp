using System;
using System.Collections.Generic;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public interface IRangeShape
{
	void InitializeRangeShape(Action<bool> onInitialized);

	void RegisterOverlapCallback(Action<AActor?, bool> onOverlap);

	void UnregisterOverlapCallback();

	void RefreshOverlapState();

	IReadOnlyList<AActor> GetCurrentOverlappingActors();

	void ClearRangeShape();
}
