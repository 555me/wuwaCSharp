using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnXboxPermissionCheckResult : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FOnXboxPermissionCheckResult_DelegateParams
	{
		[FieldOffset(0)]
		public byte Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnXboxPermissionCheckResult__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnXboxPermissionCheckResult__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnXboxPermissionCheckResult()
	{
	}

	public FOnXboxPermissionCheckResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnXboxPermissionCheckResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FXboxPermissionCheckResult>) ?? ((Action<FXboxPermissionCheckResult>)Delegate.CreateDelegate(typeof(Action<FXboxPermissionCheckResult>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FXboxPermissionCheckResult> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FXboxPermissionCheckResult? Result)
	{
		__FOnXboxPermissionCheckResult_DelegateParams* ptr = (__FOnXboxPermissionCheckResult_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (Result != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FXboxPermissionCheckResult.StaticStruct(), (nint)(&ptr->Result), Result.NativePtr);
		}
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FXboxPermissionCheckResult> obj = (target as Action<FXboxPermissionCheckResult>) ?? throw new ArgumentException(target?.GetType().ToString());
		FXboxPermissionCheckResult obj2 = new FXboxPermissionCheckResult((nint)(&((__FOnXboxPermissionCheckResult_DelegateParams*)__Parameters)->Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
