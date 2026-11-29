using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnXboxTokenAndSignatureResult : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FOnXboxTokenAndSignatureResult_DelegateParams
	{
		[FieldOffset(0)]
		public byte Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnXboxTokenAndSignatureResult__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnXboxTokenAndSignatureResult__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnXboxTokenAndSignatureResult()
	{
	}

	public FOnXboxTokenAndSignatureResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnXboxTokenAndSignatureResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FXboxTokenAndSignatureResult>) ?? ((Action<FXboxTokenAndSignatureResult>)Delegate.CreateDelegate(typeof(Action<FXboxTokenAndSignatureResult>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FXboxTokenAndSignatureResult> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FXboxTokenAndSignatureResult? Result)
	{
		__FOnXboxTokenAndSignatureResult_DelegateParams* ptr = (__FOnXboxTokenAndSignatureResult_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (Result != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FXboxTokenAndSignatureResult.StaticStruct(), (nint)(&ptr->Result), Result.NativePtr);
		}
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FXboxTokenAndSignatureResult> obj = (target as Action<FXboxTokenAndSignatureResult>) ?? throw new ArgumentException(target?.GetType().ToString());
		FXboxTokenAndSignatureResult obj2 = new FXboxTokenAndSignatureResult((nint)(&((__FOnXboxTokenAndSignatureResult_DelegateParams*)__Parameters)->Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
