using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnStateMachineUpdatedSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnStateMachineUpdatedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint Instance;

		[FieldOffset(8)]
		public float DeltaSeconds;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SMSystem.OnStateMachineUpdatedSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SMSystem.OnStateMachineUpdatedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnStateMachineUpdatedSignature()
	{
	}

	public FOnStateMachineUpdatedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnStateMachineUpdatedSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<USMInstance, float>) ?? ((Action<USMInstance, float>)Delegate.CreateDelegate(typeof(Action<USMInstance, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<USMInstance?, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<USMInstance?, float> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(USMInstance? Instance, float DeltaSeconds)
	{
		__FOnStateMachineUpdatedSignature_DelegateParams* ptr = (__FOnStateMachineUpdatedSignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Instance = Instance?.NativePtr ?? IntPtr.Zero;
		ptr->DeltaSeconds = DeltaSeconds;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<USMInstance, float> obj = (target as Action<USMInstance, float>) ?? throw new ArgumentException(target?.GetType().ToString());
		USMInstance orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMInstance>(((__FOnStateMachineUpdatedSignature_DelegateParams*)__Parameters)->Instance);
		obj(orCreateUObjectByNativePointer, ((__FOnStateMachineUpdatedSignature_DelegateParams*)__Parameters)->DeltaSeconds);
	}
}
