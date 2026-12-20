using System;
using AkiClient.Game.Aki.GamePlay.Bubble;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierCoreBurstAbility : BubbleBarrierAbilityBase
{
	public BubbleBarrierCoreBurstAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		Component.CoreBurst += OnCoreBurst;
	}

	public override void OnDeactivated(Entity entity)
	{
		Component.CoreBurst -= OnCoreBurst;
	}

	private void OnCoreBurst(FTransformDouble transform)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		BubbleBarrierComponent component = Component;
		if (component == null)
		{
			return;
		}
		USceneComponent runtimeRootComponent = component.RuntimeRootComponent;
		if (runtimeRootComponent == null)
		{
			return;
		}
		PDA_BubbleBarrierConfig_C runtimeBubbleConfig = component.RuntimeBubbleConfig;
		if (runtimeBubbleConfig == null || !((UnrealObject)runtimeRootComponent).IsValid())
		{
			return;
		}
		FTransformDouble val = runtimeRootComponent.D_K2_GetComponentToWorld();
		FTransformDouble val2 = (ref transform) * (ref val);
		PlayBurstCameraShake(runtimeBubbleConfig, val2);
		string path = ((FSoftObjectPtr)runtimeBubbleConfig.CoreBurstEffect).ToAssetPathName();
		if (string.IsNullOrWhiteSpace(path))
		{
			return;
		}
		EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(val2), path, "BubbleBarrier.CoreBurst.Spawn", null, EEffectType.Scene, null, (ELoadEffectResult result, int _) =>
		{
			if (result == ELoadEffectResult.Fail)
			{
				Log.Instance.Warn((ELogModule)109, (ELogAuthor)73, "[BubbleBarrier] 核心爆炸特效加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
			}
		}, null, prepare: false, forceCreateActor: true);
	}

	private static void PlayBurstCameraShake(PDA_BubbleBarrierConfig_C config, FTransformDouble worldTransform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		TSubclassOf<UCameraShakeBase> coreBurstCameraShake = config.CoreBurstCameraShake;
		if (coreBurstCameraShake.IsValid())
		{
			CameraController.Instance.PlayWorldCameraShake(coreBurstCameraShake, worldTransform.GetLocation(), config.CoreBurstShakeInnerRadius, config.CoreBurstShakeOuterRadius, config.CoreBurstShakeFalloff, shakeTowardsEpicenter: false);
		}
	}
}
