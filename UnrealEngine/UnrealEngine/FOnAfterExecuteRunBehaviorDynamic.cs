using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnAfterExecuteRunBehaviorDynamic : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnAfterExecuteRunBehaviorDynamic_DelegateParams
	{
		[FieldOffset(0)]
		public nint OwnerComp;

		[FieldOffset(8)]
		public int NodeId;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroAI.OnAfterExecuteRunBehaviorDynamic__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroAI.OnAfterExecuteRunBehaviorDynamic__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnAfterExecuteRunBehaviorDynamic()
	{
	}

	public FOnAfterExecuteRunBehaviorDynamic(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnAfterExecuteRunBehaviorDynamic(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UBehaviorTreeComponent, int>) ?? ((Action<UBehaviorTreeComponent, int>)Delegate.CreateDelegate(typeof(Action<UBehaviorTreeComponent, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UBehaviorTreeComponent?, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UBehaviorTreeComponent? OwnerComp, int NodeId)
	{
		__FOnAfterExecuteRunBehaviorDynamic_DelegateParams* ptr = (__FOnAfterExecuteRunBehaviorDynamic_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->OwnerComp = OwnerComp?.NativePtr ?? IntPtr.Zero;
		ptr->NodeId = NodeId;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UBehaviorTreeComponent, int> obj = (target as Action<UBehaviorTreeComponent, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		UBehaviorTreeComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UBehaviorTreeComponent>(((__FOnAfterExecuteRunBehaviorDynamic_DelegateParams*)__Parameters)->OwnerComp);
		obj(orCreateUObjectByNativePointer, ((__FOnAfterExecuteRunBehaviorDynamic_DelegateParams*)__Parameters)->NodeId);
	}
}
