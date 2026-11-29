using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal abstract class BubbleBarrierEffectAbilityBase(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	protected int OwnerEntityId;

	protected USceneComponent Root;

	protected IBubbleRenderer Renderer;

	protected PDA_BubbleBarrierConfig_C Config;

	private readonly HashSet<int> _effectHandles = new HashSet<int>();

	private readonly HashSet<TimerHandle> _timers = new HashSet<TimerHandle>();

	private int _activationGeneration;

	protected bool IsActive { get; private set; }

	public override bool OnAddAbility(Entity entity)
	{
		if (base.OnAddAbility(entity))
		{
			BubbleBarrierComponent component = Component;
			if (component != null)
			{
				AActor runtimeBarrierActor = component.RuntimeBarrierActor;
				if (runtimeBarrierActor != null)
				{
					USceneComponent runtimeRootComponent = component.RuntimeRootComponent;
					if (runtimeRootComponent != null)
					{
						IBubbleRenderer runtimeRenderer = component.RuntimeRenderer;
						if (runtimeRenderer != null)
						{
							PDA_BubbleBarrierConfig_C runtimeBubbleConfig = component.RuntimeBubbleConfig;
							if (runtimeBubbleConfig != null && ((UnrealObject)runtimeBarrierActor).IsValid() && ((UnrealObject)runtimeRootComponent).IsValid())
							{
								OwnerEntityId = ((ObjectBase)entity).Id;
								Root = runtimeRootComponent;
								Renderer = runtimeRenderer;
								Config = runtimeBubbleConfig;
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	public sealed override void OnActivated(Entity entity)
	{
		_activationGeneration++;
		IsActive = true;
		Component.ManifestVisibilityChanged += OnVisibilityChanged;
		OnEffectActivated();
	}

	public sealed override void OnDeactivated(Entity entity)
	{
		DeactivateEffects();
	}

	public sealed override void OnDestroy(Entity entity)
	{
		DeactivateEffects();
		Root = null;
		Renderer = null;
		Config = null;
		base.OnDestroy(entity);
	}

	protected abstract void OnEffectActivated();

	protected abstract void OnEffectDeactivated();

	private void DeactivateEffects()
	{
		if (!IsActive)
		{
			return;
		}
		IsActive = false;
		_activationGeneration++;
		Component.ManifestVisibilityChanged -= OnVisibilityChanged;
		foreach (TimerHandle timer in _timers)
		{
			timer.Remove();
		}
		_timers.Clear();
		try
		{
			OnEffectDeactivated();
		}
		finally
		{
			int[] array = NoLinq.ToArray<int>((IEnumerable<int>)_effectHandles);
			foreach (int num in array)
			{
				EffectSystem.Instance.RemoveFinishCallback(num, OnEffectFinished);
				EffectSystem.Instance.StopEffectById(num, "BubbleBarrier.Effects.Deactivate", immediately: true);
			}
			_effectHandles.Clear();
		}
	}

	private void OnVisibilityChanged(bool visible)
	{
		foreach (int effectHandle in _effectHandles)
		{
			EffectSystem.Instance.SetEffectHidden(effectHandle, !visible, "BubbleBarrier.Manifest");
		}
	}

	protected int SpawnEffect(string path, FTransformDouble localTransform, bool persistent = false, Func<bool>? isRequestCurrent = null, Func<FTransformDouble>? getCurrentTransform = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActive || !((UnrealObject)Root).IsValid() || string.IsNullOrWhiteSpace(path))
		{
			return 0;
		}
		EffectSystem effectSystem = EffectSystem.Instance;
		int generation = _activationGeneration;
		USceneComponent root = Root;
		ref FTransformDouble reference = ref localTransform;
		FTransformDouble val = root.D_K2_GetComponentToWorld();
		FTransformDouble value = (ref reference) * (ref val);
		EffectContext context = new EffectContext(OwnerEntityId, (UObject?)(object)root);
		int num = (persistent ? effectSystem.SpawnEffect((UObject?)(object)root, new Nullable(value), path, "BubbleBarrier.Effects.Spawn", context, EEffectType.Scene, null, OnLoaded, BeforePlay, prepare: false, forceCreateActor: true) : effectSystem.SpawnUnloopedEffect((UObject?)(object)root, new Nullable(value), path, "BubbleBarrier.Effects.Spawn", context, EEffectType.Scene, null, OnLoaded, BeforePlay, prepare: false, forceCreateActor: true));
		if (!effectSystem.IsValid(num))
		{
			return num;
		}
		_effectHandles.Add(num);
		effectSystem.AddFinishCallback(num, OnEffectFinished);
		return num;
		void BeforePlay(int handle)
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			if (!IsCurrent())
			{
				effectSystem.StopEffectById(handle, "BubbleBarrier.Effects.Stale", immediately: true);
			}
			else
			{
				OneOf<KuroEffectActorHandle, AActor> effectActor = effectSystem.GetEffectActor(handle);
				effectActor.K2_AttachToComponent(root, FName.NAME_None, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
				effectActor.D_K2_SetActorRelativeTransform(getCurrentTransform?.Invoke() ?? localTransform, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
				effectSystem.SetEffectHidden(handle, !Component.RuntimeManifestVisible, "BubbleBarrier.Effects.Play");
			}
		}
		bool IsCurrent()
		{
			if (IsActive && generation == _activationGeneration && ((UnrealObject)root).IsValid())
			{
				return isRequestCurrent?.Invoke() ?? true;
			}
			return false;
		}
		void OnLoaded(ELoadEffectResult result, int handle)
		{
			if (result != ELoadEffectResult.Success)
			{
				_effectHandles.Remove(handle);
				if (IsCurrent() && result == ELoadEffectResult.Fail)
				{
					Log.Instance.Warn((ELogModule)109, (ELogAuthor)73, "[BubbleBarrier] 特效加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
				}
			}
			else if (!IsCurrent())
			{
				effectSystem.StopEffectById(handle, "BubbleBarrier.Effects.Stale", immediately: true);
			}
			else
			{
				effectSystem.SetEffectHidden(handle, !Component.RuntimeManifestVisible, "BubbleBarrier.Effects.Loaded");
			}
		}
	}

	protected void StopEffect(ref int handle)
	{
		int num = handle;
		handle = 0;
		if (num != 0)
		{
			_effectHandles.Remove(num);
			EffectSystem.Instance.RemoveFinishCallback(num, OnEffectFinished);
			EffectSystem.Instance.StopEffectById(num, "BubbleBarrier.Effects.Stop", immediately: true);
		}
	}

	protected void Schedule(double delayMilliseconds, Action action)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		if (!IsActive)
		{
			return;
		}
		if (delayMilliseconds <= 0.0)
		{
			action();
			return;
		}
		TimerHandle val = null;
		int generation = _activationGeneration;
		TimerHandle timer1 = val;
		val = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (timer1 != null)
			{
				_timers.Remove(timer1);
			}
			if (IsActive && generation == _activationGeneration)
			{
				action();
			}
		}), Math.Max((float)delayMilliseconds, 20f), (Stat)null, "BubbleBarrier.Effects.Delay", false, 1f);
		if (val != null)
		{
			_timers.Add(val);
		}
		else
		{
			action();
		}
	}

	private void OnEffectFinished(int handle)
	{
		_effectHandles.Remove(handle);
	}
}
