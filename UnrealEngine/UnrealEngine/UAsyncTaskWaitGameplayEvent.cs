#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskWaitGameplayEvent")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAsyncTaskWaitGameplayEvent : UBlueprintAsyncActionBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ListenForGameplayEvent_FunctionParams
	{
		[FieldOffset(0)]
		public nint AbilitySystemComponent;

		[FieldOffset(8)]
		public nint __Result;
	}

	public new const string __ObjectPath = "/Script/KuroGAS.AsyncTaskWaitGameplayEvent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EventReceived;

	private FWaitGameplayEventDelegate? _EventReceived;

	internal static int __PropertyOffset_AbilitySystemComponent;

	private static nint __ListenForGameplayEvent_NativeFunctionPtr;

	private static nint __EndTask_NativeFunctionPtr;

	public FWaitGameplayEventDelegate EventReceived
	{
		get
		{
			FastCheckIsValid();
			return _EventReceived ?? (_EventReceived = new FWaitGameplayEventDelegate(NativePtr + __PropertyOffset_EventReceived, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_EventReceived, value?.NativePtr ?? 0);
		}
	}

	public unsafe UAbilitySystemComponent? AbilitySystemComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAbilitySystemComponent>((void**)(NativePtr + __PropertyOffset_AbilitySystemComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AbilitySystemComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAsyncTaskWaitGameplayEvent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAsyncTaskWaitGameplayEvent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static UAsyncTaskWaitGameplayEvent? ListenForGameplayEvent(UAbilitySystemComponent? AbilitySystemComponent)
	{
		__ListenForGameplayEvent_FunctionParams* ptr = (__ListenForGameplayEvent_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ListenForGameplayEvent_NativeFunctionPtr, ptr);
		ptr->AbilitySystemComponent = AbilitySystemComponent?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ListenForGameplayEvent_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskWaitGameplayEvent>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe void EndTask()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __EndTask_NativeFunctionPtr, null);
	}

	static UAsyncTaskWaitGameplayEvent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskWaitGameplayEvent");
	}

	protected UAsyncTaskWaitGameplayEvent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
