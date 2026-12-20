using UnrealEngine;

public sealed class Formation3DInitialEffectPreparation
{
	private const float InitialDelta = 1f / 30f;

	private readonly Formation3DEffectMipPreparation Preparation;

	private readonly Formation3DEffectMipPreparation.InitialBatch Batch;

	public Formation3DInitialEffectPreparation(UiModelActorComponent actor, UiModelEffectComponent effects, UiModelAnsControllerComponent ans)
	{
		Preparation = effects.GetFormationMipPreparation();
		Batch = Preparation.BeginInitialBatch();
		try
		{
			Evaluate(actor.MainMeshComponent);
			if (actor.ChildMeshComponentList != null)
			{
				foreach (USkeletalMeshComponent childMeshComponent in actor.ChildMeshComponentList)
				{
					Evaluate(childMeshComponent);
				}
			}
			if (actor.DecorationMeshComponentList != null)
			{
				foreach (USkeletalMeshComponent decorationMeshComponent in actor.DecorationMeshComponentList)
				{
					Evaluate(decorationMeshComponent);
				}
			}
			ans.Tick(0f);
		}
		catch
		{
			Preparation.CancelInitialBatch(Batch);
			throw;
		}
		finally
		{
			Preparation.EndInitialBatch(Batch);
		}
	}

	private static void Evaluate(USkeletalMeshComponent? mesh)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (mesh == null || !((UnrealObject)mesh).IsValid())
		{
			return;
		}
		UAnimInstance animInstance = mesh.GetAnimInstance();
		if (animInstance == null || !((UnrealObject)animInstance).IsValid())
		{
			return;
		}
		bool componentTickEnabled = ((UActorComponent)mesh).IsComponentTickEnabled();
		bool bEnableUpdateRateOptimizations = ((USkinnedMeshComponent)mesh).bEnableUpdateRateOptimizations;
		EVisibilityBasedAnimTickOption visibilityBasedAnimTickOption = ((USkinnedMeshComponent)mesh).VisibilityBasedAnimTickOption;
		try
		{
			((UActorComponent)mesh).SetComponentTickEnabled(true);
			((USkinnedMeshComponent)mesh).bEnableUpdateRateOptimizations = false;
			((USkinnedMeshComponent)mesh).VisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)0;
			mesh.ForceUpdateAnimation(1f / 30f, false);
		}
		finally
		{
			if (((UnrealObject)mesh).IsValid())
			{
				((USkinnedMeshComponent)mesh).bEnableUpdateRateOptimizations = bEnableUpdateRateOptimizations;
				((USkinnedMeshComponent)mesh).VisibilityBasedAnimTickOption = visibilityBasedAnimTickOption;
				((UActorComponent)mesh).SetComponentTickEnabled(componentTickEnabled);
			}
		}
	}

	public void Cancel()
	{
		Preparation.CancelInitialBatch(Batch);
	}
}
