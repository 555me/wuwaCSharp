using UnrealEngine;
using UnrealEngine.Utils;

public class __WuYinQuBattleActor_InheritProxy : WuYinQuBattleActor
{
	public __WuYinQuBattleActor_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(WuYinQuBattleActor.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __WuYinQuBattleActor_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected override void __CPPCALL_手动初始化_Implementation()
	{
		手动初始化_Implementation();
	}

	protected override void __CPPCALL_显示Debug线框_Implementation()
	{
		显示Debug线框_Implementation();
	}

	protected override void __CPPCALL_切换到清空状态_Implementation()
	{
		切换到清空状态_Implementation();
	}

	protected override void __CPPCALL_切换到静止状态_Implementation()
	{
		切换到静止状态_Implementation();
	}

	protected override void __CPPCALL_切换到战斗阶段1_Implementation()
	{
		切换到战斗阶段1_Implementation();
	}

	protected override void __CPPCALL_切换到战斗阶段2_Implementation()
	{
		切换到战斗阶段2_Implementation();
	}

	protected override void __CPPCALL_切换到战斗阶段3_Implementation()
	{
		切换到战斗阶段3_Implementation();
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		base.ReceiveEndPlay_Implementation(endPlayReason);
	}
}
