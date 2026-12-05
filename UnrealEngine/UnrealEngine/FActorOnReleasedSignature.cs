using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FActorOnReleasedSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FActorOnReleasedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint TouchedActor;

		[FieldOffset(8)]
		public byte ButtonReleased;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ActorOnReleasedSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnReleased;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ActorOnReleasedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorOnReleasedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor, FKey>) ?? ((Action<AActor, FKey>)Delegate.CreateDelegate(typeof(Action<AActor, FKey>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?, FKey> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<AActor?, FKey> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? TouchedActor, FKey? ButtonReleased)
	{
		__FActorOnReleasedSignature_DelegateParams* ptr = (__FActorOnReleasedSignature_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->TouchedActor = TouchedActor?.NativePtr ?? IntPtr.Zero;
		if (ButtonReleased != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->ButtonReleased), ButtonReleased.NativePtr);
		}
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor, FKey> obj = (target as Action<AActor, FKey>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FActorOnReleasedSignature_DelegateParams*)__Parameters)->TouchedActor);
		FKey arg = new FKey((nint)(&((__FActorOnReleasedSignature_DelegateParams*)__Parameters)->ButtonReleased), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(orCreateUObjectByNativePointer, arg);
	}
}
