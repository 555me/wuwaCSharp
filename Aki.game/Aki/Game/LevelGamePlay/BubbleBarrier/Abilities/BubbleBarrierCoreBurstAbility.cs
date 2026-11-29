using System;
using AkiClient.Game.Aki.GamePlay.Bubble;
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
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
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
		string path = ((FSoftObjectPtr)runtimeBubbleConfig.CoreBurstEffect).ToAssetPathName();
		if (string.IsNullOrWhiteSpace(path))
		{
			return;
		}
		FTransformDouble val = runtimeRootComponent.D_K2_GetComponentToWorld();
		FTransformDouble value = (ref transform) * (ref val);
		EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(value), path, "BubbleBarrier.CoreBurst.Spawn", null, EEffectType.Scene, null, (ELoadEffectResult result, int _) =>
		{
			if (result == ELoadEffectResult.Fail)
			{
				Log.Instance.Warn((ELogModule)109, (ELogAuthor)73, "[BubbleBarrier] 核心爆炸特效加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
			}
		}, null, prepare: false, forceCreateActor: true);
	}
}
