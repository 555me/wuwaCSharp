using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FComponentWakeSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FComponentWakeSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint WakingComponent;

		[FieldOffset(8)]
		public FName BoneName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ComponentWakeSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnComponentWake;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ComponentWakeSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FComponentWakeSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UPrimitiveComponent, FName>) ?? ((Action<UPrimitiveComponent, FName>)Delegate.CreateDelegate(typeof(Action<UPrimitiveComponent, FName>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UPrimitiveComponent?, FName> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<UPrimitiveComponent?, FName> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UPrimitiveComponent? WakingComponent, FName BoneName)
	{
		__FComponentWakeSignature_DelegateParams* ptr = (__FComponentWakeSignature_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->WakingComponent = WakingComponent?.NativePtr ?? IntPtr.Zero;
		ptr->BoneName = BoneName;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UPrimitiveComponent, FName> obj = (target as Action<UPrimitiveComponent, FName>) ?? throw new ArgumentException(target?.GetType().ToString());
		UPrimitiveComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentWakeSignature_DelegateParams*)__Parameters)->WakingComponent);
		obj(orCreateUObjectByNativePointer, ((__FComponentWakeSignature_DelegateParams*)__Parameters)->BoneName);
	}
}
