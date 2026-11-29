using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnXboxAvoidListResult : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnXboxAvoidListResult_DelegateParams
	{
		[FieldOffset(0)]
		public byte Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnXboxAvoidListResult__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnXboxAvoidListResult__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnXboxAvoidListResult()
	{
	}

	public FOnXboxAvoidListResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnXboxAvoidListResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FXboxAvoidListResult>) ?? ((Action<FXboxAvoidListResult>)Delegate.CreateDelegate(typeof(Action<FXboxAvoidListResult>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FXboxAvoidListResult> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FXboxAvoidListResult? Result)
	{
		__FOnXboxAvoidListResult_DelegateParams* ptr = (__FOnXboxAvoidListResult_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (Result != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FXboxAvoidListResult.StaticStruct(), (nint)(&ptr->Result), Result.NativePtr);
		}
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FXboxAvoidListResult> obj = (target as Action<FXboxAvoidListResult>) ?? throw new ArgumentException(target?.GetType().ToString());
		FXboxAvoidListResult obj2 = new FXboxAvoidListResult((nint)(&((__FOnXboxAvoidListResult_DelegateParams*)__Parameters)->Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
