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
public sealed class CaughtEntity : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __CaughtEntity_DelegateParams
	{
		[FieldOffset(0)]
		public int RoleEntityID;

		[FieldOffset(4)]
		public int CaughtEntityID;

		[FieldOffset(8)]
		public FString CaughtID;

		[FieldOffset(24)]
		public TEnumAsByte<ECaughtResultType> Result;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:CaughtEntity__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__CaughtEntity__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__CaughtEntity__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:CaughtEntity__DelegateSignature");
		}
		return BP_EventManager_C.__CaughtEntity__DelegateSignature_NativeFunctionPtr;
	}

	public CaughtEntity()
	{
	}

	public CaughtEntity(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public CaughtEntity(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, int, string, TEnumAsByte<ECaughtResultType>>) ?? ((Action<int, int, string, TEnumAsByte<ECaughtResultType>>)Delegate.CreateDelegate(typeof(Action<int, int, string, TEnumAsByte<ECaughtResultType>>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, int, string, TEnumAsByte<ECaughtResultType>> Callback)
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

	public void Remove(Action<int, int, string, TEnumAsByte<ECaughtResultType>> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int RoleEntityID, int CaughtEntityID, string CaughtID, ECaughtResultType Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		__CaughtEntity_DelegateParams* ptr = (__CaughtEntity_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->RoleEntityID = RoleEntityID;
		ptr->CaughtEntityID = CaughtEntityID;
		FString.CopyFrom((void*)(&ptr->CaughtID), CaughtID);
		Unsafe.Write(&ptr->Result, TEnumAsByte<ECaughtResultType>.op_Implicit(Result));
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(BP_EventManager_C.__CaughtEntity__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, int, string, TEnumAsByte<ECaughtResultType>>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg3: FString.ToString((void*)(&((__CaughtEntity_DelegateParams*)__Parameters)->CaughtID)), arg1: ((__CaughtEntity_DelegateParams*)__Parameters)->RoleEntityID, arg2: ((__CaughtEntity_DelegateParams*)__Parameters)->CaughtEntityID, arg4: ((__CaughtEntity_DelegateParams*)__Parameters)->Result);
	}
}
