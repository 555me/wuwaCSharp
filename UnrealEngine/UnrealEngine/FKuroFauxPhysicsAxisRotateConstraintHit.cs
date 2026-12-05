using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FKuroFauxPhysicsAxisRotateConstraintHit : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private ref struct __FKuroFauxPhysicsAxisRotateConstraintHit_DelegateParams
	{
		[FieldOffset(0)]
		public float Strength;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroFauxPhysics.KuroFauxPhysicsAxisRotateConstraintHit__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroFauxPhysics.KuroFauxPhysicsAxisRotateConstraintHit__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroFauxPhysicsAxisRotateConstraintHit()
	{
	}

	public FKuroFauxPhysicsAxisRotateConstraintHit(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroFauxPhysicsAxisRotateConstraintHit(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<float>) ?? ((Action<float>)Delegate.CreateDelegate(typeof(Action<float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<float> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(float Strength)
	{
		__FKuroFauxPhysicsAxisRotateConstraintHit_DelegateParams* ptr = (__FKuroFauxPhysicsAxisRotateConstraintHit_DelegateParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Strength = Strength;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FKuroFauxPhysicsAxisRotateConstraintHit_DelegateParams*)__Parameters)->Strength);
	}
}
