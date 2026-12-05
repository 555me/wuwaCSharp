using UnrealEngine;
using UnrealEngine.Utils;

public class __TsCharacterDebugComponent_InheritProxy : TsCharacterDebugComponent
{
	public __TsCharacterDebugComponent_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(TsCharacterDebugComponent.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __TsCharacterDebugComponent_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_SetMovementDebug_Implementation(__SetMovementDebug_FunctionParams* __Params)
	{
		SetMovementDebug_Implementation(__Params->newDebug);
	}

	protected override void __CPPCALL_ChangeEnterClimbTrace_Implementation()
	{
		ChangeEnterClimbTrace_Implementation();
	}

	protected override void __CPPCALL_ChangeVaultClimbTrace_Implementation()
	{
		ChangeVaultClimbTrace_Implementation();
	}

	protected override void __CPPCALL_ChangeUpArriveClimbTrace_Implementation()
	{
		ChangeUpArriveClimbTrace_Implementation();
	}

	protected override void __CPPCALL_ChangeClimbingTrace_Implementation()
	{
		ChangeClimbingTrace_Implementation();
	}

	protected override void __CPPCALL_ChangeNoTop_Implementation()
	{
		ChangeNoTop_Implementation();
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		base.ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe override void __CPPCALL_ActivateDebugSpeed_Implementation(__ActivateDebugSpeed_FunctionParams* __Params)
	{
		ActivateDebugSpeed_Implementation(__Params->activate);
	}

	protected override void __CPPCALL_DebugDrawActivateArea_Implementation()
	{
		DebugDrawActivateArea_Implementation();
	}

	protected unsafe override void __CPPCALL_SetDebugRiseEnable_Implementation(__SetDebugRiseEnable_FunctionParams* __Params)
	{
		SetDebugRiseEnable_Implementation(__Params->enable);
	}

	protected override void __CPPCALL_DrawDebugPatrolPoints_Implementation()
	{
		DrawDebugPatrolPoints_Implementation();
	}

	protected override void __CPPCALL_DrawErrorNavigationPaths_Implementation()
	{
		DrawErrorNavigationPaths_Implementation();
	}
}
