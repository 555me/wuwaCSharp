using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FTouchBindingDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FTouchBindingDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> TouchIndex;

		[FieldOffset(4)]
		public FVector Position;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.TouchBindingDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.TouchBindingDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FTouchBindingDelegate()
	{
	}

	public FTouchBindingDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTouchBindingDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<TEnumAsByte<ETouchIndex>, FVector>) ?? ((Action<TEnumAsByte<ETouchIndex>, FVector>)Delegate.CreateDelegate(typeof(Action<TEnumAsByte<ETouchIndex>, FVector>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<TEnumAsByte<ETouchIndex>, FVector> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(ETouchIndex TouchIndex, FVector Position)
	{
		__FTouchBindingDelegate_DelegateParams* ptr = (__FTouchBindingDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->TouchIndex = TouchIndex;
		ptr->Position = Position;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<TEnumAsByte<ETouchIndex>, FVector>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FTouchBindingDelegate_DelegateParams*)__Parameters)->TouchIndex, ((__FTouchBindingDelegate_DelegateParams*)__Parameters)->Position);
	}
}
