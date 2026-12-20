using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierCoreMaterialAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly List<UMaterialInterface?> OriginalMaterials = new List<UMaterialInterface>();

	private UPrimitiveComponent? Mesh;

	private ItemMaterialActorController? Exposed;

	private ItemMaterialActorController? Hit;

	private bool Active;

	public override bool NeedTickInternal => true;

	public override bool OnAddAbility(Entity entity)
	{
		if (base.OnAddAbility(entity))
		{
			AActor? runtimeBarrierActor = Component.RuntimeBarrierActor;
			if (runtimeBarrierActor != null && ((UnrealObject)runtimeBarrierActor).IsValid() && Component.RuntimeRenderer != null)
			{
				return Component.RuntimeBubbleConfig != null;
			}
		}
		return false;
	}

	public override void OnActivated(Entity entity)
	{
		Active = true;
		Component.CorePhaseEntered += OnCorePhaseEntered;
		Component.CoreHit += OnCoreHit;
		Component.CoreBurst += OnCoreBurst;
		if (Component.BarrierState == BubbleBarrierDefine.EBubbleBarrierState.CorePhase)
		{
			InitializeMaterials();
		}
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		float deltaSecond = Math.Max(deltaMilliseconds, 0f) * 0.001f;
		Exposed?.Update(deltaSecond);
		if (Hit == null)
		{
			return;
		}
		Hit.Update(deltaSecond);
		if (Hit.IsValid())
		{
			Hit.UpdateParameters(forceUpdate: true);
			return;
		}
		Hit.Destroy();
		Hit = null;
		ItemMaterialActorController? exposed = Exposed;
		if (exposed != null && exposed.IsValid())
		{
			Exposed.UpdateParameters(forceUpdate: true);
		}
		else
		{
			RestoreMaterials();
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		Deactivate();
	}

	public override void OnDestroy(Entity entity)
	{
		Deactivate();
		base.OnDestroy(entity);
	}

	private void Deactivate()
	{
		if (Active)
		{
			Active = false;
			Component.CorePhaseEntered -= OnCorePhaseEntered;
			Component.CoreHit -= OnCoreHit;
			Component.CoreBurst -= OnCoreBurst;
			ClearMaterials();
		}
	}

	private void OnCorePhaseEntered(FTransformDouble transform)
	{
		InitializeMaterials();
	}

	private void InitializeMaterials()
	{
		ClearMaterials();
		Mesh = (UPrimitiveComponent?)(object)Component.RuntimeRenderContext.Isms[6];
		UPrimitiveComponent? mesh = Mesh;
		if (mesh != null && ((UnrealObject)mesh).IsValid())
		{
			for (int i = 0; i < Mesh.GetNumMaterials(); i++)
			{
				OriginalMaterials.Add(Mesh.GetMaterial(i));
			}
			ItemMaterialControllerActorData coreExposedMaterial = Component.RuntimeBubbleConfig.CoreExposedMaterial;
			if (coreExposedMaterial != null)
			{
				Exposed = new ItemMaterialActorController(Component.RuntimeBarrierActor, coreExposedMaterial, Mesh);
			}
		}
	}

	private void OnCoreHit(FTransformDouble transform)
	{
		UPrimitiveComponent? mesh = Mesh;
		if (mesh != null && ((UnrealObject)mesh).IsValid())
		{
			ItemMaterialControllerActorData coreHitMaterial = Component.RuntimeBubbleConfig.CoreHitMaterial;
			if (coreHitMaterial != null)
			{
				Hit?.Destroy();
				Hit = new ItemMaterialActorController(Component.RuntimeBarrierActor, coreHitMaterial, Mesh);
			}
		}
	}

	private void OnCoreBurst(FTransformDouble transform)
	{
		ClearMaterials();
	}

	private void ClearMaterials()
	{
		Hit?.Destroy();
		Hit = null;
		Exposed?.Destroy();
		Exposed = null;
		RestoreMaterials();
		OriginalMaterials.Clear();
		Mesh = null;
	}

	private void RestoreMaterials()
	{
		UPrimitiveComponent? mesh = Mesh;
		if (mesh != null && ((UnrealObject)mesh).IsValid())
		{
			for (int i = 0; i < OriginalMaterials.Count; i++)
			{
				Mesh.SetMaterial(i, OriginalMaterials[i]);
			}
		}
	}
}
