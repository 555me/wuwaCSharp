using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FComponentHitSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 184)]
	private ref struct __FComponentHitSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint HitComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public FVector NormalImpulse;

		[FieldOffset(36)]
		public byte Hit;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ComponentHitSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnComponentHit;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ComponentHitSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FComponentHitSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UPrimitiveComponent, AActor, UPrimitiveComponent, FVector, FHitResult>) ?? ((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, FVector, FHitResult>)Delegate.CreateDelegate(typeof(Action<UPrimitiveComponent, AActor, UPrimitiveComponent, FVector, FHitResult>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UPrimitiveComponent?, AActor?, UPrimitiveComponent?, FVector, FHitResult> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<UPrimitiveComponent?, AActor?, UPrimitiveComponent?, FVector, FHitResult> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UPrimitiveComponent? HitComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, FVector NormalImpulse, in FHitResult? Hit)
	{
		__FComponentHitSignature_DelegateParams* ptr = (__FComponentHitSignature_DelegateParams*)(((long)stackalloc byte[199] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->HitComponent = HitComponent?.NativePtr ?? IntPtr.Zero;
		ptr->OtherActor = OtherActor?.NativePtr ?? IntPtr.Zero;
		ptr->OtherComp = OtherComp?.NativePtr ?? IntPtr.Zero;
		ptr->NormalImpulse = NormalImpulse;
		if (Hit != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->Hit), Hit.NativePtr);
		}
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<UPrimitiveComponent, AActor, UPrimitiveComponent, FVector, FHitResult>) ?? throw new ArgumentException(target?.GetType().ToString()))(BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentHitSignature_DelegateParams*)__Parameters)->HitComponent), BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FComponentHitSignature_DelegateParams*)__Parameters)->OtherActor), BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentHitSignature_DelegateParams*)__Parameters)->OtherComp), arg5: new FHitResult((nint)(&((__FComponentHitSignature_DelegateParams*)__Parameters)->Hit), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg4: ((__FComponentHitSignature_DelegateParams*)__Parameters)->NormalImpulse);
	}
}
