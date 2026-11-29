using UnrealEngine;
using UnrealEngine.Utils;

public class __TsTransitionWorldPartitionTriggerVolume_InheritProxy : TsTransitionWorldPartitionTriggerVolume
{
	public __TsTransitionWorldPartitionTriggerVolume_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsTransitionWorldPartitionTriggerVolume.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsTransitionWorldPartitionTriggerVolume_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_SetMatForActivatingDataLayers_Implementation(__SetMatForActivatingDataLayers_FunctionParams* __Params)
	{
		UKuroSceneMatModifyDataAsset orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroSceneMatModifyDataAsset>(__Params->asset);
		SetMatForActivatingDataLayers_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_WasMatForActivatingDataLayersSet_Implementation(__WasMatForActivatingDataLayersSet_FunctionParams* __Params)
	{
		__Params->__Result = WasMatForActivatingDataLayersSet_Implementation();
	}

	protected unsafe override void __CPPCALL_SetMatForDeactivatingDataLayers_Implementation(__SetMatForDeactivatingDataLayers_FunctionParams* __Params)
	{
		UKuroSceneMatModifyDataAsset orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroSceneMatModifyDataAsset>(__Params->asset);
		SetMatForDeactivatingDataLayers_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_WasMatForDeactivatingDataLayersSet_Implementation(__WasMatForDeactivatingDataLayersSet_FunctionParams* __Params)
	{
		__Params->__Result = WasMatForDeactivatingDataLayersSet_Implementation();
	}

	protected unsafe override void __CPPCALL_SetSeqForSourceIn_Implementation(__SetSeqForSourceIn_FunctionParams* __Params)
	{
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->asset);
		string beforeModifyMatMark = FString.ToString((void*)(&__Params->beforeModifyMatMark));
		SetSeqForSourceIn_Implementation(orCreateUObjectByNativePointer, beforeModifyMatMark);
	}

	protected unsafe override void __CPPCALL_WasSeqForSourceInSet_Implementation(__WasSeqForSourceInSet_FunctionParams* __Params)
	{
		__Params->__Result = WasSeqForSourceInSet_Implementation();
	}

	protected unsafe override void __CPPCALL_SetSeqForSourceOut_Implementation(__SetSeqForSourceOut_FunctionParams* __Params)
	{
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->asset);
		string beforeModifyMatMark = FString.ToString((void*)(&__Params->beforeModifyMatMark));
		SetSeqForSourceOut_Implementation(orCreateUObjectByNativePointer, beforeModifyMatMark);
	}

	protected unsafe override void __CPPCALL_WasSeqForSourceOutSet_Implementation(__WasSeqForSourceOutSet_FunctionParams* __Params)
	{
		__Params->__Result = WasSeqForSourceOutSet_Implementation();
	}

	protected override void __CPPCALL_OnStateChanged_Implementation()
	{
		base.OnStateChanged_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		ReceiveEndPlay_Implementation(endPlayReason);
	}
}
