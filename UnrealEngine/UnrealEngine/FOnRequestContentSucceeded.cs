using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnRequestContentSucceeded : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnRequestContentSucceeded_DelegateParams
	{
		[FieldOffset(0)]
		public nint MobilePendingContent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/MobilePatchingUtils.OnRequestContentSucceeded__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/MobilePatchingUtils.OnRequestContentSucceeded__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnRequestContentSucceeded()
	{
	}

	public FOnRequestContentSucceeded(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnRequestContentSucceeded(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UMobilePendingContent>) ?? ((Action<UMobilePendingContent>)Delegate.CreateDelegate(typeof(Action<UMobilePendingContent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UMobilePendingContent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UMobilePendingContent? MobilePendingContent)
	{
		__FOnRequestContentSucceeded_DelegateParams* ptr = (__FOnRequestContentSucceeded_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->MobilePendingContent = MobilePendingContent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UMobilePendingContent> obj = (target as Action<UMobilePendingContent>) ?? throw new ArgumentException(target?.GetType().ToString());
		UMobilePendingContent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMobilePendingContent>(((__FOnRequestContentSucceeded_DelegateParams*)__Parameters)->MobilePendingContent);
		obj(orCreateUObjectByNativePointer);
	}
}
