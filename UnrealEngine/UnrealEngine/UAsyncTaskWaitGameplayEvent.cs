#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskWaitGameplayEvent")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAsyncTaskWaitGameplayEvent : UBlueprintAsyncActionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGAS.AsyncTaskWaitGameplayEvent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EventReceived;

	private FWaitGameplayEventDelegate? _EventReceived;

	internal static int __PropertyOffset_AbilitySystemComponent;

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

	public static UAsyncTaskWaitGameplayEvent? ListenForGameplayEvent(UAbilitySystemComponent? AbilitySystemComponent)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskWaitGameplayEvent>(__ListenForGameplayEvent_Internal(AbilitySystemComponent?.NativePtr ?? IntPtr.Zero));
	}

	public void EndTask()
	{
		__EndTask_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ListenForGameplayEvent_Internal(nint AbilitySystemComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndTask_Internal(nint @this);

	static UAsyncTaskWaitGameplayEvent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskWaitGameplayEvent");
	}

	protected UAsyncTaskWaitGameplayEvent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
