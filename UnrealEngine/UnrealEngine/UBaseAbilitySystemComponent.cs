using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.BaseAbilitySystemComponent")]
[UnrealStructLayout(5024, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 5024)]
public class UBaseAbilitySystemComponent : UAbilitySystemComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UpdateActiveGameplayEffectDurationHandle_FunctionParams
	{
		[FieldOffset(0)]
		public byte Handle;

		[FieldOffset(8)]
		public float DurationModifyValue;

		[FieldOffset(12)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ResetDilationForActiveEffects_FunctionParams
	{
		[FieldOffset(0)]
		public float TimeDilation;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RemoveActiveEffectsByUniqueServerId_FunctionParams
	{
		[FieldOffset(0)]
		public int GameplayEffectSpecServerId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveActiveEffectsById_FunctionParams
	{
		[FieldOffset(0)]
		public long GeId;

		[FieldOffset(8)]
		public int StackCount;

		[FieldOffset(12)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RemoveAbility_FunctionParams
	{
		[FieldOffset(0)]
		public byte Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __PauseAllActiveGameplayEffects_FunctionParams
	{
		[FieldOffset(0)]
		public bool bPause;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __PauseActiveGameplayEffect_FunctionParams
	{
		[FieldOffset(0)]
		public byte Handle;

		[FieldOffset(8)]
		public bool bPause;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __OnAnyTagChangeInternal_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag GameplayTag;

		[FieldOffset(12)]
		public int NewTagCount;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InternalApplyModToAttribute_FunctionParams
	{
		[FieldOffset(0)]
		public int AttributeId;

		[FieldOffset(4)]
		public TEnumAsByte<EGameplayModOp> ModifierOp;

		[FieldOffset(8)]
		public float ModifierMagnitude;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __HasGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag GameplayTag;

		[FieldOffset(12)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __HasAnyGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public byte GameplayTagContainer;

		[FieldOffset(32)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __HasAllGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public byte GameplayTagContainer;

		[FieldOffset(32)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetGameplayEffectCountById_FunctionParams
	{
		[FieldOffset(0)]
		public long GameplayEffectId;

		[FieldOffset(8)]
		public nint OptionalInstigatorFilterComponent;

		[FieldOffset(16)]
		public bool bEnforceOnGoingCheck;

		[FieldOffset(20)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetActiveEffectsById_FunctionParams
	{
		[FieldOffset(0)]
		public long GeId;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetActiveEffectsByGrantedTags_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag Tag;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetAbilityScopeLockCount_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAbility_FunctionParams
	{
		[FieldOffset(0)]
		public TSubclassOf<UGameplayAbility> Ability;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __BP_InitAbilityActorInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FName AnimInstanceTag;
	}

	public new const string __ObjectPath = "/Script/KuroGAS.BaseAbilitySystemComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UpdateActiveGameplayEffectDurationHandle_NativeFunctionPtr;

	private static nint __ResetDilationForActiveEffects_NativeFunctionPtr;

	private static nint __RemoveActiveEffectsByUniqueServerId_NativeFunctionPtr;

	private static nint __RemoveActiveEffectsById_NativeFunctionPtr;

	private static nint __RemoveAbility_NativeFunctionPtr;

	private static nint __PauseAllActiveGameplayEffects_NativeFunctionPtr;

	private static nint __PauseActiveGameplayEffect_NativeFunctionPtr;

	private static nint __OnAnyTagChangeInternal_NativeFunctionPtr;

	private static nint __InternalApplyModToAttribute_NativeFunctionPtr;

	private static nint __HasGameplayTag_NativeFunctionPtr;

	private static nint __HasAnyGameplayTag_NativeFunctionPtr;

	private static nint __HasAllGameplayTag_NativeFunctionPtr;

	private static nint __GetGameplayEffectCountById_NativeFunctionPtr;

	private static nint __GetActiveEffectsById_NativeFunctionPtr;

	private static nint __GetActiveEffectsByGrantedTags_NativeFunctionPtr;

	private static nint __GetAbilityScopeLockCount_NativeFunctionPtr;

	private static nint __GetAbility_NativeFunctionPtr;

	private static nint __BP_InitAbilityActorInfo_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBaseAbilitySystemComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBaseAbilitySystemComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe bool UpdateActiveGameplayEffectDurationHandle(FActiveGameplayEffectHandle? Handle, float DurationModifyValue)
	{
		__UpdateActiveGameplayEffectDurationHandle_FunctionParams* ptr = (__UpdateActiveGameplayEffectDurationHandle_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateActiveGameplayEffectDurationHandle_NativeFunctionPtr, ptr);
		if (Handle != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FActiveGameplayEffectHandle.StaticStruct(), (nint)(&ptr->Handle), Handle.NativePtr);
		}
		ptr->DurationModifyValue = DurationModifyValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __UpdateActiveGameplayEffectDurationHandle_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void ResetDilationForActiveEffects(float TimeDilation)
	{
		__ResetDilationForActiveEffects_FunctionParams* ptr = (__ResetDilationForActiveEffects_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResetDilationForActiveEffects_NativeFunctionPtr, ptr);
		ptr->TimeDilation = TimeDilation;
		UnrealReflectionUtils.CallUFunction(NativePtr, __ResetDilationForActiveEffects_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void RemoveActiveEffectsByUniqueServerId(int GameplayEffectSpecServerId)
	{
		__RemoveActiveEffectsByUniqueServerId_FunctionParams* ptr = (__RemoveActiveEffectsByUniqueServerId_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveActiveEffectsByUniqueServerId_NativeFunctionPtr, ptr);
		ptr->GameplayEffectSpecServerId = GameplayEffectSpecServerId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __RemoveActiveEffectsByUniqueServerId_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe int RemoveActiveEffectsById(long GeId, int StackCount = -1)
	{
		__RemoveActiveEffectsById_FunctionParams* ptr = (__RemoveActiveEffectsById_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveActiveEffectsById_NativeFunctionPtr, ptr);
		ptr->GeId = GeId;
		ptr->StackCount = StackCount;
		UnrealReflectionUtils.CallUFunction(NativePtr, __RemoveActiveEffectsById_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void RemoveAbility(in FGameplayAbilitySpecHandle? Handle)
	{
		__RemoveAbility_FunctionParams* ptr = (__RemoveAbility_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveAbility_NativeFunctionPtr, ptr);
		if (Handle != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAbilitySpecHandle.StaticStruct(), (nint)(&ptr->Handle), Handle.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __RemoveAbility_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void PauseAllActiveGameplayEffects(bool bPause)
	{
		__PauseAllActiveGameplayEffects_FunctionParams* ptr = (__PauseAllActiveGameplayEffects_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PauseAllActiveGameplayEffects_NativeFunctionPtr, ptr);
		ptr->bPause = bPause;
		UnrealReflectionUtils.CallUFunction(NativePtr, __PauseAllActiveGameplayEffects_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void PauseActiveGameplayEffect(FActiveGameplayEffectHandle? Handle, bool bPause)
	{
		__PauseActiveGameplayEffect_FunctionParams* ptr = (__PauseActiveGameplayEffect_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PauseActiveGameplayEffect_NativeFunctionPtr, ptr);
		if (Handle != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FActiveGameplayEffectHandle.StaticStruct(), (nint)(&ptr->Handle), Handle.NativePtr);
		}
		ptr->bPause = bPause;
		UnrealReflectionUtils.CallUFunction(NativePtr, __PauseActiveGameplayEffect_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual bool OnAnyTagChangeInternal(in FGameplayTag GameplayTag, int NewTagCount)
	{
		__OnAnyTagChangeInternal_FunctionParams* ptr = (__OnAnyTagChangeInternal_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnAnyTagChangeInternal_NativeFunctionPtr, ptr);
		ptr->GameplayTag = GameplayTag;
		ptr->NewTagCount = NewTagCount;
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnAnyTagChangeInternal_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void InternalApplyModToAttribute(int AttributeId, EGameplayModOp ModifierOp, float ModifierMagnitude)
	{
		__InternalApplyModToAttribute_FunctionParams* ptr = (__InternalApplyModToAttribute_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InternalApplyModToAttribute_NativeFunctionPtr, ptr);
		ptr->AttributeId = AttributeId;
		ptr->ModifierOp = ModifierOp;
		ptr->ModifierMagnitude = ModifierMagnitude;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InternalApplyModToAttribute_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool HasGameplayTag(FGameplayTag GameplayTag)
	{
		__HasGameplayTag_FunctionParams* ptr = (__HasGameplayTag_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__HasGameplayTag_NativeFunctionPtr, ptr);
		ptr->GameplayTag = GameplayTag;
		UnrealReflectionUtils.CallUFunction(NativePtr, __HasGameplayTag_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool HasAnyGameplayTag(in FGameplayTagContainer? GameplayTagContainer)
	{
		__HasAnyGameplayTag_FunctionParams* ptr = (__HasAnyGameplayTag_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__HasAnyGameplayTag_NativeFunctionPtr, ptr);
		if (GameplayTagContainer != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), (nint)(&ptr->GameplayTagContainer), GameplayTagContainer.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __HasAnyGameplayTag_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__HasAnyGameplayTag_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe bool HasAllGameplayTag(in FGameplayTagContainer? GameplayTagContainer)
	{
		__HasAllGameplayTag_FunctionParams* ptr = (__HasAllGameplayTag_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__HasAllGameplayTag_NativeFunctionPtr, ptr);
		if (GameplayTagContainer != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), (nint)(&ptr->GameplayTagContainer), GameplayTagContainer.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __HasAllGameplayTag_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__HasAllGameplayTag_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe int GetGameplayEffectCountById(long GameplayEffectId, UAbilitySystemComponent? OptionalInstigatorFilterComponent, bool bEnforceOnGoingCheck = true)
	{
		__GetGameplayEffectCountById_FunctionParams* ptr = (__GetGameplayEffectCountById_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetGameplayEffectCountById_NativeFunctionPtr, ptr);
		ptr->GameplayEffectId = GameplayEffectId;
		ptr->OptionalInstigatorFilterComponent = OptionalInstigatorFilterComponent?.NativePtr ?? IntPtr.Zero;
		ptr->bEnforceOnGoingCheck = bEnforceOnGoingCheck;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetGameplayEffectCountById_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FActiveGameplayEffectHandle> GetActiveEffectsById(long GeId)
	{
		__GetActiveEffectsById_FunctionParams* ptr = (__GetActiveEffectsById_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetActiveEffectsById_NativeFunctionPtr, ptr);
		ptr->GeId = GeId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetActiveEffectsById_NativeFunctionPtr, ptr);
		TArray<FActiveGameplayEffectHandle> result = new TArray<FActiveGameplayEffectHandle>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetActiveEffectsById_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FActiveGameplayEffectHandle> GetActiveEffectsByGrantedTags(in FGameplayTag Tag)
	{
		__GetActiveEffectsByGrantedTags_FunctionParams* ptr = (__GetActiveEffectsByGrantedTags_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetActiveEffectsByGrantedTags_NativeFunctionPtr, ptr);
		ptr->Tag = Tag;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetActiveEffectsByGrantedTags_NativeFunctionPtr, ptr);
		TArray<FActiveGameplayEffectHandle> result = new TArray<FActiveGameplayEffectHandle>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetActiveEffectsByGrantedTags_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe int GetAbilityScopeLockCount()
	{
		__GetAbilityScopeLockCount_FunctionParams* ptr = (__GetAbilityScopeLockCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAbilityScopeLockCount_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAbilityScopeLockCount_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FGameplayAbilitySpecHandle GetAbility(in TSubclassOf<UGameplayAbility> Ability)
	{
		__GetAbility_FunctionParams* ptr = (__GetAbility_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAbility_NativeFunctionPtr, ptr);
		ptr->Ability = Ability;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAbility_NativeFunctionPtr, ptr);
		return new FGameplayAbilitySpecHandle((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe void BP_InitAbilityActorInfo(FName AnimInstanceTag)
	{
		__BP_InitAbilityActorInfo_FunctionParams* ptr = (__BP_InitAbilityActorInfo_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__BP_InitAbilityActorInfo_NativeFunctionPtr, ptr);
		ptr->AnimInstanceTag = AnimInstanceTag;
		UnrealReflectionUtils.CallUFunction(NativePtr, __BP_InitAbilityActorInfo_NativeFunctionPtr, ptr);
	}

	static UBaseAbilitySystemComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.BaseAbilitySystemComponent");
	}

	protected UBaseAbilitySystemComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
