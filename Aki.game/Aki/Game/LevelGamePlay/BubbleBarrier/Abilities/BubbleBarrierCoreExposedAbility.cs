using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierCoreExposedAbility : BubbleBarrierEffectAbilityBase
{
	private int _effect;

	private int _phaseVersion;

	private FTransformDouble _transform;

	public BubbleBarrierCoreExposedAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	protected override void OnEffectActivated()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Component.CorePhaseEntered += OnCorePhaseEntered;
		Component.CoreHit += OnCoreHit;
		Component.CoreBurst += OnCoreBurst;
		if (Component.BarrierState == BubbleBarrierDefine.EBubbleBarrierState.CorePhase && Component.TryGetCoreEffectTransform(out var transform))
		{
			OnCorePhaseEntered(transform);
		}
	}

	protected override void OnEffectDeactivated()
	{
		Component.CorePhaseEntered -= OnCorePhaseEntered;
		Component.CoreHit -= OnCoreHit;
		Component.CoreBurst -= OnCoreBurst;
		StopCoreEffect();
	}

	private void OnCorePhaseEntered(FTransformDouble transform)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		StopCoreEffect();
		_transform = transform;
		int version = _phaseVersion;
		_effect = SpawnEffect(((FSoftObjectPtr)Config.CoreExposedEffect).ToAssetPathName(), transform, persistent: true, () => version == _phaseVersion, () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _transform;
		});
	}

	private void OnCoreHit(FTransformDouble transform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		_transform = transform;
		if (EffectSystem.Instance.IsValid(_effect))
		{
			EffectSystem.Instance.GetEffectActor(_effect).D_K2_SetActorRelativeTransform(in transform, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
		}
	}

	private void OnCoreBurst(FTransformDouble transform)
	{
		StopCoreEffect();
	}

	private void StopCoreEffect()
	{
		_phaseVersion++;
		StopEffect(ref _effect);
	}
}
