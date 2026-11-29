using UnrealEngine;
using UnrealEngine.Utils;

public class __AudioVisualizationInstanceBase_InheritProxy : AudioVisualizationInstanceBase
{
	public __AudioVisualizationInstanceBase_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(AudioVisualizationInstanceBase.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __AudioVisualizationInstanceBase_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_StartInternal_Implementation()
	{
		StartInternal_Implementation();
	}

	protected override void __CPPCALL_EndInternal_Implementation()
	{
		EndInternal_Implementation();
	}

	protected unsafe override void __CPPCALL_CallBackInternal_Implementation(__CallBackInternal_FunctionParams* __Params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UAkCallbackInfo orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkCallbackInfo>(__Params->callbackInfo);
		EAkCallbackType callbackType = (EAkCallbackType)__Params->callbackType;
		string state = FString.ToString((void*)(&__Params->state));
		CallBackInternal_Implementation(orCreateUObjectByNativePointer, callbackType, state);
	}

	protected override void __CPPCALL_MidiBpm_Implementation()
	{
		MidiBpm_Implementation();
	}

	protected unsafe override void __CPPCALL_MidiC3On_Implementation(__MidiC3On_FunctionParams* __Params)
	{
		MidiC3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiCs3On_Implementation(__MidiCs3On_FunctionParams* __Params)
	{
		MidiCs3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiD3On_Implementation(__MidiD3On_FunctionParams* __Params)
	{
		MidiD3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiDs3On_Implementation(__MidiDs3On_FunctionParams* __Params)
	{
		MidiDs3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiE3On_Implementation(__MidiE3On_FunctionParams* __Params)
	{
		MidiE3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiF3On_Implementation(__MidiF3On_FunctionParams* __Params)
	{
		MidiF3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiFs3On_Implementation(__MidiFs3On_FunctionParams* __Params)
	{
		MidiFs3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiG3On_Implementation(__MidiG3On_FunctionParams* __Params)
	{
		MidiG3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiGs3On_Implementation(__MidiGs3On_FunctionParams* __Params)
	{
		MidiGs3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiA3On_Implementation(__MidiA3On_FunctionParams* __Params)
	{
		MidiA3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiAs3On_Implementation(__MidiAs3On_FunctionParams* __Params)
	{
		MidiAs3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiB3On_Implementation(__MidiB3On_FunctionParams* __Params)
	{
		MidiB3On_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiC3Off_Implementation(__MidiC3Off_FunctionParams* __Params)
	{
		MidiC3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiCs3Off_Implementation(__MidiCs3Off_FunctionParams* __Params)
	{
		MidiCs3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiD3Off_Implementation(__MidiD3Off_FunctionParams* __Params)
	{
		MidiD3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiDs3Off_Implementation(__MidiDs3Off_FunctionParams* __Params)
	{
		MidiDs3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiE3Off_Implementation(__MidiE3Off_FunctionParams* __Params)
	{
		MidiE3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiF3Off_Implementation(__MidiF3Off_FunctionParams* __Params)
	{
		MidiF3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiFs3Off_Implementation(__MidiFs3Off_FunctionParams* __Params)
	{
		MidiFs3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiG3Off_Implementation(__MidiG3Off_FunctionParams* __Params)
	{
		MidiG3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiGs3Off_Implementation(__MidiGs3Off_FunctionParams* __Params)
	{
		MidiGs3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiA3Off_Implementation(__MidiA3Off_FunctionParams* __Params)
	{
		MidiA3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiAs3Off_Implementation(__MidiAs3Off_FunctionParams* __Params)
	{
		MidiAs3Off_Implementation(__Params->velocity);
	}

	protected unsafe override void __CPPCALL_MidiB3Off_Implementation(__MidiB3Off_FunctionParams* __Params)
	{
		MidiB3Off_Implementation(__Params->velocity);
	}
}
