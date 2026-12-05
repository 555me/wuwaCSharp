using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FWaitGameplayEventDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 200)]
	private ref struct __FWaitGameplayEventDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FGameplayTag EventTag;

		[FieldOffset(16)]
		public byte Payload;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGAS.WaitGameplayEventDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGAS.WaitGameplayEventDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FWaitGameplayEventDelegate()
	{
	}

	public FWaitGameplayEventDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FWaitGameplayEventDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FGameplayTag, FGameplayEventData>) ?? ((Action<FGameplayTag, FGameplayEventData>)Delegate.CreateDelegate(typeof(Action<FGameplayTag, FGameplayEventData>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FGameplayTag, FGameplayEventData> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FGameplayTag, FGameplayEventData> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FGameplayTag EventTag, FGameplayEventData? Payload)
	{
		__FWaitGameplayEventDelegate_DelegateParams* ptr = (__FWaitGameplayEventDelegate_DelegateParams*)(((long)stackalloc byte[215] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EventTag = EventTag;
		if (Payload != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayEventData.StaticStruct(), (nint)(&ptr->Payload), Payload.NativePtr);
		}
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FGameplayTag, FGameplayEventData>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new FGameplayEventData((nint)(&((__FWaitGameplayEventDelegate_DelegateParams*)__Parameters)->Payload), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__FWaitGameplayEventDelegate_DelegateParams*)__Parameters)->EventTag);
	}
}
