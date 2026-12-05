using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroKeysLoadComplete : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FKuroKeysLoadComplete_DelegateParams
	{
		[FieldOffset(0)]
		public bool Success;

		[FieldOffset(8)]
		public FString Tag;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroPakKey.KuroKeysLoadComplete__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroPakKey.KuroKeysLoadComplete__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroKeysLoadComplete()
	{
	}

	public FKuroKeysLoadComplete(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroKeysLoadComplete(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool, string>) ?? ((Action<bool, string>)Delegate.CreateDelegate(typeof(Action<bool, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool Success, string Tag)
	{
		__FKuroKeysLoadComplete_DelegateParams* ptr = (__FKuroKeysLoadComplete_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Success = Success;
		FString.CopyFrom(&ptr->Tag, Tag);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: FString.ToString(&((__FKuroKeysLoadComplete_DelegateParams*)__Parameters)->Tag), arg1: ((__FKuroKeysLoadComplete_DelegateParams*)__Parameters)->Success);
	}
}
