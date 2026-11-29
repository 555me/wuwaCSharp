using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class 当触发对策事件时 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2288)]
	private ref struct __当触发对策事件时_DelegateParams
	{
		[FieldOffset(0)]
		public int 对策事件ID;

		[FieldOffset(8)]
		public byte 受击数据;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:当触发对策事件时__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__当触发对策事件时__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__当触发对策事件时__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:当触发对策事件时__DelegateSignature");
		}
		return BP_EventManager_C.__当触发对策事件时__DelegateSignature_NativeFunctionPtr;
	}

	public 当触发对策事件时()
	{
	}

	public 当触发对策事件时(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public 当触发对策事件时(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, SHitInformation>) ?? ((Action<int, SHitInformation>)Delegate.CreateDelegate(typeof(Action<int, SHitInformation>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, SHitInformation> Callback)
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

	public void Remove(Action<int, SHitInformation> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int 对策事件ID, SHitInformation? 受击数据)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		__当触发对策事件时_DelegateParams* ptr = (__当触发对策事件时_DelegateParams*)(((long)stackalloc byte[2303] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->对策事件ID = 对策事件ID;
		if ((UnrealScriptStructProxy)(object)受击数据 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SHitInformation.StaticStruct(), (nint)(&ptr->受击数据), ((UnrealObject)受击数据).NativePtr, 1, false);
		}
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(BP_EventManager_C.__当触发对策事件时__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, SHitInformation>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new SHitInformation((nint)(&((__当触发对策事件时_DelegateParams*)__Parameters)->受击数据), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__当触发对策事件时_DelegateParams*)__Parameters)->对策事件ID);
	}
}
