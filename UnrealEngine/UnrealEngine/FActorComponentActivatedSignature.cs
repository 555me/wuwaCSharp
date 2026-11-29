using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FActorComponentActivatedSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FActorComponentActivatedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint Component;

		[FieldOffset(8)]
		public bool bReset;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ActorComponentActivatedSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnComponentActivated;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ActorComponentActivatedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorComponentActivatedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UActorComponent, bool>) ?? ((Action<UActorComponent, bool>)Delegate.CreateDelegate(typeof(Action<UActorComponent, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UActorComponent?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<UActorComponent?, bool> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UActorComponent? Component, bool bReset)
	{
		__FActorComponentActivatedSignature_DelegateParams* ptr = (__FActorComponentActivatedSignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Component = Component?.NativePtr ?? IntPtr.Zero;
		ptr->bReset = bReset;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UActorComponent, bool> obj = (target as Action<UActorComponent, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		UActorComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(((__FActorComponentActivatedSignature_DelegateParams*)__Parameters)->Component);
		obj(orCreateUObjectByNativePointer, ((__FActorComponentActivatedSignature_DelegateParams*)__Parameters)->bReset);
	}
}
