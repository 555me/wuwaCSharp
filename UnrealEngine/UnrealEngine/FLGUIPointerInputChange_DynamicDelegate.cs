using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIPointerInputChange_DynamicDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	private ref struct __FLGUIPointerInputChange_DynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public ELGUIPointerInputType type;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIPointerInputChange_DynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIPointerInputChange_DynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIPointerInputChange_DynamicDelegate()
	{
	}

	public FLGUIPointerInputChange_DynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIPointerInputChange_DynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<ELGUIPointerInputType>) ?? ((Action<ELGUIPointerInputType>)Delegate.CreateDelegate(typeof(Action<ELGUIPointerInputType>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<ELGUIPointerInputType> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(ELGUIPointerInputType type)
	{
		__FLGUIPointerInputChange_DynamicDelegate_DelegateParams* ptr = (__FLGUIPointerInputChange_DynamicDelegate_DelegateParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->type = type;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<ELGUIPointerInputType>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FLGUIPointerInputChange_DynamicDelegate_DelegateParams*)__Parameters)->type);
	}
}
