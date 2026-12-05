#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskEffectDebugString")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAsyncTaskEffectDebugString : UBlueprintAsyncActionBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ListenForGameplayEffectExecutedDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public nint AbilitySystemComponent;

		[FieldOffset(8)]
		public nint __Result;
	}

	public new const string __ObjectPath = "/Script/KuroGAS.AsyncTaskEffectDebugString";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnAnyGameplayEffectExecuted;

	private FOnGameplayEffectExecuted? _OnAnyGameplayEffectExecuted;

	internal static int __PropertyOffset_ASC;

	private static nint __ListenForGameplayEffectExecutedDebugString_NativeFunctionPtr;

	private static nint __EndTask_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static UAsyncTaskEffectDebugString? ListenForGameplayEffectExecutedDebugString(UAbilitySystemComponent? AbilitySystemComponent)
	{
		__ListenForGameplayEffectExecutedDebugString_FunctionParams* ptr = (__ListenForGameplayEffectExecutedDebugString_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ListenForGameplayEffectExecutedDebugString_NativeFunctionPtr, ptr);
		ptr->AbilitySystemComponent = AbilitySystemComponent?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ListenForGameplayEffectExecutedDebugString_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskEffectDebugString>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe void EndTask()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __EndTask_NativeFunctionPtr, null);
	}

	static UAsyncTaskEffectDebugString()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskEffectDebugString");
	}

	protected UAsyncTaskEffectDebugString(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
