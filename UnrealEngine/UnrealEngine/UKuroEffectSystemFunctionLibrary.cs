using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectSystemFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroEffectSystemFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroEffectSystemFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroEffectSystemFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEffectSystemFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UpdateIsGameRunning(bool bIsGameRunning);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UpdateBodyEffect(int Id, float Opacity, bool bVisible, bool bCastShadow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void TickHandleInEditor(int Id, float Delta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StopLimitedEffectFromEntityImmediately(int EntityId, bool RootOnly);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StopEffectFromEntity(int EntityId, FName FilterName, bool Immediately);

	public unsafe static bool StopEffectById(int Handle, string Reason, bool Immediately, bool bDestroyActor = false)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		bool result = __StopEffectById_Internal(Handle, in Reason2, Immediately, bDestroyActor);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnUnloopedEffectFromSkeletalContext(UObject? WorldContext, in FTransformDouble Transform, string Path, string Reason, in FKuroSkeletalMeshEffectContext? Context, in FKuroEffectBeforeInitCallback? BeforeInitCallback, in FKuroEffectInitCallback? Callback, in FKuroEffectBeforePlayCallback? BeforePlayCallback, in FKuroEffectOnClearCallback? OnClearCallback, byte EffectType = 3, bool bPrepare = false, bool bForceCreateActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnUnloopedEffectFromSkeletalContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, in reference, in Path2, in Reason2, (Context ?? new FKuroSkeletalMeshEffectContext()).NativePtr, BeforeInitCallback?.NativePtr ?? 0, Callback?.NativePtr ?? 0, BeforePlayCallback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0, EffectType, bPrepare, bForceCreateActor);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnUnloopedEffectFromGhostContext(UObject? WorldContext, in FTransformDouble Transform, string Path, string Reason, in FKuroEffectRuntimeGhostEffectContext? Context, in FKuroEffectBeforeInitCallback? BeforeInitCallback, in FKuroEffectInitCallback? Callback, in FKuroEffectBeforePlayCallback? BeforePlayCallback, in FKuroEffectOnClearCallback? OnClearCallback, byte EffectType = 3, bool bPrepare = false, bool bForceCreateActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnUnloopedEffectFromGhostContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, in reference, in Path2, in Reason2, (Context ?? new FKuroEffectRuntimeGhostEffectContext()).NativePtr, BeforeInitCallback?.NativePtr ?? 0, Callback?.NativePtr ?? 0, BeforePlayCallback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0, EffectType, bPrepare, bForceCreateActor);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnUnloopedEffectFromAudioContext(UObject? WorldContext, in FTransformDouble Transform, string Path, string Reason, in FKuroEffectAudioContext? Context, in FKuroEffectBeforeInitCallback? BeforeInitCallback, in FKuroEffectInitCallback? Callback, in FKuroEffectBeforePlayCallback? BeforePlayCallback, in FKuroEffectOnClearCallback? OnClearCallback, byte EffectType = 3, bool bPrepare = false, bool bForceCreateActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnUnloopedEffectFromAudioContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, in reference, in Path2, in Reason2, (Context ?? new FKuroEffectAudioContext()).NativePtr, BeforeInitCallback?.NativePtr ?? 0, Callback?.NativePtr ?? 0, BeforePlayCallback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0, EffectType, bPrepare, bForceCreateActor);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnUnloopedEffect(UObject? WorldContext, in FTransformDouble Transform, string Path, string Reason, in FKuroEffectContext? Context, in FKuroEffectBeforeInitCallback? BeforeInitCallback, in FKuroEffectInitCallback? Callback, in FKuroEffectBeforePlayCallback? BeforePlayCallback, in FKuroEffectOnClearCallback? OnClearCallback, byte EffectType = 3, bool bPrepare = false, bool bForceCreateActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnUnloopedEffect_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, in reference, in Path2, in Reason2, (Context ?? new FKuroEffectContext()).NativePtr, BeforeInitCallback?.NativePtr ?? 0, Callback?.NativePtr ?? 0, BeforePlayCallback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0, EffectType, bPrepare, bForceCreateActor);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnEffectWithActorFromSkeletalContext(UObject? WorldContext, AActor? Actor, string Path, string Reason, in FKuroSkeletalMeshEffectContext? Context, bool bAutoPlay = true, bool bIsExternalActor = true, byte EffectType = 3)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnEffectWithActorFromSkeletalContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero, in Path2, in Reason2, (Context ?? new FKuroSkeletalMeshEffectContext()).NativePtr, bAutoPlay, bIsExternalActor, EffectType);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnEffectWithActorFromGhostContext(UObject? WorldContext, AActor? Actor, string Path, string Reason, in FKuroEffectRuntimeGhostEffectContext? Context, bool bAutoPlay = true, bool bIsExternalActor = true, byte EffectType = 3)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnEffectWithActorFromGhostContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero, in Path2, in Reason2, (Context ?? new FKuroEffectRuntimeGhostEffectContext()).NativePtr, bAutoPlay, bIsExternalActor, EffectType);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnEffectWithActorFromAudioContext(UObject? WorldContext, AActor? Actor, string Path, string Reason, in FKuroEffectAudioContext? Context, bool bAutoPlay = true, bool bIsExternalActor = true, byte EffectType = 3)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnEffectWithActorFromAudioContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero, in Path2, in Reason2, (Context ?? new FKuroEffectAudioContext()).NativePtr, bAutoPlay, bIsExternalActor, EffectType);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnEffectWithActor(UObject? WorldContext, AActor? Actor, string Path, string Reason, in FKuroEffectContext? Context, bool bAutoPlay = true, bool bIsExternalActor = true, byte EffectType = 3)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnEffectWithActor_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero, in Path2, in Reason2, (Context ?? new FKuroEffectContext()).NativePtr, bAutoPlay, bIsExternalActor, EffectType);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnEffectFromSkeletalContext(UObject? WorldContext, in FTransformDouble Transform, string Path, string Reason, in FKuroSkeletalMeshEffectContext? Context, in FKuroEffectBeforeInitCallback? BeforeInitCallback, in FKuroEffectInitCallback? Callback, in FKuroEffectBeforePlayCallback? BeforePlayCallback, in FKuroEffectOnClearCallback? OnClearCallback, byte EffectType = 3, bool bPrepare = false, bool bForceCreateActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnEffectFromSkeletalContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, in reference, in Path2, in Reason2, (Context ?? new FKuroSkeletalMeshEffectContext()).NativePtr, BeforeInitCallback?.NativePtr ?? 0, Callback?.NativePtr ?? 0, BeforePlayCallback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0, EffectType, bPrepare, bForceCreateActor);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnEffectFromGhostContext(UObject? WorldContext, in FTransformDouble Transform, string Path, string Reason, in FKuroEffectRuntimeGhostEffectContext? Context, in FKuroEffectBeforeInitCallback? BeforeInitCallback, in FKuroEffectInitCallback? Callback, in FKuroEffectBeforePlayCallback? BeforePlayCallback, in FKuroEffectOnClearCallback? OnClearCallback, byte EffectType = 3, bool bPrepare = false, bool bForceCreateActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnEffectFromGhostContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, in reference, in Path2, in Reason2, (Context ?? new FKuroEffectRuntimeGhostEffectContext()).NativePtr, BeforeInitCallback?.NativePtr ?? 0, Callback?.NativePtr ?? 0, BeforePlayCallback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0, EffectType, bPrepare, bForceCreateActor);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnEffectFromAudioContext(UObject? WorldContext, in FTransformDouble Transform, string Path, string Reason, in FKuroEffectAudioContext? Context, in FKuroEffectBeforeInitCallback? BeforeInitCallback, in FKuroEffectInitCallback? Callback, in FKuroEffectBeforePlayCallback? BeforePlayCallback, in FKuroEffectOnClearCallback? OnClearCallback, byte EffectType = 3, bool bPrepare = false, bool bForceCreateActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnEffectFromAudioContext_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, in reference, in Path2, in Reason2, (Context ?? new FKuroEffectAudioContext()).NativePtr, BeforeInitCallback?.NativePtr ?? 0, Callback?.NativePtr ?? 0, BeforePlayCallback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0, EffectType, bPrepare, bForceCreateActor);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static int SpawnEffect(UObject? WorldContext, in FTransformDouble Transform, string Path, string Reason, in FKuroEffectContext? Context, in FKuroEffectBeforeInitCallback? BeforeInitCallback, in FKuroEffectInitCallback? Callback, in FKuroEffectBeforePlayCallback? BeforePlayCallback, in FKuroEffectOnClearCallback? OnClearCallback, byte EffectType = 3, bool bPrepare = false, bool bForceCreateActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		FString Path2 = FString.AllocTemp(Path);
		FString Reason2 = FString.AllocTemp(Reason);
		int result = __SpawnEffect_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, in reference, in Path2, in Reason2, (Context ?? new FKuroEffectContext()).NativePtr, BeforeInitCallback?.NativePtr ?? 0, Callback?.NativePtr ?? 0, BeforePlayCallback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0, EffectType, bPrepare, bForceCreateActor);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetUseDebugDrawNew(bool bUseDebugDrawNew);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetTimeScale(int Id, float TimeScale, bool bIgnoreGlobalTimeScale = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetThreeStageTime(int Id, float StartTime, float LoopTime, float EndTime, bool bResetPassTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetHandleLifeCycle(int Id, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGlobalTimeScale(float InGlobalTimeScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGlobalStoppingTime(bool bStoppingTime, float PlayTime, int Source = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEntityUltraSkillState(int EntityId, bool InUltraSkill);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEffectStoppingTimeFromEntity(int EntityId, bool bStoppingTime, int Source = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEffectStoppingTime(int EffectId, bool bStoppingTime, int Source = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEffectQualityLevel(int Id, int QualityLevel);

	public static void SetEffectParameterNiagara(int Id, in FKuroEffectNiagaraParametersStruct? Parameter)
	{
		__SetEffectParameterNiagara_Internal(Id, (Parameter ?? new FKuroEffectNiagaraParametersStruct()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEffectLruCapacity(int Capacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEffectIgnoreVisibilityOptimize(int EffectId, bool bIgnore);

	public unsafe static void SetEffectHidden(int Handle, bool bHidden, string Reason, bool bIsLogic = false)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		__SetEffectHidden_Internal(Handle, bHidden, in Reason2, bIsLogic);
		FString.NativeDestruct(&Reason2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEffectExtraState(int EffectId, int ExtraState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEffectDataFloatConstParam(int Id, FName ParamName, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetAdditionTimeScaleEnable(int SourceType, bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetAdditionTimeScale(int SourceType, int Id, float TimeScale);

	public unsafe static void ReplayEffect(int Id, string Reason, in FTransformDouble Transform, bool bResetTransform = false)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		__ReplayEffect_Internal(Id, in Reason2, in reference, bResetTransform);
		FString.NativeDestruct(&Reason2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RemoveFinishCallback(int Id);

	public static void RegisterJsFunction(in FSkeletalMeshSpecOnBodyEffectChangeRetVal? InSkeletalMeshSpec_OnBodyEffectChange, in FSkeletalMeshSpecCreateRenderCompRetVal? InSkeletalMeshSpec_CreateRenderingComponent, in FSkeletalMeshSpecDestroyRenderingComponent? InSkeletalMeshSpec_DestroyRenderingComponent, in FEffectHandleGetEntityOwnerActorRetVal? InEffectHandle_GetEntityOwnerActor, in FEffectHandleGetEntityModelConfigIdRetVal? InEffectHandle_GetEntityModelConfigId, in FEffectHandleGetOrAddEffectDynamicGroupRetVal? InEffectHandle_GetOrAddEffectDynamicGroup, in FAudioSystemGetAkComponentRetVal? InAudioSystem_GetAkComponent, in FAudioSystemExecuteActionStop? InAudioSystem_ExecuteActionStop, in FAudioSystemPostEventTransformRetVal? InAudioSystem_PostEventTransform, in FAudioSystemPostEventAkComponentRetVal? InAudioSystem_PostEventAkComponent, in FNiagaraSpecIsNeedQualityBiasRetVal? InNiagaraSpec_IsNeedQualityBias, in FPostProcessSpecIsNeedPostEffectRetVal? InPostProcessSpec_IsNeedPostEffect, in FPostProcessSpecIsDisableInUltraSkillRetVal? InPostProcessSpec_IsDisableInUltraSkill, in FActorSystemGetRetVal? InActorSystem_Get, in FActorSystemPutRetVal? InActorSystem_Put, in FEffectSystemSetEffectView? InEffectSystem_SetEffectView, in FEffectSystemCheckIsNetPlayerRetVal? InEffectSystem_CheckIsNetPlayer, in FEffectSystemCheckMobileBlackEffectRetVal? InEffectSystem_CheckMobileBlackEffect, in FEffectSpecRegisterBodyEffect? InEffectSpec_RegisterBodyEffect, in FEffectSpecUnregisterBodyEffect? InEffectSpec_UnregisterBodyEffect, in FMaterialSpecGetRenderingComponentByContextRetVal? InMaterialSpec_GetRenderingComponentByContext, in FMaterialSpecGetRenderingComponentBySkeletalRetVal? InMaterialSpec_GetRenderingComponentBySkeletal, in FMaterialSpecSpawnRenderActorRetVal? InMaterialSpec_SpawnRenderActor, in FMaterialSpecGetRenderingComponentByRenderActorRetVal? InMaterialSpec_GetRenderingComponentByRenderActor, in FMaterialSpecAddMaterialControllerDataRetVal? InMaterialSpec_AddMaterialControllerData, in FMaterialSpecRemoveMaterialControllerData? InMaterialSpec_RemoveMaterialControllerData, in FMaterialSpecDestroyRenderingComponent? InMaterialSpec_DestroyRenderingComponent, in FEffectAudioControllerAddPlayEffectAudioRetVal? InEffectAudioController_AddPlayEffectAudio, in FEffectAudioControllerAddPlayEffectAudioPriorityRetVal? InEffectAudioController_AddPlayEffectAudioPriority, in FEffectAudioControllerOnStopEffectAudio? InEffectAudioController_OnStopEffectAudio)
	{
		__RegisterJsFunction_Internal(InSkeletalMeshSpec_OnBodyEffectChange?.NativePtr ?? 0, InSkeletalMeshSpec_CreateRenderingComponent?.NativePtr ?? 0, InSkeletalMeshSpec_DestroyRenderingComponent?.NativePtr ?? 0, InEffectHandle_GetEntityOwnerActor?.NativePtr ?? 0, InEffectHandle_GetEntityModelConfigId?.NativePtr ?? 0, InEffectHandle_GetOrAddEffectDynamicGroup?.NativePtr ?? 0, InAudioSystem_GetAkComponent?.NativePtr ?? 0, InAudioSystem_ExecuteActionStop?.NativePtr ?? 0, InAudioSystem_PostEventTransform?.NativePtr ?? 0, InAudioSystem_PostEventAkComponent?.NativePtr ?? 0, InNiagaraSpec_IsNeedQualityBias?.NativePtr ?? 0, InPostProcessSpec_IsNeedPostEffect?.NativePtr ?? 0, InPostProcessSpec_IsDisableInUltraSkill?.NativePtr ?? 0, InActorSystem_Get?.NativePtr ?? 0, InActorSystem_Put?.NativePtr ?? 0, InEffectSystem_SetEffectView?.NativePtr ?? 0, InEffectSystem_CheckIsNetPlayer?.NativePtr ?? 0, InEffectSystem_CheckMobileBlackEffect?.NativePtr ?? 0, InEffectSpec_RegisterBodyEffect?.NativePtr ?? 0, InEffectSpec_UnregisterBodyEffect?.NativePtr ?? 0, InMaterialSpec_GetRenderingComponentByContext?.NativePtr ?? 0, InMaterialSpec_GetRenderingComponentBySkeletal?.NativePtr ?? 0, InMaterialSpec_SpawnRenderActor?.NativePtr ?? 0, InMaterialSpec_GetRenderingComponentByRenderActor?.NativePtr ?? 0, InMaterialSpec_AddMaterialControllerData?.NativePtr ?? 0, InMaterialSpec_RemoveMaterialControllerData?.NativePtr ?? 0, InMaterialSpec_DestroyRenderingComponent?.NativePtr ?? 0, InEffectAudioController_AddPlayEffectAudio?.NativePtr ?? 0, InEffectAudioController_AddPlayEffectAudioPriority?.NativePtr ?? 0, InEffectAudioController_OnStopEffectAudio?.NativePtr ?? 0);
	}

	public static void RefreshEffectForSpecData(in TArray<FKuroEffectSpecData>? SpecDataArray, in TArray<FKuroEffectSpecChildData>? SpecChildDataArray, bool IsRefresh)
	{
		__RefreshEffectForSpecData_Internal((SpecDataArray ?? new TArray<FKuroEffectSpecData>()).NativePtr, (SpecChildDataArray ?? new TArray<FKuroEffectSpecChildData>()).NativePtr, IsRefresh);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OnUiSceneStateChange(EKuroUI3DState UiSceneState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OnTickSystemPausedChange(bool bIsPaused);

	public static void OnPlayerEffectContainerFormationLoaded(in TArray<FKuroSceneTeamItem>? SceneTeamItems)
	{
		__OnPlayerEffectContainerFormationLoaded_Internal((SceneTeamItems ?? new TArray<FKuroSceneTeamItem>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OnIsInEditorTickChange(bool bIsInEditorTick);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OnGlobalTimeScaleChange();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OnEffectQualityBiasRemoteChange(float EffectQualityBiasRemote);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OnDisableOtherEffectChange(bool bDisableOtherEffect);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPlaying(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsHandleFreeze(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEntityInUltraSkill(int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEffectValid(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEffectSpecDataContainsType(in FName EffectPath, byte Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEffectActorValid(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void InitStaticGlobalData(bool bUseLog, bool bIsInEditorTick, bool bUseDbConfig);

	public static bool Initialize(UGameInstance? GameInstance, in TArray<FKuroEffectSpecData>? SpecDataArray, in TArray<FKuroEffectSpecChildData>? SpecChildDataArray, bool InIsGameRunning, float InBoundsVisibleThreshold, float InMaxVisibleCullDeltaTime, float InWasRecentlyRenderInterval, bool InUseVisibilityTestPass, UClassStackOnlyPtr EffectViewClass, bool IsResetSpecData)
	{
		return __Initialize_Internal(GameInstance?.NativePtr ?? IntPtr.Zero, (SpecDataArray ?? new TArray<FKuroEffectSpecData>()).NativePtr, (SpecChildDataArray ?? new TArray<FKuroEffectSpecChildData>()).NativePtr, InIsGameRunning, InBoundsVisibleThreshold, InMaxVisibleCullDeltaTime, InWasRecentlyRenderInterval, InUseVisibilityTestPass, EffectViewClass._NativePtr, IsResetSpecData);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasNiagaraComponentHandle(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasInitialize();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasEffectForSpecData();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void HandleSeekToTimeWithProcess(int Id, float Time, bool bSeekContinue = false, float Delta = -1f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HandleSeekToTime(int Id, float Time, bool bAutoLoop, bool bForce = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GlobalStoppingTime(int Source = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GlobalStoppingPlayTime(int Source = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetTotalPassTime(int Id);

	public static UNiagaraComponent? GetSureNiagaraComponent(int Id)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraComponent>(__GetSureNiagaraComponent_Internal(Id));
	}

	public static AActor? GetSureEffectActor(int Id)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetSureEffectActor_Internal(Id));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetSeekToTargetTime(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetPlayerEffectLruSize(int Pos);

	public unsafe static string GetPath(int Id)
	{
		return FString.ToStringAndDeleteNativePtr(__GetPath_Internal(Id));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetPassTime(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetLastStopTime(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetLastPlayTime(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte GetEffectSpecDataType(in FName EffectPath);

	public static UEffectModelBase? GetEffectModel(int Id)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UEffectModelBase>(__GetEffectModel_Internal(Id));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetEffectLruSize();

	public unsafe static int GetEffectLruCount(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		int result = __GetEffectLruCount_Internal(in Path2);
		FString.NativeDestruct(&Path2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetEffectLruCapacity();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetEffectCount();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetAdditionTimeScaleEnable(int SourceType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetActiveEffectCount();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void FreezeHandle(int Id, bool bFreeze, bool bForce = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ForceCheckPendingInit(int Handle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EffectIsLoop(int Id);

	public static void DynamicRegisterSpawnCallback(int EffectId, in FKuroEffectInitCallback? Callback, in FKuroEffectOnClearCallback? OnClearCallback)
	{
		__DynamicRegisterSpawnCallback_Internal(EffectId, Callback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DebugUpdate(int Id, bool bDebugUpdate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DebugPrintEffect();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DebugPrintCurrentImportanceEffects();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DebugPrintAllErrorEffects();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CommitNiagaraPostPhysics(float DeltaSeconds);

	public static void CollectMaterialVectorCurve(int Id, FName Key, in FKuroCurveVector? Value)
	{
		__CollectMaterialVectorCurve_Internal(Id, Key, (Value ?? new FKuroCurveVector()).NativePtr);
	}

	public static void CollectMaterialLinearColorCurve(int Id, FName Key, in FKuroCurveLinearColor? Value)
	{
		__CollectMaterialLinearColorCurve_Internal(Id, Key, (Value ?? new FKuroCurveLinearColor()).NativePtr);
	}

	public static void CollectMaterialFloatCurve(int Id, FName Key, in FKuroCurveFloat? Value)
	{
		__CollectMaterialFloatCurve_Internal(Id, Key, (Value ?? new FKuroCurveFloat()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearUltraSkillState();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearPool(bool IsInternal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Clear();

	public static void AttachToEffectSkeletalMesh(int Id, AActor? AttachActor, FName SocketName = default(FName), EAttachmentRule TransformRule = EAttachmentRule.KeepRelative)
	{
		__AttachToEffectSkeletalMesh_Internal(Id, AttachActor?.NativePtr ?? IntPtr.Zero, SocketName, TransformRule);
	}

	public static void AttachSkeletalMesh(int Id, in FKuroSkeletalMeshEffectContext? Context)
	{
		__AttachSkeletalMesh_Internal(Id, (Context ?? new FKuroSkeletalMeshEffectContext()).NativePtr);
	}

	public static void AddFinishCallback(int Id, in FKuroEffectFinishCallback? Callback, in FKuroEffectOnClearCallback? OnClearCallback)
	{
		__AddFinishCallback_Internal(Id, Callback?.NativePtr ?? 0, OnClearCallback?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StopEffectById_Internal(int Handle, in FString Reason, bool Immediately, bool bDestroyActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnUnloopedEffectFromSkeletalContext_Internal(nint WorldContext, in FTransformDouble Transform, in FString Path, in FString Reason, nint Context, nint BeforeInitCallback, nint Callback, nint BeforePlayCallback, nint OnClearCallback, byte EffectType, bool bPrepare, bool bForceCreateActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnUnloopedEffectFromGhostContext_Internal(nint WorldContext, in FTransformDouble Transform, in FString Path, in FString Reason, nint Context, nint BeforeInitCallback, nint Callback, nint BeforePlayCallback, nint OnClearCallback, byte EffectType, bool bPrepare, bool bForceCreateActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnUnloopedEffectFromAudioContext_Internal(nint WorldContext, in FTransformDouble Transform, in FString Path, in FString Reason, nint Context, nint BeforeInitCallback, nint Callback, nint BeforePlayCallback, nint OnClearCallback, byte EffectType, bool bPrepare, bool bForceCreateActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnUnloopedEffect_Internal(nint WorldContext, in FTransformDouble Transform, in FString Path, in FString Reason, nint Context, nint BeforeInitCallback, nint Callback, nint BeforePlayCallback, nint OnClearCallback, byte EffectType, bool bPrepare, bool bForceCreateActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnEffectWithActorFromSkeletalContext_Internal(nint WorldContext, nint Actor, in FString Path, in FString Reason, nint Context, bool bAutoPlay, bool bIsExternalActor, byte EffectType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnEffectWithActorFromGhostContext_Internal(nint WorldContext, nint Actor, in FString Path, in FString Reason, nint Context, bool bAutoPlay, bool bIsExternalActor, byte EffectType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnEffectWithActorFromAudioContext_Internal(nint WorldContext, nint Actor, in FString Path, in FString Reason, nint Context, bool bAutoPlay, bool bIsExternalActor, byte EffectType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnEffectWithActor_Internal(nint WorldContext, nint Actor, in FString Path, in FString Reason, nint Context, bool bAutoPlay, bool bIsExternalActor, byte EffectType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnEffectFromSkeletalContext_Internal(nint WorldContext, in FTransformDouble Transform, in FString Path, in FString Reason, nint Context, nint BeforeInitCallback, nint Callback, nint BeforePlayCallback, nint OnClearCallback, byte EffectType, bool bPrepare, bool bForceCreateActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnEffectFromGhostContext_Internal(nint WorldContext, in FTransformDouble Transform, in FString Path, in FString Reason, nint Context, nint BeforeInitCallback, nint Callback, nint BeforePlayCallback, nint OnClearCallback, byte EffectType, bool bPrepare, bool bForceCreateActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnEffectFromAudioContext_Internal(nint WorldContext, in FTransformDouble Transform, in FString Path, in FString Reason, nint Context, nint BeforeInitCallback, nint Callback, nint BeforePlayCallback, nint OnClearCallback, byte EffectType, bool bPrepare, bool bForceCreateActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnEffect_Internal(nint WorldContext, in FTransformDouble Transform, in FString Path, in FString Reason, nint Context, nint BeforeInitCallback, nint Callback, nint BeforePlayCallback, nint OnClearCallback, byte EffectType, bool bPrepare, bool bForceCreateActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEffectParameterNiagara_Internal(int Id, nint Parameter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEffectHidden_Internal(int Handle, bool bHidden, in FString Reason, bool bIsLogic);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReplayEffect_Internal(int Id, in FString Reason, in FTransformDouble Transform, bool bResetTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterJsFunction_Internal(nint InSkeletalMeshSpec_OnBodyEffectChange, nint InSkeletalMeshSpec_CreateRenderingComponent, nint InSkeletalMeshSpec_DestroyRenderingComponent, nint InEffectHandle_GetEntityOwnerActor, nint InEffectHandle_GetEntityModelConfigId, nint InEffectHandle_GetOrAddEffectDynamicGroup, nint InAudioSystem_GetAkComponent, nint InAudioSystem_ExecuteActionStop, nint InAudioSystem_PostEventTransform, nint InAudioSystem_PostEventAkComponent, nint InNiagaraSpec_IsNeedQualityBias, nint InPostProcessSpec_IsNeedPostEffect, nint InPostProcessSpec_IsDisableInUltraSkill, nint InActorSystem_Get, nint InActorSystem_Put, nint InEffectSystem_SetEffectView, nint InEffectSystem_CheckIsNetPlayer, nint InEffectSystem_CheckMobileBlackEffect, nint InEffectSpec_RegisterBodyEffect, nint InEffectSpec_UnregisterBodyEffect, nint InMaterialSpec_GetRenderingComponentByContext, nint InMaterialSpec_GetRenderingComponentBySkeletal, nint InMaterialSpec_SpawnRenderActor, nint InMaterialSpec_GetRenderingComponentByRenderActor, nint InMaterialSpec_AddMaterialControllerData, nint InMaterialSpec_RemoveMaterialControllerData, nint InMaterialSpec_DestroyRenderingComponent, nint InEffectAudioController_AddPlayEffectAudio, nint InEffectAudioController_AddPlayEffectAudioPriority, nint InEffectAudioController_OnStopEffectAudio);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshEffectForSpecData_Internal(nint SpecDataArray, nint SpecChildDataArray, bool IsRefresh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPlayerEffectContainerFormationLoaded_Internal(nint SceneTeamItems);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Initialize_Internal(nint GameInstance, nint SpecDataArray, nint SpecChildDataArray, bool InIsGameRunning, float InBoundsVisibleThreshold, float InMaxVisibleCullDeltaTime, float InWasRecentlyRenderInterval, bool InUseVisibilityTestPass, nint EffectViewClass, bool IsResetSpecData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSureNiagaraComponent_Internal(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSureEffectActor_Internal(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPath_Internal(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEffectModel_Internal(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetEffectLruCount_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DynamicRegisterSpawnCallback_Internal(int EffectId, nint Callback, nint OnClearCallback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CollectMaterialVectorCurve_Internal(int Id, FName Key, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CollectMaterialLinearColorCurve_Internal(int Id, FName Key, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CollectMaterialFloatCurve_Internal(int Id, FName Key, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AttachToEffectSkeletalMesh_Internal(int Id, nint AttachActor, FName SocketName, EAttachmentRule TransformRule);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AttachSkeletalMesh_Internal(int Id, nint Context);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFinishCallback_Internal(int Id, nint Callback, nint OnClearCallback);

	static UKuroEffectSystemFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroEffectSystemFunctionLibrary");
	}

	protected UKuroEffectSystemFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
