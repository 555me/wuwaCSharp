using System;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Interaction.Struct;
using CSharpScript.Game.Module.Interaction;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGeneralBpBridge.LevelGeneralBpBridge_C")]
public class LevelGeneralBpBridge : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 288)]
	protected ref struct __HandleCoditionInteractOption_FunctionParams
	{
		[FieldOffset(0)]
		public byte inInteractOptionConfig;

		[FieldOffset(248)]
		public FString inInteractionConfigId;

		[FieldOffset(264)]
		public float inOptionIndex;

		[FieldOffset(272)]
		public nint inTrigger;

		[FieldOffset(280)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TriggerLevelGeneralEvents_FunctionParams
	{
		[FieldOffset(0)]
		public float inEventGroupId;

		[FieldOffset(8)]
		public nint inTrigger;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __HandleConditionalEventListen_FunctionParams
	{
		[FieldOffset(0)]
		public byte inTargetMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __HandleConditionPush_FunctionParams
	{
		[FieldOffset(0)]
		public int inConditionGroupId;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGeneralBpBridge.LevelGeneralBpBridge_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool HandleCoditionInteractOption(SInteractionOption inInteractOptionConfig, string inInteractionConfigId, float inOptionIndex, AActor inTrigger)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(LevelGeneralBpBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("HandleCoditionInteractOption"), StaticClass(), ref num, ref num2))
		{
			return HandleCoditionInteractOption_Implementation(inInteractOptionConfig, inInteractionConfigId, inOptionIndex, inTrigger);
		}
		__HandleCoditionInteractOption_FunctionParams* ptr = (__HandleCoditionInteractOption_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CopyNativeStruct(SInteractionOption.StaticStruct(), (nint)(&ptr->inInteractOptionConfig), (inInteractOptionConfig != null) ? ((UnrealObject)inInteractOptionConfig).NativePtr : 0, 1, false);
		FString.CopyFrom((void*)(&ptr->inInteractionConfigId), inInteractionConfigId);
		ptr->inOptionIndex = inOptionIndex;
		ptr->inTrigger = ((inTrigger != null) ? ((UnrealObject)inTrigger).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool HandleCoditionInteractOption_Implementation(SInteractionOption inInteractOptionConfig, string inInteractionConfigId, float inOptionIndex, AActor inTrigger)
	{
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void TriggerLevelGeneralEvents(float inEventGroupId, AActor inTrigger)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(LevelGeneralBpBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("TriggerLevelGeneralEvents"), StaticClass(), ref num, ref num2))
		{
			TriggerLevelGeneralEvents_Implementation(inEventGroupId, inTrigger);
			return;
		}
		__TriggerLevelGeneralEvents_FunctionParams* ptr = (__TriggerLevelGeneralEvents_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->inEventGroupId = inEventGroupId;
		ptr->inTrigger = ((inTrigger != null) ? ((UnrealObject)inTrigger).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void TriggerLevelGeneralEvents_Implementation(float inEventGroupId, AActor inTrigger)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void HandleConditionalEventListen(TMap<int, int> inTargetMap)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(LevelGeneralBpBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("HandleConditionalEventListen"), StaticClass(), ref num, ref num2))
		{
			HandleConditionalEventListen_Implementation(inTargetMap);
			return;
		}
		__HandleConditionalEventListen_FunctionParams* ptr = (__HandleConditionalEventListen_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		if (inTargetMap != null)
		{
			((UnrealProxyObject)inTargetMap).CopyTo((nint)(&ptr->inTargetMap), default(UScriptStructStackOnlyPtr));
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void HandleConditionalEventListen_Implementation(TMap<int, int> inTargetMap)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void HandleConditionPush(int inConditionGroupId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(LevelGeneralBpBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("HandleConditionPush"), StaticClass(), ref num, ref num2))
		{
			HandleConditionPush_Implementation(inConditionGroupId);
			return;
		}
		__HandleConditionPush_FunctionParams* ptr = (__HandleConditionPush_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->inConditionGroupId = inConditionGroupId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void HandleConditionPush_Implementation(int inConditionGroupId)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void OpenInteractHints()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(LevelGeneralBpBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OpenInteractHints"), StaticClass(), ref num, ref num2))
		{
			OpenInteractHints_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void OpenInteractHints_Implementation()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		TsInteractionUtils.OpenInteractHintView();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void CloseInteractHints()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(LevelGeneralBpBridge) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("CloseInteractHints"), StaticClass(), ref num, ref num2))
		{
			CloseInteractHints_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void CloseInteractHints_Implementation()
	{
		TsInteractionUtils.CloseInteractHintView();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGeneralBpBridge.LevelGeneralBpBridge_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LevelGeneralBpBridge()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LevelGeneralBpBridge(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LevelGeneralBpBridge(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_HandleCoditionInteractOption_Implementation(__HandleCoditionInteractOption_FunctionParams* __Params)
	{
		SInteractionOption inInteractOptionConfig = new SInteractionOption((nint)(&__Params->inInteractOptionConfig), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		string inInteractionConfigId = FString.ToString((void*)(&__Params->inInteractionConfigId));
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inTrigger);
		__Params->__Result = HandleCoditionInteractOption_Implementation(inInteractOptionConfig, inInteractionConfigId, __Params->inOptionIndex, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_TriggerLevelGeneralEvents_Implementation(__TriggerLevelGeneralEvents_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inTrigger);
		TriggerLevelGeneralEvents_Implementation(__Params->inEventGroupId, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_HandleConditionalEventListen_Implementation(__HandleConditionalEventListen_FunctionParams* __Params)
	{
		TMap<int, int> inTargetMap = new TMap<int, int>((nint)(&__Params->inTargetMap), true, true);
		HandleConditionalEventListen_Implementation(inTargetMap);
	}

	protected unsafe virtual void __CPPCALL_HandleConditionPush_Implementation(__HandleConditionPush_FunctionParams* __Params)
	{
		HandleConditionPush_Implementation(__Params->inConditionGroupId);
	}

	protected virtual void __CPPCALL_OpenInteractHints_Implementation()
	{
		OpenInteractHints_Implementation();
	}

	protected virtual void __CPPCALL_CloseInteractHints_Implementation()
	{
		CloseInteractHints_Implementation();
	}
}
