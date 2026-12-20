using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierEliminationAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierEffectAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly HashSet<int> PendingHandles = new HashSet<int>();

	private readonly List<(int Handle, float Duration)> PendingAnimations = new List<(int, float)>();

	private int BatchGeneration;

	private const float BURST_START_DELAY_SECONDS = 0.2f;

	private static readonly FName BurstFrequencyName = new FName("BubbleBurstFrequency");

	protected override void OnEffectActivated()
	{
		Component.BubbleEliminated += OnBubbleEliminated;
		Component.EliminationSettled += OnEliminationSettled;
	}

	protected override void OnEffectDeactivated()
	{
		Component.BubbleEliminated -= OnBubbleEliminated;
		Component.EliminationSettled -= OnEliminationSettled;
		foreach (int pendingHandle in PendingHandles)
		{
			Renderer.ReleaseBubble(pendingHandle);
		}
		PendingHandles.Clear();
		PendingAnimations.Clear();
		BatchGeneration++;
	}

	private void OnBubbleEliminated(BubbleEliminationRequest request)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		int renderHandle = request.RenderHandle;
		if (renderHandle == -1 || !PendingHandles.Add(renderHandle))
		{
			return;
		}
		BubbleBarrierRenderContext runtimeRenderContext = Component.RuntimeRenderContext;
		UInstancedStaticMeshComponent val = runtimeRenderContext.Isms[runtimeRenderContext.HandleIsm[renderHandle]];
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		float num = 1f;
		for (int i = 0; i < ((UPrimitiveComponent)val).GetNumMaterials(); i++)
		{
			UMaterialInterface material = ((UPrimitiveComponent)val).GetMaterial(i);
			UMaterialInstanceDynamic val2 = (UMaterialInstanceDynamic)(object)((material is UMaterialInstanceDynamic) ? material : null);
			if (val2 != null)
			{
				float num2 = val2.K2_GetScalarParameterValue(BurstFrequencyName);
				if (float.IsFinite(num2))
				{
					num = Math.Max(num2, 0f);
				}
				break;
			}
		}
		float item = ((num > 0f && Config.EliminateMeshHideDelay > 0f) ? Math.Max(Config.EliminateMeshHideDelay / num, 0.001f) : 0f);
		PendingAnimations.Add((renderHandle, item));
	}

	private void OnEliminationSettled(bool enterCorePhase)
	{
		int generation = ++BatchGeneration;
		int count = PendingAnimations.Count;
		float num = ((count > 0) ? 0.2f : 0f);
		float num2 = 0f;
		float num3 = UGameplayStatics.GetUnpausedTimeSeconds((UObject)(object)Root) + num;
		BubbleBarrierRenderContext runtimeRenderContext = Component.RuntimeRenderContext;
		for (int i = 0; i < count; i++)
		{
			int item = PendingAnimations[i].Handle;
			UInstancedStaticMeshComponent? obj = runtimeRenderContext.Isms[runtimeRenderContext.HandleIsm[item]];
			int num4 = runtimeRenderContext.HandleInstance[item];
			float item2 = PendingAnimations[i].Duration;
			num2 = Math.Max(num2, item2);
			if (obj != null)
			{
				obj.SetCustomDataValue(num4, 7, num3 + 1f, false);
			}
			if (obj != null)
			{
				obj.SetCustomDataValue(num4, 8, item2, true);
			}
		}
		PendingAnimations.Clear();
		Schedule((num + num2) * 1000f, () =>
		{
			Component.RequestEliminationBurst(CompleteBatch);
		});
		void CompleteBatch()
		{
			if (IsActive && generation == BatchGeneration)
			{
				foreach (int pendingHandle in PendingHandles)
				{
					Renderer.ReleaseBubble(pendingHandle);
				}
				PendingHandles.Clear();
				Component.NotifyEliminationBurstStarted();
				if (enterCorePhase)
				{
					Component.ActivatePendingCorePhase();
				}
				else
				{
					Schedule(Config.EliminateRotationDelay * 1000f, () =>
					{
						Component.ActivatePendingRotation();
					});
				}
			}
		}
	}

	static BubbleBarrierEliminationAbility()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
