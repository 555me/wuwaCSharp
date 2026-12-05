using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FComponentSleepSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FComponentSleepSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint SleepingComponent;

		[FieldOffset(8)]
		public FName BoneName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ComponentSleepSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnComponentSleep;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ComponentSleepSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FComponentSleepSignature(nint NativePtr, UnrealObject? MemoryOwner)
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
	public unsafe void Broadcast(UPrimitiveComponent? SleepingComponent, FName BoneName)
	{
		__FComponentSleepSignature_DelegateParams* ptr = (__FComponentSleepSignature_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SleepingComponent = SleepingComponent?.NativePtr ?? IntPtr.Zero;
		ptr->BoneName = BoneName;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UPrimitiveComponent, FName> obj = (target as Action<UPrimitiveComponent, FName>) ?? throw new ArgumentException(target?.GetType().ToString());
		UPrimitiveComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentSleepSignature_DelegateParams*)__Parameters)->SleepingComponent);
		obj(orCreateUObjectByNativePointer, ((__FComponentSleepSignature_DelegateParams*)__Parameters)->BoneName);
	}
}
