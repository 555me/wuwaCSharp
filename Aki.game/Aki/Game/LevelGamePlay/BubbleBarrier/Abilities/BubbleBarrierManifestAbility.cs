using Aki.Game.LevelGamePlay.ConsciousnessManifest;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

public sealed class BubbleBarrierManifestAbility : BubbleBarrierAbilityBase
{
	public BubbleBarrierManifestAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		if (base.OnAddAbility(entity))
		{
			BubbleBarrierComponent? component = Component;
			if (component == null)
			{
				return false;
			}
			AActor? runtimeBarrierActor = component.RuntimeBarrierActor;
			return ((runtimeBarrierActor != null) ? new bool?(((UnrealObject)runtimeBarrierActor).IsValid()) : ((bool?)null)) == true;
		}
		return false;
	}

	public override void OnActivated(Entity entity)
	{
		BubbleBarrierComponent component = Component;
		ConsciousnessRevealEntry entry = new ConsciousnessRevealEntry
		{
			TargetKey = ConsciousnessManifestRegistry.GetEntityTargetKey(((ObjectBase)entity).Id),
			EntityId = ((ObjectBase)entity).Id,
			Entity = entity,
			Actor = component.RuntimeBarrierActor,
			Source = EConsciousnessRevealSource.BubbleBarrier,
			Type = EConsciousnessRevealType.BubbleBarrier,
			SpecificScanType = (entity.GetComponent<ScanComponent>()?.GetSpecificScanType() ?? 0),
			MatchSpecificScanType = (int scanType) => entity.GetComponent<ScanComponent>()?.MatchSpecificScanType(scanType) ?? false,
			GetLocation = () => entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy,
			TryGetScanBounds = TryGetScanBounds,
			SetVisible = component.SetManifestVisible,
			OnEnterRange = (int scanType) =>
			{
				entity.GetComponent<ScanComponent>()?.StartProcess(scanType);
			},
			GetTarget = () => component
		};
		ConsciousnessManifestRegistry.Instance.Register(entry);
		component.SetManifestVisible(ConsciousnessManifestSessionRegistry.TryAcceptRevealedTarget(entry), immediate: false);
	}

	private bool TryGetScanBounds(PDA_ConsciousnessManifestProfile_C profile, out ConsciousnessRevealBounds bounds)
	{
		bounds = default;
		if (Component != null)
		{
			return ConsciousnessRevealBoundsUtils.TryGetBubbleBounds(Component, profile, out bounds);
		}
		return false;
	}

	public override void OnDeactivated(Entity entity)
	{
		ConsciousnessManifestRegistry.Instance.UnregisterEntity(((ObjectBase)entity).Id);
		Component?.SetManifestVisible(visible: false, immediate: true);
	}
}
