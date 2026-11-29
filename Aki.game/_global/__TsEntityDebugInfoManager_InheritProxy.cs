using UnrealEngine;
using UnrealEngine.Utils;

public class __TsEntityDebugInfoManager_InheritProxy : TsEntityDebugInfoManager
{
	public __TsEntityDebugInfoManager_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsEntityDebugInfoManager.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsEntityDebugInfoManager_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_GetDebugEntityNameList_Implementation(__GetDebugEntityNameList_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> debugEntityNameList_Implementation = GetDebugEntityNameList_Implementation();
		if (debugEntityNameList_Implementation != null)
		{
			((UnrealProxyObject)debugEntityNameList_Implementation).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe override void __CPPCALL_GetSelectedEntityId_Implementation(__GetSelectedEntityId_FunctionParams* __Params)
	{
		string label = FString.ToString((void*)(&__Params->label));
		__Params->__Result = GetSelectedEntityId_Implementation(label);
	}

	protected unsafe override void __CPPCALL_GetEntityTimeScale_Implementation(__GetEntityTimeScale_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityTimeScale_Implementation(__Params->entityId);
	}

	protected unsafe override void __CPPCALL_SetEntityTimeScale_Implementation(__SetEntityTimeScale_FunctionParams* __Params)
	{
		SetEntityTimeScale_Implementation(__Params->entityId, __Params->timeScale);
	}

	protected unsafe override void __CPPCALL_GetEntityPbDataId_Implementation(__GetEntityPbDataId_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityPbDataId_Implementation(__Params->entityId);
	}

	protected unsafe override void __CPPCALL_GetInteractionDebugInfos_Implementation(__GetInteractionDebugInfos_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetInteractionDebugInfos_Implementation(__Params->entityId));
	}

	protected unsafe override void __CPPCALL_GetEntityCommonTagDebugString_Implementation(__GetEntityCommonTagDebugString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetEntityCommonTagDebugString_Implementation(__Params->entityId));
	}

	protected unsafe override void __CPPCALL_GetDebugEntityActor_Implementation(__GetDebugEntityActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? debugEntityActor_Implementation = GetDebugEntityActor_Implementation(__Params->entityId);
		*num = ((debugEntityActor_Implementation != null) ? ((UnrealObject)debugEntityActor_Implementation).NativePtr : 0);
	}

	protected unsafe override void __CPPCALL_GetDebugBaseInfo_Implementation(__GetDebugBaseInfo_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetDebugBaseInfo_Implementation(__Params->entityId));
	}

	protected unsafe override void __CPPCALL_GetDebugEntityName_Implementation(__GetDebugEntityName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetDebugEntityName_Implementation(__Params->entityId));
	}
}
