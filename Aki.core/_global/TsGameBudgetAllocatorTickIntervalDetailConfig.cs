using UnrealEngine;

public class TsGameBudgetAllocatorTickIntervalDetailConfig
{
	public readonly EGameBudgetAllocatorGlobalMode GlobalMode;

	public readonly EGameBudgetAllocatorActorMode ActorMode;

	public readonly uint MaxInterval;

	public readonly uint TickReductionStartSize;

	public readonly uint TickReductionIntervalSize;

	public readonly float TickReductionStartScreenRatio;

	public readonly float TickReductionIntervalScreenRatio;

	public TsGameBudgetAllocatorTickIntervalDetailConfig(EGameBudgetAllocatorGlobalMode globalMode, EGameBudgetAllocatorActorMode actorMode, uint maxInterval, uint tickReductionStartSize, uint tickReductionIntervalSize, float tickReductionStartScreenRatio = 0f, float tickReductionIntervalScreenRatio = 0f)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GlobalMode = globalMode;
		ActorMode = actorMode;
		MaxInterval = maxInterval;
		TickReductionStartSize = tickReductionStartSize;
		TickReductionIntervalSize = tickReductionIntervalSize;
		TickReductionStartScreenRatio = tickReductionStartScreenRatio;
		TickReductionIntervalScreenRatio = tickReductionIntervalScreenRatio;
	}
}
