using UnrealEngine;
using UnrealEngine.Utils;

public class __TsBpFxEffect_InheritProxy : TsBpFxEffect
{
	public __TsBpFxEffect_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsBpFxEffect.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsBpFxEffect_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		base.ReceiveEndPlay_Implementation(__Params->endPlayReason);
	}

	protected override void __CPPCALL_TryRecord_Implementation()
	{
		TryRecord_Implementation();
	}

	protected unsafe override void __CPPCALL_AddAutoFloatTrack_Implementation(__AddAutoFloatTrack_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AddAutoFloatTrack_Implementation(__Params->propertyName);
	}

	protected unsafe override void __CPPCALL_AddAutoVectorTrack_Implementation(__AddAutoVectorTrack_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		base.AddAutoVectorTrack_Implementation(__Params->propertyName);
	}

	protected unsafe override void __CPPCALL_AddAutoObjectTrack_Implementation(__AddAutoObjectTrack_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		base.AddAutoObjectTrack_Implementation(__Params->propertyName);
	}

	protected override void __CPPCALL_OnRecordStart_Implementation()
	{
		base.OnRecordStart_Implementation();
	}

	protected unsafe override void __CPPCALL_OnRecordTick_Implementation(__OnRecordTick_FunctionParams* __Params)
	{
		base.OnRecordTick_Implementation(__Params->deltaSeconds);
	}

	protected override void __CPPCALL_OnRecordStop_Implementation()
	{
		base.OnRecordStop_Implementation();
	}
}
