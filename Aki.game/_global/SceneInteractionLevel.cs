using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using UnrealEngine;

public class SceneInteractionLevel
{
	protected ULevelStreamingDynamic? LevelStreamingDynamic;

	public string LevelName = "";

	protected Nullable Location;

	protected Nullable Rotation;

	protected int PbDataId;

	protected int HandleId;

	protected int EntityId;

	protected Nullable CurrentState;

	protected bool LoadingLevelComplete;

	protected SceneInteractionActor? InteractionActor;

	protected bool HasTempState;

	protected Nullable TempTargetState;

	protected bool TempNeedTransition;

	protected bool IsDestroyed;

	protected bool Active = true;

	protected bool TempForce;

	protected Action? OnLevelStreamingShowCallback;

	protected Action? OnLevelStreamingLoadedCallback;

	protected Action? OnLevelStreamingHideCallback;

	private bool IsInitShow;

	private static readonly bool EnableSceneInteractionLog;

	public AActor? MainActor => (AActor?)(object)InteractionActor;

	public void Init(ULevelStreamingDynamic levelStreamingDynamic, string inLevelName, FVectorDouble location, FRotator rotation, int handleId, Nullable initState, Action? onLevelStreamingCompleteCallback, bool afterLoadVisible, bool isInitShow = false, int pbDataId = 0, int entityId = 0, Action? onLevelStreamingLoadedCompleteCallback = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		LevelStreamingDynamic = levelStreamingDynamic;
		LevelName = inLevelName;
		Location = location;
		Rotation = rotation;
		HandleId = handleId;
		CurrentState = initState;
		HasTempState = false;
		IsInitShow = isInitShow;
		PbDataId = pbDataId;
		EntityId = entityId;
		LevelStreamingDynamic.bInitiallyLoaded = true;
		LevelStreamingDynamic.bInitiallyVisible = true;
		((ULevelStreaming)LevelStreamingDynamic).SetShouldBeLoaded(true);
		((ULevelStreaming)LevelStreamingDynamic).SetShouldBeVisible(afterLoadVisible);
		LoadingLevelComplete = false;
		IsDestroyed = false;
		OnLevelStreamingShowCallback = onLevelStreamingCompleteCallback;
		OnLevelStreamingLoadedCallback = onLevelStreamingLoadedCompleteCallback;
		_ = EnableSceneInteractionLog;
		((ULevelStreaming)LevelStreamingDynamic).OnLevelShown.Add((Action)(() =>
		{
			OnLevelShow("Init");
		}));
		((ULevelStreaming)LevelStreamingDynamic).OnLevelLoaded.Add((Action)(() =>
		{
			OnLevelLoaded("Init");
		}));
	}

	public void ToggleLevelVisible(bool visible, bool needHidden, Action? onLevelStreamingShowOrHideCallback = null, string reason = "")
	{
		ULevelStreamingDynamic? levelStreamingDynamic = LevelStreamingDynamic;
		if (levelStreamingDynamic == null || !((UnrealObject)levelStreamingDynamic).IsValid())
		{
			return;
		}
		TArray<AActor> allActorsInLevel = GetAllActorsInLevel();
		if ((allActorsInLevel != null && !visible) & needHidden)
		{
			int i = 0;
			for (int num = allActorsInLevel.Num(); i < num; i++)
			{
				AActor val = allActorsInLevel.Get(i);
				if (val != null)
				{
					val.SetActorHiddenInGame(true);
				}
			}
		}
		((ULevelStreaming)LevelStreamingDynamic).SetShouldBeVisible(visible);
		if (visible)
		{
			OnLevelStreamingShowCallback = onLevelStreamingShowOrHideCallback;
			((FMulticastScriptDelegate)((ULevelStreaming)LevelStreamingDynamic).OnLevelShown).Clear();
			((ULevelStreaming)LevelStreamingDynamic).OnLevelShown.Add((Action)(() =>
			{
				OnLevelShow(reason);
			}));
			return;
		}
		InteractionActor?.TryStopCurrentState();
		InteractionActor?.Clear();
		OnLevelStreamingHideCallback = onLevelStreamingShowOrHideCallback;
		((FMulticastScriptDelegate)((ULevelStreaming)LevelStreamingDynamic).OnLevelHidden).Clear();
		((ULevelStreaming)LevelStreamingDynamic).OnLevelHidden.Add((Action)(() =>
		{
			OnLevelHide(reason);
		}));
	}

