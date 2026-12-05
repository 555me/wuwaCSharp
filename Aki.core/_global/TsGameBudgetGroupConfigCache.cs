using UnrealEngine;

public class TsGameBudgetGroupConfigCache : TsGameBudgetGroupConfig
{
	public uint DefaultDisableActorTickDistance;

	public EDisableActorTickStrategy DefaultDisableActorTickStrategy;

	public readonly FGameBudgetAllocatorGroupConfig ueGroupConfig;

	public TsGameBudgetGroupConfigCache(FGameBudgetAllocatorGroupConfig ueGroupConfig)
		: base(ueGroupConfig.GroupName, ueGroupConfig.SignificanceGroup)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		this.ueGroupConfig = ueGroupConfig;
		DefaultDisableActorTickDistance = ueGroupConfig.DisableActorTickDistance;
		DefaultDisableActorTickStrategy = ueGroupConfig.DisableActorTickStrategy;
	}
}
