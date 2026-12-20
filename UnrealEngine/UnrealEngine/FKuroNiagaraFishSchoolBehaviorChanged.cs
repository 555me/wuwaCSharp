using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FKuroNiagaraFishSchoolBehaviorChanged : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	private ref struct __FKuroNiagaraFishSchoolBehaviorChanged_DelegateParams
	{
		[FieldOffset(0)]
		public EKuroNiagaraFishSchoolBehavior OldBehavior;

		[FieldOffset(1)]
		public EKuroNiagaraFishSchoolBehavior NewBehavior;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchoolBehaviorChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchoolBehaviorChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroNiagaraFishSchoolBehaviorChanged()
	{
	}

	public FKuroNiagaraFishSchoolBehaviorChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishSchoolBehaviorChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<EKuroNiagaraFishSchoolBehavior, EKuroNiagaraFishSchoolBehavior>) ?? ((Action<EKuroNiagaraFishSchoolBehavior, EKuroNiagaraFishSchoolBehavior>)Delegate.CreateDelegate(typeof(Action<EKuroNiagaraFishSchoolBehavior, EKuroNiagaraFishSchoolBehavior>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<EKuroNiagaraFishSchoolBehavior, EKuroNiagaraFishSchoolBehavior> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<EKuroNiagaraFishSchoolBehavior, EKuroNiagaraFishSchoolBehavior> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(EKuroNiagaraFishSchoolBehavior OldBehavior, EKuroNiagaraFishSchoolBehavior NewBehavior)
	{
		__FKuroNiagaraFishSchoolBehaviorChanged_DelegateParams* ptr = (__FKuroNiagaraFishSchoolBehaviorChanged_DelegateParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->OldBehavior = OldBehavior;
		ptr->NewBehavior = NewBehavior;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<EKuroNiagaraFishSchoolBehavior, EKuroNiagaraFishSchoolBehavior>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FKuroNiagaraFishSchoolBehaviorChanged_DelegateParams*)__Parameters)->OldBehavior, ((__FKuroNiagaraFishSchoolBehaviorChanged_DelegateParams*)__Parameters)->NewBehavior);
	}
}
