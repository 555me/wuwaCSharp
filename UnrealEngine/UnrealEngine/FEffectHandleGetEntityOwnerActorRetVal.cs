using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FEffectHandleGetEntityOwnerActorRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FEffectHandleGetEntityOwnerActorRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(8)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.EffectHandleGetEntityOwnerActorRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.EffectHandleGetEntityOwnerActorRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FEffectHandleGetEntityOwnerActorRetVal()
	{
	}

	public FEffectHandleGetEntityOwnerActorRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEffectHandleGetEntityOwnerActorRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<int, AActor>) ?? ((Func<int, AActor>)Delegate.CreateDelegate(typeof(Func<int, AActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<int, AActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe AActor? Execute(int EntityId)
	{
		__FEffectHandleGetEntityOwnerActorRetVal_DelegateParams* ptr = (__FEffectHandleGetEntityOwnerActorRetVal_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EntityId = EntityId;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FEffectHandleGetEntityOwnerActorRetVal_DelegateParams*)__Parameters)->__Result = ((target as Func<int, AActor>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FEffectHandleGetEntityOwnerActorRetVal_DelegateParams*)__Parameters)->EntityId)?.NativePtr ?? IntPtr.Zero;
	}
}
