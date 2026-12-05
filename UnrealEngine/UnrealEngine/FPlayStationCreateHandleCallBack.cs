using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FPlayStationCreateHandleCallBack : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FPlayStationCreateHandleCallBack_DelegateParams
	{
		[FieldOffset(0)]
		public int ret;

		[FieldOffset(4)]
		public int result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.PlayStationCreateHandleCallBack__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.PlayStationCreateHandleCallBack__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FPlayStationCreateHandleCallBack()
	{
	}

	public FPlayStationCreateHandleCallBack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPlayStationCreateHandleCallBack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, int>) ?? ((Action<int, int>)Delegate.CreateDelegate(typeof(Action<int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int ret, int result)
	{
		__FPlayStationCreateHandleCallBack_DelegateParams* ptr = (__FPlayStationCreateHandleCallBack_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ret = ret;
		ptr->result = result;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FPlayStationCreateHandleCallBack_DelegateParams*)__Parameters)->ret, ((__FPlayStationCreateHandleCallBack_DelegateParams*)__Parameters)->result);
	}
}
