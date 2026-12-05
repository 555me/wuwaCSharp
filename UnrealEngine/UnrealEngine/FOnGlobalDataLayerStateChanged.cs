using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnGlobalDataLayerStateChanged : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnGlobalDataLayerStateChanged_DelegateParams
	{
		[FieldOffset(0)]
		public FName DataLayerLabel;

		[FieldOffset(12)]
		public EDataLayerState State;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnGlobalDataLayerStateChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnGlobalDataLayerStateChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnGlobalDataLayerStateChanged()
	{
	}

	public FOnGlobalDataLayerStateChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnGlobalDataLayerStateChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FName, EDataLayerState>) ?? ((Action<FName, EDataLayerState>)Delegate.CreateDelegate(typeof(Action<FName, EDataLayerState>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FName, EDataLayerState> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FName, EDataLayerState> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FName DataLayerLabel, EDataLayerState State)
	{
		__FOnGlobalDataLayerStateChanged_DelegateParams* ptr = (__FOnGlobalDataLayerStateChanged_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->DataLayerLabel = DataLayerLabel;
		ptr->State = State;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FName, EDataLayerState>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnGlobalDataLayerStateChanged_DelegateParams*)__Parameters)->DataLayerLabel, ((__FOnGlobalDataLayerStateChanged_DelegateParams*)__Parameters)->State);
	}
}
