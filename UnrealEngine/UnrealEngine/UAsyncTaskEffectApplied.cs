#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskEffectApplied")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UAsyncTaskEffectApplied : UBlueprintAsyncActionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGAS.AsyncTaskEffectApplied";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnEffectApplied;

	private FOnEffectApplied? _OnEffectApplied;

	internal static int __PropertyOffset_ASC;

	public FOnEffectApplied OnEffectApplied
	{
		get
		{
			FastCheckIsValid();
			return _OnEffectApplied ?? (_OnEffectApplied = new FOnEffectApplied(NativePtr + __PropertyOffset_OnEffectApplied, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnEffectApplied, value?.NativePtr ?? 0);
		}
	}

	public unsafe UAbilitySystemComponent? ASC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAbilitySystemComponent>((void**)(NativePtr + __PropertyOffset_ASC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ASC), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAsyncTaskEffectApplied()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAsyncTaskEffectApplied(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UAsyncTaskEffectApplied? ListenForEffectApplied(UAbilitySystemComponent? AbilitySystemComponent, FGameplayTag EffectGameplayTag, FGameplayTag IgnoreGameplayTag)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskEffectApplied>(__ListenForEffectApplied_Internal(AbilitySystemComponent?.NativePtr ?? IntPtr.Zero, EffectGameplayTag, IgnoreGameplayTag));
	}

	public void EndTask()
	{
		__EndTask_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ListenForEffectApplied_Internal(nint AbilitySystemComponent, FGameplayTag EffectGameplayTag, FGameplayTag IgnoreGameplayTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndTask_Internal(nint @this);

	static UAsyncTaskEffectApplied()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskEffectApplied");
	}

	protected UAsyncTaskEffectApplied(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
