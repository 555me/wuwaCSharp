using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FActorSystemPutRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FActorSystemPutRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public FString Reason;

		[FieldOffset(16)]
		public nint Actor;

		[FieldOffset(24)]
		public bool __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.ActorSystemPutRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.ActorSystemPutRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FActorSystemPutRetVal()
	{
	}

	public FActorSystemPutRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FActorSystemPutRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<string, AActor, bool>) ?? ((Func<string, AActor, bool>)Delegate.CreateDelegate(typeof(Func<string, AActor, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<string, AActor?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe bool Execute(string Reason, AActor? Actor)
	{
		__FActorSystemPutRetVal_DelegateParams* ptr = (__FActorSystemPutRetVal_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->Reason, Reason);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<string, AActor, bool> obj = (target as Func<string, AActor, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FActorSystemPutRetVal_DelegateParams*)__Parameters)->Reason);
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FActorSystemPutRetVal_DelegateParams*)__Parameters)->Actor);
		bool _Result = obj(arg, orCreateUObjectByNativePointer);
		((__FActorSystemPutRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
