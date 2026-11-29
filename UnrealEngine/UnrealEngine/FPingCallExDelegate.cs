using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FPingCallExDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FPingCallExDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FString Address;

		[FieldOffset(16)]
		public float Time;

		[FieldOffset(20)]
		public int responseState;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.PingCallExDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.PingCallExDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FPingCallExDelegate()
	{
	}

	public FPingCallExDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPingCallExDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<string, float, int>) ?? ((Action<string, float, int>)Delegate.CreateDelegate(typeof(Action<string, float, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<string, float, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(string Address, float Time, int responseState)
	{
		__FPingCallExDelegate_DelegateParams* ptr = (__FPingCallExDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->Address, Address);
		ptr->Time = Time;
		ptr->responseState = responseState;
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, float, int> obj = (target as Action<string, float, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FPingCallExDelegate_DelegateParams*)__Parameters)->Address);
		obj(arg, ((__FPingCallExDelegate_DelegateParams*)__Parameters)->Time, ((__FPingCallExDelegate_DelegateParams*)__Parameters)->responseState);
	}
}
