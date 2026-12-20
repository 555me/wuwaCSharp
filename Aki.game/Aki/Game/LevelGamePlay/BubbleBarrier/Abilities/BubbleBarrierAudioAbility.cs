using System;
using Aki.Game.LevelGamePlay.ConsciousnessManifest;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierAudioAbility : BubbleBarrierEffectAbilityBase
{
	public BubbleBarrierAudioAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	protected override void OnEffectActivated()
	{
		Component.ShotAttached += OnShotAttached;
		Component.EliminationBurstStarted += OnEliminationBurstStarted;
		Component.CoreHit += OnCoreHit;
		Component.CoreBurst += OnCoreBurst;
	}

	protected override void OnEffectDeactivated()
	{
		Component.ShotAttached -= OnShotAttached;
		Component.EliminationBurstStarted -= OnEliminationBurstStarted;
		Component.CoreHit -= OnCoreHit;
		Component.CoreBurst -= OnCoreBurst;
	}

	private void OnShotAttached(FTransformDouble transform)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PDA_ConsciousnessManifestBubbleProfile_C profile = GetProfile();
		if (profile != null)
		{
			Play(profile.BubbleHitAkEvent, transform);
		}
	}

	private void OnEliminationBurstStarted()
	{
		Schedule(Math.Max(0f, Config.EliminateAudioDelay - Config.EliminateMeshHideDelay) * 1000f, () =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			PDA_ConsciousnessManifestBubbleProfile_C profile = GetProfile();
			if (profile != null)
			{
				Play(profile.BubbleEliminateAkEvent, FTransformDouble.Identity);
			}
		});
	}

	private void OnCoreHit(FTransformDouble transform)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PDA_ConsciousnessManifestBubbleProfile_C profile = GetProfile();
		if (profile != null)
		{
			Play(profile.CoreHitAkEvent, transform);
		}
	}

	private void OnCoreBurst(FTransformDouble transform)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PDA_ConsciousnessManifestBubbleProfile_C profile = GetProfile();
		if (profile != null)
		{
			Play(profile.CoreBurstAkEvent, transform);
		}
	}

	private static PDA_ConsciousnessManifestBubbleProfile_C? GetProfile()
	{
		return ConsciousnessManifestSessionRegistry.GetActiveContext()?.ActiveProfile as PDA_ConsciousnessManifestBubbleProfile_C;
	}

	private void Play(TSoftObjectPtr<UAkAudioEvent> akEvent, FTransformDouble localTransform)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)Root).IsValid())
		{
			return;
		}
		string text = ((FSoftObjectPtr)akEvent).ToAssetPathName();
		if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, "None", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = AudioSystem.Instance.parseAudioEventPath(text);
			if (!string.IsNullOrEmpty(text2))
			{
				AudioSystem instance = AudioSystem.Instance;
				FTransformDouble val = Root.D_K2_GetComponentToWorld();
				instance.PostEvent(text2, (Nullable)((ref localTransform) * (ref val)), (Nullable)null);
			}
		}
	}
}
