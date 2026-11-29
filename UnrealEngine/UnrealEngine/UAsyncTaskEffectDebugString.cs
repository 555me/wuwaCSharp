#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskEffectDebugString")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAsyncTaskEffectDebugString : UBlueprintAsyncActionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGAS.AsyncTaskEffectDebugString";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnAnyGameplayEffectExecuted;

	private FOnGameplayEffectExecuted? _OnAnyGameplayEffectExecuted;

	internal static int __PropertyOffset_ASC;

	public FOnGameplayEffectExecuted OnAnyGameplayEffectExecuted
	{
		get
		{
			FastCheckIsValid();
			return _OnAnyGameplayEffectExecuted ?? (_OnAnyGameplayEffectExecuted = new FOnGameplayEffectExecuted(NativePtr + __PropertyOffset_OnAnyGameplayEffectExecuted, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAnyGameplayEffectExecuted, value?.NativePtr ?? 0);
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

	public UAsyncTaskEffectDebugString()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAsyncTaskEffectDebugString(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UAsyncTaskEffectDebugString? ListenForGameplayEffectExecutedDebugString(UAbilitySystemComponent? AbilitySystemComponent)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskEffectDebugString>(__ListenForGameplayEffectExecutedDebugString_Internal(AbilitySystemComponent?.NativePtr ?? IntPtr.Zero));
	}

	public void EndTask()
	{
		__EndTask_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ListenForGameplayEffectExecutedDebugString_Internal(nint AbilitySystemComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndTask_Internal(nint @this);

	static UAsyncTaskEffectDebugString()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskEffectDebugString");
	}

	protected UAsyncTaskEffectDebugString(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
