using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIDynScrollViewItemSizeDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FLGUIDynScrollViewItemSizeDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int Index;

		[FieldOffset(4)]
		public FVector2D __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIDynScrollViewItemSizeDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIDynScrollViewItemSizeDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIDynScrollViewItemSizeDelegate()
	{
	}

	public FLGUIDynScrollViewItemSizeDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIDynScrollViewItemSizeDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<int, FVector2D>) ?? ((Func<int, FVector2D>)Delegate.CreateDelegate(typeof(Func<int, FVector2D>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<int, FVector2D> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe FVector2D Execute(int Index)
	{
		__FLGUIDynScrollViewItemSizeDelegate_DelegateParams* ptr = (__FLGUIDynScrollViewItemSizeDelegate_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Index = Index;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FVector2D _Result = ((target as Func<int, FVector2D>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FLGUIDynScrollViewItemSizeDelegate_DelegateParams*)__Parameters)->Index);
		((__FLGUIDynScrollViewItemSizeDelegate_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
