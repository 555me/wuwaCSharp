using System;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierPlayerOcclusionAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly FName EnabledName = new FName("PlayerOcclusionEnabled");

	private readonly FName FromName = new FName("PlayerOcclusionTransitionFrom");

	private readonly FName TargetName = new FName("PlayerOcclusionTransitionTarget");

	private readonly FName TimeName = new FName("PlayerOcclusionTransitionTime");

	private readonly FName DurationName = new FName("PlayerOcclusionTransitionDuration");

	private const float TRANSITION_DURATION = 0.2f;

	private float TransitionFrom;

	private float TransitionTarget;

	private float TransitionTime;

	public override void OnActivated(Entity entity)
	{
		TransitionFrom = (TransitionTarget = 0f);
		TransitionTime = UGameplayStatics.GetTimeSeconds((UObject)(object)GlobalData.World);
		Component.ManifestVisibilityChanged += OnVisibilityChanged;
		OnVisibilityChanged(Component.RuntimeManifestVisible);
	}

	private void OnVisibilityChanged(bool visible)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		float timeSeconds = UGameplayStatics.GetTimeSeconds((UObject)(object)GlobalData.World);
		float num = Math.Clamp((timeSeconds - TransitionTime) / 0.2f, 0f, 1f);
		float num2 = num * num * (3f - 2f * num);
		TransitionFrom += (TransitionTarget - TransitionFrom) * num2;
		TransitionTarget = (visible ? 1f : 0f);
		TransitionTime = timeSeconds;
		UInstancedStaticMeshComponent[] isms = Component.RuntimeRenderContext.Isms;
		for (int i = 0; i < 6; i++)
		{
			UInstancedStaticMeshComponent val = isms[i];
			if (val != null && ((UnrealObject)val).IsValid())
			{
				((UMeshComponent)val).SetScalarParameterValueOnMaterials(FromName, TransitionFrom);
				((UMeshComponent)val).SetScalarParameterValueOnMaterials(TargetName, TransitionTarget);
				((UMeshComponent)val).SetScalarParameterValueOnMaterials(TimeName, timeSeconds);
				((UMeshComponent)val).SetScalarParameterValueOnMaterials(DurationName, 0.2f);
				((UMeshComponent)val).SetScalarParameterValueOnMaterials(EnabledName, 1f);
			}
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		Component.ManifestVisibilityChanged -= OnVisibilityChanged;
		OnVisibilityChanged(visible: false);
	}
}
