using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FActorComponentDeactivateSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FActorComponentDeactivateSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint Component;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ActorComponentDeactivateSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnComponentDeactivated;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ActorComponentDeactivateSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorComponentDeactivateSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UActorComponent>) ?? ((Action<UActorComponent>)Delegate.CreateDelegate(typeof(Action<UActorComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UActorComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<UActorComponent?> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UActorComponent? Component)
	{
		__FActorComponentDeactivateSignature_DelegateParams* ptr = (__FActorComponentDeactivateSignature_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Component = Component?.NativePtr ?? IntPtr.Zero;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UActorComponent> obj = (target as Action<UActorComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		UActorComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(((__FActorComponentDeactivateSignature_DelegateParams*)__Parameters)->Component);
		obj(orCreateUObjectByNativePointer);
	}
}
