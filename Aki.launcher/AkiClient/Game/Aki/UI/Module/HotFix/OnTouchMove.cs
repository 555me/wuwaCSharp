using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Module.HotFix;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class OnTouchMove : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnTouchMove_DelegateParams
	{
		[FieldOffset(0)]
		public int TouchID;

		[FieldOffset(4)]
		public FVector TouchPointPosition;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Module/HotFix/HotFixLGUIEventSystemActor.HotFixLGUIEventSystemActor_C:OnTouchMove__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (HotFixLGUIEventSystemActor_C.__OnTouchMove__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			HotFixLGUIEventSystemActor_C.__OnTouchMove__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Module/HotFix/HotFixLGUIEventSystemActor.HotFixLGUIEventSystemActor_C:OnTouchMove__DelegateSignature");
		}
		return HotFixLGUIEventSystemActor_C.__OnTouchMove__DelegateSignature_NativeFunctionPtr;
	}

	public OnTouchMove()
	{
	}

	public OnTouchMove(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public OnTouchMove(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, FVector>) ?? ((Action<int, FVector>)Delegate.CreateDelegate(typeof(Action<int, FVector>), Callback.Target, Callback.Method)));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe void Add(Action<int, FVector> Callback)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (RegisterId == 0)
		{
			CallbackType val = _003C_003EO._003C0_003E__OnScriptCallback;
			if (val == null)
			{
				CallbackType val2 = OnScriptCallback;
				_003C_003EO._003C0_003E__OnScriptCallback = val2;
				val = val2;
			}
			RegisterId = UnrealScriptDelegate.RegisterDelegate(val);
		}
		((FMulticastScriptDelegate)this).Add((Delegate)Callback, RegisterId);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public void Remove(Action<int, FVector> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe void Broadcast(int TouchID, FVector TouchPointPosition)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__OnTouchMove_DelegateParams* ptr = (__OnTouchMove_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->TouchID = TouchID;
		Unsafe.Write(&ptr->TouchPointPosition, TouchPointPosition);
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	protected unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, FVector>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__OnTouchMove_DelegateParams*)__Parameters)->TouchID, ((__OnTouchMove_DelegateParams*)__Parameters)->TouchPointPosition);
	}
}
