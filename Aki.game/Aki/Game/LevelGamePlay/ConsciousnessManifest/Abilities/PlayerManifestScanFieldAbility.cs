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
	private const int InvalidPostProcessHandle = -1;

	private int _effectGroupHandle;

	private int _postProcessHandle = -1;

	private UEffectModelPostProcess? _postProcessModel;

	private UMaterialInstanceDynamic? _postProcessMaterial;

	private readonly EffectParameterNiagara _effectParameters = new EffectParameterNiagara
	{
		UserParameterFloat = new List<(FName, float)>()
	};

	private ConsciousnessManifestActorBridge? _actorBridge;

	public override bool NeedTickInternal => true;

	public override void OnActivated(Entity entity)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		ConsciousnessManifestContext context = Component.Context;
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		context.ScanElapsedMilliseconds = 0f;
		context.CurrentScanRadius = activeProfile.ScanStartRadius;
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component != null)
		{
			context.ScanCenter.DeepCopy(component.ActorLocationProxy);
		}
		ConsciousnessManifestActorBridge consciousnessManifestActorBridge = (_actorBridge = new ConsciousnessManifestActorBridge(context));
		consciousnessManifestActorBridge.Initialize();
		if (!context.IsActive || _actorBridge != consciousnessManifestActorBridge)
		{
			if (_actorBridge == consciousnessManifestActorBridge)
			{
				_actorBridge = null;
			}
			consciousnessManifestActorBridge.Dispose();
			return;
		}
		EffectModelGroup? scanEffectGroup = activeProfile.ScanEffectGroup;
		string text = ((scanEffectGroup != null) ? ((UnrealUObject)scanEffectGroup).GetPathName() : null);
		if (!string.IsNullOrEmpty(text))
		{
			_effectGroupHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, component?.ActorTransform, text, "ConsciousnessManifest.ScanField", new EffectContext(((ObjectBase)entity).Id, (UObject?)(object)component?.Owner), EEffectType.Scene, null, null, null, prepare: false, forceCreateActor: true);
		}
		if (EffectSystem.Instance.IsValid(_effectGroupHandle) && component?.Owner != null)
		{
			EffectSystem.Instance.GetEffectActor(_effectGroupHandle).K2_AttachToActor(component.Owner, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
		}
		EffectModelPostProcess? scanPostProcessModel = activeProfile.ScanPostProcessModel;
		string text2 = ((scanPostProcessModel != null) ? ((UnrealUObject)scanPostProcessModel).GetPathName() : null);
		UEffectModelPostProcess val = (string.IsNullOrEmpty(text2) ? null : ResourceSystem.Instance.Load<UEffectModelPostProcess>(text2, "js_undefined"));
		if (component?.Owner != null && val != null && ((UnrealObject)val).IsValid() && val.bEnablePostprocessMaterial)
		{
			UMaterialInterface postprocessMaterial = val.PostprocessMaterial;
			if (postprocessMaterial != null && ((UnrealObject)postprocessMaterial).IsValid())
			{
				_postProcessModel = val;
				_postProcessMaterial = UKismetMaterialLibrary.CreateDynamicMaterialInstance((UObject)(object)component.Owner, val.PostprocessMaterial, default(FName), (EMIDCreationFlags)0);
				if (_postProcessMaterial != null)
				{
					UKuroEffectLibrary.UpdateEffectModelPostProcessMaterial(val, _postProcessMaterial, true, 0f);
					_postProcessHandle = UKuroRenderingRuntimeBPPluginBPLibrary.AddPostprocessMaterialWithSourceActor(component.Owner, (UMaterialInterface)(object)_postProcessMaterial, val.WeatherPriority, ((UEffectModelBase)val).UiScenePrimitive);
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
		else if (context.IsActive)
		{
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
			UpdateEffect(context);
			RevealInRange(context);
			ConsciousnessManifestDebugDrawUtils.DrawModeOnScreen(context);
			ConsciousnessManifestDebugDrawUtils.DrawScanField(context);
		}
	}

	private void UpdateEffect(ConsciousnessManifestContext context)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		if (activeProfile == null)
		{
			return;
		}
		if (EffectSystem.Instance.IsValid(_effectGroupHandle))
		{
			List<(FName, float)> userParameterFloat = _effectParameters.UserParameterFloat;
			(FName, float) tuple = (activeProfile.NiagaraRadiusParameter, context.CurrentScanRadius / 100f);
			if (userParameterFloat.Count == 0)
			{
				userParameterFloat.Add(tuple);
			}
			else
			{
				userParameterFloat[0] = tuple;
			}
			EffectSystem.Instance.SetEffectParameterNiagara(_effectGroupHandle, _effectParameters);
		}
		if (_postProcessMaterial == null)
		{
			return;
		}
		if (_postProcessModel != null)
		{
			if (context.ScanElapsedMilliseconds >= activeProfile.ScanExpandDuration * (float)TimeUtil.Instance.InverseMillisecond)
			{
				StopPostProcess();
				return;
			}
			UKuroEffectLibrary.UpdateEffectModelPostProcessMaterial(_postProcessModel, _postProcessMaterial, false, (float)((double)context.ScanElapsedMilliseconds * TimeUtil.Instance.Millisecond));
		}
		_postProcessMaterial.SetScalarParameterValue(activeProfile.PostProcessRadiusParameter, activeProfile.PostProcessMaxRadius);
		_postProcessMaterial.SetScalarParameterValue(activeProfile.PostProcessPercentParameter, ResolveScanPercent(context));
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

	private void RevealInRange(ConsciousnessManifestContext context)
	{
		PDA_ConsciousnessManifestProfile_C profile = context.ActiveProfile;
		if (profile == null)
		{
			return;
		}
		HashSet<string> current = new HashSet<string>();
		ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			if (MatchesSpecificScanType(entry, profile))
			{
				bool flag = ConsciousnessRevealBoundsUtils.IsInRange(context, entry);
				if (entry.Source == EConsciousnessRevealSource.EntityScan)
				{
					Entity? entity = entry.Entity;
					if (entity != null)
					{
						entity.GetComponent<ConsciousnessRevealComponent>()?.SetManifestRangeState(flag, profile.InRangeStateTag, profile.OutOfRangeStateTag);
					}
					if (flag)
					{
						if (context.ManifestStateTargetKeys.Add(entry.TargetKey))
						{
							entry.OnEnterRange?.Invoke(profile.SpecificScanType);
						}
					}
					else if (context.ManifestStateTargetKeys.Remove(entry.TargetKey))
					{
						entry.OnLeaveRange?.Invoke();
					}
				}
				if (MatchesMode(entry.Type, context.Mode))
				{
					if (entry.Type == EConsciousnessRevealType.JellyfishBarrier)
					{
						entry.SetVisible(obj: true);
					}
					else if (flag)
					{
						current.Add(entry.TargetKey);
						if (context.RevealedTargetKeys.Add(entry.TargetKey))
						{
							if (entry.Source != EConsciousnessRevealSource.EntityScan)
							{
								entry.OnEnterRange?.Invoke(profile.SpecificScanType);
							}
							entry.SetVisible(obj: true);
						}
					}
				}
			}
		});
		string[] array = NoLinq.ToArray<string>((IEnumerable<string>)context.RevealedTargetKeys);
		foreach (string text in array)
		{
			if (current.Contains(text))
			{
				continue;
			}
			ConsciousnessRevealEntry consciousnessRevealEntry = ConsciousnessManifestRegistry.Instance.Get(text);
			if (consciousnessRevealEntry != null)
			{
				if (consciousnessRevealEntry.Source != EConsciousnessRevealSource.EntityScan)
				{
					consciousnessRevealEntry.OnLeaveRange?.Invoke();
				}
				consciousnessRevealEntry.SetVisible(obj: false);
			}
			context.RevealedTargetKeys.Remove(text);
		}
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
		ConsciousnessManifestActorBridge? actorBridge = _actorBridge;
		_actorBridge = null;
		actorBridge?.Dispose();
		ConsciousnessManifestContext context = Component.Context;
		foreach (string manifestStateTargetKey in context.ManifestStateTargetKeys)
		{
			ConsciousnessManifestRegistry.Instance.Get(manifestStateTargetKey)?.OnLeaveRange?.Invoke();
		}
		context.ManifestStateTargetKeys.Clear();
		ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
		{
			Entity? entity2 = entry.Entity;
			if (entity2 != null)
			{
				entity2.GetComponent<ConsciousnessRevealComponent>()?.ClearManifestRangeState();
			}
		});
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
			ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
			{
				if (entry.Type == EConsciousnessRevealType.JellyfishBarrier)
				{
					entry.SetVisible(obj: false);
				}
			});
		}
		context.RevealedTargetKeys.Clear();
		if (EffectSystem.Instance.IsValid(_effectGroupHandle))
		{
			EffectSystem.Instance.StopEffectById(_effectGroupHandle, "ConsciousnessManifest.ScanField.Stop", immediately: false);
		}
		_effectGroupHandle = 0;
		_effectParameters.UserParameterFloat.Clear();
		StopPostProcess();
	}

	private void StopPostProcess()
	{
		if (_postProcessHandle != -1)
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.RemovePostprocessMaterial((UObject)(object)GlobalData.World, _postProcessHandle);
		}
		_postProcessHandle = -1;
		_postProcessMaterial = null;
		_postProcessModel = null;
	}
}
