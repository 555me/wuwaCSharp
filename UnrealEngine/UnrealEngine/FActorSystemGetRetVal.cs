using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FActorSystemGetRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate AActor? FActorSystemGetRetVal_ScriptDelegate(TSubclassOf<AActor> Class, in FTransformDouble Transform);

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	private ref struct __FActorSystemGetRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public TSubclassOf<AActor> Class;

		[FieldOffset(16)]
		public FTransformDouble Transform;

		[FieldOffset(80)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.ActorSystemGetRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.ActorSystemGetRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorSystemGetRetVal()
	{
	}

	public FActorSystemGetRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FActorSystemGetRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FActorSystemGetRetVal_ScriptDelegate) ?? ((FActorSystemGetRetVal_ScriptDelegate)Delegate.CreateDelegate(typeof(FActorSystemGetRetVal_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FActorSystemGetRetVal_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe AActor? Execute(TSubclassOf<AActor> Class, in FTransformDouble Transform)
	{
		__FActorSystemGetRetVal_DelegateParams* ptr = (__FActorSystemGetRetVal_DelegateParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Class = Class;
		ptr->Transform = Transform;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FActorSystemGetRetVal_DelegateParams*)__Parameters)->__Result = ((target as FActorSystemGetRetVal_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FActorSystemGetRetVal_DelegateParams*)__Parameters)->Class, in ((__FActorSystemGetRetVal_DelegateParams*)__Parameters)->Transform)?.NativePtr ?? IntPtr.Zero;
	}
}
