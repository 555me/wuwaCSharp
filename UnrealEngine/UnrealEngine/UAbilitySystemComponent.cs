#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayAbilities.AbilitySystemComponent")]
[UnrealStructLayout(5024, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 5024)]
public class UAbilitySystemComponent : UGameplayTasksComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/GameplayAbilities.AbilitySystemComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __AbilityConfirmOrCancel__DelegateSignature_NativeFunctionPtr;

	public static nint __AbilityAbilityKey__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_SpawnedAttributes;

	private TArray<UAttributeSet>? _SpawnedAttributes;

	internal static int __PropertyOffset_AffectedAnimInstanceTag;

	internal static int __PropertyOffset_OutgoingDuration;

	internal static int __PropertyOffset_IncomingDuration;

	internal static int __PropertyOffset_ClientDebugStrings;

	private TArray<string>? _ClientDebugStrings;

	internal static int __PropertyOffset_ServerDebugStrings;

	private TArray<string>? _ServerDebugStrings;

	internal static int __PropertyOffset_UserAbilityActivationInhibited;

	internal static int __PropertyOffset_ReplicationProxyEnabled;

	internal static int __PropertyOffset_bSuppressGrantAbility;

	internal static int __PropertyOffset_bSuppressGameplayCues;

	internal static int __PropertyOffset_OwnerActor;

	internal static int __PropertyOffset_AvatarActor;

	internal static int __PropertyOffset_AllReplicatedInstancedAbilities;

	private TArray<UGameplayAbility>? _AllReplicatedInstancedAbilities;

	internal static int __PropertyOffset_bCachedIsNetSimulated;

	internal static int __PropertyOffset_bPendingMontageRep;

	internal static int __PropertyOffset_LocalAnimMontageInfo;

	private FGameplayAbilityLocalAnimMontage? _LocalAnimMontageInfo;

	internal static int __PropertyOffset_BlockedAbilityBindings;

	private TArray<byte>? _BlockedAbilityBindings;

	internal static int __PropertyOffset_TagUpdated;

	private FTagUpdated? _TagUpdated;

	public TArray<UAttributeSet> SpawnedAttributes
	{
		get
		{
			FastCheckIsValid();
			return _SpawnedAttributes ?? (_SpawnedAttributes = new TArray<UAttributeSet>(NativePtr + __PropertyOffset_SpawnedAttributes, this));
		}
		set
		{
			SpawnedAttributes.CopyAssign(value);
		}
	}

	public unsafe FName AffectedAnimInstanceTag
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AffectedAnimInstanceTag);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AffectedAnimInstanceTag) = value;
		}
	}

	public unsafe float OutgoingDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OutgoingDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OutgoingDuration) = value;
		}
	}

	public unsafe float IncomingDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IncomingDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IncomingDuration) = value;
		}
	}

	public TArray<string> ClientDebugStrings
	{
		get
		{
			FastCheckIsValid();
			return _ClientDebugStrings ?? (_ClientDebugStrings = new TArray<string>(NativePtr + __PropertyOffset_ClientDebugStrings, this));
		}
		set
		{
			ClientDebugStrings.CopyAssign(value);
		}
	}

	public TArray<string> ServerDebugStrings
	{
		get
		{
			FastCheckIsValid();
			return _ServerDebugStrings ?? (_ServerDebugStrings = new TArray<string>(NativePtr + __PropertyOffset_ServerDebugStrings, this));
		}
		set
		{
			ServerDebugStrings.CopyAssign(value);
		}
	}

	public unsafe bool UserAbilityActivationInhibited
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UserAbilityActivationInhibited);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UserAbilityActivationInhibited) = value;
		}
	}

	public unsafe bool ReplicationProxyEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ReplicationProxyEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ReplicationProxyEnabled) = value;
		}
	}

	public unsafe bool bSuppressGrantAbility
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSuppressGrantAbility);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSuppressGrantAbility) = value;
		}
	}

	public unsafe bool bSuppressGameplayCues
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSuppressGameplayCues);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSuppressGameplayCues) = value;
		}
	}

	public unsafe AActor? OwnerActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_OwnerActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OwnerActor), value);
		}
	}

	public unsafe AActor? AvatarActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_AvatarActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AvatarActor), value);
		}
	}

	public TArray<UGameplayAbility> AllReplicatedInstancedAbilities
	{
		get
		{
			FastCheckIsValid();
			return _AllReplicatedInstancedAbilities ?? (_AllReplicatedInstancedAbilities = new TArray<UGameplayAbility>(NativePtr + __PropertyOffset_AllReplicatedInstancedAbilities, this));
		}
		set
		{
			AllReplicatedInstancedAbilities.CopyAssign(value);
		}
	}

	public unsafe bool bCachedIsNetSimulated
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCachedIsNetSimulated);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCachedIsNetSimulated) = value;
		}
	}

	public unsafe bool bPendingMontageRep
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPendingMontageRep);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPendingMontageRep) = value;
		}
	}

	public FGameplayAbilityLocalAnimMontage LocalAnimMontageInfo
	{
		get
		{
			FastCheckIsValid();
			return _LocalAnimMontageInfo ?? (_LocalAnimMontageInfo = new FGameplayAbilityLocalAnimMontage(NativePtr + __PropertyOffset_LocalAnimMontageInfo, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAbilityLocalAnimMontage.StaticStruct(), NativePtr + __PropertyOffset_LocalAnimMontageInfo, value.NativePtr);
		}
	}

	public TArray<byte> BlockedAbilityBindings
	{
		get
		{
			FastCheckIsValid();
			return _BlockedAbilityBindings ?? (_BlockedAbilityBindings = new TArray<byte>(NativePtr + __PropertyOffset_BlockedAbilityBindings, this));
		}
		set
		{
			BlockedAbilityBindings.CopyAssign(value);
		}
	}

	public FTagUpdated TagUpdated
	{
		get
		{
			FastCheckIsValid();
			return _TagUpdated ?? (_TagUpdated = new FTagUpdated(NativePtr + __PropertyOffset_TagUpdated, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_TagUpdated, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAbilitySystemComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAbilitySystemComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateTagMap(in FGameplayTag BaseTag, int CountDelta)
	{
		__UpdateTagMap_Internal(NativePtr, in BaseTag, CountDelta);
	}

	public bool TryActivateAbilityByClass(TSubclassOf<UGameplayAbility> InAbilityToActivate, bool bAllowRemoteActivation = true)
	{
		return __TryActivateAbilityByClass_Internal(NativePtr, InAbilityToActivate._NativePtr, bAllowRemoteActivation);
	}

	public bool TryActivateAbilitiesByTag(in FGameplayTagContainer? GameplayTagContainer, bool bAllowRemoteActivation = true)
	{
		return __TryActivateAbilitiesByTag_Internal(NativePtr, (GameplayTagContainer ?? new FGameplayTagContainer()).NativePtr, bAllowRemoteActivation);
	}

	public void TargetConfirm()
	{
		__TargetConfirm_Internal(NativePtr);
	}

	public void TargetCancel()
	{
		__TargetCancel_Internal(NativePtr);
	}

	public void SetUserAbilityActivationInhibited(bool NewInhibit)
	{
		__SetUserAbilityActivationInhibited_Internal(NativePtr, NewInhibit);
	}

	public void SetTagMapCount(in FGameplayTag Tag, int NewCount, bool NeedNotify = true)
	{
		__SetTagMapCount_Internal(NativePtr, in Tag, NewCount, NeedNotify);
	}

	public void SetRemoteGameplayEffectInhibition(int HandleId, bool bShouldBeInhibited)
	{
		__SetRemoteGameplayEffectInhibition_Internal(NativePtr, HandleId, bShouldBeInhibited);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGeHandleStart(int HandleIdStart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGeHandleIdPrefix(int InHandleIdPrefix);

	public void SetActiveGameplayEffectLevel(FActiveGameplayEffectHandle? ActiveHandle, int NewLevel)
	{
		__SetActiveGameplayEffectLevel_Internal(NativePtr, (ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr, NewLevel);
	}

	public void ServerSetInputReleased(FGameplayAbilitySpecHandle? AbilityHandle)
	{
		__ServerSetInputReleased_Internal(NativePtr, (AbilityHandle ?? new FGameplayAbilitySpecHandle()).NativePtr);
	}

	public void ServerSetInputPressed(FGameplayAbilitySpecHandle? AbilityHandle)
	{
		__ServerSetInputPressed_Internal(NativePtr, (AbilityHandle ?? new FGameplayAbilitySpecHandle()).NativePtr);
	}

	public void ServerPrintDebug_RequestWithStrings(in TArray<string>? Strings)
	{
		__ServerPrintDebug_RequestWithStrings_Internal(NativePtr, (Strings ?? new TArray<string>()).NativePtr);
	}

	public void ServerPrintDebug_Request()
	{
		__ServerPrintDebug_Request_Internal(NativePtr);
	}

	public void ServerCurrentMontageSetPlayRate(UAnimMontage? ClientAnimMontage, float InPlayRate)
	{
		__ServerCurrentMontageSetPlayRate_Internal(NativePtr, ClientAnimMontage?.NativePtr ?? IntPtr.Zero, InPlayRate);
	}

	public void ServerCurrentMontageSetNextSectionName(UAnimMontage? ClientAnimMontage, float ClientPosition, FName SectionName, FName NextSectionName)
	{
		__ServerCurrentMontageSetNextSectionName_Internal(NativePtr, ClientAnimMontage?.NativePtr ?? IntPtr.Zero, ClientPosition, SectionName, NextSectionName);
	}

	public void ServerCurrentMontageJumpToSectionName(UAnimMontage? ClientAnimMontage, FName SectionName)
	{
		__ServerCurrentMontageJumpToSectionName_Internal(NativePtr, ClientAnimMontage?.NativePtr ?? IntPtr.Zero, SectionName);
	}

	public void ResetTagMap()
	{
		__ResetTagMap_Internal(NativePtr);
	}

	public bool RemoveActiveGameplayEffect(FActiveGameplayEffectHandle? Handle, int StacksToRemove = -1)
	{
		return __RemoveActiveGameplayEffect_Internal(NativePtr, (Handle ?? new FActiveGameplayEffectHandle()).NativePtr, StacksToRemove);
	}

	public int RemoveActiveEffectsWithTags(FGameplayTagContainer? Tags)
	{
		return __RemoveActiveEffectsWithTags_Internal(NativePtr, (Tags ?? new FGameplayTagContainer()).NativePtr);
	}

	public int RemoveActiveEffectsWithSourceTags(FGameplayTagContainer? Tags)
	{
		return __RemoveActiveEffectsWithSourceTags_Internal(NativePtr, (Tags ?? new FGameplayTagContainer()).NativePtr);
	}

	public int RemoveActiveEffectsWithGrantedTags(FGameplayTagContainer? Tags)
	{
		return __RemoveActiveEffectsWithGrantedTags_Internal(NativePtr, (Tags ?? new FGameplayTagContainer()).NativePtr);
	}

	public int RemoveActiveEffectsWithAppliedTags(FGameplayTagContainer? Tags)
	{
		return __RemoveActiveEffectsWithAppliedTags_Internal(NativePtr, (Tags ?? new FGameplayTagContainer()).NativePtr);
	}

	public void OnTagUpdated(in FGameplayTag Tag, bool TagExists, int CountDelta)
	{
		__OnTagUpdated_Internal(NativePtr, in Tag, TagExists, CountDelta);
	}

	public void OnRep_ServerDebugString()
	{
		__OnRep_ServerDebugString_Internal(NativePtr);
	}

	public void OnRep_ReplicatedAnimMontage()
	{
		__OnRep_ReplicatedAnimMontage_Internal(NativePtr);
	}

	public void OnRep_OwningActor()
	{
		__OnRep_OwningActor_Internal(NativePtr);
	}

	public void OnRep_ClientDebugString()
	{
		__OnRep_ClientDebugString_Internal(NativePtr);
	}

	public void OnRep_ActivateAbilities()
	{
		__OnRep_ActivateAbilities_Internal(NativePtr);
	}

	public void K2_InitStats(TSubclassOf<UAttributeSet> Attributes, UDataTable? DataTable)
	{
		__K2_InitStats_Internal(NativePtr, Attributes._NativePtr, DataTable?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsGameplayCueActive(FGameplayTag GameplayCueTag)
	{
		return __IsGameplayCueActive_Internal(NativePtr, GameplayCueTag);
	}

	public bool GetUserAbilityActivationInhibited()
	{
		return __GetUserAbilityActivationInhibited_Internal(NativePtr);
	}

	public int GetTagCount(FGameplayTag TagToCheck)
	{
		return __GetTagCount_Internal(NativePtr, TagToCheck);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetGeHandleIdPrefix();

	public TArray<FActiveGameplayEffectHandle> GetActiveEffectsWithAllTags(FGameplayTagContainer? Tags)
	{
		return new TArray<FActiveGameplayEffectHandle>(__GetActiveEffectsWithAllTags_Internal(NativePtr, (Tags ?? new FGameplayTagContainer()).NativePtr), null);
	}

	public void ClientTryActivateAbility(FGameplayAbilitySpecHandle? AbilityToActivate)
	{
		__ClientTryActivateAbility_Internal(NativePtr, (AbilityToActivate ?? new FGameplayAbilitySpecHandle()).NativePtr);
	}

	public void ClientPrintDebug_Response(in TArray<string>? Strings, int GameFlags)
	{
		__ClientPrintDebug_Response_Internal(NativePtr, (Strings ?? new TArray<string>()).NativePtr, GameFlags);
	}

	public void ClientActivateAbilityFailed(FGameplayAbilitySpecHandle? AbilityToActivate, short PredictionKey)
	{
		__ClientActivateAbilityFailed_Internal(NativePtr, (AbilityToActivate ?? new FGameplayAbilitySpecHandle()).NativePtr, PredictionKey);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateTagMap_Internal(nint @this, in FGameplayTag BaseTag, int CountDelta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TryActivateAbilityByClass_Internal(nint @this, nint InAbilityToActivate, bool bAllowRemoteActivation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TryActivateAbilitiesByTag_Internal(nint @this, nint GameplayTagContainer, bool bAllowRemoteActivation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TargetConfirm_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TargetCancel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUserAbilityActivationInhibited_Internal(nint @this, bool NewInhibit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTagMapCount_Internal(nint @this, in FGameplayTag Tag, int NewCount, bool NeedNotify);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRemoteGameplayEffectInhibition_Internal(nint @this, int HandleId, bool bShouldBeInhibited);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActiveGameplayEffectLevel_Internal(nint @this, nint ActiveHandle, int NewLevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerSetInputReleased_Internal(nint @this, nint AbilityHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerSetInputPressed_Internal(nint @this, nint AbilityHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerPrintDebug_RequestWithStrings_Internal(nint @this, nint Strings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerPrintDebug_Request_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerCurrentMontageSetPlayRate_Internal(nint @this, nint ClientAnimMontage, float InPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerCurrentMontageSetNextSectionName_Internal(nint @this, nint ClientAnimMontage, float ClientPosition, FName SectionName, FName NextSectionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerCurrentMontageJumpToSectionName_Internal(nint @this, nint ClientAnimMontage, FName SectionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetTagMap_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveActiveGameplayEffect_Internal(nint @this, nint Handle, int StacksToRemove);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __RemoveActiveEffectsWithTags_Internal(nint @this, nint Tags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __RemoveActiveEffectsWithSourceTags_Internal(nint @this, nint Tags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __RemoveActiveEffectsWithGrantedTags_Internal(nint @this, nint Tags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __RemoveActiveEffectsWithAppliedTags_Internal(nint @this, nint Tags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnTagUpdated_Internal(nint @this, in FGameplayTag Tag, bool TagExists, int CountDelta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ServerDebugString_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplicatedAnimMontage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_OwningActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ClientDebugString_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ActivateAbilities_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_InitStats_Internal(nint @this, nint Attributes, nint DataTable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGameplayCueActive_Internal(nint @this, FGameplayTag GameplayCueTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetUserAbilityActivationInhibited_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetTagCount_Internal(nint @this, FGameplayTag TagToCheck);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveEffectsWithAllTags_Internal(nint @this, nint Tags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientTryActivateAbility_Internal(nint @this, nint AbilityToActivate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientPrintDebug_Response_Internal(nint @this, nint Strings, int GameFlags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientActivateAbilityFailed_Internal(nint @this, nint AbilityToActivate, short PredictionKey);

	static UAbilitySystemComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/GameplayAbilities.AbilitySystemComponent");
	}

	protected UAbilitySystemComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
