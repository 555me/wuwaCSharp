using UnrealEngine;
using UnrealEngine.Utils;

public class __TsSimpleNpc_InheritProxy : TsSimpleNpc
{
	public __TsSimpleNpc_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsSimpleNpc.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsSimpleNpc_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_EditorInit_Implementation()
	{
		base.EditorInit_Implementation();
	}

	protected unsafe override void __CPPCALL_EditorTick_Implementation(__EditorTick_FunctionParams* __Params)
	{
		base.EditorTick_Implementation(((__EditorTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ReceiveEndPlay_Implementation(__Params->endPlayReason);
	}

	protected override void __CPPCALL_LoadModel_Implementation()
	{
		LoadModel_Implementation();
	}

	protected unsafe override void __CPPCALL_DebugSetNpcDitherValue_Implementation(__DebugSetNpcDitherValue_FunctionParams* __Params)
	{
		DebugSetNpcDitherValue_Implementation(__Params->value);
	}

	protected override void __CPPCALL_SetDefaultCollision_Implementation()
	{
		SetDefaultCollision_Implementation();
	}

	protected override void __CPPCALL_ResetMeshLocation_Implementation()
	{
		ResetMeshLocation_Implementation();
	}

	protected override void __CPPCALL_FindFloor_Implementation()
	{
		FindFloor_Implementation();
	}

	protected unsafe override void __CPPCALL_ShowDialog_Implementation(__ShowDialog_FunctionParams* __Params)
	{
		string text = FString.ToString((void*)(&__Params->text));
		ShowDialog_Implementation(text, __Params->removeSeconds);
	}

	protected override void __CPPCALL_HideDialog_Implementation()
	{
		HideDialog_Implementation();
	}

	protected unsafe override void __CPPCALL_TryPlayMontage_Implementation(__TryPlayMontage_FunctionParams* __Params)
	{
		string montagePath = FString.ToString((void*)(&__Params->montagePath));
		__Params->__Result = TryPlayMontage_Implementation(montagePath);
	}

	protected override void __CPPCALL_StopMontage_Implementation()
	{
		StopMontage_Implementation();
	}
}
