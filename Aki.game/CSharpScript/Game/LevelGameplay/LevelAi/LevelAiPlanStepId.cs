namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class LevelAiPlanStepId
{
	[StaticVariableRuleIgnore]
	public static readonly LevelAiPlanStepId None = new LevelAiPlanStepId();

	public int LevelIndex;

	public int StepIndex;

	public LevelAiPlanStepId(int levelIndex = -1, int stepIndex = -1)
	{
		LevelIndex = levelIndex;
		StepIndex = stepIndex;
	}

	public void Reset()
	{
		LevelIndex = -1;
		StepIndex = -1;
	}

	public void CopyFrom(LevelAiPlanStepId other)
	{
		LevelIndex = other.LevelIndex;
		StepIndex = other.StepIndex;
	}

	public bool Equal(LevelAiPlanStepId other)
	{
		if (LevelIndex == other.LevelIndex)
		{
			return StepIndex == other.StepIndex;
		}
		return false;
	}

	public static bool Equal(LevelAiPlanStepId l, LevelAiPlanStepId r)
	{
		if (l.LevelIndex == r.LevelIndex)
		{
			return l.StepIndex == r.StepIndex;
		}
		return false;
	}
}
