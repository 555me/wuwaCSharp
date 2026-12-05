using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnRotateStepSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnRotateStepSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint AimPivot;

		[FieldOffset(8)]
		public FVector TargetLocation;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGAS.OnRotateStepSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGAS.OnRotateStepSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnRotateStepSignature()
	{
	}

	public FOnRotateStepSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnRotateStepSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<USceneComponent, FVector>) ?? ((Action<USceneComponent, FVector>)Delegate.CreateDelegate(typeof(Action<USceneComponent, FVector>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<USceneComponent?, FVector> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<USceneComponent?, FVector> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(USceneComponent? AimPivot, FVector TargetLocation)
	{
		__FOnRotateStepSignature_DelegateParams* ptr = (__FOnRotateStepSignature_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->AimPivot = AimPivot?.NativePtr ?? IntPtr.Zero;
		ptr->TargetLocation = TargetLocation;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<USceneComponent, FVector> obj = (target as Action<USceneComponent, FVector>) ?? throw new ArgumentException(target?.GetType().ToString());
		USceneComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(((__FOnRotateStepSignature_DelegateParams*)__Parameters)->AimPivot);
		obj(orCreateUObjectByNativePointer, ((__FOnRotateStepSignature_DelegateParams*)__Parameters)->TargetLocation);
	}
}
