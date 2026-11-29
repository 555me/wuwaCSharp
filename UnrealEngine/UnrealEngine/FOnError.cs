using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnError : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 20)]
	private ref struct __FOnError_DelegateParams
	{
		[FieldOffset(0)]
		public int Code1;

		[FieldOffset(4)]
		public int Code2;

		[FieldOffset(8)]
		public int Code3;

		[FieldOffset(12)]
		public int Code4;

		[FieldOffset(16)]
		public int Code5;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.OnError__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.OnError__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnError()
	{
	}

	public FOnError(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnError(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, int, int, int, int>) ?? ((Action<int, int, int, int, int>)Delegate.CreateDelegate(typeof(Action<int, int, int, int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, int, int, int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int Code1, int Code2, int Code3, int Code4, int Code5)
	{
		__FOnError_DelegateParams* ptr = (__FOnError_DelegateParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Code1 = Code1;
		ptr->Code2 = Code2;
		ptr->Code3 = Code3;
		ptr->Code4 = Code4;
		ptr->Code5 = Code5;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, int, int, int, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnError_DelegateParams*)__Parameters)->Code1, ((__FOnError_DelegateParams*)__Parameters)->Code2, ((__FOnError_DelegateParams*)__Parameters)->Code3, ((__FOnError_DelegateParams*)__Parameters)->Code4, ((__FOnError_DelegateParams*)__Parameters)->Code5);
	}
}
