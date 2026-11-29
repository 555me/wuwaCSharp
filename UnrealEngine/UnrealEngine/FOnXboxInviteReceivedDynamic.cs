using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnXboxInviteReceivedDynamic : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 88)]
	private ref struct __FOnXboxInviteReceivedDynamic_DelegateParams
	{
		[FieldOffset(0)]
		public byte Info;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnXboxInviteReceivedDynamic__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnXboxInviteReceivedDynamic__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnXboxInviteReceivedDynamic()
	{
	}

	public FOnXboxInviteReceivedDynamic(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnXboxInviteReceivedDynamic(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FXboxInviteInfo>) ?? ((Action<FXboxInviteInfo>)Delegate.CreateDelegate(typeof(Action<FXboxInviteInfo>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FXboxInviteInfo> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FXboxInviteInfo? Info)
	{
		__FOnXboxInviteReceivedDynamic_DelegateParams* ptr = (__FOnXboxInviteReceivedDynamic_DelegateParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (Info != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FXboxInviteInfo.StaticStruct(), (nint)(&ptr->Info), Info.NativePtr);
		}
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FXboxInviteInfo> obj = (target as Action<FXboxInviteInfo>) ?? throw new ArgumentException(target?.GetType().ToString());
		FXboxInviteInfo obj2 = new FXboxInviteInfo((nint)(&((__FOnXboxInviteReceivedDynamic_DelegateParams*)__Parameters)->Info), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
