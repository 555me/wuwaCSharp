using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetTrophyCallBack : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FGetTrophyCallBack_DelegateParams
	{
		[FieldOffset(0)]
		public byte data;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.GetTrophyCallBack__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.GetTrophyCallBack__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FGetTrophyCallBack()
	{
	}

	public FGetTrophyCallBack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetTrophyCallBack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FTrophyInfoData>) ?? ((Action<FTrophyInfoData>)Delegate.CreateDelegate(typeof(Action<FTrophyInfoData>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FTrophyInfoData> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FTrophyInfoData? data)
	{
		__FGetTrophyCallBack_DelegateParams* ptr = (__FGetTrophyCallBack_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (data != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FTrophyInfoData.StaticStruct(), (nint)(&ptr->data), data.NativePtr);
		}
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FTrophyInfoData> obj = (target as Action<FTrophyInfoData>) ?? throw new ArgumentException(target?.GetType().ToString());
		FTrophyInfoData obj2 = new FTrophyInfoData((nint)(&((__FGetTrophyCallBack_DelegateParams*)__Parameters)->data), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
