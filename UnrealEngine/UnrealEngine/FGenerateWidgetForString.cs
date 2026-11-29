using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGenerateWidgetForString : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FGenerateWidgetForString_DelegateParams
	{
		[FieldOffset(0)]
		public FString Item;

		[FieldOffset(16)]
		public nint __Result;
	}

	public const string __ObjectPath = "/Script/UMG.Widget:GenerateWidgetForString__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UWidget.__GenerateWidgetForString__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UWidget.__GenerateWidgetForString__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.Widget:GenerateWidgetForString__DelegateSignature");
		}
		return UWidget.__GenerateWidgetForString__DelegateSignature_NativeFunctionPtr;
	}

	public FGenerateWidgetForString()
	{
	}

	public FGenerateWidgetForString(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGenerateWidgetForString(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<string, UWidget>) ?? ((Func<string, UWidget>)Delegate.CreateDelegate(typeof(Func<string, UWidget>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<string, UWidget?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UWidget? Execute(string Item)
	{
		__FGenerateWidgetForString_DelegateParams* ptr = (__FGenerateWidgetForString_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->Item, Item);
		ExecuteInternal(ptr);
		UWidget? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UWidget>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UWidget.__GenerateWidgetForString__DelegateSignature_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<string, UWidget> obj = (target as Func<string, UWidget>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FGenerateWidgetForString_DelegateParams*)__Parameters)->Item);
		((__FGenerateWidgetForString_DelegateParams*)__Parameters)->__Result = obj(arg)?.NativePtr ?? IntPtr.Zero;
	}
}
