using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayAbilities.AbilitySystemBlueprintLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UAbilitySystemBlueprintLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/GameplayAbilities.AbilitySystemBlueprintLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAbilitySystemBlueprintLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAbilitySystemBlueprintLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SendGameplayEventToActor(AActor? Actor, FGameplayTag EventTag, FGameplayEventData? Payload)
	{
		__SendGameplayEventToActor_Internal(Actor?.NativePtr ?? IntPtr.Zero, EventTag, (Payload ?? new FGameplayEventData()).NativePtr);
	}

	public static float GetActiveGameplayEffectTotalDuration(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __GetActiveGameplayEffectTotalDuration_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static float GetActiveGameplayEffectStartTime(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __GetActiveGameplayEffectStartTime_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static int GetActiveGameplayEffectStackLimitCount(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __GetActiveGameplayEffectStackLimitCount_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static int GetActiveGameplayEffectStackCount(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __GetActiveGameplayEffectStackCount_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static float GetActiveGameplayEffectRemainingDuration(UObject? WorldContextObject, FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __GetActiveGameplayEffectRemainingDuration_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static float GetActiveGameplayEffectExpectedEndTime(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __GetActiveGameplayEffectExpectedEndTime_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public unsafe static string GetActiveGameplayEffectDebugString(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return FString.ToStringAndDeleteNativePtr(__GetActiveGameplayEffectDebugString_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr));
	}

	public static UAbilitySystemComponent? GetAbilitySystemComponent(AActor? Actor)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAbilitySystemComponent>(__GetAbilitySystemComponent_Internal(Actor?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendGameplayEventToActor_Internal(nint Actor, FGameplayTag EventTag, nint Payload);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActiveGameplayEffectTotalDuration_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActiveGameplayEffectStartTime_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetActiveGameplayEffectStackLimitCount_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetActiveGameplayEffectStackCount_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActiveGameplayEffectRemainingDuration_Internal(nint WorldContextObject, nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActiveGameplayEffectExpectedEndTime_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetActiveGameplayEffectDebugString_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAbilitySystemComponent_Internal(nint Actor);

	static UAbilitySystemBlueprintLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/GameplayAbilities.AbilitySystemBlueprintLibrary");
	}

	protected UAbilitySystemBlueprintLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
