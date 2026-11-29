using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnTunnelFlickSwitch : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	private ref struct __FOnTunnelFlickSwitch_DelegateParams
	{
		[FieldOffset(0)]
		public bool bGoLeft;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRhythmGame.OnTunnelFlickSwitch__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRhythmGame.OnTunnelFlickSwitch__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnTunnelFlickSwitch()
	{
	}

	public FOnTunnelFlickSwitch(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnTunnelFlickSwitch(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool>) ?? ((Action<bool>)Delegate.CreateDelegate(typeof(Action<bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bGoLeft)
	{
		__FOnTunnelFlickSwitch_DelegateParams* ptr = (__FOnTunnelFlickSwitch_DelegateParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bGoLeft = bGoLeft;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnTunnelFlickSwitch_DelegateParams*)__Parameters)->bGoLeft);
	}
}
