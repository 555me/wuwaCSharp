using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierCoreMaterialAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly List<UMaterialInterface?> _originalMaterials = new List<UMaterialInterface>();

	private UPrimitiveComponent? _mesh;

	private ItemMaterialActorController? _exposed;

	private ItemMaterialActorController? _hit;

	private bool _active;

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
		_active = true;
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
		_exposed?.Update(deltaSecond);
		if (_hit == null)
		{
			return;
		}
		_hit.Update(deltaSecond);
		if (_hit.IsValid())
		{
			_hit.UpdateParameters(forceUpdate: true);
			return;
		}
		_hit.Destroy();
		_hit = null;
		ItemMaterialActorController? exposed = _exposed;
		if (exposed != null && exposed.IsValid())
		{
			_exposed.UpdateParameters(forceUpdate: true);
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
		if (_active)
		{
			_active = false;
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
		_mesh = (UPrimitiveComponent?)(object)Component.RuntimeRenderContext.Isms[6];
		UPrimitiveComponent? mesh = _mesh;
		if (mesh != null && ((UnrealObject)mesh).IsValid())
		{
			for (int i = 0; i < _mesh.GetNumMaterials(); i++)
			{
				_originalMaterials.Add(_mesh.GetMaterial(i));
			}
			ItemMaterialControllerActorData coreExposedMaterial = Component.RuntimeBubbleConfig.CoreExposedMaterial;
			if (coreExposedMaterial != null)
			{
				_exposed = new ItemMaterialActorController(Component.RuntimeBarrierActor, coreExposedMaterial, _mesh);
			}
		}
	}

	private void OnCoreHit(FTransformDouble transform)
	{
		UPrimitiveComponent? mesh = _mesh;
		if (mesh != null && ((UnrealObject)mesh).IsValid())
		{
			ItemMaterialControllerActorData coreHitMaterial = Component.RuntimeBubbleConfig.CoreHitMaterial;
			if (coreHitMaterial != null)
			{
				_hit?.Destroy();
				_hit = new ItemMaterialActorController(Component.RuntimeBarrierActor, coreHitMaterial, _mesh);
			}
		}
	}

	private void OnCoreBurst(FTransformDouble transform)
	{
		ClearMaterials();
	}

	private void ClearMaterials()
	{
		_hit?.Destroy();
		_hit = null;
		_exposed?.Destroy();
		_exposed = null;
		RestoreMaterials();
		_originalMaterials.Clear();
		_mesh = null;
	}

	private void RestoreMaterials()
	{
		UPrimitiveComponent? mesh = _mesh;
		if (mesh != null && ((UnrealObject)mesh).IsValid())
		{
			for (int i = 0; i < _originalMaterials.Count; i++)
			{
				_mesh.SetMaterial(i, _originalMaterials[i]);
			}
		}
	}
}
