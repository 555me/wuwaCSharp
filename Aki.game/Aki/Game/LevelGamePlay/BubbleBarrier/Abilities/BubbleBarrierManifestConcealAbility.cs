using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierManifestConcealAbility : BubbleBarrierManifestMaskAbilityBase
{
	public override bool NeedTickInternal => true;

	public BubbleBarrierManifestConcealAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		Component.ManifestVisibilityChanged += OnVisibilityChanged;
		OnVisibilityChanged(Component.RuntimeManifestVisible);
	}

	private void OnVisibilityChanged(bool visible)
	{
		if (!visible && Component.CanConcealManifest())
		{
			AnimateTo(0f);
		}
		else
		{
			StopAnimation();
		}
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		base.OnTick(entity, deltaMilliseconds);
		if (!IsAnimating)
		{
			Component.RemoveRuntimeAbility(Type);
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		Component.ManifestVisibilityChanged -= OnVisibilityChanged;
		StopAnimation();
		if (!Component.RuntimeManifestVisible)
		{
			ApplyAlpha(0f);
		}
	}
}
