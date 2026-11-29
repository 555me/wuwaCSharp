using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FUIBaseActorPreDestroyedSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FUIBaseActorPreDestroyedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint DestroyedActor;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.UIBaseActorPreDestroyedSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnPreDestroyed;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.UIBaseActorPreDestroyedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FUIBaseActorPreDestroyedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor>) ?? ((Action<AActor>)Delegate.CreateDelegate(typeof(Action<AActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<AActor?> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? DestroyedActor)
	{
		__FUIBaseActorPreDestroyedSignature_DelegateParams* ptr = (__FUIBaseActorPreDestroyedSignature_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->DestroyedActor = DestroyedActor?.NativePtr ?? IntPtr.Zero;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor> obj = (target as Action<AActor>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FUIBaseActorPreDestroyedSignature_DelegateParams*)__Parameters)->DestroyedActor);
		obj(orCreateUObjectByNativePointer);
	}
}
