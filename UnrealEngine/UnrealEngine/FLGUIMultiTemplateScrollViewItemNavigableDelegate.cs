using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIMultiTemplateScrollViewItemNavigableDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FLGUIMultiTemplateScrollViewItemNavigableDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int GridIndex;

		[FieldOffset(4)]
		public bool __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIMultiTemplateScrollViewItemNavigableDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIMultiTemplateScrollViewItemNavigableDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIMultiTemplateScrollViewItemNavigableDelegate()
	{
	}

	public FLGUIMultiTemplateScrollViewItemNavigableDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIMultiTemplateScrollViewItemNavigableDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<int, bool>) ?? ((Func<int, bool>)Delegate.CreateDelegate(typeof(Func<int, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<int, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe bool Execute(int GridIndex)
	{
		__FLGUIMultiTemplateScrollViewItemNavigableDelegate_DelegateParams* ptr = (__FLGUIMultiTemplateScrollViewItemNavigableDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->GridIndex = GridIndex;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		bool _Result = ((target as Func<int, bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FLGUIMultiTemplateScrollViewItemNavigableDelegate_DelegateParams*)__Parameters)->GridIndex);
		((__FLGUIMultiTemplateScrollViewItemNavigableDelegate_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
