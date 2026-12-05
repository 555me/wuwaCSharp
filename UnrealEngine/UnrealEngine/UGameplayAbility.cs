#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayAbilities.GameplayAbility")]
[UnrealStructLayout(960, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 960)]
public class UGameplayAbility : UObject, IUnrealUObject, IUnrealObject, IGameplayTaskOwnerInterface, IUnrealNativeInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __K2_OnEndAbility_FunctionParams
	{
		[FieldOffset(0)]
		public bool bWasCancelled;
	}

	[StructLayout(LayoutKind.Explicit, Size = 184)]
	protected ref struct __K2_ActivateAbilityFromEvent_FunctionParams
	{
		[FieldOffset(0)]
		public byte EventData;
	}

	internal static int __InterfaceOffset_IGameplayTaskOwnerInterface;

	public new const string __ObjectPath = "/Script/GameplayAbilities.GameplayAbility";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AbilityTags;

	private FGameplayTagContainer? _AbilityTags;

	internal static int __PropertyOffset_bReplicateInputDirectly;

	internal static int __PropertyOffset_RemoteInstanceEnded;

	internal static int __PropertyOffset_bServerRespectsRemoteAbilityCancellation;

	internal static int __PropertyOffset_bRetriggerInstancedAbility;

	internal static int __PropertyOffset_CurrentEventData;

	private FGameplayEventData? _CurrentEventData;

	internal static int __PropertyOffset_AbilityTriggers;

	private TArray<FAbilityTriggerData>? _AbilityTriggers;

	internal static int __PropertyOffset_CancelAbilitiesWithTag;

	private FGameplayTagContainer? _CancelAbilitiesWithTag;

	internal static int __PropertyOffset_BlockAbilitiesWithTag;

	private FGameplayTagContainer? _BlockAbilitiesWithTag;

	internal static int __PropertyOffset_ActivationOwnedTags;

	private FGameplayTagContainer? _ActivationOwnedTags;

	internal static int __PropertyOffset_ActivationRequiredTags;

	private FGameplayTagContainer? _ActivationRequiredTags;

	internal static int __PropertyOffset_ActivationBlockedTags;

	private FGameplayTagContainer? _ActivationBlockedTags;

	internal static int __PropertyOffset_SourceRequiredTags;

	private FGameplayTagContainer? _SourceRequiredTags;

	internal static int __PropertyOffset_SourceBlockedTags;

	private FGameplayTagContainer? _SourceBlockedTags;

	internal static int __PropertyOffset_TargetRequiredTags;

	private FGameplayTagContainer? _TargetRequiredTags;

	internal static int __PropertyOffset_TargetBlockedTags;

	private FGameplayTagContainer? _TargetBlockedTags;

	internal static int __PropertyOffset_ActiveTasks;

	private TArray<UGameplayTask>? _ActiveTasks;

	internal static int __PropertyOffset_CurrentMontage;

	internal static int __PropertyOffset_bIsActive;

	internal static int __PropertyOffset_bIsCancelable;

	internal static int __PropertyOffset_bIsBlockingOtherAbilities;

	internal static int __PropertyOffset_bMarkPendingKillOnAbilityEnd;

	public FGameplayTagContainer AbilityTags
	{
		get
		{
			FastCheckIsValid();
			return _AbilityTags ?? (_AbilityTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_AbilityTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_AbilityTags, value.NativePtr);
		}
	}

	public unsafe bool bReplicateInputDirectly
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReplicateInputDirectly);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReplicateInputDirectly) = value;
		}
	}

	public unsafe bool RemoteInstanceEnded
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_RemoteInstanceEnded);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_RemoteInstanceEnded) = value;
		}
	}

	public unsafe bool bServerRespectsRemoteAbilityCancellation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bServerRespectsRemoteAbilityCancellation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bServerRespectsRemoteAbilityCancellation) = value;
		}
	}

	public unsafe bool bRetriggerInstancedAbility
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRetriggerInstancedAbility);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRetriggerInstancedAbility) = value;
		}
	}

	public FGameplayEventData CurrentEventData
	{
		get
		{
			FastCheckIsValid();
			return _CurrentEventData ?? (_CurrentEventData = new FGameplayEventData(NativePtr + __PropertyOffset_CurrentEventData, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayEventData.StaticStruct(), NativePtr + __PropertyOffset_CurrentEventData, value.NativePtr);
		}
	}

	public TArray<FAbilityTriggerData> AbilityTriggers
	{
		get
		{
			FastCheckIsValid();
			return _AbilityTriggers ?? (_AbilityTriggers = new TArray<FAbilityTriggerData>(NativePtr + __PropertyOffset_AbilityTriggers, this));
		}
		set
		{
			AbilityTriggers.CopyAssign(value);
		}
	}

	public FGameplayTagContainer CancelAbilitiesWithTag
	{
		get
		{
			FastCheckIsValid();
			return _CancelAbilitiesWithTag ?? (_CancelAbilitiesWithTag = new FGameplayTagContainer(NativePtr + __PropertyOffset_CancelAbilitiesWithTag, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_CancelAbilitiesWithTag, value.NativePtr);
		}
	}

	public FGameplayTagContainer BlockAbilitiesWithTag
	{
		get
		{
			FastCheckIsValid();
			return _BlockAbilitiesWithTag ?? (_BlockAbilitiesWithTag = new FGameplayTagContainer(NativePtr + __PropertyOffset_BlockAbilitiesWithTag, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_BlockAbilitiesWithTag, value.NativePtr);
		}
	}

	public FGameplayTagContainer ActivationOwnedTags
	{
		get
		{
			FastCheckIsValid();
			return _ActivationOwnedTags ?? (_ActivationOwnedTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_ActivationOwnedTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_ActivationOwnedTags, value.NativePtr);
		}
	}

	public FGameplayTagContainer ActivationRequiredTags
	{
		get
		{
			FastCheckIsValid();
			return _ActivationRequiredTags ?? (_ActivationRequiredTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_ActivationRequiredTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_ActivationRequiredTags, value.NativePtr);
		}
	}

	public FGameplayTagContainer ActivationBlockedTags
	{
		get
		{
			FastCheckIsValid();
			return _ActivationBlockedTags ?? (_ActivationBlockedTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_ActivationBlockedTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_ActivationBlockedTags, value.NativePtr);
		}
	}

	public FGameplayTagContainer SourceRequiredTags
	{
		get
		{
			FastCheckIsValid();
			return _SourceRequiredTags ?? (_SourceRequiredTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_SourceRequiredTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_SourceRequiredTags, value.NativePtr);
		}
	}

	public FGameplayTagContainer SourceBlockedTags
	{
		get
		{
			FastCheckIsValid();
			return _SourceBlockedTags ?? (_SourceBlockedTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_SourceBlockedTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_SourceBlockedTags, value.NativePtr);
		}
	}

	public FGameplayTagContainer TargetRequiredTags
	{
		get
		{
			FastCheckIsValid();
			return _TargetRequiredTags ?? (_TargetRequiredTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_TargetRequiredTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_TargetRequiredTags, value.NativePtr);
		}
	}

	public FGameplayTagContainer TargetBlockedTags
	{
		get
		{
			FastCheckIsValid();
			return _TargetBlockedTags ?? (_TargetBlockedTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_TargetBlockedTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_TargetBlockedTags, value.NativePtr);
		}
	}

	public TArray<UGameplayTask> ActiveTasks
	{
		get
		{
			FastCheckIsValid();
			return _ActiveTasks ?? (_ActiveTasks = new TArray<UGameplayTask>(NativePtr + __PropertyOffset_ActiveTasks, this));
		}
		set
		{
			ActiveTasks.CopyAssign(value);
		}
	}

	public unsafe UAnimMontage? CurrentMontage
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(NativePtr + __PropertyOffset_CurrentMontage));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurrentMontage), value);
		}
	}

	public unsafe bool bIsActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsActive) = value;
		}
	}

	public unsafe bool bIsCancelable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsCancelable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsCancelable) = value;
		}
	}

	public unsafe bool bIsBlockingOtherAbilities
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsBlockingOtherAbilities);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsBlockingOtherAbilities) = value;
		}
	}

	public unsafe bool bMarkPendingKillOnAbilityEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMarkPendingKillOnAbilityEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMarkPendingKillOnAbilityEnd) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IGameplayTaskOwnerInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IGameplayTaskOwnerInterface;
	}

	public UGameplayAbility()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGameplayAbility(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetShouldBlockOtherAbilities(bool bShouldBlockAbilities)
	{
		__SetShouldBlockOtherAbilities_Internal(NativePtr, bShouldBlockAbilities);
	}

	public void SetCanBeCanceled(bool bCanBeCanceled)
	{
		__SetCanBeCanceled_Internal(NativePtr, bCanBeCanceled);
	}

	public void SendGameplayEvent(FGameplayTag EventTag, FGameplayEventData? Payload)
	{
		__SendGameplayEvent_Internal(NativePtr, EventTag, (Payload ?? new FGameplayEventData()).NativePtr);
	}

	public void RemoveGrantedByEffect()
	{
		__RemoveGrantedByEffect_Internal(NativePtr);
	}

	public void MontageStop(float OverrideBlendOutTime = -1f)
	{
		__MontageStop_Internal(NativePtr, OverrideBlendOutTime);
	}

	public void MontageSetNextSectionName(FName FromSectionName, FName ToSectionName)
	{
		__MontageSetNextSectionName_Internal(NativePtr, FromSectionName, ToSectionName);
	}

	public void MontageJumpToSection(FName SectionName)
	{
		__MontageJumpToSection_Internal(NativePtr, SectionName);
	}

	public void K2_RemoveGameplayCue(FGameplayTag GameplayCueTag)
	{
		__K2_RemoveGameplayCue_Internal(NativePtr, GameplayCueTag);
	}

	public virtual void K2_OnEndAbility(bool bWasCancelled)
	{
		__K2_OnEndAbility_Internal(NativePtr, bWasCancelled);
	}

	public bool K2_HasAuthority()
	{
		return __K2_HasAuthority_Internal(NativePtr);
	}

	public void K2_EndAbility()
	{
		__K2_EndAbility_Internal(NativePtr);
	}

	public virtual void K2_CommitExecute()
	{
		__K2_CommitExecute_Internal(NativePtr);
	}

	public bool K2_CommitAbilityCost(bool BroadcastCommitEvent = false)
	{
		return __K2_CommitAbilityCost_Internal(NativePtr, BroadcastCommitEvent);
	}

	public bool K2_CommitAbilityCooldown(bool BroadcastCommitEvent = false, bool ForceCooldown = false)
	{
		return __K2_CommitAbilityCooldown_Internal(NativePtr, BroadcastCommitEvent, ForceCooldown);
	}

	public bool K2_CommitAbility()
	{
		return __K2_CommitAbility_Internal(NativePtr);
	}

	public bool K2_CheckAbilityCost()
	{
		return __K2_CheckAbilityCost_Internal(NativePtr);
	}

	public bool K2_CheckAbilityCooldown()
	{
		return __K2_CheckAbilityCooldown_Internal(NativePtr);
	}

	public void K2_CancelAbility()
	{
		__K2_CancelAbility_Internal(NativePtr);
	}

	public virtual void K2_ActivateAbilityFromEvent(in FGameplayEventData? EventData)
	{
		__K2_ActivateAbilityFromEvent_Internal(NativePtr, (EventData ?? new FGameplayEventData()).NativePtr);
	}

	public virtual void K2_ActivateAbility()
	{
		__K2_ActivateAbility_Internal(NativePtr);
	}

	public bool IsLocallyControlled()
	{
		return __IsLocallyControlled_Internal(NativePtr);
	}

	public void InvalidateClientPredictionKey()
	{
		__InvalidateClientPredictionKey_Internal(NativePtr);
	}

	public USkeletalMeshComponent? GetOwningComponentFromActorInfo()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__GetOwningComponentFromActorInfo_Internal(NativePtr));
	}

	public AActor? GetOwningActorFromActorInfo()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetOwningActorFromActorInfo_Internal(NativePtr));
	}

	public UObject? GetCurrentSourceObject()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetCurrentSourceObject_Internal(NativePtr));
	}

	public UAnimMontage? GetCurrentMontage()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimMontage>(__GetCurrentMontage_Internal(NativePtr));
	}

	public float GetCooldownTimeRemaining()
	{
		return __GetCooldownTimeRemaining_Internal(NativePtr);
	}

	public AActor? GetAvatarActorFromActorInfo()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetAvatarActorFromActorInfo_Internal(NativePtr));
	}

	public UAbilitySystemComponent? GetAbilitySystemComponentFromActorInfo()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAbilitySystemComponent>(__GetAbilitySystemComponentFromActorInfo_Internal(NativePtr));
	}

	public int GetAbilityLevel()
	{
		return __GetAbilityLevel_Internal(NativePtr);
	}

	public void EndTaskByInstanceName(FName InstanceName)
	{
		__EndTaskByInstanceName_Internal(NativePtr, InstanceName);
	}

	public void EndAbilityState(FName OptionalStateNameToEnd)
	{
		__EndAbilityState_Internal(NativePtr, OptionalStateNameToEnd);
	}

	public void ConfirmTaskByInstanceName(FName InstanceName, bool bEndTask)
	{
		__ConfirmTaskByInstanceName_Internal(NativePtr, InstanceName, bEndTask);
	}

	public void CancelTaskByInstanceName(FName InstanceName)
	{
		__CancelTaskByInstanceName_Internal(NativePtr, InstanceName);
	}

	public void BP_RemoveGameplayEffectFromOwnerWithHandle(FActiveGameplayEffectHandle? Handle, int StacksToRemove = -1)
	{
		__BP_RemoveGameplayEffectFromOwnerWithHandle_Internal(NativePtr, (Handle ?? new FActiveGameplayEffectHandle()).NativePtr, StacksToRemove);
	}

	public void BP_RemoveGameplayEffectFromOwnerWithGrantedTags(FGameplayTagContainer? WithGrantedTags, int StacksToRemove = -1)
	{
		__BP_RemoveGameplayEffectFromOwnerWithGrantedTags_Internal(NativePtr, (WithGrantedTags ?? new FGameplayTagContainer()).NativePtr, StacksToRemove);
	}

	public void BP_RemoveGameplayEffectFromOwnerWithAssetTags(FGameplayTagContainer? WithAssetTags, int StacksToRemove = -1)
	{
		__BP_RemoveGameplayEffectFromOwnerWithAssetTags_Internal(NativePtr, (WithAssetTags ?? new FGameplayTagContainer()).NativePtr, StacksToRemove);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShouldBlockOtherAbilities_Internal(nint @this, bool bShouldBlockAbilities);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCanBeCanceled_Internal(nint @this, bool bCanBeCanceled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendGameplayEvent_Internal(nint @this, FGameplayTag EventTag, nint Payload);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveGrantedByEffect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MontageStop_Internal(nint @this, float OverrideBlendOutTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MontageSetNextSectionName_Internal(nint @this, FName FromSectionName, FName ToSectionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MontageJumpToSection_Internal(nint @this, FName SectionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_RemoveGameplayCue_Internal(nint @this, FGameplayTag GameplayCueTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnEndAbility_Internal(nint @this, bool bWasCancelled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_HasAuthority_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_EndAbility_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_CommitExecute_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_CommitAbilityCost_Internal(nint @this, bool BroadcastCommitEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_CommitAbilityCooldown_Internal(nint @this, bool BroadcastCommitEvent, bool ForceCooldown);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_CommitAbility_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_CheckAbilityCost_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_CheckAbilityCooldown_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_CancelAbility_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ActivateAbilityFromEvent_Internal(nint @this, nint EventData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ActivateAbility_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLocallyControlled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InvalidateClientPredictionKey_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwningComponentFromActorInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwningActorFromActorInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentSourceObject_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentMontage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCooldownTimeRemaining_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAvatarActorFromActorInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAbilitySystemComponentFromActorInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAbilityLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndTaskByInstanceName_Internal(nint @this, FName InstanceName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndAbilityState_Internal(nint @this, FName OptionalStateNameToEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ConfirmTaskByInstanceName_Internal(nint @this, FName InstanceName, bool bEndTask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CancelTaskByInstanceName_Internal(nint @this, FName InstanceName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_RemoveGameplayEffectFromOwnerWithHandle_Internal(nint @this, nint Handle, int StacksToRemove);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_RemoveGameplayEffectFromOwnerWithGrantedTags_Internal(nint @this, nint WithGrantedTags, int StacksToRemove);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_RemoveGameplayEffectFromOwnerWithAssetTags_Internal(nint @this, nint WithAssetTags, int StacksToRemove);

	static UGameplayAbility()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/GameplayAbilities.GameplayAbility");
	}

	protected UGameplayAbility(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
