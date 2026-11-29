using UnrealEngine;
using UnrealEngine.Utils;

public class __TsBasePlayerController_InheritProxy : TsBasePlayerController
{
	public __TsBasePlayerController_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsBasePlayerController.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsBasePlayerController_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_ReceiveSetupInputComponent_Implementation()
	{
		base.ReceiveSetupInputComponent_Implementation();
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected override void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		base.ReceiveDestroyed_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		base.ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected override void __CPPCALL_OnReceivedPlayer_Implementation()
	{
		base.OnReceivedPlayer_Implementation();
	}

	protected override void __CPPCALL_InitInputHandle_Implementation()
	{
		InitInputHandle_Implementation();
	}

	protected override void __CPPCALL_AddInputBinding_Implementation()
	{
		AddInputBinding_Implementation();
	}

	protected override void __CPPCALL_ClearInputBinding_Implementation()
	{
		ClearInputBinding_Implementation();
	}

	protected override void __CPPCALL_OnSetupInputComponent_Implementation()
	{
		OnSetupInputComponent_Implementation();
	}

	protected override void __CPPCALL_BindTouchHandle_Implementation()
	{
		BindTouchHandle_Implementation();
	}

	protected unsafe override void __CPPCALL_OnTouchBegin_Implementation(__OnTouchBegin_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		ETouchIndex touchIndex = (ETouchIndex)__Params->touchIndex;
		OnTouchBegin_Implementation(touchIndex, __Params->position);
	}

	protected unsafe override void __CPPCALL_OnTouchEnd_Implementation(__OnTouchEnd_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		ETouchIndex touchIndex = (ETouchIndex)__Params->touchIndex;
		OnTouchEnd_Implementation(touchIndex, __Params->position);
	}

	protected unsafe override void __CPPCALL_OnTouchMove_Implementation(__OnTouchMove_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		ETouchIndex touchIndex = (ETouchIndex)__Params->touchIndex;
		OnTouchMove_Implementation(touchIndex, __Params->position);
	}

	protected unsafe override void __CPPCALL_OnPressAnyKey_Implementation(__OnPressAnyKey_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FKey key = new FKey((nint)(&__Params->key), true, true);
		OnPressAnyKey_Implementation(key);
	}

	protected unsafe override void __CPPCALL_OnReleaseAnyKey_Implementation(__OnReleaseAnyKey_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		FKey key = new FKey((nint)(&__Params->key), true, true);
		OnReleaseAnyKey_Implementation(key);
	}

	protected unsafe override void __CPPCALL_RemoveActionHandle_Implementation(__RemoveActionHandle_FunctionParams* __Params)
	{
		string actionName = FString.ToString((void*)(&__Params->actionName));
		RemoveActionHandle_Implementation(actionName);
	}

	protected unsafe override void __CPPCALL_GetActionHandle_Implementation(__GetActionHandle_FunctionParams* __Params)
	{
		string actionName = FString.ToString((void*)(&__Params->actionName));
		nint* num = &__Params->__Result;
		TsActionHandle? actionHandle_Implementation = GetActionHandle_Implementation(actionName);
		*num = ((actionHandle_Implementation != null) ? ((UnrealObject)actionHandle_Implementation).NativePtr : 0);
	}

	protected unsafe override void __CPPCALL_RemoveAxisHandle_Implementation(__RemoveAxisHandle_FunctionParams* __Params)
	{
		string axisName = FString.ToString((void*)(&__Params->axisName));
		RemoveAxisHandle_Implementation(axisName);
	}

	protected unsafe override void __CPPCALL_GetAxisHandle_Implementation(__GetAxisHandle_FunctionParams* __Params)
	{
		string actionName = FString.ToString((void*)(&__Params->actionName));
		nint* num = &__Params->__Result;
		TsAxisHandle? axisHandle_Implementation = GetAxisHandle_Implementation(actionName);
		*num = ((axisHandle_Implementation != null) ? ((UnrealObject)axisHandle_Implementation).NativePtr : 0);
	}

	protected unsafe override void __CPPCALL_IsInTouch_Implementation(__IsInTouch_FunctionParams* __Params)
	{
		__Params->__Result = IsInTouch_Implementation(__Params->touchId);
	}

	protected unsafe override void __CPPCALL_SetIsPrintKeyName_Implementation(__SetIsPrintKeyName_FunctionParams* __Params)
	{
		SetIsPrintKeyName_Implementation(__Params->bPrintKeyName);
	}
}
