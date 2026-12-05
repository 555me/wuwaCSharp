using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FActorEndPlaySignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FActorEndPlaySignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ActorEndPlaySignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnEndPlay;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ActorEndPlaySignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorEndPlaySignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor, TEnumAsByte<EEndPlayReason>>) ?? ((Action<AActor, TEnumAsByte<EEndPlayReason>>)Delegate.CreateDelegate(typeof(Action<AActor, TEnumAsByte<EEndPlayReason>>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?, TEnumAsByte<EEndPlayReason>> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<AActor?, TEnumAsByte<EEndPlayReason>> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? Actor, EEndPlayReason EndPlayReason)
	{
		__FActorEndPlaySignature_DelegateParams* ptr = (__FActorEndPlaySignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ptr->EndPlayReason = EndPlayReason;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor, TEnumAsByte<EEndPlayReason>> obj = (target as Action<AActor, TEnumAsByte<EEndPlayReason>>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FActorEndPlaySignature_DelegateParams*)__Parameters)->Actor);
		obj(orCreateUObjectByNativePointer, ((__FActorEndPlaySignature_DelegateParams*)__Parameters)->EndPlayReason);
	}
}
