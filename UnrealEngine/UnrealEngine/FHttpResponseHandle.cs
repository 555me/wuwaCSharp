using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FHttpResponseHandle : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FHttpResponseHandle_DelegateParams
	{
		[FieldOffset(0)]
		public bool bConnectedSuccessfully;

		[FieldOffset(4)]
		public int HttpResponseCode;

		[FieldOffset(8)]
		public FString Data;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.HttpResponseHandle__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.HttpResponseHandle__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FHttpResponseHandle()
	{
	}

	public FHttpResponseHandle(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FHttpResponseHandle(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool, int, string>) ?? ((Action<bool, int, string>)Delegate.CreateDelegate(typeof(Action<bool, int, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool, int, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool bConnectedSuccessfully, int HttpResponseCode, string Data)
	{
		__FHttpResponseHandle_DelegateParams* ptr = (__FHttpResponseHandle_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bConnectedSuccessfully = bConnectedSuccessfully;
		ptr->HttpResponseCode = HttpResponseCode;
		FString.CopyFrom(&ptr->Data, Data);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, int, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg3: FString.ToString(&((__FHttpResponseHandle_DelegateParams*)__Parameters)->Data), arg1: ((__FHttpResponseHandle_DelegateParams*)__Parameters)->bConnectedSuccessfully, arg2: ((__FHttpResponseHandle_DelegateParams*)__Parameters)->HttpResponseCode);
	}
}
