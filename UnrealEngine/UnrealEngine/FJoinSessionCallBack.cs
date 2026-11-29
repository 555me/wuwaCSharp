using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FJoinSessionCallBack : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FJoinSessionCallBack_DelegateParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public FString playerSessionId;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.JoinSessionCallBack__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.JoinSessionCallBack__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FJoinSessionCallBack()
	{
	}

	public FJoinSessionCallBack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FJoinSessionCallBack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<string, string>) ?? ((Action<string, string>)Delegate.CreateDelegate(typeof(Action<string, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<string, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(string userId, string playerSessionId)
	{
		__FJoinSessionCallBack_DelegateParams* ptr = (__FJoinSessionCallBack_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->userId, userId);
		FString.CopyFrom(&ptr->playerSessionId, playerSessionId);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, string> obj = (target as Action<string, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FJoinSessionCallBack_DelegateParams*)__Parameters)->userId);
		string arg2 = FString.ToString(&((__FJoinSessionCallBack_DelegateParams*)__Parameters)->playerSessionId);
		obj(arg, arg2);
	}
}
