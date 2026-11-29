using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FComponentConveyBaseMovementSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FComponentConveyBaseMovementSignature_DelegateParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(4)]
		public FVector FloorLocation;

		[FieldOffset(16)]
		public nint CharacterMovement;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ComponentConveyBaseMovementSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnConveyBase;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ComponentConveyBaseMovementSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FComponentConveyBaseMovementSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<float, FVector, UCharacterMovementComponent>) ?? ((Action<float, FVector, UCharacterMovementComponent>)Delegate.CreateDelegate(typeof(Action<float, FVector, UCharacterMovementComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<float, FVector, UCharacterMovementComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<float, FVector, UCharacterMovementComponent?> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(float DeltaSeconds, FVector FloorLocation, UCharacterMovementComponent? CharacterMovement)
	{
		__FComponentConveyBaseMovementSignature_DelegateParams* ptr = (__FComponentConveyBaseMovementSignature_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->FloorLocation = FloorLocation;
		ptr->CharacterMovement = CharacterMovement?.NativePtr ?? IntPtr.Zero;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<float, FVector, UCharacterMovementComponent>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg3: BuiltinUtils.GetOrCreateUObjectByNativePointer<UCharacterMovementComponent>(((__FComponentConveyBaseMovementSignature_DelegateParams*)__Parameters)->CharacterMovement), arg1: ((__FComponentConveyBaseMovementSignature_DelegateParams*)__Parameters)->DeltaSeconds, arg2: ((__FComponentConveyBaseMovementSignature_DelegateParams*)__Parameters)->FloorLocation);
	}
}
