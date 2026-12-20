using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGameBudgetBucketOnceConsumeDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FGameBudgetBucketOnceConsumeDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FBucketOnceConsumeContext Context;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameBudget.GameBudgetBucketOnceConsumeDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameBudget.GameBudgetBucketOnceConsumeDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FGameBudgetBucketOnceConsumeDelegate()
	{
	}

	public FGameBudgetBucketOnceConsumeDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGameBudgetBucketOnceConsumeDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FBucketOnceConsumeContext>) ?? ((Action<FBucketOnceConsumeContext>)Delegate.CreateDelegate(typeof(Action<FBucketOnceConsumeContext>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FBucketOnceConsumeContext> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FBucketOnceConsumeContext Context)
	{
		__FGameBudgetBucketOnceConsumeDelegate_DelegateParams* ptr = (__FGameBudgetBucketOnceConsumeDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Context = Context;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FBucketOnceConsumeContext>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FGameBudgetBucketOnceConsumeDelegate_DelegateParams*)__Parameters)->Context);
	}
}
