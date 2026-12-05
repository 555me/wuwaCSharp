using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FActorBeginOverlapSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FActorBeginOverlapSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint OverlappedActor;

		[FieldOffset(8)]
		public nint OtherActor;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ActorBeginOverlapSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnActorBeginOverlap;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ActorBeginOverlapSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorBeginOverlapSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor, AActor>) ?? ((Action<AActor, AActor>)Delegate.CreateDelegate(typeof(Action<AActor, AActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?, AActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<AActor?, AActor?> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? OverlappedActor, AActor? OtherActor)
	{
		__FActorBeginOverlapSignature_DelegateParams* ptr = (__FActorBeginOverlapSignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->OverlappedActor = OverlappedActor?.NativePtr ?? IntPtr.Zero;
		ptr->OtherActor = OtherActor?.NativePtr ?? IntPtr.Zero;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor, AActor> obj = (target as Action<AActor, AActor>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FActorBeginOverlapSignature_DelegateParams*)__Parameters)->OverlappedActor);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FActorBeginOverlapSignature_DelegateParams*)__Parameters)->OtherActor);
		obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
