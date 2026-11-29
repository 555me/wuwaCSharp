using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FActorHitSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 176)]
	private ref struct __FActorHitSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint SelfActor;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public FVector NormalImpulse;

		[FieldOffset(28)]
		public byte Hit;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ActorHitSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnActorHit;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ActorHitSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorHitSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor, AActor, FVector, FHitResult>) ?? ((Action<AActor, AActor, FVector, FHitResult>)Delegate.CreateDelegate(typeof(Action<AActor, AActor, FVector, FHitResult>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?, AActor?, FVector, FHitResult> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<AActor?, AActor?, FVector, FHitResult> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? SelfActor, AActor? OtherActor, FVector NormalImpulse, in FHitResult? Hit)
	{
		__FActorHitSignature_DelegateParams* ptr = (__FActorHitSignature_DelegateParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SelfActor = SelfActor?.NativePtr ?? IntPtr.Zero;
		ptr->OtherActor = OtherActor?.NativePtr ?? IntPtr.Zero;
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
		((target as Action<AActor, AActor, FVector, FHitResult>) ?? throw new ArgumentException(target?.GetType().ToString()))(BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FActorHitSignature_DelegateParams*)__Parameters)->SelfActor), BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FActorHitSignature_DelegateParams*)__Parameters)->OtherActor), arg4: new FHitResult((nint)(&((__FActorHitSignature_DelegateParams*)__Parameters)->Hit), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg3: ((__FActorHitSignature_DelegateParams*)__Parameters)->NormalImpulse);
	}
}
