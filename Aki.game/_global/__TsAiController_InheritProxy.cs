using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Monster.Common;
using UnrealEngine;
using UnrealEngine.Utils;

public class __TsAiController_InheritProxy : TsAiController
{
	public __TsAiController_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsAiController.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsAiController_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_ReceiveUnPossess_Implementation(__ReceiveUnPossess_FunctionParams* __Params)
	{
		APawn orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveUnPossess_FunctionParams)__Params).UnpossessedPawn);
		base.ReceiveUnPossess_Implementation(orCreateUObjectByNativePointer);
	}

	protected override void __CPPCALL_OnStart_Implementation()
	{
		OnStart_Implementation();
	}

	protected override void __CPPCALL_获取控制权时_Implementation()
	{
		获取控制权时_Implementation();
	}

	protected unsafe override void __CPPCALL_状态切换时_Implementation(__状态切换时_FunctionParams* __Params)
	{
		ECharacterState oldState = (ECharacterState)__Params->oldState;
		ECharacterState newState = (ECharacterState)__Params->newState;
		状态切换时_Implementation(oldState, newState, __Params->isAutonomousProxy);
	}

	protected unsafe override void __CPPCALL_渲染状态改变时_Implementation(__渲染状态改变时_FunctionParams* __Params)
	{
		渲染状态改变时_Implementation(__Params->wasRendered);
	}

	protected unsafe override void __CPPCALL_AddComplicatedEventBinder_Implementation(__AddComplicatedEventBinder_FunctionParams* __Params)
	{
		SAiConditions conditions = new SAiConditions((nint)(&__Params->conditions), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		AddComplicatedEventBinder_Implementation(conditions, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_AddSceneItemDestroyEventBinder_Implementation(__AddSceneItemDestroyEventBinder_FunctionParams* __Params)
	{
		UKuroActorEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroActorEventBinder>(__Params->eventBinder);
		AddSceneItemDestroyEventBinder_Implementation(__Params->distance, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_AddLevelVarBoolEventBinder_Implementation(__AddLevelVarBoolEventBinder_FunctionParams* __Params)
	{
		SAiLevelVar levelVar = new SAiLevelVar((nint)(&__Params->levelVar), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		AddLevelVarBoolEventBinder_Implementation(levelVar, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_AddLevelVarIntEventBinder_Implementation(__AddLevelVarIntEventBinder_FunctionParams* __Params)
	{
		SAiLevelVar levelVar = new SAiLevelVar((nint)(&__Params->levelVar), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UKuroIntEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroIntEventBinder>(__Params->eventBinder);
		AddLevelVarIntEventBinder_Implementation(levelVar, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_AddHateEventBinder_Implementation(__AddHateEventBinder_FunctionParams* __Params)
	{
		UKuroPerceptionEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroPerceptionEventBinder>(__Params->handler);
		AddHateEventBinder_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_AddPerceptionEventBinder_Implementation(__AddPerceptionEventBinder_FunctionParams* __Params)
	{
		UKuroPerceptionEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroPerceptionEventBinder>(__Params->handler);
		AddPerceptionEventBinder_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_SetPerceptionEventState_Implementation(__SetPerceptionEventState_FunctionParams* __Params)
	{
		SetPerceptionEventState_Implementation(__Params->includeFriend, __Params->includeEnemy, __Params->includeNeutral);
	}

	protected unsafe override void __CPPCALL_AddHateOutRangeEventBinder_Implementation(__AddHateOutRangeEventBinder_FunctionParams* __Params)
	{
		UKuroPerceptionEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroPerceptionEventBinder>(__Params->handler);
		AddHateOutRangeEventBinder_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_ActivateSkillGroup_Implementation(__ActivateSkillGroup_FunctionParams* __Params)
	{
		ActivateSkillGroup_Implementation(__Params->skillGroupIndex, __Params->activate);
	}

	protected unsafe override void __CPPCALL_AddSkillCd_Implementation(__AddSkillCd_FunctionParams* __Params)
	{
		AddSkillCd_Implementation(__Params->skillInfoId, __Params->cdAdd);
	}

	protected unsafe override void __CPPCALL_AicApplyBuff_Implementation(__AicApplyBuff_FunctionParams* __Params)
	{
		AicApplyBuff_Implementation(__Params->buffId);
	}

	protected unsafe override void __CPPCALL_AicApplyBuffToTarget_Implementation(__AicApplyBuffToTarget_FunctionParams* __Params)
	{
		AicApplyBuffToTarget_Implementation(__Params->targetId, __Params->buffId);
	}

	protected unsafe override void __CPPCALL_AicRemoveBuff_Implementation(__AicRemoveBuff_FunctionParams* __Params)
	{
		AicRemoveBuff_Implementation(__Params->buffId);
	}

	protected unsafe override void __CPPCALL_AicAddTag_Implementation(__AicAddTag_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AicAddTag_Implementation(__Params->tag);
	}

	protected unsafe override void __CPPCALL_AicRemoveTag_Implementation(__AicRemoveTag_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AicRemoveTag_Implementation(__Params->tag);
	}

	protected unsafe override void __CPPCALL_SetBattleWanderTime_Implementation(__SetBattleWanderTime_FunctionParams* __Params)
	{
		SetBattleWanderTime_Implementation(__Params->min, __Params->max);
	}

	protected unsafe override void __CPPCALL_SetBattleWanderIndex_Implementation(__SetBattleWanderIndex_FunctionParams* __Params)
	{
		SetBattleWanderIndex_Implementation(__Params->index);
	}

	protected unsafe override void __CPPCALL_AddBattleWanderEndTime_Implementation(__AddBattleWanderEndTime_FunctionParams* __Params)
	{
		AddBattleWanderEndTime_Implementation(__Params->addTime);
	}

	protected unsafe override void __CPPCALL_SetAiSenseEnable_Implementation(__SetAiSenseEnable_FunctionParams* __Params)
	{
		SetAiSenseEnable_Implementation(__Params->index, __Params->enable);
	}

	protected unsafe override void __CPPCALL_AddOrRemoveAiSense_Implementation(__AddOrRemoveAiSense_FunctionParams* __Params)
	{
		AddOrRemoveAiSense_Implementation(__Params->aiSenseId, __Params->add);
	}

	protected unsafe override void __CPPCALL_EnableAiSenseByType_Implementation(__EnableAiSenseByType_FunctionParams* __Params)
	{
		EnableAiSenseByType_Implementation(__Params->type, __Params->enable);
	}

	protected unsafe override void __CPPCALL_SetAiHateConfig_Implementation(__SetAiHateConfig_FunctionParams* __Params)
	{
		string aiHateConfig_Implementation = FString.ToString((void*)(&__Params->configId));
		SetAiHateConfig_Implementation(aiHateConfig_Implementation);
	}

	protected unsafe override void __CPPCALL_ChangeHatred_Implementation(__ChangeHatred_FunctionParams* __Params)
	{
		ChangeHatred_Implementation(__Params->entityId, __Params->rate, __Params->abs);
	}

	protected unsafe override void __CPPCALL_ClearHatred_Implementation(__ClearHatred_FunctionParams* __Params)
	{
		ClearHatred_Implementation(__Params->entityId);
	}

	protected override void __CPPCALL_BindPlayerDamageEvents_Implementation()
	{
		BindPlayerDamageEvents_Implementation();
	}

	protected unsafe override void __CPPCALL_AddAlertEventBinder_Implementation(__AddAlertEventBinder_FunctionParams* __Params)
	{
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		AddAlertEventBinder_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_SetAiAlertConfig_Implementation(__SetAiAlertConfig_FunctionParams* __Params)
	{
		string aiAlertConfig_Implementation = FString.ToString((void*)(&__Params->configId));
		SetAiAlertConfig_Implementation(aiAlertConfig_Implementation);
	}

	protected unsafe override void __CPPCALL_SetAiEnable_Implementation(__SetAiEnable_FunctionParams* __Params)
	{
		string key = FString.ToString((void*)(&__Params->key));
		SetAiEnable_Implementation(__Params->enable, key);
	}

	protected unsafe override void __CPPCALL_TestChangeAi_Implementation(__TestChangeAi_FunctionParams* __Params)
	{
		string id = FString.ToString((void*)(&__Params->id));
		TestChangeAi_Implementation(id);
	}

	protected unsafe override void __CPPCALL_LogReport_Implementation(__LogReport_FunctionParams* __Params)
	{
		LogReport_Implementation(__Params->logId);
	}

	protected unsafe override void __CPPCALL_逻辑主控_Implementation(__逻辑主控_FunctionParams* __Params)
	{
		__Params->__Result = 逻辑主控_Implementation();
	}

	protected unsafe override void __CPPCALL_移动主控_Implementation(__移动主控_FunctionParams* __Params)
	{
		__Params->__Result = 移动主控_Implementation();
	}

	protected unsafe override void __CPPCALL_检查状态机状态_Implementation(__检查状态机状态_FunctionParams* __Params)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> states = new TArray<string>((nint)(&__Params->states), true, true);
		__Params->__Result = 检查状态机状态_Implementation(ref states);
		if (states != null)
		{
			((UnrealProxyObject)states).CopyTo((nint)(&__Params->states), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe override void __CPPCALL_切换状态机状态_Implementation(__切换状态机状态_FunctionParams* __Params)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> states = new TArray<string>((nint)(&__Params->states), true, true);
		切换状态机状态_Implementation(ref states);
		if (states != null)
		{
			((UnrealProxyObject)states).CopyTo((nint)(&__Params->states), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe override void __CPPCALL_GetCoolDownDone_Implementation(__GetCoolDownDone_FunctionParams* __Params)
	{
		__Params->__Result = GetCoolDownDone_Implementation(__Params->id);
	}

	protected unsafe override void __CPPCALL_GetCoolDownRemainTime_Implementation(__GetCoolDownRemainTime_FunctionParams* __Params)
	{
		__Params->__Result = GetCoolDownRemainTime_Implementation(__Params->id);
	}

	protected unsafe override void __CPPCALL_SetCoolDown_Implementation(__SetCoolDown_FunctionParams* __Params)
	{
		SetCoolDown_Implementation(__Params->id, __Params->cd);
	}

	protected unsafe override void __CPPCALL_InitCooldownEvent_Implementation(__InitCooldownEvent_FunctionParams* __Params)
	{
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		InitCooldownEvent_Implementation(__Params->id, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_StartCooldownTimer_Implementation(__StartCooldownTimer_FunctionParams* __Params)
	{
		StartCooldownTimer_Implementation(__Params->id, __Params->duration);
	}

	protected unsafe override void __CPPCALL_GetDebugStateMachine_Implementation(__GetDebugStateMachine_FunctionParams* __Params)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		TArray<FText> output = new TArray<FText>((nint)(&__Params->output), true, true);
		GetDebugStateMachine_Implementation(ref output);
		if (output != null)
		{
			((UnrealProxyObject)output).CopyTo((nint)(&__Params->output), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe override void __CPPCALL_GetDebugText_Implementation(__GetDebugText_FunctionParams* __Params)
	{
		byte* num = &__Params->__Result;
		FText debugText_Implementation = GetDebugText_Implementation();
		FText.NativeCopy((void*)num, (void*)((debugText_Implementation != null) ? ((UnrealObject)debugText_Implementation).NativePtr : 0), 1);
	}

	protected override void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		base.ReceiveDestroyed_Implementation();
	}
}
