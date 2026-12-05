using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FPlayStationGetBlockResult : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FPlayStationGetBlockResult_DelegateParams
	{
		[FieldOffset(0)]
		public byte data;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.PlayStationGetBlockResult__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.PlayStationGetBlockResult__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FPlayStationGetBlockResult()
	{
	}

	public FPlayStationGetBlockResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPlayStationGetBlockResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FBlockUserData>) ?? ((Action<FBlockUserData>)Delegate.CreateDelegate(typeof(Action<FBlockUserData>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FBlockUserData> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FBlockUserData? data)
	{
		__FPlayStationGetBlockResult_DelegateParams* ptr = (__FPlayStationGetBlockResult_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (data != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FBlockUserData.StaticStruct(), (nint)(&ptr->data), data.NativePtr);
		}
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FBlockUserData> obj = (target as Action<FBlockUserData>) ?? throw new ArgumentException(target?.GetType().ToString());
		FBlockUserData obj2 = new FBlockUserData((nint)(&((__FPlayStationGetBlockResult_DelegateParams*)__Parameters)->data), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
