using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range.RangeShape;

public class ActorRefVolumeRangeShape : IRangeShape
{
	private readonly SceneItemReferenceComponent? SceneItemReferenceComponent;

	private Action<AActor?, bool>? OverlapCallback;

	private bool IsInitialized;

	private bool IsCleared;

	public ActorRefVolumeRangeShape(RangeComponent rangeComponentOwner)
	{
		SceneItemReferenceComponent = ((EntityComponent)rangeComponentOwner).Entity.GetComponent<SceneItemReferenceComponent>();
	}

	public void InitializeRangeShape(Action<bool> onInitialized)
	{
		if (!IsCleared && !IsInitialized)
		{
			IsInitialized = true;
			onInitialized(obj: true);
		}
	}

	public void RegisterOverlapCallback(Action<AActor?, bool> onOverlap)
	{
		UnregisterOverlapCallback();
		OverlapCallback = onOverlap;
		SceneItemReferenceComponent?.AddOnPlayerOverlapCallback(OnPlayerOverlap);
	}

	public void UnregisterOverlapCallback()
	{
		SceneItemReferenceComponent?.RemoveOnPlayerOverlapCallback(OnPlayerOverlap);
		OverlapCallback = null;
	}

	public void RefreshOverlapState()
	{
	}

	public IReadOnlyList<AActor> GetCurrentOverlappingActors()
	{
		AActor myRoleTrigger = RoleTriggerController.Instance.GetMyRoleTrigger();
		SceneItemReferenceComponent? sceneItemReferenceComponent = SceneItemReferenceComponent;
		if (sceneItemReferenceComponent == null || !sceneItemReferenceComponent.IsPlayerOverlappedRefVolume() || myRoleTrigger == null || !((UnrealObject)myRoleTrigger).IsValid())
		{
			return Array.Empty<AActor>();
		}
		return new _003C_003Ez__ReadOnlySingleElementList<AActor>(myRoleTrigger);
	}

	private void OnPlayerOverlap(bool isEnter)
	{
		OverlapCallback?.Invoke(RoleTriggerController.Instance.GetMyRoleTrigger(), isEnter);
	}

	public void ClearRangeShape()
	{
		if (!IsCleared)
		{
			IsCleared = true;
			UnregisterOverlapCallback();
		}
	}
}