	public void SetStreamingPriority(int priority)
	{
		ULevelStreamingDynamic? levelStreamingDynamic = LevelStreamingDynamic;
		if (levelStreamingDynamic != null && ((UnrealObject)levelStreamingDynamic).IsValid())
		{
			((ULevelStreaming)LevelStreamingDynamic).SetPriority(priority);
		}
	}

	public TArray<AActor>? GetAllActorsInLevel()
	{
		if (LevelStreamingDynamic == null)
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)11, "错误，流送关卡为空!!!!!!!!!!!!!", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		ULevel loadedLevel = ((ULevelStreaming)LevelStreamingDynamic).GetLoadedLevel();
		if (loadedLevel != null)
		{
			return UKuroRenderingRuntimeBPPluginBPLibrary.GetLevelActors(loadedLevel);
		}
		return null;
	}

	public bool IsStreamingComplete()
	{
		return LoadingLevelComplete;
	}

	public bool IsInfoDestroyed()
	{
		return IsDestroyed;
	}

	public void Destroy()
	{
		IsDestroyed = true;
		SetCollisionActorsOwner(null);
		if (InteractionActor != null)
		{
			InteractionActor.Clear();
		}
		if (LevelStreamingDynamic != null)
		{
			((FMulticastScriptDelegate)((ULevelStreaming)LevelStreamingDynamic).OnLevelShown).Clear();
			((FMulticastScriptDelegate)((ULevelStreaming)LevelStreamingDynamic).OnLevelLoaded).Clear();
			((ULevelStreaming)LevelStreamingDynamic).SetShouldBeLoaded(false);
		}
		LevelStreamingDynamic = null;
		InteractionActor = null;
		OnLevelStreamingShowCallback = null;
		OnLevelStreamingHideCallback = null;
	}

	public void Update(float deltaSeconds)
	{
		if (Active && !IsDestroyed && LoadingLevelComplete)
		{
			SceneInteractionActor? interactionActor = InteractionActor;
			if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
			{
				InteractionActor.Update(deltaSeconds);
			}
		}
	}

	public bool SwitchToState(EKuroSceneInteractionState targetState, bool needTransition, bool force, bool jumpToEnd)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!Active)
		{
			CurrentState = targetState;
			return true;
		}
		if (InteractionActor != null)
		{
			return DoSwitchToState(targetState, needTransition, force, jumpToEnd);
		}
		HasTempState = true;
		TempTargetState = targetState;
		TempNeedTransition = needTransition;
		TempForce = force;
		return true;
	}

	public IReadOnlyDictionary<string, AActor>? GetAllActor()
	{
		if (!LoadingLevelComplete)
		{
			return null;
		}
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return (IReadOnlyDictionary<string, AActor>?)InteractionActor.GetAllActor();
	}

	public AActor? GetActorByKey(string key)
	{
		if (!LoadingLevelComplete)
		{
			return null;
		}
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		AActor val = null;
		val = InteractionActor.GetActorByKey(key);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)11, "获取actor失败 level:" + LevelName + " 不存在key=" + key + " 的Actor", default(ReadOnlySpan<(string, object)>));
		}
		return val;
	}

	public Nullable GetActorOriginalRelTransform(AActor actor)
	{
		if (!LoadingLevelComplete)
		{
			return null;
		}
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return InteractionActor.GetActorOriginalRelTransform(actor);
	}

	public TArray<AActor>? GetRefActorsByTag(FGameplayTag tag)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!LoadingLevelComplete)
		{
			return null;
		}
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return InteractionActor.GetRefActorsByTag(tag);
	}

	private bool DoSwitchToState(EKuroSceneInteractionState targetState, bool needTransition, bool force, bool jumpToEnd)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return false;
		}
		if (!force && CurrentState == (Nullable)targetState)
		{
			Log.Instance.Info((ELogModule)79, (ELogAuthor)13, "切换状态失败，无法切换到当前状态", new ReadOnlySpan<(string, object)>(("LevelName", (object)LevelName)));
			return false;
		}
		CurrentState = targetState;
		InteractionActor.SetState(targetState, needTransition, jumpToEnd);
		return true;
	}

	public EKuroSceneInteractionState GetCurrentState()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (InteractionActor != null)
		{
			return InteractionActor.GetCurrentState();
		}
		return (EKuroSceneInteractionState)21;
	}

	public void ChangePlayDirection(bool bPlayBack)
	{
		if (InteractionActor != null)
		{
			InteractionActor.ChangeDirection(bPlayBack);
		}
	}

	public void PlaySceneEffect(ESceneInteractionEffect effectKey)
	{
		if (InteractionActor != null)
		{
			InteractionActor.PlayIndependentEffect(effectKey);
		}
	}

	public void EndSceneEffect(ESceneInteractionEffect effectKey)
	{
		if (InteractionActor != null)
		{
			InteractionActor.EndIndependentEffect(effectKey);
		}
	}

	public void PlaySceneEndEffect(ESceneInteractionEffect effectKey)
	{
		if (InteractionActor != null)
		{
			InteractionActor.PlayIndependentEndEffect(effectKey);
		}
	}

	private void ApplyCustomPrimitiveData(ULevel? level)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, LevelCustomPrimitiveData>? levelCustomPrimitiveData = RenderModuleConfig.Instance.LevelCustomPrimitiveData;
		Nullable val = ((levelCustomPrimitiveData != null && levelCustomPrimitiveData.ContainsKey(PbDataId)) ? new Nullable(RenderModuleConfig.Instance.LevelCustomPrimitiveData[PbDataId]) : ((Nullable)null));
		if (!val.HasValue)
		{
			return;
		}
		LevelCustomPrimitiveData value = val.Value;
		if (value.CustomPrimitiveDataIndex0() == null || value.CustomPrimitiveDataIndex0Length <= 0)
		{
			return;
		}
		TArray<AActor> levelActors = UKuroRenderingRuntimeBPPluginBPLibrary.GetLevelActors(level);
		if (levelActors == null)
		{
			return;
		}
		int i = 0;
		for (int num = levelActors.Num(); i < num; i++)
		{
			AActor val2 = levelActors.Get(i);
			if (!((UnrealObject)val2).IsValid())
			{
				continue;
			}
			TArray<UActorComponent> val3 = val2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
			if (val3 == null)
			{
				continue;
			}
			for (int j = 0; j < val3.Num(); j++)
			{
				UActorComponent val4 = val3.Get(j);
				UStaticMeshComponent val5 = (UStaticMeshComponent)(object)((val4 is UStaticMeshComponent) ? val4 : null);
				if (val5 == null || !((UnrealObject)val5).IsValid())
				{
					Log.Instance.Error((ELogModule)130, (ELogAuthor)73, "[SceneInteractionLevel.OnLevelShow] Comp无效", new ReadOnlySpan<(string, object)>(("LevelName", (object)LevelName)));
					continue;
				}
				switch (value.CustomPrimitiveDataIndex0Length)
				{
				case 1:
					((UPrimitiveComponent)val5).SetCustomPrimitiveDataFloat(0, value.CustomPrimitiveDataIndex0()[0]);
					break;
				case 2:
					((UPrimitiveComponent)val5).SetCustomPrimitiveDataVector2(0, new FVector2D(value.CustomPrimitiveDataIndex0()[0], value.CustomPrimitiveDataIndex0()[1]));
					break;
				case 3:
					((UPrimitiveComponent)val5).SetCustomPrimitiveDataVector3(0, new FVector(value.CustomPrimitiveDataIndex0()[0], value.CustomPrimitiveDataIndex0()[1], value.CustomPrimitiveDataIndex0()[2]));
					break;
				case 4:
					((UPrimitiveComponent)val5).SetCustomPrimitiveDataVector4(0, new FVector4(value.CustomPrimitiveDataIndex0()[0], value.CustomPrimitiveDataIndex0()[1], value.CustomPrimitiveDataIndex0()[2], value.CustomPrimitiveDataIndex0()[3]));
					break;
				default:
					Log.Instance.Error((ELogModule)130, (ELogAuthor)73, "[SceneInteractionLevel.OnLevelShow] CustomPrimitiveData太长", new ReadOnlySpan<(string, object)>(("CustomPrimitiveData0", (object)value.CustomPrimitiveDataIndex0())));
					break;
				}
			}
		}
	}

	private void OnLevelLoaded(string reason)
	{
		_ = EnableSceneInteractionLog;
		OnLevelStreamingLoadedCallback?.Invoke();
		OnLevelStreamingLoadedCallback = null;
	}

	private void OnLevelShow(string reason)
	{
		if (LevelStreamingDynamic == null)
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)11, "错误，流送关卡为空!!!!!!!!!!!!!", new ReadOnlySpan<(string, object)>(("this.LevelName", (object)LevelName)));
			return;
		}
		LoadingLevelComplete = true;
		ULevel loadedLevel = ((ULevelStreaming)LevelStreamingDynamic).GetLoadedLevel();
		AActor sceneInteractionLevelActor = UKuroRenderingRuntimeBPPluginBPLibrary.GetSceneInteractionLevelActor(loadedLevel);
		InteractionActor = sceneInteractionLevelActor as SceneInteractionActor;
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)11, "找不到关卡蓝图,查看prefab是否按照规范进行制作", new ReadOnlySpan<(string, object)>(("LevelName", (object)LevelName)));
			((FMulticastScriptDelegate)((ULevelStreaming)LevelStreamingDynamic).OnLevelShown).Clear();
			return;
		}
		InteractionActor.Init(PbDataId, HandleId, LevelName, () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			DoSwitchToState(CurrentState.GetValueOrDefault(), needTransition: false, force: true, !IsInitShow);
			if (OnLevelStreamingShowCallback != null)
			{
				OnLevelStreamingShowCallback();
			}
			OnLevelStreamingShowCallback = null;
			if (HasTempState)
			{
				DoSwitchToState(TempTargetState.Value, TempNeedTransition, TempForce, !IsInitShow);
				HasTempState = false;
			}
			ULevelStreamingDynamic? levelStreamingDynamic = LevelStreamingDynamic;
			if (levelStreamingDynamic != null)
			{
				((FMulticastScriptDelegate)((ULevelStreaming)levelStreamingDynamic).OnLevelShown).Clear();
			}
		}, EntityId);
		ApplyCustomPrimitiveData(loadedLevel);
		_ = EnableSceneInteractionLog;
	}

	private void OnLevelHide(string reason)
	{
		if (OnLevelStreamingHideCallback != null)
		{
			OnLevelStreamingHideCallback();
		}
		OnLevelStreamingHideCallback = null;
		ULevelStreamingDynamic? levelStreamingDynamic = LevelStreamingDynamic;
		if (levelStreamingDynamic != null)
		{
			((FMulticastScriptDelegate)((ULevelStreaming)levelStreamingDynamic).OnLevelHidden).Clear();
		}
		_ = EnableSceneInteractionLog;
	}

	public AActor? GetAttachActor()
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return ((AActor)InteractionActor).GetAttachParentActor();
	}

	public void AttachToActor(AActor parentActor)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return;
		}
		USceneComponent rootComponent = ((AActor)InteractionActor).RootComponent;
		if (rootComponent != null && ((UnrealObject)rootComponent).IsValid())
		{
			if (((AActor)InteractionActor).RootComponent.Mobility == TEnumAsByte<EComponentMobility>.op_Implicit((EComponentMobility)0))
			{
				Log.Instance.Warn((ELogModule)79, (ELogAuthor)40, "Prefab根场景组件的移动性为Static, 将被强行设置为Movable, 后续请检查Prefab并修改", new ReadOnlySpan<(string, object)>(("LevelName", (object)LevelName)));
				((AActor)InteractionActor).RootComponent.SetMobility((EComponentMobility)2);
			}
			AttachToActorController.Instance.AttachToActor((AActor?)(object)InteractionActor, parentActor, EDetachType.DestroyExternal, "AttachToActor", null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: true);
			((AActor)InteractionActor).D_K2_SetActorRelativeLocation(Vector.ZeroVectorDouble, false, ref WorldGlobal.SweepHitResult, false);
			((AActor)InteractionActor).K2_SetActorRelativeRotation(Rotator.ZeroRotator, false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public void SetCollisionActorsOwner(AActor? owner)
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return;
		}
		if (InteractionActor.CollisionActors != null)
		{
			int num = InteractionActor.CollisionActors.Num();
			for (int i = 0; i < num; i++)
			{
				AActor val = InteractionActor.CollisionActors.Get(i);
				if (ObjectUtils.IsValid((UObject)(object)val))
				{
					val.SetOwner(owner);
				}
			}
		}
		if (InteractionActor.PartCollisionActorsAndCorrespondingTags == null)
		{
			return;
		}
		int num2 = InteractionActor.PartCollisionActorsAndCorrespondingTags.Num();
		for (int j = 0; j < num2; j++)
		{
			AActor key = InteractionActor.PartCollisionActorsAndCorrespondingTags.GetKey(j);
			if (ObjectUtils.IsValid((UObject)(object)key))
			{
				key.SetOwner(owner);
			}
		}
	}

	public AActor? GetMainCollisionActor()
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		if (InteractionActor.CollisionActors != null)
		{
			TArray<AActor> collisionActors = InteractionActor.CollisionActors;
			if (collisionActors != null && collisionActors.Num() > 0)
			{
				return InteractionActor.CollisionActors.Get(0);
			}
		}
		return null;
	}

	public ASkeletalMeshActor? GetSkeletalMeshActor()
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		if (InteractionActor.AllSkeletalMeshActors != null)
		{
			TArray<ASkeletalMeshActor> allSkeletalMeshActors = InteractionActor.AllSkeletalMeshActors;
			if (allSkeletalMeshActors != null && allSkeletalMeshActors.Num() > 0)
			{
				return InteractionActor.AllSkeletalMeshActors.Get(0);
			}
		}
		return null;
	}

	public Nullable GetPartCollisionActorTag(AActor actor)
	{
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		TMap<AActor, FGameplayTag> partCollisionActorsAndCorrespondingTags = InteractionActor.PartCollisionActorsAndCorrespondingTags;
		if (partCollisionActorsAndCorrespondingTags == null || !ObjectUtils.IsValid((UObject)(object)actor))
		{
			return null;
		}
		FGameplayTag value = default;
		if (!partCollisionActorsAndCorrespondingTags.TryGetValue(actor, ref value))
		{
			List<string> list = new List<string>();
			int num = partCollisionActorsAndCorrespondingTags.Num();
			for (int i = 0; i < num; i++)
			{
				AActor key = partCollisionActorsAndCorrespondingTags.GetKey(i);
				list.Add(ObjectUtils.IsValid((UObject)(object)key) ? ((UnrealUObject)key).GetName() : "Invalid");
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray9<(string, object)> buffer = default;
			buffer[0] = ("LevelName", LevelName);
			buffer[1] = ("PbDataId", PbDataId);
			buffer[2] = ("EntityId", EntityId);
			buffer[3] = ("HandleId", HandleId);
			buffer[4] = ("InteractionActor", ((UnrealUObject)InteractionActor).GetName());
			buffer[5] = ("HitActor", ((UnrealUObject)actor).GetName());
			buffer[6] = ("HitActorPath", ((UnrealUObject)actor).GetPathName());
			buffer[7] = ("ConfiguredActorNum", num);
			buffer[8] = ("ConfiguredActors", string.Join(",", list));
			instance.Error((ELogModule)130, (ELogAuthor)73, "[SceneInteractionLevel.GetPartCollisionActorTag] 受击Actor未配置在PartCollisionActorsAndCorrespondingTags中，请检查场景交互物蓝图配置", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return value;
	}

	public int? GetPartCollisionActorsNum()
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return InteractionActor.PartCollisionActorsAndCorrespondingTags?.Num();
	}

	public AActor? GetPartCollisionActor(int index)
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		if (InteractionActor.PartCollisionActorsAndCorrespondingTags == null)
		{
			return null;
		}
		int num = InteractionActor.PartCollisionActorsAndCorrespondingTags.Num();
		if (index >= num)
		{
			return null;
		}
		return InteractionActor.PartCollisionActorsAndCorrespondingTags?.GetKey(index);
	}

	public TArray<AActor>? GetInteractionEffectHookActors()
	{
		if (InteractionActor.InteractionEffectHookActors != null)
		{
			return InteractionActor.InteractionEffectHookActors;
		}
		return null;
	}

	public void PlayExtraEffect(FGameplayTag tag, bool jumpToEnd)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.PlayExtraEffectOnTagsChange(tag, jumpToEnd);
		}
	}

	public void PlayKuroSkeletalMeshDestruction(AActor actor, bool jumpToEnd)
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.PlayKuroSkeletalMeshDestruction(actor, jumpToEnd);
		}
	}

	public void StopExtraEffect(FGameplayTag tag)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.StopExtraEffectOnTagsChange(tag);
		}
	}

	public void UpdateHitInfo(Vector pos, FVector dir)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.UpdateHitInfo(pos.ToUeVector(false), dir);
		}
	}

	public void UpdateRangeOverlapInfo(bool isEnter, AActor otherActor)
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.UpdateRangeOverlapInfo(isEnter, otherActor);
		}
	}

	public float? GetActiveTagSequencePlaybackProgress(FGameplayTag tag)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return InteractionActor.GetActiveTagSequencePlaybackProgress(tag);
	}

	public void SetActiveTagSequencePlaybackProgress(FGameplayTag tag, float progress)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.SetActiveTagSequencePlaybackProgress(tag, progress);
		}
	}

	public double? GetActiveTagSequenceDurationTime(FGameplayTag tag)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return InteractionActor.GetActiveTagSequenceDurationTime(tag);
	}

	public void SetActiveTagSequenceDurationTime(FGameplayTag tag, float durationSecond)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.SetActiveTagSequenceDurationTime(tag, durationSecond);
		}
	}

	public void PauseActiveTagSequence(FGameplayTag tag)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.PauseActiveTagSequence(tag);
		}
	}

	public void ResumeActiveTagSequence(FGameplayTag tag, bool bReverseFromConfig = false)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.ResumeActiveTagSequence(tag, bReverseFromConfig);
		}
	}

	public bool? GetIsActiveTagSequencePlayReverseFromConfig(FGameplayTag tag)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return InteractionActor.GetIsActiveTagSequencePlayReverseFromConfig(tag);
	}

	public void PlayActiveTagSequenceTo(FGameplayTag tag, float progress, bool bReverseFromConfig = false)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.PlayActiveTagSequenceTo(tag, progress, bReverseFromConfig);
		}
	}

	public void SetOverrideSeqBindActor(AActor actorToBind, string? bindingName = null)
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.SetOverrideSeqBindActor(actorToBind, bindingName);
		}
	}

	public void UnsetOverrideSeqBindActor(AActor actorToUnBind, string? bindingName = null)
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor != null && ((UnrealObject)interactionActor).IsValid())
		{
			InteractionActor.UnsetOverrideSeqBindActor(actorToUnBind, bindingName);
		}
	}

	public TArray<AActor>? GetReceivingDecalsActors()
	{
		SceneInteractionActor? interactionActor = InteractionActor;
		if (interactionActor == null || !((UnrealObject)interactionActor).IsValid())
		{
			return null;
		}
		return InteractionActor.ReceivingDecalsActors;
	}

	public void Disable()
	{
		Active = false;
		if (InteractionActor != null)
		{
			InteractionActor.Active = false;
		}
	}

	public void Enable()
	{
		Active = true;
		if (InteractionActor != null)
		{
			InteractionActor.Active = true;
		}
	}
}
