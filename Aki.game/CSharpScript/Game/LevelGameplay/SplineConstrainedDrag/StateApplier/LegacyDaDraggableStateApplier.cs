using System;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.StateApplier;

public class LegacyDaDraggableStateApplier : IDraggableStateApplier
{
	private int? CurrentHandle;

	private readonly string? DaPath;

	public LegacyDaDraggableStateApplier(string? daPath)
	{
		DaPath = daPath;
	}

	public void Initialize(AActor actor)
	{
	}

	public void ApplyState(AActor actor, EDraggableState state)
	{
		if (state == EDraggableState.Selected)
		{
			AddSelectionMaterial(actor);
		}
		else
		{
			ClearSelectionMaterial();
		}
	}

	public void Dispose(AActor actor)
	{
		ClearSelectionMaterial();
	}

	private void AddSelectionMaterial(AActor actor)
	{
		ClearSelectionMaterial();
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		if (DaPath == null)
		{
			Log.Instance.Warn((ELogModule)107, (ELogAuthor)73, "[LegacyDaDraggableStateApplier] AddSelectionMaterial: DraggableActorEffectDa is empty", new ReadOnlySpan<(string, object)>(("actor", (object)actor)));
			return;
		}
		ISelectionMatCacheEntry selectionMatCacheEntry = SplineConstrainedDragModel.Instance.GetSelectionMatCacheEntry(DaPath);
		ItemMaterialControllerActorData itemMaterialControllerActorData = selectionMatCacheEntry?.Asset;
		if (itemMaterialControllerActorData == null || !((UnrealObject)itemMaterialControllerActorData).IsValid())
		{
			itemMaterialControllerActorData = ResourceSystem.Instance.Load<ItemMaterialControllerActorData>(DaPath, "js_undefined");
			if (itemMaterialControllerActorData == null || !((UnrealObject)itemMaterialControllerActorData).IsValid())
			{
				Log.Instance.Error((ELogModule)107, (ELogAuthor)73, "[LegacyDaDraggableStateApplier] AddSelectionMaterial sync load failed", new ReadOnlySpan<(string, object)>(("path", (object)DaPath)));
				return;
			}
			if (selectionMatCacheEntry != null)
			{
				selectionMatCacheEntry.Asset = itemMaterialControllerActorData;
			}
		}
		CurrentHandle = ItemMaterialManager.Instance.AddMaterialData(actor, itemMaterialControllerActorData);
	}

	private void ClearSelectionMaterial()
	{
		int? currentHandle = CurrentHandle;
		if (currentHandle.HasValue)
		{
			ItemMaterialManager.Instance.DisableActorData(CurrentHandle.Value);
			CurrentHandle = null;
		}
	}
}
