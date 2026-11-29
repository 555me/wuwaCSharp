using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnListItemSelectionChangedDynamic : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnListItemSelectionChangedDynamic_DelegateParams
	{
		[FieldOffset(0)]
		public nint Item;

		[FieldOffset(8)]
		public bool bIsSelected;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/UMG.OnListItemSelectionChangedDynamic__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.OnListItemSelectionChangedDynamic__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnListItemSelectionChangedDynamic()
	{
	}

	public FOnListItemSelectionChangedDynamic(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnListItemSelectionChangedDynamic(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UObject, bool>) ?? ((Action<UObject, bool>)Delegate.CreateDelegate(typeof(Action<UObject, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UObject?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UObject?, bool> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UObject? Item, bool bIsSelected)
	{
		__FOnListItemSelectionChangedDynamic_DelegateParams* ptr = (__FOnListItemSelectionChangedDynamic_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Item = Item?.NativePtr ?? IntPtr.Zero;
		ptr->bIsSelected = bIsSelected;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UObject, bool> obj = (target as Action<UObject, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(((__FOnListItemSelectionChangedDynamic_DelegateParams*)__Parameters)->Item);
		obj(orCreateUObjectByNativePointer, ((__FOnListItemSelectionChangedDynamic_DelegateParams*)__Parameters)->bIsSelected);
	}
}
