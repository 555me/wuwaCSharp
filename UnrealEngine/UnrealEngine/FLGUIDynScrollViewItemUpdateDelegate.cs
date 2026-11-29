using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIDynScrollViewItemUpdateDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FLGUIDynScrollViewItemUpdateDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int Index;

		[FieldOffset(8)]
		public nint Actor;

		[FieldOffset(16)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIDynScrollViewItemUpdateDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIDynScrollViewItemUpdateDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIDynScrollViewItemUpdateDelegate()
	{
	}

	public FLGUIDynScrollViewItemUpdateDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIDynScrollViewItemUpdateDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<int, AUIBaseActor, AUIBaseActor>) ?? ((Func<int, AUIBaseActor, AUIBaseActor>)Delegate.CreateDelegate(typeof(Func<int, AUIBaseActor, AUIBaseActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<int, AUIBaseActor?, AUIBaseActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe AUIBaseActor? Execute(int Index, AUIBaseActor? Actor)
	{
		__FLGUIDynScrollViewItemUpdateDelegate_DelegateParams* ptr = (__FLGUIDynScrollViewItemUpdateDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Index = Index;
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FLGUIDynScrollViewItemUpdateDelegate_DelegateParams*)__Parameters)->__Result = ((target as Func<int, AUIBaseActor, AUIBaseActor>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(((__FLGUIDynScrollViewItemUpdateDelegate_DelegateParams*)__Parameters)->Actor), arg1: ((__FLGUIDynScrollViewItemUpdateDelegate_DelegateParams*)__Parameters)->Index)?.NativePtr ?? IntPtr.Zero;
	}
}
