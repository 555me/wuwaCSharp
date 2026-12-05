using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnListItemScrolledIntoViewDynamic : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnListItemScrolledIntoViewDynamic_DelegateParams
	{
		[FieldOffset(0)]
		public nint Item;

		[FieldOffset(8)]
		public nint Widget;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/UMG.OnListItemScrolledIntoViewDynamic__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.OnListItemScrolledIntoViewDynamic__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnListItemScrolledIntoViewDynamic()
	{
	}

	public FOnListItemScrolledIntoViewDynamic(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnListItemScrolledIntoViewDynamic(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UObject, UUserWidget>) ?? ((Action<UObject, UUserWidget>)Delegate.CreateDelegate(typeof(Action<UObject, UUserWidget>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UObject?, UUserWidget?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UObject?, UUserWidget?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UObject? Item, UUserWidget? Widget)
	{
		__FOnListItemScrolledIntoViewDynamic_DelegateParams* ptr = (__FOnListItemScrolledIntoViewDynamic_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Item = Item?.NativePtr ?? IntPtr.Zero;
		ptr->Widget = Widget?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UObject, UUserWidget> obj = (target as Action<UObject, UUserWidget>) ?? throw new ArgumentException(target?.GetType().ToString());
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(((__FOnListItemScrolledIntoViewDynamic_DelegateParams*)__Parameters)->Item);
		UUserWidget orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUserWidget>(((__FOnListItemScrolledIntoViewDynamic_DelegateParams*)__Parameters)->Widget);
		obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
