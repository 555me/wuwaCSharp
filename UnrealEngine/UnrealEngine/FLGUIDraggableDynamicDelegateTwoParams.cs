using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIDraggableDynamicDelegateTwoParams : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	private ref struct __FLGUIDraggableDynamicDelegateTwoParams_DelegateParams
	{
		[FieldOffset(0)]
		public bool PositionChanged;

		[FieldOffset(1)]
		public bool SizeChanged;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIDraggableDynamicDelegateTwoParams__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIDraggableDynamicDelegateTwoParams__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIDraggableDynamicDelegateTwoParams()
	{
	}

	public FLGUIDraggableDynamicDelegateTwoParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIDraggableDynamicDelegateTwoParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool, bool>) ?? ((Action<bool, bool>)Delegate.CreateDelegate(typeof(Action<bool, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool PositionChanged, bool SizeChanged)
	{
		__FLGUIDraggableDynamicDelegateTwoParams_DelegateParams* ptr = (__FLGUIDraggableDynamicDelegateTwoParams_DelegateParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->PositionChanged = PositionChanged;
		ptr->SizeChanged = SizeChanged;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FLGUIDraggableDynamicDelegateTwoParams_DelegateParams*)__Parameters)->PositionChanged, ((__FLGUIDraggableDynamicDelegateTwoParams_DelegateParams*)__Parameters)->SizeChanged);
	}
}
