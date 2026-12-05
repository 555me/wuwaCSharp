using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIHitDynamicDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 160)]
	private ref struct __FLGUIHitDynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public bool isHit;

		[FieldOffset(4)]
		public byte hitResult;

		[FieldOffset(152)]
		public nint hitComponent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIHitDynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIHitDynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIHitDynamicDelegate()
	{
	}

	public FLGUIHitDynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIHitDynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool, FHitResult, USceneComponent>) ?? ((Action<bool, FHitResult, USceneComponent>)Delegate.CreateDelegate(typeof(Action<bool, FHitResult, USceneComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool, FHitResult, USceneComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool isHit, in FHitResult? hitResult, USceneComponent? hitComponent)
	{
		__FLGUIHitDynamicDelegate_DelegateParams* ptr = (__FLGUIHitDynamicDelegate_DelegateParams*)(((long)stackalloc byte[175] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->isHit = isHit;
		if (hitResult != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->hitResult), hitResult.NativePtr);
		}
		ptr->hitComponent = hitComponent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, FHitResult, USceneComponent>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new FHitResult((nint)(&((__FLGUIHitDynamicDelegate_DelegateParams*)__Parameters)->hitResult), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg3: BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(((__FLGUIHitDynamicDelegate_DelegateParams*)__Parameters)->hitComponent), arg1: ((__FLGUIHitDynamicDelegate_DelegateParams*)__Parameters)->isHit);
	}
}
