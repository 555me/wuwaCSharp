using AkiClient.Game.Aki.Data.Interaction.Struct;
using UnrealEngine;
using UnrealEngine.Utils;

public class __LevelGeneralBpBridge_InheritProxy : LevelGeneralBpBridge
{
	public __LevelGeneralBpBridge_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(LevelGeneralBpBridge.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __LevelGeneralBpBridge_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_HandleCoditionInteractOption_Implementation(__HandleCoditionInteractOption_FunctionParams* __Params)
	{
		SInteractionOption inInteractOptionConfig = new SInteractionOption((nint)(&__Params->inInteractOptionConfig), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		string inInteractionConfigId = FString.ToString((void*)(&__Params->inInteractionConfigId));
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inTrigger);
		__Params->__Result = HandleCoditionInteractOption_Implementation(inInteractOptionConfig, inInteractionConfigId, __Params->inOptionIndex, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_TriggerLevelGeneralEvents_Implementation(__TriggerLevelGeneralEvents_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inTrigger);
		TriggerLevelGeneralEvents_Implementation(__Params->inEventGroupId, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_HandleConditionalEventListen_Implementation(__HandleConditionalEventListen_FunctionParams* __Params)
	{
		TMap<int, int> inTargetMap = new TMap<int, int>((nint)(&__Params->inTargetMap), true, true);
		HandleConditionalEventListen_Implementation(inTargetMap);
	}

	protected unsafe override void __CPPCALL_HandleConditionPush_Implementation(__HandleConditionPush_FunctionParams* __Params)
	{
		HandleConditionPush_Implementation(__Params->inConditionGroupId);
	}

	protected override void __CPPCALL_OpenInteractHints_Implementation()
	{
		OpenInteractHints_Implementation();
	}

	protected override void __CPPCALL_CloseInteractHints_Implementation()
	{
		CloseInteractHints_Implementation();
	}
}
