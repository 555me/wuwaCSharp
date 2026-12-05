using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnLevelSequencePlayerCameraCutEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnLevelSequencePlayerCameraCutEvent_DelegateParams
	{
		[FieldOffset(0)]
		public nint CameraComponent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LevelSequence.OnLevelSequencePlayerCameraCutEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LevelSequence.OnLevelSequencePlayerCameraCutEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnLevelSequencePlayerCameraCutEvent()
	{
	}

	public FOnLevelSequencePlayerCameraCutEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnLevelSequencePlayerCameraCutEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UCameraComponent>) ?? ((Action<UCameraComponent>)Delegate.CreateDelegate(typeof(Action<UCameraComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UCameraComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UCameraComponent?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UCameraComponent? CameraComponent)
	{
		__FOnLevelSequencePlayerCameraCutEvent_DelegateParams* ptr = (__FOnLevelSequencePlayerCameraCutEvent_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->CameraComponent = CameraComponent?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UCameraComponent> obj = (target as Action<UCameraComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		UCameraComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCameraComponent>(((__FOnLevelSequencePlayerCameraCutEvent_DelegateParams*)__Parameters)->CameraComponent);
		obj(orCreateUObjectByNativePointer);
	}
}
