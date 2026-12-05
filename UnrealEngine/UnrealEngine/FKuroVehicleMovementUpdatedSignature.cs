using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FKuroVehicleMovementUpdatedSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 28)]
	private ref struct __FKuroVehicleMovementUpdatedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(4)]
		public FVector OldLocation;

		[FieldOffset(16)]
		public FVector OldVelocity;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroVehicle.KuroVehicleMovementUpdatedSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroVehicle.KuroVehicleMovementUpdatedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroVehicleMovementUpdatedSignature()
	{
	}

	public FKuroVehicleMovementUpdatedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroVehicleMovementUpdatedSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<float, FVector, FVector>) ?? ((Action<float, FVector, FVector>)Delegate.CreateDelegate(typeof(Action<float, FVector, FVector>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<float, FVector, FVector> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<float, FVector, FVector> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(float DeltaSeconds, FVector OldLocation, FVector OldVelocity)
	{
		__FKuroVehicleMovementUpdatedSignature_DelegateParams* ptr = (__FKuroVehicleMovementUpdatedSignature_DelegateParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->OldLocation = OldLocation;
		ptr->OldVelocity = OldVelocity;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<float, FVector, FVector>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FKuroVehicleMovementUpdatedSignature_DelegateParams*)__Parameters)->DeltaSeconds, ((__FKuroVehicleMovementUpdatedSignature_DelegateParams*)__Parameters)->OldLocation, ((__FKuroVehicleMovementUpdatedSignature_DelegateParams*)__Parameters)->OldVelocity);
	}
}
