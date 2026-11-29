using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FKuroVehicleMovementModeChangedSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FKuroVehicleMovementModeChangedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint Vehicle;

		[FieldOffset(8)]
		public TEnumAsByte<EKuroVehicleMovementMode> PrevMovementMode;

		[FieldOffset(9)]
		public byte PreviousCustomMode;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroVehicle.KuroVehicleMovementModeChangedSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroVehicle.KuroVehicleMovementModeChangedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroVehicleMovementModeChangedSignature()
	{
	}

	public FKuroVehicleMovementModeChangedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroVehicleMovementModeChangedSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AKuroBaseVehicle, TEnumAsByte<EKuroVehicleMovementMode>, byte>) ?? ((Action<AKuroBaseVehicle, TEnumAsByte<EKuroVehicleMovementMode>, byte>)Delegate.CreateDelegate(typeof(Action<AKuroBaseVehicle, TEnumAsByte<EKuroVehicleMovementMode>, byte>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AKuroBaseVehicle?, TEnumAsByte<EKuroVehicleMovementMode>, byte> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<AKuroBaseVehicle?, TEnumAsByte<EKuroVehicleMovementMode>, byte> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AKuroBaseVehicle? Vehicle, EKuroVehicleMovementMode PrevMovementMode, byte PreviousCustomMode)
	{
		__FKuroVehicleMovementModeChangedSignature_DelegateParams* ptr = (__FKuroVehicleMovementModeChangedSignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Vehicle = Vehicle?.NativePtr ?? IntPtr.Zero;
		ptr->PrevMovementMode = PrevMovementMode;
		ptr->PreviousCustomMode = PreviousCustomMode;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AKuroBaseVehicle, TEnumAsByte<EKuroVehicleMovementMode>, byte> obj = (target as Action<AKuroBaseVehicle, TEnumAsByte<EKuroVehicleMovementMode>, byte>) ?? throw new ArgumentException(target?.GetType().ToString());
		AKuroBaseVehicle orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AKuroBaseVehicle>(((__FKuroVehicleMovementModeChangedSignature_DelegateParams*)__Parameters)->Vehicle);
		obj(orCreateUObjectByNativePointer, ((__FKuroVehicleMovementModeChangedSignature_DelegateParams*)__Parameters)->PrevMovementMode, ((__FKuroVehicleMovementModeChangedSignature_DelegateParams*)__Parameters)->PreviousCustomMode);
	}
}
