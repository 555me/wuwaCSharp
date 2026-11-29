using UnrealEngine;
using UnrealEngine.Utils;

public class __TsServiceAnimalPerception_InheritProxy : TsServiceAnimalPerception
{
	public __TsServiceAnimalPerception_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsServiceAnimalPerception.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsServiceAnimalPerception_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_ReceiveActivationAI_Implementation(__ReceiveActivationAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveActivationAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveActivationAI_FunctionParams)__Params).ControlledPawn);
		base.ReceiveActivationAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe override void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		base.ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
