using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Sequence.Manager;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class 演出状态改变时 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __演出状态改变时_DelegateParams
	{
		[FieldOffset(0)]
		public FString PlotId;

		[FieldOffset(16)]
		public TEnumAsByte<EPlotState> State;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:演出状态改变时__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__演出状态改变时__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__演出状态改变时__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:演出状态改变时__DelegateSignature");
		}
		return BP_EventManager_C.__演出状态改变时__DelegateSignature_NativeFunctionPtr;
	}

	public 演出状态改变时()
	{
	}

	public 演出状态改变时(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public 演出状态改变时(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<string, TEnumAsByte<EPlotState>>) ?? ((Action<string, TEnumAsByte<EPlotState>>)Delegate.CreateDelegate(typeof(Action<string, TEnumAsByte<EPlotState>>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<string, TEnumAsByte<EPlotState>> Callback)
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

	public void Remove(Action<string, TEnumAsByte<EPlotState>> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(string PlotId, EPlotState State)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		__演出状态改变时_DelegateParams* ptr = (__演出状态改变时_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->PlotId), PlotId);
		Unsafe.Write(&ptr->State, TEnumAsByte<EPlotState>.op_Implicit(State));
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(BP_EventManager_C.__演出状态改变时__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, TEnumAsByte<EPlotState>> obj = (target as Action<string, TEnumAsByte<EPlotState>>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString((void*)(&((__演出状态改变时_DelegateParams*)__Parameters)->PlotId));
		obj(arg, ((__演出状态改变时_DelegateParams*)__Parameters)->State);
	}
}
