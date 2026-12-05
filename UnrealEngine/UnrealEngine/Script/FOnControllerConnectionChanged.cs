using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine.Script;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnControllerConnectionChanged : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FOnControllerConnectionChanged_DelegateParams
	{
		[FieldOffset(0)]
		public bool bIsConnected;

		[FieldOffset(4)]
		public int PlatformUserId;

		[FieldOffset(8)]
		public int ControllerId;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.OnControllerConnectionChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.OnControllerConnectionChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnControllerConnectionChanged()
	{
	}

	public FOnControllerConnectionChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnControllerConnectionChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, int, int>) ?? ((Action<bool, int, int>)Delegate.CreateDelegate(typeof(Action<bool, int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, int, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bIsConnected, int PlatformUserId, int ControllerId)
	{
		__FOnControllerConnectionChanged_DelegateParams* ptr = (__FOnControllerConnectionChanged_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bIsConnected = bIsConnected;
		ptr->PlatformUserId = PlatformUserId;
		ptr->ControllerId = ControllerId;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, int, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnControllerConnectionChanged_DelegateParams*)__Parameters)->bIsConnected, ((__FOnControllerConnectionChanged_DelegateParams*)__Parameters)->PlatformUserId, ((__FOnControllerConnectionChanged_DelegateParams*)__Parameters)->ControllerId);
	}
}
