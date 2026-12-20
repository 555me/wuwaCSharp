#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimInstance")]
[UnrealStructLayout(2224, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2224)]
public class UAnimInstance : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public new const string __ObjectPath = "/Script/Engine.AnimInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CurrentSkeleton;

	internal static int __PropertyOffset_RootMotionMode;

	internal static int __PropertyOffset_bUseMultiThreadedAnimationUpdate;

	internal static byte __PropertyMask_bUseMultiThreadedAnimationUpdate;

	internal static int __PropertyOffset_bResultWithUnSafeThreadFunction;

	internal static int __PropertyOffset_AnimOrigin;

	internal static int __PropertyOffset_bUsingCopyPoseFromMesh;

	internal static byte __PropertyMask_bUsingCopyPoseFromMesh;

	internal static int __PropertyOffset_bReceiveNotifiesFromLinkedInstances;

	internal static byte __PropertyMask_bReceiveNotifiesFromLinkedInstances;

	internal static int __PropertyOffset_bPropagateNotifiesToLinkedInstances;

	internal static byte __PropertyMask_bPropagateNotifiesToLinkedInstances;

	internal static int __PropertyOffset_RibbonAnims;

	private TMap<FName, UAnimSequence>? _RibbonAnims;

	internal static int __PropertyOffset_SoftRibbonAnims;

	private TMap<FName, TSoftObjectPtr<UAnimSequence>>? _SoftRibbonAnims;

	internal static int __PropertyOffset_bQueueMontageEvents;

	internal static byte __PropertyMask_bQueueMontageEvents;

	internal static int __PropertyOffset_bEnableAnimCurvesFilter;

	internal static int __PropertyOffset_AnimCurvesToFilter;

	private TArray<FName>? _AnimCurvesToFilter;

	internal static int __PropertyOffset_bShouldRestoreAnimCurvesToFilter;

	internal static int __PropertyOffset_bEnableAnimCurvesFilterBackup;

	internal static int __PropertyOffset_AnimCurvesToFilterBackup;

	private TArray<FName>? _AnimCurvesToFilterBackup;

	internal static int __PropertyOffset_DebugDestructText;

	internal static int __PropertyOffset_SoftAssetsLoaded;

	private TSet<UAnimationAsset>? _SoftAssetsLoaded;

	internal static int __PropertyOffset_OnMontageBlendingOut;

	private FOnMontageBlendingOutStartedMCDelegate? _OnMontageBlendingOut;

	internal static int __PropertyOffset_OnMontageStarted;

	private FOnMontageStartedMCDelegate? _OnMontageStarted;

	internal static int __PropertyOffset_OnMontageEnded;

	private FOnMontageEndedMCDelegate? _OnMontageEnded;

	internal static int __PropertyOffset_OnAllMontageInstancesEnded;

	private FOnAllMontageInstancesEndedMCDelegate? _OnAllMontageInstancesEnded;

	internal static int __PropertyOffset_ActiveAnimNotifyState;

	private TArray<FAnimNotifyEvent>? _ActiveAnimNotifyState;

	internal static int __PropertyOffset_AnimAssetVariantIndex;

	internal static int __PropertyOffset_AnimAssetVariantBlendTime;

	internal static int __PropertyOffset_bIsNetMode;

	public unsafe USkeleton? CurrentSkeleton
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeleton>((void**)(NativePtr + __PropertyOffset_CurrentSkeleton));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurrentSkeleton), value);
		}
	}

	public unsafe TEnumAsByte<ERootMotionMode> RootMotionMode
	{
		get
		{
			return *(TEnumAsByte<ERootMotionMode>*)(NativePtr + __PropertyOffset_RootMotionMode);
		}
		set
		{
			*(TEnumAsByte<ERootMotionMode>*)(NativePtr + __PropertyOffset_RootMotionMode) = value;
		}
	}

	public unsafe bool bUseMultiThreadedAnimationUpdate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMultiThreadedAnimationUpdate) & __PropertyMask_bUseMultiThreadedAnimationUpdate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMultiThreadedAnimationUpdate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMultiThreadedAnimationUpdate) & ~__PropertyMask_bUseMultiThreadedAnimationUpdate) | (value ? __PropertyMask_bUseMultiThreadedAnimationUpdate : 0));
		}
	}

	public unsafe bool bResultWithUnSafeThreadFunction
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bResultWithUnSafeThreadFunction);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bResultWithUnSafeThreadFunction) = value;
		}
	}

	public unsafe FName AnimOrigin
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AnimOrigin);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AnimOrigin) = value;
		}
	}

	public unsafe bool bUsingCopyPoseFromMesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsingCopyPoseFromMesh) & __PropertyMask_bUsingCopyPoseFromMesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsingCopyPoseFromMesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsingCopyPoseFromMesh) & ~__PropertyMask_bUsingCopyPoseFromMesh) | (value ? __PropertyMask_bUsingCopyPoseFromMesh : 0));
		}
	}

	public unsafe bool bReceiveNotifiesFromLinkedInstances
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReceiveNotifiesFromLinkedInstances) & __PropertyMask_bReceiveNotifiesFromLinkedInstances) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReceiveNotifiesFromLinkedInstances) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReceiveNotifiesFromLinkedInstances) & ~__PropertyMask_bReceiveNotifiesFromLinkedInstances) | (value ? __PropertyMask_bReceiveNotifiesFromLinkedInstances : 0));
		}
	}

	public unsafe bool bPropagateNotifiesToLinkedInstances
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPropagateNotifiesToLinkedInstances) & __PropertyMask_bPropagateNotifiesToLinkedInstances) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPropagateNotifiesToLinkedInstances) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPropagateNotifiesToLinkedInstances) & ~__PropertyMask_bPropagateNotifiesToLinkedInstances) | (value ? __PropertyMask_bPropagateNotifiesToLinkedInstances : 0));
		}
	}

	public TMap<FName, UAnimSequence> RibbonAnims
	{
		get
		{
			FastCheckIsValid();
			return _RibbonAnims ?? (_RibbonAnims = new TMap<FName, UAnimSequence>(NativePtr + __PropertyOffset_RibbonAnims, this));
		}
		set
		{
			RibbonAnims.CopyAssign(value);
		}
	}

	public TMap<FName, TSoftObjectPtr<UAnimSequence>> SoftRibbonAnims
	{
		get
		{
			FastCheckIsValid();
			return _SoftRibbonAnims ?? (_SoftRibbonAnims = new TMap<FName, TSoftObjectPtr<UAnimSequence>>(NativePtr + __PropertyOffset_SoftRibbonAnims, this));
		}
		set
		{
			SoftRibbonAnims.CopyAssign(value);
		}
	}

	public unsafe bool bQueueMontageEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bQueueMontageEvents) & __PropertyMask_bQueueMontageEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bQueueMontageEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bQueueMontageEvents) & ~__PropertyMask_bQueueMontageEvents) | (value ? __PropertyMask_bQueueMontageEvents : 0));
		}
	}

	public unsafe bool bEnableAnimCurvesFilter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableAnimCurvesFilter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableAnimCurvesFilter) = value;
		}
	}

	public TArray<FName> AnimCurvesToFilter
	{
		get
		{
			FastCheckIsValid();
			return _AnimCurvesToFilter ?? (_AnimCurvesToFilter = new TArray<FName>(NativePtr + __PropertyOffset_AnimCurvesToFilter, this));
		}
		set
		{
			AnimCurvesToFilter.CopyAssign(value);
		}
	}

	public unsafe bool bShouldRestoreAnimCurvesToFilter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bShouldRestoreAnimCurvesToFilter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bShouldRestoreAnimCurvesToFilter) = value;
		}
	}

	public unsafe bool bEnableAnimCurvesFilterBackup
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableAnimCurvesFilterBackup);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableAnimCurvesFilterBackup) = value;
		}
	}

	public TArray<FName> AnimCurvesToFilterBackup
	{
		get
		{
			FastCheckIsValid();
			return _AnimCurvesToFilterBackup ?? (_AnimCurvesToFilterBackup = new TArray<FName>(NativePtr + __PropertyOffset_AnimCurvesToFilterBackup, this));
		}
		set
		{
			AnimCurvesToFilterBackup.CopyAssign(value);
		}
	}

	public unsafe string DebugDestructText
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DebugDestructText));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DebugDestructText), value);
		}
	}

	public TSet<UAnimationAsset> SoftAssetsLoaded
	{
		get
		{
			FastCheckIsValid();
			return _SoftAssetsLoaded ?? (_SoftAssetsLoaded = new TSet<UAnimationAsset>(NativePtr + __PropertyOffset_SoftAssetsLoaded, this));
		}
		set
		{
			SoftAssetsLoaded.CopyAssign(value);
		}
	}

	public FOnMontageBlendingOutStartedMCDelegate OnMontageBlendingOut
	{
		get
		{
			FastCheckIsValid();
			return _OnMontageBlendingOut ?? (_OnMontageBlendingOut = new FOnMontageBlendingOutStartedMCDelegate(NativePtr + __PropertyOffset_OnMontageBlendingOut, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMontageBlendingOut, value?.NativePtr ?? 0);
		}
	}

	public FOnMontageStartedMCDelegate OnMontageStarted
	{
		get
		{
			FastCheckIsValid();
			return _OnMontageStarted ?? (_OnMontageStarted = new FOnMontageStartedMCDelegate(NativePtr + __PropertyOffset_OnMontageStarted, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMontageStarted, value?.NativePtr ?? 0);
		}
	}

	public FOnMontageEndedMCDelegate OnMontageEnded
	{
		get
		{
			FastCheckIsValid();
			return _OnMontageEnded ?? (_OnMontageEnded = new FOnMontageEndedMCDelegate(NativePtr + __PropertyOffset_OnMontageEnded, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMontageEnded, value?.NativePtr ?? 0);
		}
	}

	public FOnAllMontageInstancesEndedMCDelegate OnAllMontageInstancesEnded
	{
		get
		{
			FastCheckIsValid();
			return _OnAllMontageInstancesEnded ?? (_OnAllMontageInstancesEnded = new FOnAllMontageInstancesEndedMCDelegate(NativePtr + __PropertyOffset_OnAllMontageInstancesEnded, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAllMontageInstancesEnded, value?.NativePtr ?? 0);
		}
	}

	public TArray<FAnimNotifyEvent> ActiveAnimNotifyState
	{
		get
		{
			FastCheckIsValid();
			return _ActiveAnimNotifyState ?? (_ActiveAnimNotifyState = new TArray<FAnimNotifyEvent>(NativePtr + __PropertyOffset_ActiveAnimNotifyState, this));
		}
		set
		{
			ActiveAnimNotifyState.CopyAssign(value);
		}
	}

	public unsafe int AnimAssetVariantIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AnimAssetVariantIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AnimAssetVariantIndex) = value;
		}
	}

	public unsafe float AnimAssetVariantBlendTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimAssetVariantBlendTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimAssetVariantBlendTime) = value;
		}
	}

	public unsafe bool bIsNetMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsNetMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsNetMode) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAnimInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAnimInstance(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnlockAIResources(bool bUnlockMovement, bool UnlockAILogic)
	{
		__UnlockAIResources_Internal(NativePtr, bUnlockMovement, UnlockAILogic);
	}

	public void UnlinkAnimClassLayers(TSubclassOf<UAnimInstance> InClass)
	{
		__UnlinkAnimClassLayers_Internal(NativePtr, InClass._NativePtr);
	}

	public APawn? TryGetPawnOwner()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__TryGetPawnOwner_Internal(NativePtr));
	}

	public bool SyncAnimStates(UAnimInstance? Other)
	{
		return __SyncAnimStates_Internal(NativePtr, Other?.NativePtr ?? IntPtr.Zero);
	}

	public void StopSlotAnimation(float InBlendOutTime = 0.25f, FName SlotNodeName = default(FName))
	{
		__StopSlotAnimation_Internal(NativePtr, InBlendOutTime, SlotNodeName);
	}

	public void SetStateOrdersReceivePending(TArray<int>? Orders)
	{
		__SetStateOrdersReceivePending_Internal(NativePtr, (Orders ?? new TArray<int>()).NativePtr);
	}

	public void SetStateMachineNetMode(bool isNetMode = false)
	{
		__SetStateMachineNetMode_Internal(NativePtr, isNetMode);
	}

	public void SetRootMotionMode(ERootMotionMode Value)
	{
		__SetRootMotionMode_Internal(NativePtr, Value);
	}

	public void SetReceiveNotifiesFromLinkedInstances(bool bSet)
	{
		__SetReceiveNotifiesFromLinkedInstances_Internal(NativePtr, bSet);
	}

	public void SetPropagateNotifiesToLinkedInstances(bool bSet)
	{
		__SetPropagateNotifiesToLinkedInstances_Internal(NativePtr, bSet);
	}

	public void SetMorphTarget(FName MorphTargetName, float Value)
	{
		__SetMorphTarget_Internal(NativePtr, MorphTargetName, Value);
	}

	public void SetDelayAnimTime(float Time, float CollectPeriod)
	{
		__SetDelayAnimTime_Internal(NativePtr, Time, CollectPeriod);
	}

	public void SetAnimAssetVariantIndex(int InAnimAssetVariantIndex, float InBlendTime = 0f)
	{
		__SetAnimAssetVariantIndex_Internal(NativePtr, InAnimAssetVariantIndex, InBlendTime);
	}

	public void SavePoseSnapshot(FName SnapshotName)
	{
		__SavePoseSnapshot_Internal(NativePtr, SnapshotName);
	}

	public void RemoveForceUpdateSlotNameWhenMontageBlend(FName SlotName)
	{
		__RemoveForceUpdateSlotNameWhenMontageBlend_Internal(NativePtr, SlotName);
	}

	public UAnimMontage? PlaySlotAnimationAsDynamicMontage(UAnimSequenceBase? Asset, FName SlotNodeName, float BlendInTime = 0.25f, float BlendOutTime = 0.25f, float InPlayRate = 1f, int LoopCount = 1, float BlendOutTriggerTime = -1f, float InTimeToStartMontageAt = 0f, bool bStopAllMontages = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimMontage>(__PlaySlotAnimationAsDynamicMontage_Internal(NativePtr, Asset?.NativePtr ?? IntPtr.Zero, SlotNodeName, BlendInTime, BlendOutTime, InPlayRate, LoopCount, BlendOutTriggerTime, InTimeToStartMontageAt, bStopAllMontages));
	}

	public float PlaySlotAnimation(UAnimSequenceBase? Asset, FName SlotNodeName, float BlendInTime = 0.25f, float BlendOutTime = 0.25f, float InPlayRate = 1f, int LoopCount = 1)
	{
		return __PlaySlotAnimation_Internal(NativePtr, Asset?.NativePtr ?? IntPtr.Zero, SlotNodeName, BlendInTime, BlendOutTime, InPlayRate, LoopCount);
	}

	public void Montage_StopGroupByName(float InBlendOutTime, FName GroupName)
	{
		__Montage_StopGroupByName_Internal(NativePtr, InBlendOutTime, GroupName);
	}

	public void Montage_Stop(float InBlendOutTime, UAnimMontage? Montage = null)
	{
		__Montage_Stop_Internal(NativePtr, InBlendOutTime, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public void Montage_SetPosition(UAnimMontage? Montage, float NewPosition)
	{
		__Montage_SetPosition_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero, NewPosition);
	}

	public void Montage_SetPlayRate(UAnimMontage? Montage, float NewPlayRate = 1f)
	{
		__Montage_SetPlayRate_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero, NewPlayRate);
	}

	public void Montage_SetNextSection(FName SectionNameToChange, FName NextSection, UAnimMontage? Montage = null)
	{
		__Montage_SetNextSection_Internal(NativePtr, SectionNameToChange, NextSection, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public void Montage_Resume(UAnimMontage? Montage)
	{
		__Montage_Resume_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public float Montage_Play(UAnimMontage? MontageToPlay, float InPlayRate = 1f, EMontagePlayReturnType ReturnValueType = EMontagePlayReturnType.MontageLength, float InTimeToStartMontageAt = 0f, bool bStopAllMontages = true)
	{
		return __Montage_Play_Internal(NativePtr, MontageToPlay?.NativePtr ?? IntPtr.Zero, InPlayRate, ReturnValueType, InTimeToStartMontageAt, bStopAllMontages);
	}

	public void Montage_Pause(UAnimMontage? Montage = null)
	{
		__Montage_Pause_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public void Montage_MuteAllMontage()
	{
		__Montage_MuteAllMontage_Internal(NativePtr);
	}

	public void Montage_JumpToSectionsEnd(FName SectionName, UAnimMontage? Montage = null)
	{
		__Montage_JumpToSectionsEnd_Internal(NativePtr, SectionName, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public void Montage_JumpToSection(FName SectionName, UAnimMontage? Montage = null)
	{
		__Montage_JumpToSection_Internal(NativePtr, SectionName, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public bool Montage_IsPlaying(UAnimMontage? Montage)
	{
		return __Montage_IsPlaying_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public bool Montage_IsActive(UAnimMontage? Montage)
	{
		return __Montage_IsActive_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public float Montage_GetPosition(UAnimMontage? Montage)
	{
		return __Montage_GetPosition_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public float Montage_GetPlayRate(UAnimMontage? Montage)
	{
		return __Montage_GetPlayRate_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public bool Montage_GetIsStopped(UAnimMontage? Montage)
	{
		return __Montage_GetIsStopped_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public FName Montage_GetCurrentSection(UAnimMontage? Montage = null)
	{
		return __Montage_GetCurrentSection_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public float Montage_GetBlendTime(UAnimMontage? Montage)
	{
		return __Montage_GetBlendTime_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public void LockAIResources(bool bLockMovement, bool LockAILogic)
	{
		__LockAIResources_Internal(NativePtr, bLockMovement, LockAILogic);
	}

	public void LinkAnimGraphByTag(FName InTag, TSubclassOf<UAnimInstance> InClass)
	{
		__LinkAnimGraphByTag_Internal(NativePtr, InTag, InClass._NativePtr);
	}

	public void LinkAnimClassLayers(TSubclassOf<UAnimInstance> InClass)
	{
		__LinkAnimClassLayers_Internal(NativePtr, InClass._NativePtr);
	}

	public bool IsSyncGroupBetweenMarkers(FName InSyncGroupName, FName PreviousMarker, FName NextMarker, bool bRespectMarkerOrder = true)
	{
		return __IsSyncGroupBetweenMarkers_Internal(NativePtr, InSyncGroupName, PreviousMarker, NextMarker, bRespectMarkerOrder);
	}

	public bool IsPlayingSlotAnimation(UAnimSequenceBase? Asset, FName SlotNodeName)
	{
		return __IsPlayingSlotAnimation_Internal(NativePtr, Asset?.NativePtr ?? IntPtr.Zero, SlotNodeName);
	}

	public bool IsKuroForceFlying()
	{
		return __IsKuroForceFlying_Internal(NativePtr);
	}

	public bool IsAnyMontagePlaying()
	{
		return __IsAnyMontagePlaying_Internal(NativePtr);
	}

	public bool HasMarkerBeenHitThisFrame(FName SyncGroup, FName MarkerName)
	{
		return __HasMarkerBeenHitThisFrame_Internal(NativePtr, SyncGroup, MarkerName);
	}

	public bool HasKuroRootMotionAnim()
	{
		return __HasKuroRootMotionAnim_Internal(NativePtr);
	}

	public unsafe bool GetTimeToClosestMarker(FName SyncGroup, FName MarkerName, ref float OutMarkerTime)
	{
		fixed (float* ptr = &OutMarkerTime)
		{
			void* ptr2 = ptr;
			return __GetTimeToClosestMarker_Internal(NativePtr, SyncGroup, MarkerName, ref OutMarkerTime);
		}
	}

	public bool GetStateOrdersSendPending(ref TArray<int>? Orders)
	{
		return __GetStateOrdersSendPending_Internal(NativePtr, (Orders ?? new TArray<int>()).NativePtr);
	}

	public float GetRelevantAnimTimeRemainingFraction(int MachineIndex, int StateIndex)
	{
		return __GetRelevantAnimTimeRemainingFraction_Internal(NativePtr, MachineIndex, StateIndex);
	}

	public float GetRelevantAnimTimeRemaining(int MachineIndex, int StateIndex)
	{
		return __GetRelevantAnimTimeRemaining_Internal(NativePtr, MachineIndex, StateIndex);
	}

	public float GetRelevantAnimTimeFraction(int MachineIndex, int StateIndex)
	{
		return __GetRelevantAnimTimeFraction_Internal(NativePtr, MachineIndex, StateIndex);
	}

	public float GetRelevantAnimTime(int MachineIndex, int StateIndex)
	{
		return __GetRelevantAnimTime_Internal(NativePtr, MachineIndex, StateIndex);
	}

	public float GetRelevantAnimLength(int MachineIndex, int StateIndex)
	{
		return __GetRelevantAnimLength_Internal(NativePtr, MachineIndex, StateIndex);
	}

	public bool GetReceiveNotifiesFromLinkedInstances()
	{
		return __GetReceiveNotifiesFromLinkedInstances_Internal(NativePtr);
	}

	public bool GetPropagateNotifiesToLinkedInstances()
	{
		return __GetPropagateNotifiesToLinkedInstances_Internal(NativePtr);
	}

	public USkeletalMeshComponent? GetOwningComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__GetOwningComponent_Internal(NativePtr));
	}

	public AActor? GetOwningActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetOwningActor_Internal(NativePtr));
	}

	public void GetOriginStates(ref TArray<int>? Orders)
	{
		__GetOriginStates_Internal(NativePtr, (Orders ?? new TArray<int>()).NativePtr);
	}

	public unsafe string GetMainAnimsDebugText()
	{
		return FString.ToStringAndDeleteNativePtr(__GetMainAnimsDebugText_Internal(NativePtr));
	}

	public float GetMainAnimsCurveValueWithDelta(FName CurveName, float DeltaTime, bool bRawDeltaTime = false, bool bCycleTimeIfLoop = false)
	{
		return __GetMainAnimsCurveValueWithDelta_Internal(NativePtr, CurveName, DeltaTime, bRawDeltaTime, bCycleTimeIfLoop);
	}

	public void GetMainAnims(ref TArray<FName>? Anims, ref TArray<float>? Weights, ref TArray<float>? CurrentTimes, ref TArray<float>? PlayRates)
	{
		__GetMainAnims_Internal(NativePtr, (Anims ?? new TArray<FName>()).NativePtr, (Weights ?? new TArray<float>()).NativePtr, (CurrentTimes ?? new TArray<float>()).NativePtr, (PlayRates ?? new TArray<float>()).NativePtr);
	}

	public void GetLinkedAnimLayerInstancesByGroup(FName InGroup, ref TArray<UAnimInstance>? OutLinkedInstances)
	{
		__GetLinkedAnimLayerInstancesByGroup_Internal(NativePtr, InGroup, (OutLinkedInstances ?? new TArray<UAnimInstance>()).NativePtr);
	}

	public UAnimInstance? GetLinkedAnimLayerInstanceByGroupAndClass(FName InGroup, TSubclassOf<UAnimInstance> InClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetLinkedAnimLayerInstanceByGroupAndClass_Internal(NativePtr, InGroup, InClass._NativePtr));
	}

	public UAnimInstance? GetLinkedAnimLayerInstanceByGroup(FName InGroup)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetLinkedAnimLayerInstanceByGroup_Internal(NativePtr, InGroup));
	}

	public UAnimInstance? GetLinkedAnimLayerInstanceByClass(TSubclassOf<UAnimInstance> InClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetLinkedAnimLayerInstanceByClass_Internal(NativePtr, InClass._NativePtr));
	}

	public void GetLinkedAnimGraphInstancesByTag(FName InTag, ref TArray<UAnimInstance>? OutLinkedInstances)
	{
		__GetLinkedAnimGraphInstancesByTag_Internal(NativePtr, InTag, (OutLinkedInstances ?? new TArray<UAnimInstance>()).NativePtr);
	}

	public UAnimInstance? GetLinkedAnimGraphInstanceByTag(FName InTag)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetLinkedAnimGraphInstanceByTag_Internal(NativePtr, InTag));
	}

	public FTransform GetKuroCachedBoneTransform(FName Name)
	{
		return __GetKuroCachedBoneTransform_Internal(NativePtr, Name);
	}

	public float GetInstanceTransitionTimeElapsedFraction(int MachineIndex, int TransitionIndex)
	{
		return __GetInstanceTransitionTimeElapsedFraction_Internal(NativePtr, MachineIndex, TransitionIndex);
	}

	public float GetInstanceTransitionTimeElapsed(int MachineIndex, int TransitionIndex)
	{
		return __GetInstanceTransitionTimeElapsed_Internal(NativePtr, MachineIndex, TransitionIndex);
	}

	public float GetInstanceTransitionCrossfadeDuration(int MachineIndex, int TransitionIndex)
	{
		return __GetInstanceTransitionCrossfadeDuration_Internal(NativePtr, MachineIndex, TransitionIndex);
	}

	public float GetInstanceStateWeight(int MachineIndex, int StateIndex)
	{
		return __GetInstanceStateWeight_Internal(NativePtr, MachineIndex, StateIndex);
	}

	public float GetInstanceMachineWeight(int MachineIndex)
	{
		return __GetInstanceMachineWeight_Internal(NativePtr, MachineIndex);
	}

	public float GetInstanceCurrentStateElapsedTime(int MachineIndex)
	{
		return __GetInstanceCurrentStateElapsedTime_Internal(NativePtr, MachineIndex);
	}

	public float GetInstanceAssetPlayerTimeFromEndFraction(int AssetPlayerIndex)
	{
		return __GetInstanceAssetPlayerTimeFromEndFraction_Internal(NativePtr, AssetPlayerIndex);
	}

	public float GetInstanceAssetPlayerTimeFromEnd(int AssetPlayerIndex)
	{
		return __GetInstanceAssetPlayerTimeFromEnd_Internal(NativePtr, AssetPlayerIndex);
	}

	public float GetInstanceAssetPlayerTimeFraction(int AssetPlayerIndex)
	{
		return __GetInstanceAssetPlayerTimeFraction_Internal(NativePtr, AssetPlayerIndex);
	}

	public float GetInstanceAssetPlayerTime(int AssetPlayerIndex)
	{
		return __GetInstanceAssetPlayerTime_Internal(NativePtr, AssetPlayerIndex);
	}

	public float GetInstanceAssetPlayerLength(int AssetPlayerIndex)
	{
		return __GetInstanceAssetPlayerLength_Internal(NativePtr, AssetPlayerIndex);
	}

	public float GetCurveValue(FName CurveName)
	{
		return __GetCurveValue_Internal(NativePtr, CurveName);
	}

	public FName GetCurrentStateName(int MachineIndex)
	{
		return __GetCurrentStateName_Internal(NativePtr, MachineIndex);
	}

	public UAnimMontage? GetCurrentActiveMontage()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimMontage>(__GetCurrentActiveMontage_Internal(NativePtr));
	}

	public unsafe string GetAnimsDebugText()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAnimsDebugText_Internal(NativePtr));
	}

	public int GetAnimAssetVariantIndex()
	{
		return __GetAnimAssetVariantIndex_Internal(NativePtr);
	}

	public float GetAnimAssetVariantBlendTime()
	{
		return __GetAnimAssetVariantBlendTime_Internal(NativePtr);
	}

	public void GetAllCurveNames(ref TArray<FName>? OutNames)
	{
		__GetAllCurveNames_Internal(NativePtr, (OutNames ?? new TArray<FName>()).NativePtr);
	}

	public void GetActiveCurveNames(EAnimCurveType CurveType, ref TArray<FName>? OutNames)
	{
		__GetActiveCurveNames_Internal(NativePtr, CurveType, (OutNames ?? new TArray<FName>()).NativePtr);
	}

	public void ForceSetCurrentMontageBlendTime(float BlendTime, UAnimMontage? Montage = null)
	{
		__ForceSetCurrentMontageBlendTime_Internal(NativePtr, BlendTime, Montage?.NativePtr ?? IntPtr.Zero);
	}

	public FRootMotionMovementParams ConsumeExtractedRootMotion(float Alpha)
	{
		return new FRootMotionMovementParams(__ConsumeExtractedRootMotion_Internal(NativePtr, Alpha), null);
	}

	public void ClearStateOrdersSendPending()
	{
		__ClearStateOrdersSendPending_Internal(NativePtr);
	}

	public void ClearStateOrdersReceivePending()
	{
		__ClearStateOrdersReceivePending_Internal(NativePtr);
	}

	public void ClearMorphTargets()
	{
		__ClearMorphTargets_Internal(NativePtr);
	}

	public void ClearMontage()
	{
		__ClearMontage_Internal(NativePtr);
	}

	public float CalculateDirection(in FVector Velocity, in FRotator BaseRotation)
	{
		return __CalculateDirection_Internal(NativePtr, in Velocity, in BaseRotation);
	}

	public virtual void BlueprintUpdateAnimation(float DeltaTimeX)
	{
		__BlueprintUpdateAnimation_Internal(NativePtr, DeltaTimeX);
	}

	public virtual void BlueprintPostEvaluateAnimation()
	{
		__BlueprintPostEvaluateAnimation_Internal(NativePtr);
	}

	public virtual void BlueprintLinkedAnimationLayersInitialized()
	{
		__BlueprintLinkedAnimationLayersInitialized_Internal(NativePtr);
	}

	public virtual void BlueprintInitializeAnimation()
	{
		__BlueprintInitializeAnimation_Internal(NativePtr);
	}

	public virtual void BlueprintBeginPlay()
	{
		__BlueprintBeginPlay_Internal(NativePtr);
	}

	public void AddForceUpdateSlotNameWhenMontageBlend(FName SlotName)
	{
		__AddForceUpdateSlotNameWhenMontageBlend_Internal(NativePtr, SlotName);
	}

	public void AddDeltaForDelayAnim(float Delta)
	{
		__AddDeltaForDelayAnim_Internal(NativePtr, Delta);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnlockAIResources_Internal(nint @this, bool bUnlockMovement, bool UnlockAILogic);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnlinkAnimClassLayers_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __TryGetPawnOwner_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SyncAnimStates_Internal(nint @this, nint Other);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopSlotAnimation_Internal(nint @this, float InBlendOutTime, FName SlotNodeName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStateOrdersReceivePending_Internal(nint @this, nint Orders);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStateMachineNetMode_Internal(nint @this, bool isNetMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRootMotionMode_Internal(nint @this, TEnumAsByte<ERootMotionMode> Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetReceiveNotifiesFromLinkedInstances_Internal(nint @this, bool bSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPropagateNotifiesToLinkedInstances_Internal(nint @this, bool bSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMorphTarget_Internal(nint @this, FName MorphTargetName, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDelayAnimTime_Internal(nint @this, float Time, float CollectPeriod);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimAssetVariantIndex_Internal(nint @this, int InAnimAssetVariantIndex, float InBlendTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SavePoseSnapshot_Internal(nint @this, FName SnapshotName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveForceUpdateSlotNameWhenMontageBlend_Internal(nint @this, FName SlotName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PlaySlotAnimationAsDynamicMontage_Internal(nint @this, nint Asset, FName SlotNodeName, float BlendInTime, float BlendOutTime, float InPlayRate, int LoopCount, float BlendOutTriggerTime, float InTimeToStartMontageAt, bool bStopAllMontages);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __PlaySlotAnimation_Internal(nint @this, nint Asset, FName SlotNodeName, float BlendInTime, float BlendOutTime, float InPlayRate, int LoopCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_StopGroupByName_Internal(nint @this, float InBlendOutTime, FName GroupName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_Stop_Internal(nint @this, float InBlendOutTime, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_SetPosition_Internal(nint @this, nint Montage, float NewPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_SetPlayRate_Internal(nint @this, nint Montage, float NewPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_SetNextSection_Internal(nint @this, FName SectionNameToChange, FName NextSection, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_Resume_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Montage_Play_Internal(nint @this, nint MontageToPlay, float InPlayRate, EMontagePlayReturnType ReturnValueType, float InTimeToStartMontageAt, bool bStopAllMontages);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_Pause_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_MuteAllMontage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_JumpToSectionsEnd_Internal(nint @this, FName SectionName, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Montage_JumpToSection_Internal(nint @this, FName SectionName, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Montage_IsPlaying_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Montage_IsActive_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Montage_GetPosition_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Montage_GetPlayRate_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Montage_GetIsStopped_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __Montage_GetCurrentSection_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Montage_GetBlendTime_Internal(nint @this, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LockAIResources_Internal(nint @this, bool bLockMovement, bool LockAILogic);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LinkAnimGraphByTag_Internal(nint @this, FName InTag, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LinkAnimClassLayers_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSyncGroupBetweenMarkers_Internal(nint @this, FName InSyncGroupName, FName PreviousMarker, FName NextMarker, bool bRespectMarkerOrder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlayingSlotAnimation_Internal(nint @this, nint Asset, FName SlotNodeName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsKuroForceFlying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAnyMontagePlaying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasMarkerBeenHitThisFrame_Internal(nint @this, FName SyncGroup, FName MarkerName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasKuroRootMotionAnim_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetTimeToClosestMarker_Internal(nint @this, FName SyncGroup, FName MarkerName, ref float OutMarkerTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetStateOrdersSendPending_Internal(nint @this, nint Orders);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRelevantAnimTimeRemainingFraction_Internal(nint @this, int MachineIndex, int StateIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRelevantAnimTimeRemaining_Internal(nint @this, int MachineIndex, int StateIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRelevantAnimTimeFraction_Internal(nint @this, int MachineIndex, int StateIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRelevantAnimTime_Internal(nint @this, int MachineIndex, int StateIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRelevantAnimLength_Internal(nint @this, int MachineIndex, int StateIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetReceiveNotifiesFromLinkedInstances_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetPropagateNotifiesToLinkedInstances_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwningComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwningActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOriginStates_Internal(nint @this, nint Orders);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetMainAnimsDebugText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMainAnimsCurveValueWithDelta_Internal(nint @this, FName CurveName, float DeltaTime, bool bRawDeltaTime, bool bCycleTimeIfLoop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetMainAnims_Internal(nint @this, nint Anims, nint Weights, nint CurrentTimes, nint PlayRates);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetLinkedAnimLayerInstancesByGroup_Internal(nint @this, FName InGroup, nint OutLinkedInstances);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLinkedAnimLayerInstanceByGroupAndClass_Internal(nint @this, FName InGroup, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLinkedAnimLayerInstanceByGroup_Internal(nint @this, FName InGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLinkedAnimLayerInstanceByClass_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetLinkedAnimGraphInstancesByTag_Internal(nint @this, FName InTag, nint OutLinkedInstances);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLinkedAnimGraphInstanceByTag_Internal(nint @this, FName InTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetKuroCachedBoneTransform_Internal(nint @this, FName Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceTransitionTimeElapsedFraction_Internal(nint @this, int MachineIndex, int TransitionIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceTransitionTimeElapsed_Internal(nint @this, int MachineIndex, int TransitionIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceTransitionCrossfadeDuration_Internal(nint @this, int MachineIndex, int TransitionIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceStateWeight_Internal(nint @this, int MachineIndex, int StateIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceMachineWeight_Internal(nint @this, int MachineIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceCurrentStateElapsedTime_Internal(nint @this, int MachineIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceAssetPlayerTimeFromEndFraction_Internal(nint @this, int AssetPlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceAssetPlayerTimeFromEnd_Internal(nint @this, int AssetPlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceAssetPlayerTimeFraction_Internal(nint @this, int AssetPlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceAssetPlayerTime_Internal(nint @this, int AssetPlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceAssetPlayerLength_Internal(nint @this, int AssetPlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurveValue_Internal(nint @this, FName CurveName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetCurrentStateName_Internal(nint @this, int MachineIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentActiveMontage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAnimsDebugText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAnimAssetVariantIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnimAssetVariantBlendTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllCurveNames_Internal(nint @this, nint OutNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActiveCurveNames_Internal(nint @this, EAnimCurveType CurveType, nint OutNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceSetCurrentMontageBlendTime_Internal(nint @this, float BlendTime, nint Montage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ConsumeExtractedRootMotion_Internal(nint @this, float Alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearStateOrdersSendPending_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearStateOrdersReceivePending_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearMorphTargets_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearMontage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __CalculateDirection_Internal(nint @this, in FVector Velocity, in FRotator BaseRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BlueprintUpdateAnimation_Internal(nint @this, float DeltaTimeX);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BlueprintPostEvaluateAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BlueprintLinkedAnimationLayersInitialized_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BlueprintInitializeAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BlueprintBeginPlay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddForceUpdateSlotNameWhenMontageBlend_Internal(nint @this, FName SlotName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddDeltaForDelayAnim_Internal(nint @this, float Delta);

	static UAnimInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimInstance");
	}

	protected UAnimInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
