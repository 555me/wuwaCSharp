using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnPawnControllerChanged : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnPawnControllerChanged_DelegateParams
	{
		[FieldOffset(0)]
		public nint Pawn;

		[FieldOffset(8)]
		public nint Controller;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnPawnControllerChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnPawnControllerChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnPawnControllerChanged()
	{
	}

	public FOnPawnControllerChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnPawnControllerChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<APawn, AController>) ?? ((Action<APawn, AController>)Delegate.CreateDelegate(typeof(Action<APawn, AController>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<APawn?, AController?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<APawn?, AController?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(APawn? Pawn, AController? Controller)
	{
		__FOnPawnControllerChanged_DelegateParams* ptr = (__FOnPawnControllerChanged_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Pawn = Pawn?.NativePtr ?? IntPtr.Zero;
		ptr->Controller = Controller?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<APawn, AController> obj = (target as Action<APawn, AController>) ?? throw new ArgumentException(target?.GetType().ToString());
		APawn orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__FOnPawnControllerChanged_DelegateParams*)__Parameters)->Pawn);
		AController orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AController>(((__FOnPawnControllerChanged_DelegateParams*)__Parameters)->Controller);
		obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
