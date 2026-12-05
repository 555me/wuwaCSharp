using System;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiPlanStep
{
	public LevelAiStandaloneNode Node;

	public SubNodesInfo SubNodesInfo;

	public int SubLevelIndex;

	public LevelAiWorldState WorldState;

	public int Cost;

	public LevelAiPlanStep(LevelAiStandaloneNode node, LevelAiWorldState worldState, int cost = 0, int subLevelIndex = -1)
	{
		Node = node;
		WorldState = worldState;
		SubNodesInfo = new SubNodesInfo();
		SubLevelIndex = subLevelIndex;
		Cost = Math.Max(0, cost);
	}
}
