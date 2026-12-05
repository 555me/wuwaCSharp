using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnXboxUserStoreIdResult : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnXboxUserStoreIdResult_DelegateParams
	{
		[FieldOffset(0)]
		public byte Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnXboxUserStoreIdResult__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnXboxUserStoreIdResult__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnXboxUserStoreIdResult()
	{
	}

	public FOnXboxUserStoreIdResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnXboxUserStoreIdResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FXboxUserStoreIdResult>) ?? ((Action<FXboxUserStoreIdResult>)Delegate.CreateDelegate(typeof(Action<FXboxUserStoreIdResult>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FXboxUserStoreIdResult> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FXboxUserStoreIdResult? Result)
	{
		__FOnXboxUserStoreIdResult_DelegateParams* ptr = (__FOnXboxUserStoreIdResult_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (Result != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FXboxUserStoreIdResult.StaticStruct(), (nint)(&ptr->Result), Result.NativePtr);
		}
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FXboxUserStoreIdResult> obj = (target as Action<FXboxUserStoreIdResult>) ?? throw new ArgumentException(target?.GetType().ToString());
		FXboxUserStoreIdResult obj2 = new FXboxUserStoreIdResult((nint)(&((__FOnXboxUserStoreIdResult_DelegateParams*)__Parameters)->Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
