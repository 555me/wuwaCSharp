using UnrealEngine;

public class TsGameBudgetGroupConfig
{
	public readonly FName GroupName;

	public readonly ESignificanceGroup SignificanceGroup;

	public TsGameBudgetGroupConfig(FName groupName, ESignificanceGroup significanceGroup)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GroupName = groupName;
		SignificanceGroup = significanceGroup;
	}

	public TsGameBudgetGroupConfig(TsGameBudgetGroupConfigCache ConfigCache)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GroupName = ConfigCache.GroupName;
		SignificanceGroup = ConfigCache.SignificanceGroup;
	}
}
