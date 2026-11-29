using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiPlanLevel
{
	public List<LevelAiPlanStep> Steps = new List<LevelAiPlanStep>();

	public SubNodesInfo RootSubNodesInfo;

	public LevelAiPlanStepId ParentStepId;

	public LevelAiWorldState WorldStateAtLevelStart;

	public int Cost;

	public LevelAiPlanLevel(LevelAiWorldState worldStateAtLevelStart, LevelAiPlanStepId? parentStepId = null)
	{
		WorldStateAtLevelStart = worldStateAtLevelStart;
		RootSubNodesInfo = new SubNodesInfo();
		ParentStepId = new LevelAiPlanStepId();
		if (parentStepId != null)
		{
			ParentStepId.CopyFrom(parentStepId);
		}
		else
		{
			ParentStepId.CopyFrom(LevelAiPlanStepId.None);
		}
		Cost = 0;
	}

	public LevelAiPlanLevel MakeCopy()
	{
		LevelAiPlanLevel levelAiPlanLevel = new LevelAiPlanLevel(WorldStateAtLevelStart, ParentStepId);
		levelAiPlanLevel.Steps.Capacity = Steps.Count;
		for (int i = 0; i < Steps.Count; i++)
		{
			levelAiPlanLevel.Steps.Add(Steps[i]);
		}
		levelAiPlanLevel.Cost = Cost;
		return levelAiPlanLevel;
	}
}
