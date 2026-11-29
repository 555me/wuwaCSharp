using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.MulticastSparseDelegate)]
public sealed class FComponentOnInputTouchBeginSignature : FSparseDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FComponentOnInputTouchBeginSignature_DelegateParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;

		[FieldOffset(8)]
		public nint TouchedComponent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.ComponentOnInputTouchBeginSignature__DelegateSignature";

	private static int RegisterId;

	public override FName DelegateName => FNameStatic.OnInputTouchBegin;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.ComponentOnInputTouchBeginSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FComponentOnInputTouchBeginSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<TEnumAsByte<ETouchIndex>, UPrimitiveComponent>) ?? ((Action<TEnumAsByte<ETouchIndex>, UPrimitiveComponent>)Delegate.CreateDelegate(typeof(Action<TEnumAsByte<ETouchIndex>, UPrimitiveComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<TEnumAsByte<ETouchIndex>, UPrimitiveComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(DelegateName, Callback, RegisterId);
	}

	public void Remove(Action<TEnumAsByte<ETouchIndex>, UPrimitiveComponent?> Callback)
	{
		Remove(DelegateName, Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ETouchIndex FingerIndex, UPrimitiveComponent? TouchedComponent)
	{
		__FComponentOnInputTouchBeginSignature_DelegateParams* ptr = (__FComponentOnInputTouchBeginSignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->FingerIndex = FingerIndex;
		ptr->TouchedComponent = TouchedComponent?.NativePtr ?? IntPtr.Zero;
		FSparseDelegate.BroadcastInternal(GetOwner().NativePtr, DelegateName, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<TEnumAsByte<ETouchIndex>, UPrimitiveComponent>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__FComponentOnInputTouchBeginSignature_DelegateParams*)__Parameters)->TouchedComponent), arg1: ((__FComponentOnInputTouchBeginSignature_DelegateParams*)__Parameters)->FingerIndex);
	}
}
