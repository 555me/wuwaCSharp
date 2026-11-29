using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public sealed class PlayerManifestBubbleShootAbility : PlayerManifestAbilityBase
{
	private const float AIM_PREVIEW_INTERVAL_MILLISECONDS = 50f;

	private float _aimPreviewElapsedMilliseconds;

	public override bool NeedTickInternal => true;

	public PlayerManifestBubbleShootAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		_aimPreviewElapsedMilliseconds = 50f;
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		ConsciousnessManifestBubbleShotUtils.UpdateAim(entity, Component.Context);
		_aimPreviewElapsedMilliseconds += deltaMilliseconds;
		if (_aimPreviewElapsedMilliseconds >= 50f)
		{
			_aimPreviewElapsedMilliseconds = 0f;
			ConsciousnessManifestBubbleShotUtils.UpdateAimPreview(Component.Context);
		}
		ConsciousnessManifestDebugDrawUtils.DrawPendingBubbleShots(Component.Context);
	}

	public override void OnDeactivated(Entity entity)
	{
		_aimPreviewElapsedMilliseconds = 0f;
		ConsciousnessManifestBubbleShotUtils.ClearAimPreviews();
		ConsciousnessManifestContext consciousnessManifestContext = Component?.Context;
		if (consciousnessManifestContext != null)
		{
			ConsciousnessManifestBubbleShotUtils.ClearPendingShots(consciousnessManifestContext);
			consciousnessManifestContext.ColorStateTag.Clear();
		}
	}
}
