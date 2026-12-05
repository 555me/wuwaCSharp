using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetWidget : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FGetWidget_DelegateParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	public const string __ObjectPath = "/Script/UMG.Widget:GetWidget__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UWidget.__GetWidget__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UWidget.__GetWidget__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.Widget:GetWidget__DelegateSignature");
		}
		return UWidget.__GetWidget__DelegateSignature_NativeFunctionPtr;
	}

	public FGetWidget()
	{
	}

	public FGetWidget(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetWidget(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<UWidget>) ?? ((Func<UWidget>)Delegate.CreateDelegate(typeof(Func<UWidget>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<UWidget?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UWidget? Execute()
	{
		__FGetWidget_DelegateParams* ptr = (__FGetWidget_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWidget>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FGetWidget_DelegateParams*)__Parameters)->__Result = ((target as Func<UWidget>) ?? throw new ArgumentException(target?.GetType().ToString()))()?.NativePtr ?? IntPtr.Zero;
	}
}
