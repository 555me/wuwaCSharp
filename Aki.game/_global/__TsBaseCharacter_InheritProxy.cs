using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using UnrealEngine;
using UnrealEngine.Utils;

public class __TsBaseCharacter_InheritProxy : TsBaseCharacter
{
	public __TsBaseCharacter_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsBaseCharacter.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsBaseCharacter_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_K2_OnMovementModeChanged_Implementation(__K2_OnMovementModeChanged_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		EMovementMode prevMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(((__K2_OnMovementModeChanged_FunctionParams)__Params).PrevMovementMode);
		EMovementMode newMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(((__K2_OnMovementModeChanged_FunctionParams)__Params).NewMovementMode);
		base.K2_OnMovementModeChanged_Implementation(prevMovementMode, newMovementMode, ((__K2_OnMovementModeChanged_FunctionParams)__Params).PrevCustomMode, ((__K2_OnMovementModeChanged_FunctionParams)__Params).NewCustomMode);
	}

	protected unsafe override void __CPPCALL_BindGameplayEnableState_Implementation(__BindGameplayEnableState_FunctionParams* __Params)
	{
		BindGameplayEnableState_Implementation(ref __Params->gameplayEnable);
	}

	protected unsafe override void __CPPCALL_ReceivePossessed_Implementation(__ReceivePossessed_FunctionParams* __Params)
	{
		AController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AController>(((__ReceivePossessed_FunctionParams)__Params).NewController);
		base.ReceivePossessed_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_ReceiveUnpossessed_Implementation(__ReceiveUnpossessed_FunctionParams* __Params)
	{
		AController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AController>(((__ReceiveUnpossessed_FunctionParams)__Params).OldController);
		base.ReceiveUnpossessed_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_GetEntityId_Implementation(__GetEntityId_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityId_Implementation();
	}

	protected override void __CPPCALL_Initialize_Implementation()
	{
		Initialize_Implementation();
	}

	protected unsafe override void __CPPCALL_SetDitherEffect_Implementation(__SetDitherEffect_FunctionParams* __Params)
	{
		ECharacterDitherType ditherType = (ECharacterDitherType)__Params->ditherType;
		SetDitherEffect_Implementation(__Params->dither, ditherType);
	}

	protected unsafe override void __CPPCALL_K2_UpdateCustomMovement_Implementation(__K2_UpdateCustomMovement_FunctionParams* __Params)
	{
		base.K2_UpdateCustomMovement_Implementation(((__K2_UpdateCustomMovement_FunctionParams)__Params).DeltaTime);
	}

	protected unsafe override void __CPPCALL_FightCommand_Implementation(__FightCommand_FunctionParams* __Params)
	{
		FightCommand_Implementation(__Params->isInAir);
	}

	protected override void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		base.ReceiveDestroyed_Implementation();
	}
}
