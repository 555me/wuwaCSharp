using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FKuroFastCollisionOverlapSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FKuroFastCollisionOverlapSignature_ScriptDelegate(UKuroFastCollisionShapeComponent? OverlappedComponent, in TArray<UObject>? OtherObjects);

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FKuroFastCollisionOverlapSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public byte OtherObjects;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroFastCollision.KuroFastCollisionOverlapSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroFastCollision.KuroFastCollisionOverlapSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroFastCollisionOverlapSignature()
	{
	}

	public FKuroFastCollisionOverlapSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroFastCollisionOverlapSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FKuroFastCollisionOverlapSignature_ScriptDelegate) ?? ((FKuroFastCollisionOverlapSignature_ScriptDelegate)Delegate.CreateDelegate(typeof(FKuroFastCollisionOverlapSignature_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FKuroFastCollisionOverlapSignature_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FKuroFastCollisionOverlapSignature_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UKuroFastCollisionShapeComponent? OverlappedComponent, in TArray<UObject>? OtherObjects)
	{
		__FKuroFastCollisionOverlapSignature_DelegateParams* ptr = (__FKuroFastCollisionOverlapSignature_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->OverlappedComponent = OverlappedComponent?.NativePtr ?? IntPtr.Zero;
		TArray<UObject>? obj = OtherObjects;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OtherObjects));
		}
		BroadcastInternal(ptr);
		OtherObjects?.MoveAssign((nint)(&ptr->OtherObjects));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FKuroFastCollisionOverlapSignature_ScriptDelegate obj = (target as FKuroFastCollisionOverlapSignature_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		UKuroFastCollisionShapeComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroFastCollisionShapeComponent>(((__FKuroFastCollisionOverlapSignature_DelegateParams*)__Parameters)->OverlappedComponent);
		TArray<UObject> OtherObjects = new TArray<UObject>((nint)(&((__FKuroFastCollisionOverlapSignature_DelegateParams*)__Parameters)->OtherObjects), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(orCreateUObjectByNativePointer, in OtherObjects);
		OtherObjects?.CopyTo((nint)(&((__FKuroFastCollisionOverlapSignature_DelegateParams*)__Parameters)->OtherObjects));
	}
}
