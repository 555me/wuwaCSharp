using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Interaction;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class RequestEntityPlant : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void RequestEntityPlant_ScriptDelegate(EPlantType LauncherType, ref TArray<FVector>? FinalTargetPosition);

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __RequestEntityPlant_DelegateParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPlantType> LauncherType;

		[FieldOffset(8)]
		public byte FinalTargetPosition;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Interaction/BP_PlantLauncher.BP_PlantLauncher_C:RequestEntityPlant__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_PlantLauncher_C.__RequestEntityPlant__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_PlantLauncher_C.__RequestEntityPlant__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Interaction/BP_PlantLauncher.BP_PlantLauncher_C:RequestEntityPlant__DelegateSignature");
		}
		return BP_PlantLauncher_C.__RequestEntityPlant__DelegateSignature_NativeFunctionPtr;
	}

	public RequestEntityPlant()
	{
	}

	public RequestEntityPlant(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public RequestEntityPlant(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as RequestEntityPlant_ScriptDelegate) ?? ((RequestEntityPlant_ScriptDelegate)Delegate.CreateDelegate(typeof(RequestEntityPlant_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(RequestEntityPlant_ScriptDelegate Callback)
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

	public void Remove(RequestEntityPlant_ScriptDelegate Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(EPlantType LauncherType, ref TArray<FVector>? FinalTargetPosition)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		__RequestEntityPlant_DelegateParams* ptr = (__RequestEntityPlant_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		Unsafe.Write(&ptr->LauncherType, TEnumAsByte<EPlantType>.op_Implicit(LauncherType));
		TArray<FVector>? obj = FinalTargetPosition;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector>(obj, (nint)(&ptr->FinalTargetPosition));
		}
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
		TArray<FVector>? obj2 = FinalTargetPosition;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->FinalTargetPosition));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(BP_PlantLauncher_C.__RequestEntityPlant__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		RequestEntityPlant_ScriptDelegate obj = (target as RequestEntityPlant_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FVector> FinalTargetPosition = new TArray<FVector>((nint)(&((__RequestEntityPlant_DelegateParams*)__Parameters)->FinalTargetPosition), true, true);
		obj(TEnumAsByte<EPlantType>.op_Implicit(((__RequestEntityPlant_DelegateParams*)__Parameters)->LauncherType), ref FinalTargetPosition);
		if (FinalTargetPosition != null)
		{
			((UnrealProxyObject)FinalTargetPosition).CopyTo((nint)(&((__RequestEntityPlant_DelegateParams*)__Parameters)->FinalTargetPosition), default(UScriptStructStackOnlyPtr));
		}
	}
}
