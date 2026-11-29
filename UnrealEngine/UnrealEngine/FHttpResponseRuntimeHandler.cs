using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FHttpResponseRuntimeHandler : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FHttpResponseRuntimeHandler_DelegateParams
	{
		[FieldOffset(0)]
		public bool Success;

		[FieldOffset(4)]
		public int Code;

		[FieldOffset(8)]
		public FString Data;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroEditorRuntime.HttpResponseRuntimeHandler__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroEditorRuntime.HttpResponseRuntimeHandler__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FHttpResponseRuntimeHandler()
	{
	}

	public FHttpResponseRuntimeHandler(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FHttpResponseRuntimeHandler(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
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
	public unsafe void Execute(bool Success, int Code, string Data)
	{
		__FHttpResponseRuntimeHandler_DelegateParams* ptr = (__FHttpResponseRuntimeHandler_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Success = Success;
		ptr->Code = Code;
		FString.CopyFrom(&ptr->Data, Data);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, int, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg3: FString.ToString(&((__FHttpResponseRuntimeHandler_DelegateParams*)__Parameters)->Data), arg1: ((__FHttpResponseRuntimeHandler_DelegateParams*)__Parameters)->Success, arg2: ((__FHttpResponseRuntimeHandler_DelegateParams*)__Parameters)->Code);
	}
}
