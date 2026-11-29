using UnrealEngine;
using UnrealEngine.Utils;

public class __TsCharacterController_InheritProxy : TsCharacterController
{
	public __TsCharacterController_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsCharacterController.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsCharacterController_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected override void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		base.ReceiveDestroyed_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceivePossess_Implementation(__ReceivePossess_FunctionParams* __Params)
	{
		APawn orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceivePossess_FunctionParams)__Params).PossessedPawn);
		base.ReceivePossess_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_ReceiveUnPossess_Implementation(__ReceiveUnPossess_FunctionParams* __Params)
	{
		APawn orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveUnPossess_FunctionParams)__Params).UnpossessedPawn);
		base.ReceiveUnPossess_Implementation(orCreateUObjectByNativePointer);
	}

	protected override void __CPPCALL_OnSetupInputComponent_Implementation()
	{
		OnSetupInputComponent_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceivePreProcessInput_Implementation(__ReceivePreProcessInput_FunctionParams* __Params)
	{
		base.ReceivePreProcessInput_Implementation(((__ReceivePreProcessInput_FunctionParams)__Params).DeltaTime, ((__ReceivePreProcessInput_FunctionParams)__Params).bGamePaused);
	}

	protected unsafe override void __CPPCALL_ReceivePostProcessInput_Implementation(__ReceivePostProcessInput_FunctionParams* __Params)
	{
		base.ReceivePostProcessInput_Implementation(((__ReceivePostProcessInput_FunctionParams)__Params).DeltaTime, ((__ReceivePostProcessInput_FunctionParams)__Params).bGamePaused);
	}

	protected override void __CPPCALL_OnSetUiRootActive_Implementation()
	{
		OnSetUiRootActive_Implementation();
	}

	protected override void __CPPCALL_OnSetUiRootDeactivate_Implementation()
	{
		OnSetUiRootDeactivate_Implementation();
	}
}
