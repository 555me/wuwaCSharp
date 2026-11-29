using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiPlan
{
	private readonly LevelAi LevelAiAsset;

	public List<LevelAiPlanLevel> Levels = new List<LevelAiPlanLevel>();

	public int Cost;

	public LevelAiPlan(LevelAi asset, LevelAiWorldState? worldStateAtLevelStart)
	{
		LevelAiAsset = asset;
		if (worldStateAtLevelStart != null)
		{
			Levels.Add(new LevelAiPlanLevel(worldStateAtLevelStart));
		}
		Cost = 0;
	}

	public bool HasLevel(int levelIndex)
	{
		if (levelIndex < Levels.Count)
		{
			return Levels[levelIndex] != null;
		}
		return false;
	}

	public bool HasStep(LevelAiPlanStepId stepId, int levelIndex = 0)
	{
		if (!HasLevel(stepId.LevelIndex) || !HasLevel(levelIndex))
		{
			return false;
		}
		if (stepId.LevelIndex == levelIndex)
		{
			LevelAiPlanLevel levelAiPlanLevel = Levels[levelIndex];
			if (stepId.StepIndex < levelAiPlanLevel.Steps.Count)
			{
				return levelAiPlanLevel.Steps[stepId.StepIndex] != null;
			}
			return false;
		}
		if (stepId.LevelIndex == 0)
		{
			return false;
		}
		return HasStep(Levels[stepId.LevelIndex].ParentStepId, levelIndex);
	}

	public LevelAiPlanStep? GetStep(LevelAiPlanStepId stepId)
	{
		if (stepId == null)
		{
			return null;
		}
		if (stepId.LevelIndex >= Levels.Count)
		{
			return null;
		}
		return Levels[stepId.LevelIndex]?.Steps[stepId.StepIndex];
	}

	public bool IsComplete()
	{
		for (int i = 0; i < Levels.Count; i++)
		{
			if (!IsLevelComplete(i))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsLevelComplete(int levelIndex)
	{
		if (!HasLevel(levelIndex))
		{
			return false;
		}
		LevelAiPlanLevel levelAiPlanLevel = Levels[levelIndex];
		if (levelAiPlanLevel.Steps.Count == 0)
		{
			return false;
		}
		int index = levelAiPlanLevel.Steps.Count - 1;
		LevelAiPlanStep levelAiPlanStep = levelAiPlanLevel.Steps[index];
		bool flag = levelAiPlanStep.SubLevelIndex != -1;
		if (flag || (levelAiPlanStep.Node != null && !levelAiPlanStep.Node.PlanNextNodesAfterThis))
		{
			if (flag && !IsLevelComplete(levelAiPlanStep.SubLevelIndex))
			{
				return false;
			}
			return true;
		}
		return levelAiPlanStep.Node.NextNodes.Count == 0;
	}

	public bool FindStepToAddAfter(LevelAiPlanStepId outPlanStepId)
	{
		for (int num = Levels.Count - 1; num >= 0; num--)
		{
			if (!IsLevelComplete(num))
			{
				LevelAiPlanLevel levelAiPlanLevel = Levels[num];
				outPlanStepId.LevelIndex = num;
				outPlanStepId.StepIndex = ((levelAiPlanLevel.Steps.Count > 0) ? (levelAiPlanLevel.Steps.Count - 1) : (-1));
				return true;
			}
		}
		outPlanStepId.Reset();
		return false;
	}

	public IEnumerable<LevelAiStandaloneNode>? GetNextNodes(LevelAiPlanStepId stepId)
	{
		LevelAiPlanLevel levelAiPlanLevel = Levels[stepId.LevelIndex];
		if (stepId.StepIndex == -1)
		{
			if (levelAiPlanLevel.ParentStepId.Equal(LevelAiPlanStepId.None))
			{
				return LevelAiAsset.StartNodes;
			}
			LevelAiPlanStep step = GetStep(levelAiPlanLevel.ParentStepId);
			if (step == null)
			{
				Log.Instance.Error((ELogModule)98, (ELogAuthor)30, "子层的父节点未定义", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return step.Node.NextNodes;
		}
		return levelAiPlanLevel.Steps[stepId.StepIndex].Node.NextNodes;
	}

	public LevelAiWorldState GetWorldState(LevelAiPlanStepId stepId)
	{
		LevelAiPlanLevel levelAiPlanLevel = Levels[stepId.LevelIndex];
		if (stepId.StepIndex == -1)
		{
			return levelAiPlanLevel.WorldStateAtLevelStart;
		}
		return levelAiPlanLevel.Steps[stepId.StepIndex].WorldState;
	}

	public LevelAiPlan MakeCopy()
	{
		LevelAiPlan levelAiPlan = new LevelAiPlan(LevelAiAsset, null);
		levelAiPlan.Levels.Capacity = Levels.Count;
		for (int i = 0; i < Levels.Count; i++)
		{
			levelAiPlan.Levels.Add(Levels[i].MakeCopy());
		}
		levelAiPlan.Cost = Cost;
		return levelAiPlan;
	}

	public void GetSubNodesAtPlanStep(LevelAiPlanStepId stepId, List<SubNodesInfo> outSubNodesInfoGroup)
	{
		if (!HasStep(stepId))
		{
			return;
		}
		LevelAiPlanStepId levelAiPlanStepId = stepId;
		while (true)
		{
			LevelAiPlanLevel levelAiPlanLevel = Levels[levelAiPlanStepId.LevelIndex];
			LevelAiPlanStep levelAiPlanStep = levelAiPlanLevel.Steps[levelAiPlanStepId.StepIndex];
			outSubNodesInfoGroup.Add(levelAiPlanStep.SubNodesInfo);
			outSubNodesInfoGroup.Add(levelAiPlanLevel.RootSubNodesInfo);
			if (levelAiPlanStepId.LevelIndex > 0)
			{
				levelAiPlanStepId = levelAiPlanLevel.ParentStepId;
				continue;
			}
			break;
		}
	}
}
