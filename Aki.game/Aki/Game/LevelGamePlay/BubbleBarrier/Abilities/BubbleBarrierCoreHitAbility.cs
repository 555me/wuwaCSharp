using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierCoreHitAbility : BubbleBarrierEffectAbilityBase
{
	public BubbleBarrierCoreHitAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	protected override void OnEffectActivated()
	{
		Component.CoreHit += OnCoreHit;
	}

	protected override void OnEffectDeactivated()
	{
		Component.CoreHit -= OnCoreHit;
	}

	private void OnCoreHit(FTransformDouble transform)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SpawnEffect(((FSoftObjectPtr)Config.CoreHitEffect).ToAssetPathName(), transform);
	}
}
