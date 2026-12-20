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

	public new const string __ObjectPath = "/Script/KuroGAS.BaseAbilitySystemComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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

	public bool UpdateActiveGameplayEffectDurationHandle(FActiveGameplayEffectHandle? Handle, float DurationModifyValue)
	{
		return __UpdateActiveGameplayEffectDurationHandle_Internal(NativePtr, (Handle ?? new FActiveGameplayEffectHandle()).NativePtr, DurationModifyValue);
	}

	public void ResetDilationForActiveEffects(float TimeDilation)
	{
		__ResetDilationForActiveEffects_Internal(NativePtr, TimeDilation);
	}

	public void RemoveActiveEffectsByUniqueServerId(int GameplayEffectSpecServerId)
	{
		__RemoveActiveEffectsByUniqueServerId_Internal(NativePtr, GameplayEffectSpecServerId);
	}

	public int RemoveActiveEffectsById(long GeId, int StackCount = -1)
	{
		return __RemoveActiveEffectsById_Internal(NativePtr, GeId, StackCount);
	}

	public void RemoveAbility(in FGameplayAbilitySpecHandle? Handle)
	{
		__RemoveAbility_Internal(NativePtr, (Handle ?? new FGameplayAbilitySpecHandle()).NativePtr);
	}

	public void PauseAllActiveGameplayEffects(bool bPause)
	{
		__PauseAllActiveGameplayEffects_Internal(NativePtr, bPause);
	}

	public void PauseActiveGameplayEffect(FActiveGameplayEffectHandle? Handle, bool bPause)
	{
		__PauseActiveGameplayEffect_Internal(NativePtr, (Handle ?? new FActiveGameplayEffectHandle()).NativePtr, bPause);
	}

	public virtual bool OnAnyTagChangeInternal(in FGameplayTag GameplayTag, int NewTagCount)
	{
		return __OnAnyTagChangeInternal_Internal(NativePtr, in GameplayTag, NewTagCount);
	}

	public void InternalApplyModToAttributeMulti(ref TArray<int>? AttributeIds, EGameplayModOp ModifierOp, ref TArray<float>? ModifierMagnitudes)
	{
		__InternalApplyModToAttributeMulti_Internal(NativePtr, (AttributeIds ?? new TArray<int>()).NativePtr, ModifierOp, (ModifierMagnitudes ?? new TArray<float>()).NativePtr);
	}

	public void InternalApplyModToAttribute(int AttributeId, EGameplayModOp ModifierOp, float ModifierMagnitude)
	{
		__InternalApplyModToAttribute_Internal(NativePtr, AttributeId, ModifierOp, ModifierMagnitude);
	}

	public bool HasGameplayTag(FGameplayTag GameplayTag)
	{
		return __HasGameplayTag_Internal(NativePtr, GameplayTag);
	}

	public bool HasAnyGameplayTag(in FGameplayTagContainer? GameplayTagContainer)
	{
		return __HasAnyGameplayTag_Internal(NativePtr, (GameplayTagContainer ?? new FGameplayTagContainer()).NativePtr);
	}

	public bool HasAllGameplayTag(in FGameplayTagContainer? GameplayTagContainer)
	{
		return __HasAllGameplayTag_Internal(NativePtr, (GameplayTagContainer ?? new FGameplayTagContainer()).NativePtr);
	}

	public int GetGameplayEffectCountById(long GameplayEffectId, UAbilitySystemComponent? OptionalInstigatorFilterComponent, bool bEnforceOnGoingCheck = true)
	{
		return __GetGameplayEffectCountById_Internal(NativePtr, GameplayEffectId, OptionalInstigatorFilterComponent?.NativePtr ?? IntPtr.Zero, bEnforceOnGoingCheck);
	}

	public TArray<FActiveGameplayEffectHandle> GetActiveEffectsById(long GeId)
	{
		return new TArray<FActiveGameplayEffectHandle>(__GetActiveEffectsById_Internal(NativePtr, GeId), null);
	}

	public TArray<FActiveGameplayEffectHandle> GetActiveEffectsByGrantedTags(in FGameplayTag Tag)
	{
		return new TArray<FActiveGameplayEffectHandle>(__GetActiveEffectsByGrantedTags_Internal(NativePtr, in Tag), null);
	}

	public int GetAbilityScopeLockCount()
	{
		return __GetAbilityScopeLockCount_Internal(NativePtr);
	}

	public unsafe FGameplayAbilitySpecHandle GetAbility(in TSubclassOf<UGameplayAbility> Ability)
	{
		fixed (TSubclassOf<UGameplayAbility>* ptr = &Ability)
		{
			void* ptr2 = ptr;
			return new FGameplayAbilitySpecHandle(__GetAbility_Internal(NativePtr, in Ability._NativePtr), null);
		}
	}

	public void BP_InitAbilityActorInfo(FName AnimInstanceTag)
	{
		__BP_InitAbilityActorInfo_Internal(NativePtr, AnimInstanceTag);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdateActiveGameplayEffectDurationHandle_Internal(nint @this, nint Handle, float DurationModifyValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetDilationForActiveEffects_Internal(nint @this, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveActiveEffectsByUniqueServerId_Internal(nint @this, int GameplayEffectSpecServerId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __RemoveActiveEffectsById_Internal(nint @this, long GeId, int StackCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAbility_Internal(nint @this, nint Handle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PauseAllActiveGameplayEffects_Internal(nint @this, bool bPause);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PauseActiveGameplayEffect_Internal(nint @this, nint Handle, bool bPause);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OnAnyTagChangeInternal_Internal(nint @this, in FGameplayTag GameplayTag, int NewTagCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InternalApplyModToAttributeMulti_Internal(nint @this, nint AttributeIds, TEnumAsByte<EGameplayModOp> ModifierOp, nint ModifierMagnitudes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InternalApplyModToAttribute_Internal(nint @this, int AttributeId, TEnumAsByte<EGameplayModOp> ModifierOp, float ModifierMagnitude);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasGameplayTag_Internal(nint @this, FGameplayTag GameplayTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAnyGameplayTag_Internal(nint @this, nint GameplayTagContainer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAllGameplayTag_Internal(nint @this, nint GameplayTagContainer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetGameplayEffectCountById_Internal(nint @this, long GameplayEffectId, nint OptionalInstigatorFilterComponent, bool bEnforceOnGoingCheck);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveEffectsById_Internal(nint @this, long GeId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveEffectsByGrantedTags_Internal(nint @this, in FGameplayTag Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAbilityScopeLockCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAbility_Internal(nint @this, in nint Ability);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BP_InitAbilityActorInfo_Internal(nint @this, FName AnimInstanceTag);

	static UBaseAbilitySystemComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.BaseAbilitySystemComponent");
	}

	protected UBaseAbilitySystemComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
