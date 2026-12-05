using System;
using System.Collections.Generic;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range.RangeShape;

public class UnsupportedRangeShape : IRangeShape
{
	public void InitializeRangeShape(Action<bool> onInitialized)
	{
		onInitialized(obj: false);
	}

	public void RegisterOverlapCallback(Action<AActor?, bool> onOverlap)
	{
	}

	public void UnregisterOverlapCallback()
	{
	}

	public void RefreshOverlapState()
	{
	}

	public IReadOnlyList<AActor> GetCurrentOverlappingActors()
	{
		return Array.Empty<AActor>();
	}

	public void ClearRangeShape()
	{
	}
}
