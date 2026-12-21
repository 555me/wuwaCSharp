using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Map.UISceneLevel.UI_Scene.UI_BP;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class UiModelEffectComponent : UiModelComponentBase, IUiModelVisible, IUiModelSetDitherEffect, IUiModelSetPlanarReflectionRenderOffset
{
	public bool NeedSetUiScale;

	private readonly HashSet<int> EffectHandleSet = new HashSet<int>();

	private readonly Dictionary<UiEffectAnsContext, int> AnsEffectMap = new Dictionary<UiEffectAnsContext, int>();

	private readonly HashSet<UiEffectAnsContext> PreHiddenAnsSet = new HashSet<UiEffectAnsContext>();

	private UiModelAnsControllerComponent? AnsControllerComponent;

	private UiModelDataComponent? UiModelDataComponent;

	private UiModelLoadComponent? UiModelLoadComponent;

	private readonly Dictionary<int, USceneComponent> UiScaleEffectMap = new Dictionary<int, USceneComponent>();

	private readonly Dictionary<int, AActor> ReflectionExcludedActorMap = new Dictionary<int, AActor>();

	private bool EffectShowState = true;

	private readonly float ShowEffectDither = 0.5f;

	private readonly float HideEffectDither = 0.5f;

	private Formation3DEffectMipPreparation? FormationMipPreparation;

	private readonly Dictionary<UiEffectAnsContext, Formation3DEffectMipPreparation.InitialSpawn> DeferredInitialEffects = new Dictionary<UiEffectAnsContext, Formation3DEffectMipPreparation.InitialSpawn>();

	private long? DeferredEffectVisibleFrame;

	private int EffectGeneration;

	private bool UseFormationEffectFade
	{
		get
		{
			if (UiModelLoadComponent is UiFormationRoleLoadComponent uiFormationRoleLoadComponent)
			{
				return uiFormationRoleLoadComponent.UseFormation3DMipRequest;
			}
			return false;
		}
	}

	private Formation3DEffectMipPreparation CreateFormationMipPreparation()
	{
		return new Formation3DEffectMipPreparation((int handle) => new Formation3DEffectFade(handle), (int handle) =>
		{
			Owner.CheckGetComponent<UiModelActorComponent>()?.CharRenderingComponent?.UnregisterBodyEffect(handle);
		});
	}

	private bool ShouldHideEffect(int handle, bool ditherHidden)
	{
		if (!UseFormationEffectFade)
		{
			return ditherHidden;
		}
		UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
		bool ownerHidden = uiModelDataComponent == null || !uiModelDataComponent.GetVisible();
		bool flag = false;
		foreach (UiEffectAnsContext item in PreHiddenAnsSet)
		{
			if (item.Handle == handle)
			{
				flag = true;
				break;
			}
		}
		return FormationMipPreparation?.ShouldHide(handle, ownerHidden, ditherHidden, flag) ?? (ditherHidden | flag);
	}

	protected override void OnInit()
	{
		AnsControllerComponent = Owner.CheckGetComponent<UiModelAnsControllerComponent>();
		UiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		UiModelLoadComponent = Owner.GetComponentByCtor<UiModelLoadComponent>();
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		FormationMipPreparation?.Tick(deltaTime);
		PlayDeferredInitialEffects();
		if (!NeedSetUiScale || UiScaleEffectMap.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, USceneComponent> item in UiScaleEffectMap)
		{
			int key = item.Key;
			USceneComponent value = item.Value;
			if (!EffectSystem.Instance.IsValid(key))
			{
				list.Add(key);
				continue;
			}
			UNiagaraComponent sureNiagaraComponent = EffectSystem.Instance.GetSureNiagaraComponent(key);
			if (sureNiagaraComponent != null && value != null && ((UnrealObject)value).IsValid())
			{
				float x = value.K2_GetComponentScale().X;
				sureNiagaraComponent.SetNiagaraVariableFloat("UiScale", x);
			}
		}
		foreach (int item2 in list)
		{
			UiScaleEffectMap.Remove(item2);
		}
	}

	protected override void OnStart()
	{
		AnsControllerComponent?.RegisterAnsTrigger(typeof(UiEffectAnsContext), OnAnsBegin, OnAnsEnd, OnAnsPreHide, OnAnsPreHideRevert);
		UiModelEffectController.Instance.SetEffectAdditionTimeScaleEnable(bEnable: true, Owner.Id);
		NeedTick = true;
	}

	protected override void OnEnd()
	{
		UiModelEffectController.Instance.SetEffectAdditionTimeScaleEnable(bEnable: false, Owner.Id);
		DestroyAllEffect();
	}

	public void OnModelVisibleChange(bool visible)
	{
		float ditherEffectValue = UiModelDataComponent.GetDitherEffectValue();
		if (visible && !EffectShowState && ditherEffectValue > ShowEffectDither)
		{
			EffectShowState = true;
			SetAllEffectShowState(EffectShowState);
		}
		if (!visible && EffectShowState)
		{
			EffectShowState = false;
			SetAllEffectShowState(EffectShowState);
		}
		if (UseFormationEffectFade && FormationMipPreparation != null)
		{
			SetAllEffectShowState(EffectShowState);
		}
		if (visible)
		{
			ResumeAllEffectTime();
		}
		else
		{
			PauseAllEffectTime();
		}
		FormationMipPreparation?.UpdateInitialEffectTime();
	}

	public void OnModelDitherEffectChange(float value)
	{
		bool visible = UiModelDataComponent.GetVisible();
		if ((value > ShowEffectDither && !EffectShowState) & visible)
		{
			EffectShowState = true;
			SetAllEffectShowState(EffectShowState);
		}
		if (value < HideEffectDither && EffectShowState)
		{
			EffectShowState = false;
			SetAllEffectShowState(EffectShowState);
		}
	}

	public void OnModelPlanarReflectionRenderOffsetChange(bool enable, Nullable offset)
	{
		foreach (int item in EffectHandleSet)
		{
			SetEffectPlanarReflectionRenderOffset(item, enable, offset);
		}
	}

	private void SetEffectPlanarReflectionRenderOffset(int effectHandle, bool enable, Nullable offset)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(effectHandle);
		if (sureEffectActor == null || !((UnrealObject)sureEffectActor).IsValid())
		{
			return;
		}
		TArray<UActorComponent> val = sureEffectActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UPrimitiveComponent.StaticClass()));
		FVector val2 = offset ?? new FVector();
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val3 = val.Get(i);
			UPrimitiveComponent val4 = (UPrimitiveComponent)(object)((val3 is UPrimitiveComponent) ? val3 : null);
			if (val4 != null && ((UnrealObject)val4).IsValid())
			{
				val4.SetPlanarReflectionRenderOffset(enable, val2);
			}
		}
	}

	private void ApplyPlanarReflectionRenderOffset(int effectHandle)
	{
		bool? flag = UiModelDataComponent?.GetPlanarReflectionRenderOffsetEnabled();
		if (flag.HasValue)
		{
			SetEffectPlanarReflectionRenderOffset(effectHandle, flag.Value, UiModelDataComponent?.GetPlanarReflectionRenderOffset());
		}
	}

	private UPlanarReflectionComponent? GetUiShowRoomPlanarReflection()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = FNameUtil.GetDynamicFName("BP_UIShowRoom");
		return ((!dynamicFName.HasValue) ? null : (UKuroCollectActorComponent.GetActorWithTag(dynamicFName.Value, (ECollectActorType)1) as BP_UIShowRoom_C))?.PlanarReflection;
	}

	private void ExcludeEffectFromReflectionIfNeeded(int effectHandle, string? effectPath)
	{
		if (effectPath == null || !CommonConfig.Instance.GetUiModelEffectReflectionBlacklist().Contains(effectPath))
		{
			return;
		}
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(effectHandle);
		UPlanarReflectionComponent uiShowRoomPlanarReflection = GetUiShowRoomPlanarReflection();
		if (sureEffectActor != null && ((UnrealObject)sureEffectActor).IsValid() && uiShowRoomPlanarReflection != null)
		{
			if (!((USceneCaptureComponent)uiShowRoomPlanarReflection).HiddenActors.Contains(sureEffectActor))
			{
				((USceneCaptureComponent)uiShowRoomPlanarReflection).HiddenActors.Add(sureEffectActor);
			}
			ReflectionExcludedActorMap[effectHandle] = sureEffectActor;
			EffectSystem.Instance.AddFinishCallback(effectHandle, OnExcludedEffectFinish);
		}
	}

	private void OnExcludedEffectFinish(int effectHandle)
	{
		RevertEffectReflectionExclusion(effectHandle);
	}

	private void RevertEffectReflectionExclusion(int effectHandle)
	{
		if (!ReflectionExcludedActorMap.Remove(effectHandle, out AActor value))
		{
			return;
		}
		UPlanarReflectionComponent uiShowRoomPlanarReflection = GetUiShowRoomPlanarReflection();
		if (uiShowRoomPlanarReflection != null)
		{
			int num = ((USceneCaptureComponent)uiShowRoomPlanarReflection).HiddenActors.FindIndex(ref value);
			if (num >= 0)
			{
				((USceneCaptureComponent)uiShowRoomPlanarReflection).HiddenActors.RemoveAt(num);
			}
		}
	}

	private void RevertAllEffectReflectionExclusion()
	{
		if (ReflectionExcludedActorMap.Count == 0)
		{
			return;
		}
		UPlanarReflectionComponent uiShowRoomPlanarReflection = GetUiShowRoomPlanarReflection();
		if (uiShowRoomPlanarReflection != null)
		{
			foreach (AActor value in ReflectionExcludedActorMap.Values)
			{
				AActor current = value;
				int num = ((USceneCaptureComponent)uiShowRoomPlanarReflection).HiddenActors.FindIndex(ref current);
				if (num >= 0)
				{
					((USceneCaptureComponent)uiShowRoomPlanarReflection).HiddenActors.RemoveAt(num);
				}
			}
		}
		ReflectionExcludedActorMap.Clear();
	}

	public void PlayEffectOnRoot(string effectPath, USceneComponent sceneComponent, FName socketName, bool isForceShow)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PlayEffectByPath(effectPath, sceneComponent, socketName, attached: true, attachLocationOnly: false, Vector.ZeroVectorDouble, Rotator.ZeroRotator, Vector.OneVectorDouble, isForceShow);
	}

	public int PlayEffectByPath(string effectPath, USceneComponent sceneComponent, FName socket, bool attached, bool attachLocationOnly, FVectorDouble location, FRotator rotation, FVectorDouble scale, bool isForceShow, EffectContext? effectContext = null, Action<ELoadEffectResult, int>? callback = null)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		Formation3DEffectMipPreparation preparation = ((UiModelLoadComponent is UiFormationRoleLoadComponent { UseFormation3DMipRequest: not false }) ? (FormationMipPreparation ?? (FormationMipPreparation = CreateFormationMipPreparation())) : null);
		Formation3DEffectMipPreparation.InitialSpawn initialSpawn = preparation?.RegisterInitialSpawn(effectPath);
		int generation = EffectGeneration;
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), effectPath, "[RoleAnimStateEffectManager.PlayEffect]", (effectContext != null) ? effectContext : new EffectContext(null, (UObject?)(object)sceneComponent), EEffectType.UiScene3D, (int handle) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Expected Obj, but got Unknown
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Expected Obj, but got Unknown
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(handle);
			if (effectActor.IsValid())
			{
				if (attached && !attachLocationOnly)
				{
					effectActor.K2_AttachToComponent(sceneComponent, socket, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
					ref FRotator reference = ref rotation;
					ref FVectorDouble reference2 = ref location;
					FVector val = FVectorDouble.op_Implicit(ref scale);
					FTransformDouble relativeTransform = new FTransformDouble(ref reference, ref reference2, ref val);
					FHitResult sweepHitResult = new FHitResult();
					effectActor.D_K2_SetActorRelativeTransform(in relativeTransform, bSweep: false, ref sweepHitResult, bTeleport: true);
				}
				else
				{
					Transform val2 = Transform.Create((ITransform)(object)sceneComponent.D_GetSocketTransform(socket, (ERelativeTransformSpace)0));
					Vector val3 = Vector.Create();
					Rotator val4 = Rotator.Create();
					Rotator val5 = new Rotator();
					val5.DeepCopy(ref rotation);
					val2.TransformPosition(Vector.Create((IVector)(object)location), val3);
					val2.TransformRotation(val5, val4);
					FHitResult sweepHitResult2 = new FHitResult();
					effectActor.D_K2_SetActorLocationAndRotation(val3.ToUeVector(false), val4.ToUeRotator(), bSweep: false, ref sweepHitResult2, bTeleport: true);
					effectActor.D_SetActorScale3D(in scale);
				}
				effectActor.SetActorHiddenInGame(!EffectShowState && !isForceShow);
				if (NeedSetUiScale)
				{
					UiScaleEffectMap[handle] = sceneComponent;
				}
			}
		}, (ELoadEffectResult result, int handle) =>
		{
			if (preparation == null || !CompletePreparedEffectSpawn(preparation, generation, initialSpawn, result, handle, callback))
			{
				if (result == ELoadEffectResult.Success)
				{
					ExcludeEffectFromReflectionIfNeeded(handle, effectPath);
					ApplyPlanarReflectionRenderOffset(handle);
				}
				callback?.Invoke(result, handle);
			}
		}, (preparation == null) ? null : ((Action<int>)((int handle) =>
		{
			PrepareEffectBeforePlay(preparation, generation, initialSpawn, handle, effectPath, sceneComponent, isForceShow);
		})));
		preparation?.OnSpawnReturned(initialSpawn, num);
		if (EffectSystem.Instance.IsValid(num))
		{
			EffectHandleSet.Add(num);
		}
		return num;
	}

	private bool CompletePreparedEffectSpawn(Formation3DEffectMipPreparation preparation, int generation, Formation3DEffectMipPreparation.InitialSpawn? initialSpawn, ELoadEffectResult result, int handle, Action<ELoadEffectResult, int>? callback)
	{
		if (generation != EffectGeneration || (initialSpawn != null && initialSpawn.Cancelled) || !(UiModelLoadComponent is UiFormationRoleLoadComponent { IsFormation3DOptimizationActive: not false }))
		{
			preparation.Cancel(handle);
			if (EffectSystem.Instance.IsValid(handle))
			{
				EffectSystem.Instance.StopEffectById(handle, "[FormationMipEffect] StaleSpawn", immediately: true);
			}
			callback?.Invoke(ELoadEffectResult.Cancel, handle);
			return true;
		}
		preparation.OnSpawnComplete(result, handle, initialSpawn);
		return false;
	}

	private void PrepareEffectBeforePlay(Formation3DEffectMipPreparation preparation, int generation, Formation3DEffectMipPreparation.InitialSpawn? initialSpawn, int handle, string effectPath, USceneComponent sceneComponent, bool isForceShow)
	{
		if (generation == EffectGeneration)
		{
			Formation3DEffectMipPreparation.InitialSpawn? initialSpawn2 = initialSpawn;
			if ((initialSpawn2 == null || !initialSpawn2.Cancelled) && UiModelLoadComponent is UiFormationRoleLoadComponent { IsFormation3DOptimizationActive: not false })
			{
				bool flag = preparation.Begin(handle, effectPath, $"UiModel={Owner.Id};Generation={generation}", () =>
				{
					if (generation == EffectGeneration)
					{
						Formation3DEffectMipPreparation.InitialSpawn? initialSpawn3 = initialSpawn;
						if ((initialSpawn3 == null || !initialSpawn3.Cancelled) && ((UnrealObject)sceneComponent).IsValid())
						{
							if (UiModelLoadComponent is UiFormationRoleLoadComponent uiFormationRoleLoadComponent2)
							{
								return uiFormationRoleLoadComponent2.IsFormation3DOptimizationActive;
							}
							return false;
						}
					}
					return false;
				}, () => ShouldHideEffect(handle, !EffectShowState && !isForceShow), initialSpawn, IsOwnerVisible, () => !ShouldHideEffect(handle, ditherHidden: false));
				if (initialSpawn != null && !flag)
				{
					EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.UiModel, handle, IsOwnerVisible() ? 1 : 0);
				}
				return;
			}
		}
		EffectSystem.Instance.SetEffectHidden(handle, bHidden: true, "FormationMip.StaleSpawn", isLogic: true);
	}

	private bool IsOwnerVisible()
	{
		UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
		if (uiModelDataComponent != null && uiModelDataComponent.GetVisible())
		{
			return UiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete;
		}
		return false;
	}

	private void PlayDeferredInitialEffects()
	{
		if (DeferredInitialEffects.Count == 0 || !IsOwnerVisible())
		{
			DeferredEffectVisibleFrame = null;
			return;
		}
		long frameCount = UKismetSystemLibrary.GetFrameCount();
		long valueOrDefault = DeferredEffectVisibleFrame.GetValueOrDefault();
		if (!DeferredEffectVisibleFrame.HasValue)
		{
			valueOrDefault = frameCount;
			DeferredEffectVisibleFrame = valueOrDefault;
		}
		if (DeferredEffectVisibleFrame == frameCount)
		{
			return;
		}
		DeferredEffectVisibleFrame = null;
		UiEffectAnsContext[] array = new UiEffectAnsContext[DeferredInitialEffects.Count];
		DeferredInitialEffects.Keys.CopyTo(array, 0);
		UiEffectAnsContext[] array2 = array;
		foreach (UiEffectAnsContext uiEffectAnsContext in array2)
		{
			if (!IsOwnerVisible())
			{
				break;
			}
			if (DeferredInitialEffects.Remove(uiEffectAnsContext, out Formation3DEffectMipPreparation.InitialSpawn value) && !value.Cancelled && uiEffectAnsContext.ExistCount > 0 && ((UnrealObject)uiEffectAnsContext.MeshComponent).IsValid())
			{
				PlayEffectByAnsContext(uiEffectAnsContext);
			}
		}
	}

	public Formation3DEffectMipPreparation GetFormationMipPreparation()
	{
		return FormationMipPreparation ?? (FormationMipPreparation = CreateFormationMipPreparation());
	}

	public int PlayEffectByContext(UiModelEffectPlayContext context)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(context.Transform), context.EffectPath, "[RoleAnimStateEffectManager.PlayEffect]", new EffectContext(null, (UObject?)(object)context.AttachTargetComponent), context.EffectType, (int handle) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Expected Obj, but got Unknown
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Expected Obj, but got Unknown
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected Obj, but got Unknown
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(handle);
			if (effectActor.IsValid())
			{
				if (context.Attached && !context.AttachLocationOnly)
				{
					effectActor.K2_AttachToComponent(context.AttachTargetComponent, context.SocketName, context.LocationRule, context.RotationRule, context.ScaleRule, bWeldSimulatedBodies: false);
					ref FRotator rotator = ref context.Rotator;
					ref FVectorDouble location = ref context.Location;
					FVector val = FVectorDouble.op_Implicit(ref context.Scale);
					FTransformDouble relativeTransform = new FTransformDouble(ref rotator, ref location, ref val);
					FHitResult sweepHitResult = new FHitResult();
					effectActor.D_K2_SetActorRelativeTransform(in relativeTransform, bSweep: false, ref sweepHitResult, bTeleport: true);
				}
				else
				{
					Transform val2 = Transform.Create((ITransform)(object)context.AttachTargetComponent.D_GetSocketTransform(context.SocketName, (ERelativeTransformSpace)0));
					Vector val3 = Vector.Create();
					Rotator val4 = Rotator.Create();
					Rotator val5 = new Rotator();
					val5.DeepCopy(ref context.Rotator);
					val2.TransformPosition(Vector.Create((IVector)(object)context.Location), val3);
					val2.TransformRotation(val5, val4);
					FHitResult sweepHitResult2 = new FHitResult();
					effectActor.D_K2_SetActorLocationAndRotation(val3.ToUeVector(false), val4.ToUeRotator(), bSweep: false, ref sweepHitResult2, bTeleport: true);
					effectActor.D_SetActorScale3D(in context.Scale);
				}
				effectActor.SetActorHiddenInGame(!EffectShowState && !context.IsForceShow);
				if (NeedSetUiScale && context.AttachTargetComponent != null)
				{
					UiScaleEffectMap[handle] = context.AttachTargetComponent;
				}
			}
		}, (ELoadEffectResult result, int handle) =>
		{
			if (result == ELoadEffectResult.Success)
			{
				ExcludeEffectFromReflectionIfNeeded(handle, context.EffectPath);
				ApplyPlanarReflectionRenderOffset(handle);
			}
			context.Callback?.Invoke(result, handle);
		});
		if (EffectSystem.Instance.IsValid(num))
		{
			EffectHandleSet.Add(num);
		}
		return num;
	}

	public void PlayEffectByAnsContext(UiEffectAnsContext context)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (AnsEffectMap.ContainsKey(context) || DeferredInitialEffects.ContainsKey(context) || context.PlayOnEnd)
		{
			return;
		}
		Dictionary<string, string> dictionary = UiModelLoadComponent?.GetReplaceEffectMap();
		string text = ((dictionary != null && dictionary.TryGetValue(context.EffectPath, out var value)) ? value : context.EffectPath);
		_ = text != context.EffectPath;
		if (UseFormationEffectFade)
		{
			Formation3DEffectMipPreparation formationMipPreparation = FormationMipPreparation;
			if (formationMipPreparation != null && formationMipPreparation.IsCollectingInitialBatch && !IsOwnerVisible() && !ResourceSystem.Instance.CheckAssetLoaded<UEffectModelSkeletalMesh>(text))
			{
				Formation3DEffectMipPreparation.InitialSpawn initialSpawn = formationMipPreparation.RegisterInitialSpawn(text);
				if (initialSpawn != null)
				{
					initialSpawn.Complete = true;
					DeferredInitialEffects.Add(context, initialSpawn);
					return;
				}
			}
		}
		int num = PlayEffectByPath(text, (USceneComponent)(object)context.MeshComponent, context.Socket, context.Attached, context.AttachLocationOnly, context.Location, context.Rotation, context.Scale, isForceShow: false, context.EffectContext);
		if (context.OnEffectSpawn != null)
		{
			context.OnEffectSpawn(context.MeshComponent, num);
		}
		AnsEffectMap[context] = num;
		context.Handle = num;
	}

	public void StopEffectByAnsContext(UiEffectAnsContext context)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		DeferredInitialEffects.Remove(context);
		if (context.PlayOnEnd)
		{
			Dictionary<string, string> dictionary = UiModelLoadComponent?.GetReplaceEffectMap();
			string text = ((dictionary != null && dictionary.TryGetValue(context.EffectPath, out var value)) ? value : context.EffectPath);
			_ = text != context.EffectPath;
			PlayEffectByPath(text, (USceneComponent)(object)context.MeshComponent, context.Socket, context.Attached, context.AttachLocationOnly, context.Location, context.Rotation, context.Scale, isForceShow: false, context.EffectContext);
			return;
		}
		if (AnsEffectMap.TryGetValue(context, out var value2))
		{
			if (context.ForceImmediateStop)
			{
				EffectSystem.Instance.SetEffectHidden(value2, bHidden: true);
			}
			StopEffect(value2, context.FasterStop || context.ForceImmediateStop);
			AnsEffectMap.Remove(context);
		}
		PreHiddenAnsSet.Remove(context);
	}

	public void HideEffectByAnsContext(UiEffectAnsContext context)
	{
		if (AnsEffectMap.TryGetValue(context, out var value))
		{
			EffectSystem.Instance.SetEffectHidden(value, bHidden: true);
		}
	}

	public void DestroyAllEffect()
	{
		EffectGeneration++;
		DeferredInitialEffects.Clear();
		DeferredEffectVisibleFrame = null;
		FormationMipPreparation?.Clear();
		RevertAllEffectReflectionExclusion();
		if (EffectHandleSet == null || EffectHandleSet.Count == 0)
		{
			return;
		}
		foreach (int item in EffectHandleSet)
		{
			if (EffectSystem.Instance.IsValid(item))
			{
				EffectSystem.Instance.SetEffectHidden(item, bHidden: true);
				EffectSystem.Instance.StopEffectById(item, "[RoleAnimStateEffectManager.RecycleEffect]", immediately: true);
			}
		}
		EffectHandleSet.Clear();
		AnsEffectMap.Clear();
		PreHiddenAnsSet.Clear();
		UiScaleEffectMap.Clear();
	}

	public void SetAllEffectShowState(bool state)
	{
		foreach (int item in EffectHandleSet)
		{
			EffectSystem.Instance.SetEffectHidden(item, ShouldHideEffect(item, !state));
		}
	}

	private void ResumeAllEffectTime()
	{
		foreach (int item in EffectHandleSet)
		{
			EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.UiModel, item, 1f);
		}
	}

	private void PauseAllEffectTime()
	{
		foreach (int item in EffectHandleSet)
		{
			EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.UiModel, item, 0f);
		}
	}

	public void StopEffect(int effectHandle, bool bFastStop = true)
	{
		FormationMipPreparation?.Cancel(effectHandle);
		if (EffectSystem.Instance.IsValid(effectHandle))
		{
			EffectSystem.Instance.StopEffectById(effectHandle, "[RoleAnimStateEffectManager.StopEffect]", bFastStop);
			if (bFastStop)
			{
				EffectHandleSet.Remove(effectHandle);
				RevertEffectReflectionExclusion(effectHandle);
			}
		}
		else
		{
			EffectHandleSet.Remove(effectHandle);
			RevertEffectReflectionExclusion(effectHandle);
		}
		UiScaleEffectMap.Remove(effectHandle);
	}

	public void OnAnsBegin(UiAnsContextBase ansContext)
	{
		PlayEffectByAnsContext(ansContext as UiEffectAnsContext);
	}

	public void OnAnsPreHide(UiAnsContextBase ansContext)
	{
		if (ansContext is UiEffectAnsContext uiEffectAnsContext && AnsEffectMap.TryGetValue(uiEffectAnsContext, out var value))
		{
			EffectSystem.Instance.SetEffectHidden(value, bHidden: true);
			PreHiddenAnsSet.Add(uiEffectAnsContext);
		}
	}

	public void OnAnsPreHideRevert(UiAnsContextBase ansContext)
	{
		if (ansContext is UiEffectAnsContext uiEffectAnsContext && PreHiddenAnsSet.Remove(uiEffectAnsContext) && AnsEffectMap.TryGetValue(uiEffectAnsContext, out var value))
		{
			EffectSystem.Instance.SetEffectHidden(value, ShouldHideEffect(value, !EffectShowState));
		}
	}

	public void OnAnsEnd(UiAnsContextBase ansContext)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UiEffectAnsContext uiEffectAnsContext = ansContext as UiEffectAnsContext;
		Nullable ansSlotName = uiEffectAnsContext.EffectContext.AnsSlotName;
		if (!uiEffectAnsContext.AllowDelayedEnd && ansSlotName.HasValue)
		{
			FName value = ansSlotName.Value;
			if (!value.Equals(FNameUtil.NONE) && !CheckHasOtherSameSlotAns(uiEffectAnsContext))
			{
				HideEffectByAnsContext(uiEffectAnsContext);
			}
		}
		StopEffectByAnsContext(uiEffectAnsContext);
	}

	private bool CheckHasOtherSameSlotAns(UiEffectAnsContext inEffectAnsContext)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Nullable ansSlotName = inEffectAnsContext.EffectContext.AnsSlotName;
		if (ansSlotName.HasValue)
		{
			FName value = ansSlotName.Value;
			if (!value.Equals(FNameUtil.NONE))
			{
				foreach (UiAnsContextBase item in AnsControllerComponent.GetAnsContextSet(typeof(UiEffectAnsContext)).ContextSet)
				{
					if (item == inEffectAnsContext)
					{
						continue;
					}
					UiEffectAnsContext uiEffectAnsContext = item as UiEffectAnsContext;
					if (uiEffectAnsContext.ExistCount > 0 && uiEffectAnsContext.EffectContext.AnsSlotName.HasValue)
					{
						value = uiEffectAnsContext.EffectContext.AnsSlotName.Value;
						object obj = ansSlotName;
						if (((object)value/*cast due to constrained. prefix*/).Equals(obj))
						{
							return true;
						}
					}
				}
				return false;
			}
		}
		return false;
	}
}
