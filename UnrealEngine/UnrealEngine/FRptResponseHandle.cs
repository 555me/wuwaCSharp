using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FRptResponseHandle : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FRptResponseHandle_DelegateParams
	{
		[FieldOffset(0)]
		public FString Data;

		[FieldOffset(16)]
		public int LocalErrorCode;

		[FieldOffset(20)]
		public int RemoteErrorCode;

		[FieldOffset(24)]
		public int HttpResponseCode;

		[FieldOffset(28)]
		public bool bConnectedSuccessfully;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.RptResponseHandle__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.RptResponseHandle__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FRptResponseHandle()
	{
	}

	public FRptResponseHandle(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FRptResponseHandle(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<string, int, int, int, bool>) ?? ((Action<string, int, int, int, bool>)Delegate.CreateDelegate(typeof(Action<string, int, int, int, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<string, int, int, int, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(string Data, int LocalErrorCode, int RemoteErrorCode, int HttpResponseCode, bool bConnectedSuccessfully)
	{
		__FRptResponseHandle_DelegateParams* ptr = (__FRptResponseHandle_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->Data, Data);
		ptr->LocalErrorCode = LocalErrorCode;
		ptr->RemoteErrorCode = RemoteErrorCode;
		ptr->HttpResponseCode = HttpResponseCode;
		ptr->bConnectedSuccessfully = bConnectedSuccessfully;
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, int, int, int, bool> obj = (target as Action<string, int, int, int, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FRptResponseHandle_DelegateParams*)__Parameters)->Data);
		obj(arg, ((__FRptResponseHandle_DelegateParams*)__Parameters)->LocalErrorCode, ((__FRptResponseHandle_DelegateParams*)__Parameters)->RemoteErrorCode, ((__FRptResponseHandle_DelegateParams*)__Parameters)->HttpResponseCode, ((__FRptResponseHandle_DelegateParams*)__Parameters)->bConnectedSuccessfully);
	}
}
