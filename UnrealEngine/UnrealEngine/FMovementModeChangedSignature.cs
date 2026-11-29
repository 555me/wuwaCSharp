using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FMovementModeChangedSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FMovementModeChangedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint Character;

		[FieldOffset(8)]
		public TEnumAsByte<EMovementMode> PrevMovementMode;

		[FieldOffset(9)]
		public byte PreviousCustomMode;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.MovementModeChangedSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.MovementModeChangedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FMovementModeChangedSignature()
	{
	}

	public FMovementModeChangedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovementModeChangedSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<ACharacter, TEnumAsByte<EMovementMode>, byte>) ?? ((Action<ACharacter, TEnumAsByte<EMovementMode>, byte>)Delegate.CreateDelegate(typeof(Action<ACharacter, TEnumAsByte<EMovementMode>, byte>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<ACharacter?, TEnumAsByte<EMovementMode>, byte> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<ACharacter?, TEnumAsByte<EMovementMode>, byte> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ACharacter? Character, EMovementMode PrevMovementMode, byte PreviousCustomMode)
	{
		__FMovementModeChangedSignature_DelegateParams* ptr = (__FMovementModeChangedSignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Character = Character?.NativePtr ?? IntPtr.Zero;
		ptr->PrevMovementMode = PrevMovementMode;
		ptr->PreviousCustomMode = PreviousCustomMode;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<ACharacter, TEnumAsByte<EMovementMode>, byte> obj = (target as Action<ACharacter, TEnumAsByte<EMovementMode>, byte>) ?? throw new ArgumentException(target?.GetType().ToString());
		ACharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(((__FMovementModeChangedSignature_DelegateParams*)__Parameters)->Character);
		obj(orCreateUObjectByNativePointer, ((__FMovementModeChangedSignature_DelegateParams*)__Parameters)->PrevMovementMode, ((__FMovementModeChangedSignature_DelegateParams*)__Parameters)->PreviousCustomMode);
	}
}
