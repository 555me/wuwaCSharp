using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierBlinkAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly HashSet<int> AppliedHandles = new HashSet<int>();

	private readonly List<int> RemovedHandles = new List<int>();

	private readonly Dictionary<UInstancedStaticMeshComponent, (int Instance, float Amplitude)> DirtyIsms = new Dictionary<UInstancedStaticMeshComponent, (int, float)>();

	private float StartTimeSeconds;

	private float AppliedSpeed = float.NaN;

	private float AppliedAmplitude = float.NaN;

	public override void OnActivated(Entity entity)
	{
		EventSystem.Instance.AddWithTarget(entity, EEventName.BubbleBarrierPreviewChanged, UpdateBlink);
		UpdateBlink();
	}

	private void UpdateBlink()
	{
		BubbleBarrierRenderContext runtimeRenderContext = Component.RuntimeRenderContext;
		PDA_BubbleBarrierConfig_C runtimeBubbleConfig = Component.RuntimeBubbleConfig;
		if (runtimeBubbleConfig == null)
		{
			return;
		}
		RemovedHandles.Clear();
		foreach (int appliedHandle in AppliedHandles)
		{
			if (!runtimeRenderContext.BlinkHandles.Contains(appliedHandle))
			{
				RemovedHandles.Add(appliedHandle);
			}
		}
		foreach (int removedHandle in RemovedHandles)
		{
			AppliedHandles.Remove(removedHandle);
			WriteBlink(removedHandle, 0f, 0f, 0f);
		}
		RemovedHandles.Clear();
		float num = (runtimeRenderContext.AimPreviewBlinkSpeed ?? runtimeBubbleConfig.BlinkSpeed) * 1000f;
		float blinkMaxIntensity = runtimeBubbleConfig.BlinkMaxIntensity;
		bool flag = num != AppliedSpeed || blinkMaxIntensity != AppliedAmplitude;
		if (AppliedHandles.Count == 0)
		{
			StartTimeSeconds = UGameplayStatics.GetTimeSeconds((UObject)(object)GlobalData.World);
			flag = true;
		}
		foreach (int blinkHandle in runtimeRenderContext.BlinkHandles)
		{
			if ((flag || !AppliedHandles.Contains(blinkHandle)) && WriteBlink(blinkHandle, blinkMaxIntensity, num, StartTimeSeconds))
			{
				AppliedHandles.Add(blinkHandle);
			}
		}
		AppliedSpeed = num;
		AppliedAmplitude = blinkMaxIntensity;
		FlushDirtyIsms();
	}

	private bool WriteBlink(int handle, float amplitude, float speed, float startTimeSeconds)
	{
		BubbleBarrierRenderContext runtimeRenderContext = Component.RuntimeRenderContext;
		if (handle < 0 || handle >= runtimeRenderContext.HandleIsm.Count)
		{
			return false;
		}
		int num = runtimeRenderContext.HandleIsm[handle];
		if (num < 0)
		{
			return false;
		}
		UInstancedStaticMeshComponent val = runtimeRenderContext.Isms[num];
		int num2 = runtimeRenderContext.HandleInstance[handle];
		if (val == null || !((UnrealObject)val).IsValid() || num2 < 0)
		{
			return false;
		}
		val.SetCustomDataValue(num2, 5, speed, false);
		val.SetCustomDataValue(num2, 6, startTimeSeconds, false);
		val.SetCustomDataValue(num2, 1, amplitude, false);
		DirtyIsms[val] = (num2, amplitude);
		return true;
	}

	private void FlushDirtyIsms()
	{
		foreach (var (val2, tuple2) in DirtyIsms)
		{
			if (((UnrealObject)val2).IsValid())
			{
				val2.SetCustomDataValue(tuple2.Item1, 1, tuple2.Item2, true);
			}
		}
		DirtyIsms.Clear();
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.BubbleBarrierPreviewChanged, UpdateBlink);
		foreach (int appliedHandle in AppliedHandles)
		{
			WriteBlink(appliedHandle, 0f, 0f, 0f);
		}
		FlushDirtyIsms();
		AppliedHandles.Clear();
		AppliedSpeed = float.NaN;
		AppliedAmplitude = float.NaN;
		SetConstantTickRequested(entity, requested: false);
	}
}
