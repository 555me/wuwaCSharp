using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.StateApplier;

public class MaterialParamDraggableStateApplier : IDraggableStateApplier
{
	private List<UStaticMeshComponent> CachedStaticMeshComponents = new List<UStaticMeshComponent>();

	public void Initialize(AActor actor)
	{
		CollectStaticMeshComponents(actor);
		WriteStateParams(0, 0, 0);
	}

	public void ApplyState(AActor actor, EDraggableState state)
	{
		if (CachedStaticMeshComponents.Count == 0)
		{
			CollectStaticMeshComponents(actor);
		}
		switch (state)
		{
		case EDraggableState.Selectable:
			WriteStateParams(1, 0, 0);
			break;
		case EDraggableState.Hover:
			WriteStateParams(0, 1, 0);
			break;
		case EDraggableState.Selected:
			WriteStateParams(0, 0, 1);
			break;
		default:
			WriteStateParams(0, 0, 0);
			break;
		}
	}

	public void Dispose(AActor actor)
	{
		if (CachedStaticMeshComponents.Count == 0)
		{
			CollectStaticMeshComponents(actor);
		}
		WriteStateParams(0, 0, 0);
		CachedStaticMeshComponents = new List<UStaticMeshComponent>();
	}

	private void CollectStaticMeshComponents(AActor actor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		CachedStaticMeshComponents = new List<UStaticMeshComponent>();
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		TArray<UActorComponent> val = actor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		if (val == null || val.Num() == 0)
		{
			return;
		}
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			UStaticMeshComponent val3 = (UStaticMeshComponent)(object)((val2 is UStaticMeshComponent) ? val2 : null);
			if (val3 != null && ((UnrealObject)val3).IsValid())
			{
				CachedStaticMeshComponents.Add(val3);
			}
		}
		if (CachedStaticMeshComponents.Count == 0)
		{
			Log.Instance.Warn((ELogModule)109, (ELogAuthor)73, "[MaterialParamDraggableStateApplier] CollectStaticMeshComponents: 可拖拽Actor无StaticMeshComponent来材质表现", new ReadOnlySpan<(string, object)>(("actor", (object)actor)));
		}
	}

	private void WriteStateParams(int state1, int state2, int state3)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		foreach (UStaticMeshComponent cachedStaticMeshComponent in CachedStaticMeshComponents)
		{
			if (cachedStaticMeshComponent != null && ((UnrealObject)cachedStaticMeshComponent).IsValid())
			{
				((UMeshComponent)cachedStaticMeshComponent).SetScalarParameterValueOnMaterials(FNameUtil.GetDynamicFName("EnableState1").Value, (float)state1);
				((UMeshComponent)cachedStaticMeshComponent).SetScalarParameterValueOnMaterials(FNameUtil.GetDynamicFName("EnableState2").Value, (float)state2);
				((UMeshComponent)cachedStaticMeshComponent).SetScalarParameterValueOnMaterials(FNameUtil.GetDynamicFName("EnableState3").Value, (float)state3);
			}
		}
	}
}
