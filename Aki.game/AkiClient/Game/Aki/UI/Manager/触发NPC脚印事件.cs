using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class 触发NPC脚印事件 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void 触发NPC脚印事件_ScriptDelegate(BP_SceneBattleInteract_C? Config, ref TArray<FKuroNpcFootprintEventData>? FootprintEventData);

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __触发NPC脚印事件_DelegateParams
	{
		[FieldOffset(0)]
		public nint Config;

		[FieldOffset(8)]
		public byte FootprintEventData;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:触发NPC脚印事件__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__触发NPC脚印事件__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__触发NPC脚印事件__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:触发NPC脚印事件__DelegateSignature");
		}
		return BP_EventManager_C.__触发NPC脚印事件__DelegateSignature_NativeFunctionPtr;
	}

	public 触发NPC脚印事件()
	{
	}

	public 触发NPC脚印事件(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public 触发NPC脚印事件(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as 触发NPC脚印事件_ScriptDelegate) ?? ((触发NPC脚印事件_ScriptDelegate)Delegate.CreateDelegate(typeof(触发NPC脚印事件_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(触发NPC脚印事件_ScriptDelegate Callback)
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

	public void Remove(触发NPC脚印事件_ScriptDelegate Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(BP_SceneBattleInteract_C? Config, ref TArray<FKuroNpcFootprintEventData>? FootprintEventData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		__触发NPC脚印事件_DelegateParams* ptr = (__触发NPC脚印事件_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		TArray<FKuroNpcFootprintEventData>? obj = FootprintEventData;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FKuroNpcFootprintEventData>(obj, (nint)(&ptr->FootprintEventData));
		}
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
		TArray<FKuroNpcFootprintEventData>? obj2 = FootprintEventData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->FootprintEventData));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(BP_EventManager_C.__触发NPC脚印事件__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		触发NPC脚印事件_ScriptDelegate obj = (target as 触发NPC脚印事件_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		BP_SceneBattleInteract_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_SceneBattleInteract_C>(((__触发NPC脚印事件_DelegateParams*)__Parameters)->Config);
		TArray<FKuroNpcFootprintEventData> FootprintEventData = new TArray<FKuroNpcFootprintEventData>((nint)(&((__触发NPC脚印事件_DelegateParams*)__Parameters)->FootprintEventData), true, true);
		obj(orCreateUObjectByNativePointer, ref FootprintEventData);
		if (FootprintEventData != null)
		{
			((UnrealProxyObject)FootprintEventData).CopyTo((nint)(&((__触发NPC脚印事件_DelegateParams*)__Parameters)->FootprintEventData), default(UScriptStructStackOnlyPtr));
		}
	}
}
