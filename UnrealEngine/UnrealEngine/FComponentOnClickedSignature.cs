using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FComponentOnClickedSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FComponentOnClickedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint TouchedComponent;

		[FieldOffset(8)]
		public byte ButtonPressed;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ComponentOnClickedSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnClicked;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ComponentOnClickedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FComponentOnClickedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UPrimitiveComponent, FKey>) ?? ((Action<UPrimitiveComponent, FKey>)Delegate.CreateDelegate(typeof(Action<UPrimitiveComponent, FKey>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UPrimitiveComponent?, FKey> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<UPrimitiveComponent?, FKey> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UPrimitiveComponent? TouchedComponent, FKey? ButtonPressed)
	{
		__FComponentOnClickedSignature_DelegateParams* ptr = (__FComponentOnClickedSignature_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->TouchedComponent = TouchedComponent?.NativePtr ?? IntPtr.Zero;
		if (ButtonPressed != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->ButtonPressed), ButtonPressed.NativePtr);
		}
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UPrimitiveComponent, FKey> obj = (target as Action<UPrimitiveComponent, FKey>) ?? throw new ArgumentException(target?.GetType().ToString());
		UPrimitiveComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentOnClickedSignature_DelegateParams*)__Parameters)->TouchedComponent);
		FKey arg = new FKey((nint)(&((__FComponentOnClickedSignature_DelegateParams*)__Parameters)->ButtonPressed), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(orCreateUObjectByNativePointer, arg);
	}
}
