using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIMultiTemplateScrollViewItemCreateDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FLGUIMultiTemplateScrollViewItemCreateDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int GridIndex;

		[FieldOffset(8)]
		public nint Actor;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIMultiTemplateScrollViewItemCreateDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIMultiTemplateScrollViewItemCreateDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIMultiTemplateScrollViewItemCreateDelegate()
	{
	}

	public FLGUIMultiTemplateScrollViewItemCreateDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIMultiTemplateScrollViewItemCreateDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, AUIBaseActor>) ?? ((Action<int, AUIBaseActor>)Delegate.CreateDelegate(typeof(Action<int, AUIBaseActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, AUIBaseActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int GridIndex, AUIBaseActor? Actor)
	{
		__FLGUIMultiTemplateScrollViewItemCreateDelegate_DelegateParams* ptr = (__FLGUIMultiTemplateScrollViewItemCreateDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->GridIndex = GridIndex;
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, AUIBaseActor>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(((__FLGUIMultiTemplateScrollViewItemCreateDelegate_DelegateParams*)__Parameters)->Actor), arg1: ((__FLGUIMultiTemplateScrollViewItemCreateDelegate_DelegateParams*)__Parameters)->GridIndex);
	}
}
