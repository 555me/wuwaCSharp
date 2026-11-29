using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnGlobalDataLayerActivationStateChanged : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnGlobalDataLayerActivationStateChanged_DelegateParams
	{
		[FieldOffset(0)]
		public FName DataLayerLabel;

		[FieldOffset(12)]
		public bool bIsActive;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnGlobalDataLayerActivationStateChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnGlobalDataLayerActivationStateChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnGlobalDataLayerActivationStateChanged()
	{
	}

	public FOnGlobalDataLayerActivationStateChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnGlobalDataLayerActivationStateChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FName, bool>) ?? ((Action<FName, bool>)Delegate.CreateDelegate(typeof(Action<FName, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FName, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FName, bool> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FName DataLayerLabel, bool bIsActive)
	{
		__FOnGlobalDataLayerActivationStateChanged_DelegateParams* ptr = (__FOnGlobalDataLayerActivationStateChanged_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->DataLayerLabel = DataLayerLabel;
		ptr->bIsActive = bIsActive;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FName, bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnGlobalDataLayerActivationStateChanged_DelegateParams*)__Parameters)->DataLayerLabel, ((__FOnGlobalDataLayerActivationStateChanged_DelegateParams*)__Parameters)->bIsActive);
	}
}
