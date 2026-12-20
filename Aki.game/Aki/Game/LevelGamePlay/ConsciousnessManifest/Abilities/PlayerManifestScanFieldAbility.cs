using System;
using System.Collections;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public sealed class PlayerManifestScanFieldAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : PlayerManifestAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private const int INVALID_POST_PROCESS_HANDLE = -1;

	private const float REVEAL_REFRESH_INTERVAL_MILLISECONDS = 100f;

	private const double REVEAL_RECHECK_DISTANCE = 20.0;

	private const float NIAGARA_RADIUS_RESEND_INTERVAL_MILLISECONDS = 500f;

	private const int JELLYFISH_REVEAL_PER_FRAME = 8;

	private int EffectGroupHandle;

	private int PostProcessHandle = -1;

	private UEffectModelPostProcess? PostProcessModel;

	private UMaterialInstanceDynamic? PostProcessMaterial;

	private readonly EffectParameterNiagara EffectParameters = new EffectParameterNiagara
	{
		UserParameterFloat = new List<(FName, float)>()
	};

	private ConsciousnessManifestActorBridge? ActorBridge;

	private readonly HashSet<string> CurrentInRangeKeys = new HashSet<string>();

	private readonly List<string> StaleRevealedKeys = new List<string>();

	private readonly HashSet<ConsciousnessRevealEntry> VisibleJellyfishEntries = new HashSet<ConsciousnessRevealEntry>();

	private bool HasPendingJellyfishReveal;

	private int InRangeStateTagId;

	private int OutOfRangeStateTagId;

	private bool HasRevealSnapshot;

	private readonly Vector LastRevealCenter = Vector.Create();

	private float LastRevealRadius;

	private int LastRevealEntriesVersion;

	private int LastRevealBarrierStateVersion;

	private int LastRevealVersion;

	private float RevealElapsedMilliseconds;

	private float LastNiagaraRadius = float.NaN;

	private float NiagaraResendElapsedMilliseconds;

	public override bool NeedTickInternal => true;

	public override void OnActivated(Entity entity)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		ConsciousnessManifestContext context = Component.Context;
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		context.ScanElapsedMilliseconds = 0f;
		context.CurrentScanRadius = activeProfile.ScanStartRadius;
		InRangeStateTagId = ConsciousnessRevealComponent.GetTagId(activeProfile.InRangeStateTag);
		OutOfRangeStateTagId = ConsciousnessRevealComponent.GetTagId(activeProfile.OutOfRangeStateTag);
		ResetRevealState();
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component != null)
		{
			context.ScanCenter.DeepCopy(component.ActorLocationProxy);
		}
		ConsciousnessManifestActorBridge consciousnessManifestActorBridge = (ActorBridge = new ConsciousnessManifestActorBridge(context));
		consciousnessManifestActorBridge.Initialize();
		if (!context.IsActive || ActorBridge != consciousnessManifestActorBridge)
		{
			if (ActorBridge == consciousnessManifestActorBridge)
			{
				ActorBridge = null;
			}
			consciousnessManifestActorBridge.Dispose();
			return;
		}
		EffectModelGroup? scanEffectGroup = activeProfile.ScanEffectGroup;
		string text = ((scanEffectGroup != null) ? ((UnrealUObject)scanEffectGroup).GetPathName() : null);
		if (!string.IsNullOrEmpty(text))
		{
			EffectGroupHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, component?.ActorTransform, text, "ConsciousnessManifest.ScanField", new EffectContext(((ObjectBase)entity).Id, (UObject?)(object)component?.Owner), EEffectType.Scene, null, null, null, prepare: false, forceCreateActor: true);
		}
		if (EffectSystem.Instance.IsValid(EffectGroupHandle) && component?.Owner != null)
		{
			EffectSystem.Instance.GetEffectActor(EffectGroupHandle).K2_AttachToActor(component.Owner, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
		}
		UEffectModelPostProcess scanPostProcessModel = (UEffectModelPostProcess)(object)activeProfile.ScanPostProcessModel;
		if (component?.Owner != null && scanPostProcessModel != null && ((UnrealObject)scanPostProcessModel).IsValid() && scanPostProcessModel.bEnablePostprocessMaterial)
		{
			UMaterialInterface postprocessMaterial = scanPostProcessModel.PostprocessMaterial;
			if (postprocessMaterial != null && ((UnrealObject)postprocessMaterial).IsValid())
			{
				PostProcessModel = scanPostProcessModel;
				PostProcessMaterial = UKismetMaterialLibrary.CreateDynamicMaterialInstance((UObject)(object)component.Owner, scanPostProcessModel.PostprocessMaterial, default(FName), (EMIDCreationFlags)0);
				if (PostProcessMaterial != null)
				{
					UKuroEffectLibrary.UpdateEffectModelPostProcessMaterial(scanPostProcessModel, PostProcessMaterial, true, 0f);
					PostProcessHandle = UKuroRenderingRuntimeBPPluginBPLibrary.AddPostprocessMaterialWithSourceActor(component.Owner, (UMaterialInterface)(object)PostProcessMaterial, scanPostProcessModel.WeatherPriority, ((UEffectModelBase)scanPostProcessModel).UiScenePrimitive);
				}
			}
		}
		UpdateEffect(context);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		ConsciousnessManifestContext context = Component.Context;
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		if (activeProfile == null)
		{
			Component.RequestExit(EConsciousnessManifestExitReason.InvalidState);
		}
		else
		{
			if (!context.IsActive)
			{
				return;
			}
			BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
			if (component == null)
			{
				Component.RequestExit(EConsciousnessManifestExitReason.InvalidState);
				return;
			}
			context.ScanCenter.DeepCopy(component.ActorLocationProxy);
			context.ScanElapsedMilliseconds += deltaMilliseconds;
			float num = Math.Max(activeProfile.ScanExpandDuration * 1000f, 1f);
			float num2 = Math.Clamp(context.ScanElapsedMilliseconds / num, 0f, 1f);
			UCurveFloat? scanRadiusCurve = activeProfile.ScanRadiusCurve;
			float num3 = ((scanRadiusCurve != null) ? scanRadiusCurve.GetFloatValue(num2) : num2);
			context.CurrentScanRadius = activeProfile.ScanStartRadius + (activeProfile.ScanMaxRadius - activeProfile.ScanStartRadius) * num3;
			NiagaraResendElapsedMilliseconds += deltaMilliseconds;
			RevealElapsedMilliseconds += deltaMilliseconds;
			UpdateEffect(context);
			if (num2 < 1f || NeedRevealPass(context))
			{
				RevealInRange(context);
			}
			ConsciousnessManifestDebugDrawUtils.DrawModeOnScreen(context);
			ConsciousnessManifestDebugDrawUtils.DrawScanField(context);
		}
	}

	private void UpdateEffect(ConsciousnessManifestContext context)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		if (activeProfile == null)
		{
			return;
		}
		float num = context.CurrentScanRadius / 100f;
		if (EffectSystem.Instance.IsValid(EffectGroupHandle) && (num != LastNiagaraRadius || NiagaraResendElapsedMilliseconds >= 500f))
		{
			LastNiagaraRadius = num;
			NiagaraResendElapsedMilliseconds = 0f;
			List<(FName, float)> userParameterFloat = EffectParameters.UserParameterFloat;
			(FName, float) tuple = (activeProfile.NiagaraRadiusParameter, num);
			if (userParameterFloat.Count == 0)
			{
				userParameterFloat.Add(tuple);
			}
			else
			{
				userParameterFloat[0] = tuple;
			}
			EffectSystem.Instance.SetEffectParameterNiagara(EffectGroupHandle, EffectParameters);
		}
		if (PostProcessMaterial == null)
		{
			return;
		}
		if (PostProcessModel != null)
		{
			if (context.ScanElapsedMilliseconds >= activeProfile.ScanExpandDuration * (float)TimeUtil.Instance.InverseMillisecond)
			{
				StopPostProcess();
				return;
			}
			UKuroEffectLibrary.UpdateEffectModelPostProcessMaterial(PostProcessModel, PostProcessMaterial, false, (float)((double)context.ScanElapsedMilliseconds * TimeUtil.Instance.Millisecond));
		}
		PostProcessMaterial.SetScalarParameterValue(activeProfile.PostProcessRadiusParameter, activeProfile.PostProcessMaxRadius);
		PostProcessMaterial.SetScalarParameterValue(activeProfile.PostProcessPercentParameter, ResolveScanPercent(context));
	}

	private static float ResolveScanPercent(ConsciousnessManifestContext context)
	{
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		if (activeProfile == null)
		{
			return 1f;
		}
		float num = activeProfile.ScanMaxRadius - activeProfile.ScanStartRadius;
		if (num <= 0f)
		{
			return 1f;
		}
		return Math.Clamp((context.CurrentScanRadius - activeProfile.ScanStartRadius) / num, 0f, 1f);
	}

	private bool NeedRevealPass(ConsciousnessManifestContext context)
	{
		ConsciousnessManifestRegistry instance = ConsciousnessManifestRegistry.Instance;
		if (HasRevealSnapshot && !HasPendingJellyfishReveal && !(RevealElapsedMilliseconds >= 100f) && LastRevealEntriesVersion == instance.EntriesVersion && LastRevealBarrierStateVersion == instance.BarrierStateVersion && LastRevealVersion == context.RevealVersion && LastRevealRadius == context.CurrentScanRadius)
		{
			return Vector.Dist(LastRevealCenter, context.ScanCenter) > 20.0;
		}
		return true;
	}

	private void ResetRevealState()
	{
		CurrentInRangeKeys.Clear();
		StaleRevealedKeys.Clear();
		VisibleJellyfishEntries.Clear();
		HasPendingJellyfishReveal = false;
		HasRevealSnapshot = false;
		RevealElapsedMilliseconds = 0f;
		LastNiagaraRadius = float.NaN;
		NiagaraResendElapsedMilliseconds = 0f;
	}

	private void RevealInRange(ConsciousnessManifestContext context)
	{
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		if (activeProfile == null)
		{
			return;
		}
		ConsciousnessManifestRegistry instance = ConsciousnessManifestRegistry.Instance;
		HashSet<string> currentInRangeKeys = CurrentInRangeKeys;
		currentInRangeKeys.Clear();
		int num = 8;
		HasPendingJellyfishReveal = false;
		ConsciousnessRevealEntry[] entries = instance.GetEntries();
		foreach (ConsciousnessRevealEntry consciousnessRevealEntry in entries)
		{
			if (!MatchesSpecificScanType(consciousnessRevealEntry, activeProfile))
			{
				continue;
			}
			bool flag = MatchesMode(consciousnessRevealEntry.Type, context.Mode);
			bool flag2 = (consciousnessRevealEntry.Source == EConsciousnessRevealSource.EntityScan || (flag && consciousnessRevealEntry.Type != EConsciousnessRevealType.JellyfishBarrier)) && ConsciousnessRevealBoundsUtils.IsInRange(context, consciousnessRevealEntry);
			if (consciousnessRevealEntry.Source == EConsciousnessRevealSource.EntityScan)
			{
				Entity? entity = consciousnessRevealEntry.Entity;
				if (entity != null)
				{
					entity.GetComponent<ConsciousnessRevealComponent>()?.SetManifestRangeState(flag2, InRangeStateTagId, OutOfRangeStateTagId);
				}
				if (flag2)
				{
					if (context.ManifestStateTargetKeys.Add(consciousnessRevealEntry.TargetKey))
					{
						consciousnessRevealEntry.OnEnterRange?.Invoke(activeProfile.SpecificScanType);
					}
				}
				else if (context.ManifestStateTargetKeys.Remove(consciousnessRevealEntry.TargetKey))
				{
					consciousnessRevealEntry.OnLeaveRange?.Invoke();
				}
			}
			if (!flag)
			{
				continue;
			}
			if (consciousnessRevealEntry.Type == EConsciousnessRevealType.JellyfishBarrier)
			{
				if (!VisibleJellyfishEntries.Contains(consciousnessRevealEntry))
				{
					if (num <= 0)
					{
						HasPendingJellyfishReveal = true;
						continue;
					}
					num--;
					VisibleJellyfishEntries.Add(consciousnessRevealEntry);
					consciousnessRevealEntry.SetVisible(obj: true);
				}
			}
			else
			{
				if (!flag2)
				{
					continue;
				}
				currentInRangeKeys.Add(consciousnessRevealEntry.TargetKey);
				if (context.RevealedTargetKeys.Add(consciousnessRevealEntry.TargetKey))
				{
					context.RevealVersion++;
					if (consciousnessRevealEntry.Source != EConsciousnessRevealSource.EntityScan)
					{
						consciousnessRevealEntry.OnEnterRange?.Invoke(activeProfile.SpecificScanType);
					}
					consciousnessRevealEntry.SetVisible(obj: true);
				}
			}
		}
		List<string> staleRevealedKeys = StaleRevealedKeys;
		staleRevealedKeys.Clear();
		foreach (string revealedTargetKey in context.RevealedTargetKeys)
		{
			if (!currentInRangeKeys.Contains(revealedTargetKey))
			{
				staleRevealedKeys.Add(revealedTargetKey);
			}
		}
		foreach (string item in staleRevealedKeys)
		{
			ConsciousnessRevealEntry consciousnessRevealEntry2 = instance.Get(item);
			if (consciousnessRevealEntry2 != null)
			{
				if (consciousnessRevealEntry2.Source != EConsciousnessRevealSource.EntityScan)
				{
					consciousnessRevealEntry2.OnLeaveRange?.Invoke();
				}
				consciousnessRevealEntry2.SetVisible(obj: false);
			}
			if (context.RevealedTargetKeys.Remove(item))
			{
				context.RevealVersion++;
			}
		}
		staleRevealedKeys.Clear();
		currentInRangeKeys.Clear();
		HasRevealSnapshot = true;
		RevealElapsedMilliseconds = 0f;
		LastRevealCenter.DeepCopy(context.ScanCenter);
		LastRevealRadius = context.CurrentScanRadius;
		LastRevealEntriesVersion = instance.EntriesVersion;
		LastRevealBarrierStateVersion = instance.BarrierStateVersion;
		LastRevealVersion = context.RevealVersion;
	}

	internal static bool MatchesSpecificScanType(ConsciousnessRevealEntry entry, PDA_ConsciousnessManifestProfile_C profile)
	{
		EConsciousnessRevealSource source = entry.Source;
		if ((source == EConsciousnessRevealSource.EntityScan || source == EConsciousnessRevealSource.BubbleBarrier) ? true : false)
		{
			return entry.MatchSpecificScanType?.Invoke(profile.SpecificScanType) ?? (entry.SpecificScanType == profile.SpecificScanType);
		}
		return true;
	}

	internal static bool MatchesMode(EConsciousnessRevealType type, EConsciousnessManifestMode mode)
	{
		return mode switch
		{
			EConsciousnessManifestMode.Fish => type == EConsciousnessRevealType.FishCluster, 
			EConsciousnessManifestMode.Bubble => type == EConsciousnessRevealType.BubbleBarrier, 
			EConsciousnessManifestMode.BubbleEnergy => type == EConsciousnessRevealType.BubbleBarrier, 
			EConsciousnessManifestMode.Jellyfish => type == EConsciousnessRevealType.JellyfishBarrier, 
			_ => false, 
		};
	}

	public override void OnDeactivated(Entity entity)
	{
		ConsciousnessManifestActorBridge? actorBridge = ActorBridge;
		ActorBridge = null;
		actorBridge?.Dispose();
		ConsciousnessManifestContext context = Component.Context;
		foreach (string manifestStateTargetKey in context.ManifestStateTargetKeys)
		{
			ConsciousnessManifestRegistry.Instance.Get(manifestStateTargetKey)?.OnLeaveRange?.Invoke();
		}
		context.ManifestStateTargetKeys.Clear();
		ConsciousnessRevealEntry[] entries = ConsciousnessManifestRegistry.Instance.GetEntries();
		for (int i = 0; i < entries.Length; i++)
		{
			Entity? entity2 = entries[i].Entity;
			if (entity2 != null)
			{
				entity2.GetComponent<ConsciousnessRevealComponent>()?.ClearManifestRangeState();
			}
		}
		foreach (ConsciousnessRevealEntry item in NoLinq.OfType<ConsciousnessRevealEntry>((IEnumerable)NoLinq.Select<string, ConsciousnessRevealEntry>((IEnumerable<string>)context.RevealedTargetKeys, (Func<string, ConsciousnessRevealEntry>)((string targetKey) => ConsciousnessManifestRegistry.Instance.Get(targetKey)))))
		{
			if (item.Source != EConsciousnessRevealSource.EntityScan)
			{
				item.OnLeaveRange?.Invoke();
			}
			item.SetVisible(obj: false);
		}
		if (context.Mode == EConsciousnessManifestMode.Jellyfish)
		{
			entries = ConsciousnessManifestRegistry.Instance.GetEntries();
			foreach (ConsciousnessRevealEntry consciousnessRevealEntry in entries)
			{
				if (consciousnessRevealEntry.Type == EConsciousnessRevealType.JellyfishBarrier)
				{
					consciousnessRevealEntry.SetVisible(obj: false);
				}
			}
		}
		context.RevealedTargetKeys.Clear();
		context.RevealVersion++;
		ResetRevealState();
		if (EffectSystem.Instance.IsValid(EffectGroupHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectGroupHandle, "ConsciousnessManifest.ScanField.Stop", immediately: false);
		}
		EffectGroupHandle = 0;
		EffectParameters.UserParameterFloat.Clear();
		StopPostProcess();
	}

	private void StopPostProcess()
	{
		if (PostProcessHandle != -1)
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.RemovePostprocessMaterial((UObject)(object)GlobalData.World, PostProcessHandle);
		}
		PostProcessHandle = -1;
		PostProcessMaterial = null;
		PostProcessModel = null;
	}
}
