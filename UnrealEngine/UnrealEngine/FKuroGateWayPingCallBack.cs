using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroGateWayPingCallBack : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FKuroGateWayPingCallBack_DelegateParams
	{
		[FieldOffset(0)]
		public FString Address;

		[FieldOffset(16)]
		public int Port;

		[FieldOffset(24)]
		public double Time;

		[FieldOffset(32)]
		public EKuroNetworkPingResponseStatus Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.KuroGateWayPingCallBack__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.KuroGateWayPingCallBack__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroGateWayPingCallBack()
	{
	}

	public FKuroGateWayPingCallBack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroGateWayPingCallBack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<string, int, double, EKuroNetworkPingResponseStatus>) ?? ((Action<string, int, double, EKuroNetworkPingResponseStatus>)Delegate.CreateDelegate(typeof(Action<string, int, double, EKuroNetworkPingResponseStatus>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<string, int, double, EKuroNetworkPingResponseStatus> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(string Address, int Port, double Time, EKuroNetworkPingResponseStatus Result)
	{
		__FKuroGateWayPingCallBack_DelegateParams* ptr = (__FKuroGateWayPingCallBack_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->Address, Address);
		ptr->Port = Port;
		ptr->Time = Time;
		ptr->Result = Result;
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, int, double, EKuroNetworkPingResponseStatus> obj = (target as Action<string, int, double, EKuroNetworkPingResponseStatus>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FKuroGateWayPingCallBack_DelegateParams*)__Parameters)->Address);
		obj(arg, ((__FKuroGateWayPingCallBack_DelegateParams*)__Parameters)->Port, ((__FKuroGateWayPingCallBack_DelegateParams*)__Parameters)->Time, ((__FKuroGateWayPingCallBack_DelegateParams*)__Parameters)->Result);
	}
}
