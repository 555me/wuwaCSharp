using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnRequestContentFailed : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FOnRequestContentFailed_DelegateParams
	{
		[FieldOffset(0)]
		public byte ErrorText;

		[FieldOffset(24)]
		public int ErrorCode;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/MobilePatchingUtils.OnRequestContentFailed__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/MobilePatchingUtils.OnRequestContentFailed__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnRequestContentFailed()
	{
	}

	public FOnRequestContentFailed(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnRequestContentFailed(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FText, int>) ?? ((Action<FText, int>)Delegate.CreateDelegate(typeof(Action<FText, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FText, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FText ErrorText, int ErrorCode)
	{
		__FOnRequestContentFailed_DelegateParams* ptr = (__FOnRequestContentFailed_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FText.NativeCopy(&ptr->ErrorText, (void*)ErrorText.NativePtr);
		ptr->ErrorCode = ErrorCode;
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FText, int> obj = (target as Action<FText, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		FText arg = new FText((nint)(&((__FOnRequestContentFailed_DelegateParams*)__Parameters)->ErrorText), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(arg, ((__FOnRequestContentFailed_DelegateParams*)__Parameters)->ErrorCode);
	}
}
