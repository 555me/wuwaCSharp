using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierBlinkAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly HashSet<int> _appliedHandles = new HashSet<int>();

	private double _startTimestamp;

	public override bool NeedTickInternal => true;

	public override void OnActivated(Entity entity)
	{
		EventSystem.Instance.AddWithTarget(entity, EEventName.BubbleBarrierPreviewChanged, UpdateBlink);
		UpdateBlink();
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		UpdateBlink();
	}

	private void UpdateBlink()
	{
		BubbleBarrierRenderContext data = Component.RuntimeRenderContext;
		foreach (int item in NoLinq.Where<int>((IEnumerable<int>)_appliedHandles, (Func<int, bool>)((int handle) => !data.BlinkHandles.Contains(handle))))
		{
			SetEmissive(item, 0f);
		}
		if (_appliedHandles.Count == 0)
		{
			_startTimestamp = TimerSystem.GameplayTimeInstance.Now;
		}
		_appliedHandles.Clear();
		PDA_BubbleBarrierConfig_C runtimeBubbleConfig = Component.RuntimeBubbleConfig;
		float num = (float)Math.Max(TimerSystem.GameplayTimeInstance.Now - _startTimestamp, 0.0);
		float num2 = data.AimPreviewBlinkSpeed ?? runtimeBubbleConfig.BlinkSpeed;
		float pulse = (MathF.Sin(num * num2) * 0.5f + 0.5f) * runtimeBubbleConfig.BlinkMaxIntensity;
		foreach (int item2 in NoLinq.Where<int>((IEnumerable<int>)data.BlinkHandles, (Func<int, bool>)((int handle) => SetEmissive(handle, pulse))))
		{
			_appliedHandles.Add(item2);
		}
		SetConstantTickRequested(((EntityComponent)Component).Entity, _appliedHandles.Count > 0);
	}

	private bool SetEmissive(int handle, float value)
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
		val.SetCustomDataValue(num2, 1, value, true);
		return true;
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.BubbleBarrierPreviewChanged, UpdateBlink);
		foreach (int appliedHandle in _appliedHandles)
		{
			SetEmissive(appliedHandle, 0f);
		}
		_appliedHandles.Clear();
		SetConstantTickRequested(entity, requested: false);
	}
}
