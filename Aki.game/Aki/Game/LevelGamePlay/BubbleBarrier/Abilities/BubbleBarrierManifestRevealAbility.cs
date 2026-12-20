using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierManifestRevealAbility : BubbleBarrierManifestMaskAbilityBase
{
	public override bool NeedTickInternal => true;

	public BubbleBarrierManifestRevealAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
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
		if (visible)
		{
			AnimateTo(1f);
		}
		else if (Component.CanConcealManifest())
		{
			StopAnimation();
		}
		else
		{
			AnimateTo(0f, immediate: true);
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		Component.ManifestVisibilityChanged -= OnVisibilityChanged;
		StopAnimation();
		ApplyAlpha(0f);
	}
}
