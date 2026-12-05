using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FComponentBeginOverlapBlockSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 184)]
	private ref struct __FComponentBeginOverlapBlockSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;

		[FieldOffset(28)]
		public bool bFromSweep;

		[FieldOffset(32)]
		public byte SweepResult;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ComponentBeginOverlapBlockSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnComponentBeginOverlapBlock;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ComponentBeginOverlapBlockSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FComponentBeginOverlapBlockSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>) ?? ((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)Delegate.CreateDelegate(typeof(Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UPrimitiveComponent?, AActor?, UPrimitiveComponent?, int, bool, FHitResult> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<UPrimitiveComponent?, AActor?, UPrimitiveComponent?, int, bool, FHitResult> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		__FComponentBeginOverlapBlockSignature_DelegateParams* ptr = (__FComponentBeginOverlapBlockSignature_DelegateParams*)(((long)stackalloc byte[199] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->OverlappedComponent = OverlappedComponent?.NativePtr ?? IntPtr.Zero;
		ptr->OtherActor = OtherActor?.NativePtr ?? IntPtr.Zero;
		ptr->OtherComp = OtherComp?.NativePtr ?? IntPtr.Zero;
		ptr->OtherBodyIndex = OtherBodyIndex;
		ptr->bFromSweep = bFromSweep;
		if (SweepResult != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->SweepResult), SweepResult.NativePtr);
		}
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>) ?? throw new ArgumentException(target?.GetType().ToString()))(BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentBeginOverlapBlockSignature_DelegateParams*)__Parameters)->OverlappedComponent), BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FComponentBeginOverlapBlockSignature_DelegateParams*)__Parameters)->OtherActor), BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentBeginOverlapBlockSignature_DelegateParams*)__Parameters)->OtherComp), arg6: new FHitResult((nint)(&((__FComponentBeginOverlapBlockSignature_DelegateParams*)__Parameters)->SweepResult), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg4: ((__FComponentBeginOverlapBlockSignature_DelegateParams*)__Parameters)->OtherBodyIndex, arg5: ((__FComponentBeginOverlapBlockSignature_DelegateParams*)__Parameters)->bFromSweep);
	}
}
