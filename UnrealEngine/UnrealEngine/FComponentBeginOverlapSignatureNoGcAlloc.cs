using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FComponentBeginOverlapSignatureNoGcAlloc : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FComponentBeginOverlapSignatureNoGcAlloc_DelegateParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ComponentBeginOverlapSignatureNoGcAlloc__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnComponentBeginOverlapNoGcAlloc;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ComponentBeginOverlapSignatureNoGcAlloc__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FComponentBeginOverlapSignatureNoGcAlloc(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UPrimitiveComponent, AActor, UPrimitiveComponent>) ?? ((Action<UPrimitiveComponent, AActor, UPrimitiveComponent>)Delegate.CreateDelegate(typeof(Action<UPrimitiveComponent, AActor, UPrimitiveComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UPrimitiveComponent?, AActor?, UPrimitiveComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<UPrimitiveComponent?, AActor?, UPrimitiveComponent?> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp)
	{
		__FComponentBeginOverlapSignatureNoGcAlloc_DelegateParams* ptr = (__FComponentBeginOverlapSignatureNoGcAlloc_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->OverlappedComponent = OverlappedComponent?.NativePtr ?? IntPtr.Zero;
		ptr->OtherActor = OtherActor?.NativePtr ?? IntPtr.Zero;
		ptr->OtherComp = OtherComp?.NativePtr ?? IntPtr.Zero;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UPrimitiveComponent, AActor, UPrimitiveComponent> obj = (target as Action<UPrimitiveComponent, AActor, UPrimitiveComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		UPrimitiveComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentBeginOverlapSignatureNoGcAlloc_DelegateParams*)__Parameters)->OverlappedComponent);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FComponentBeginOverlapSignatureNoGcAlloc_DelegateParams*)__Parameters)->OtherActor);
		UPrimitiveComponent orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentBeginOverlapSignatureNoGcAlloc_DelegateParams*)__Parameters)->OtherComp);
		obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, orCreateUObjectByNativePointer3);
	}
}
