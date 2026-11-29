using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnActorEventTrigger : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnActorEventTrigger_DelegateParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public bool bContent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnActorEventTrigger__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnActorEventTrigger__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnActorEventTrigger()
	{
	}

	public FOnActorEventTrigger(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnActorEventTrigger(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor, bool>) ?? ((Action<AActor, bool>)Delegate.CreateDelegate(typeof(Action<AActor, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<AActor?, bool> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? Actor, bool bContent)
	{
		__FOnActorEventTrigger_DelegateParams* ptr = (__FOnActorEventTrigger_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ptr->bContent = bContent;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor, bool> obj = (target as Action<AActor, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FOnActorEventTrigger_DelegateParams*)__Parameters)->Actor);
		obj(orCreateUObjectByNativePointer, ((__FOnActorEventTrigger_DelegateParams*)__Parameters)->bContent);
	}
}
