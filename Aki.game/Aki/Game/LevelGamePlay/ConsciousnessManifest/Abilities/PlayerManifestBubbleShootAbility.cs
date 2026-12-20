using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public sealed class PlayerManifestBubbleShootAbility : PlayerManifestAbilityBase
{
	private const float AIM_PREVIEW_INTERVAL_MILLISECONDS = 50f;

	private float AimPreviewElapsedMilliseconds;

	public override bool NeedTickInternal => true;

	public PlayerManifestBubbleShootAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		AimPreviewElapsedMilliseconds = 50f;
		EventSystem.Instance.AddWithTarget((object)entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnBulletDestroy));
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		ConsciousnessManifestBubbleShotUtils.UpdateAim(entity, Component.Context);
		AimPreviewElapsedMilliseconds += deltaMilliseconds;
		if (AimPreviewElapsedMilliseconds >= 50f)
		{
			AimPreviewElapsedMilliseconds = 0f;
			ConsciousnessManifestBubbleShotUtils.UpdateAimPreview(Component.Context);
		}
		ConsciousnessManifestDebugDrawUtils.DrawPendingBubbleShots(Component.Context);
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget((object)entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnBulletDestroy));
		AimPreviewElapsedMilliseconds = 0f;
		ConsciousnessManifestBubbleShotUtils.ClearAimPreviews();
		ConsciousnessManifestContext consciousnessManifestContext = Component?.Context;
		if (consciousnessManifestContext != null)
		{
			ConsciousnessManifestBubbleShotUtils.ClearPendingShots(consciousnessManifestContext);
			consciousnessManifestContext.ColorStateTag.Clear();
		}
	}

	private void OnBulletDestroy(BulletInfo bulletInfo)
	{
		ConsciousnessManifestComponent component = Component;
		if (component != null)
		{
			ConsciousnessManifestBubbleShotUtils.OnBulletDestroyed(((EntityComponent)component).Entity, component.Context, bulletInfo);
		}
	}
}
