using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnToggleStateChange : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	private ref struct __FOnToggleStateChange_DelegateParams
	{
		[FieldOffset(0)]
		public EToggleState State;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.OnToggleStateChange__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.OnToggleStateChange__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnToggleStateChange()
	{
	}

	public FOnToggleStateChange(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnToggleStateChange(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<EToggleState>) ?? ((Action<EToggleState>)Delegate.CreateDelegate(typeof(Action<EToggleState>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<EToggleState> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<EToggleState> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(EToggleState State)
	{
		__FOnToggleStateChange_DelegateParams* ptr = (__FOnToggleStateChange_DelegateParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->State = State;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<EToggleState>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnToggleStateChange_DelegateParams*)__Parameters)->State);
	}
}
