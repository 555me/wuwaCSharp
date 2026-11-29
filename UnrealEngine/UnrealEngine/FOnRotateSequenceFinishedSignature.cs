using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnRotateSequenceFinishedSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnRotateSequenceFinishedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint AimPivot;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGAS.OnRotateSequenceFinishedSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGAS.OnRotateSequenceFinishedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnRotateSequenceFinishedSignature()
	{
	}

	public FOnRotateSequenceFinishedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnRotateSequenceFinishedSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<USceneComponent>) ?? ((Action<USceneComponent>)Delegate.CreateDelegate(typeof(Action<USceneComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<USceneComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<USceneComponent?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(USceneComponent? AimPivot)
	{
		__FOnRotateSequenceFinishedSignature_DelegateParams* ptr = (__FOnRotateSequenceFinishedSignature_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->AimPivot = AimPivot?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<USceneComponent> obj = (target as Action<USceneComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		USceneComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(((__FOnRotateSequenceFinishedSignature_DelegateParams*)__Parameters)->AimPivot);
		obj(orCreateUObjectByNativePointer);
	}
}
