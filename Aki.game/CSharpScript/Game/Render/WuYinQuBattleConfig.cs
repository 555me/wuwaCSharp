using UnrealEngine;

namespace CSharpScript.Game.Render;

public class WuYinQuBattleConfig
{
	[StaticVariableRuleIgnore]
	public static readonly FVector TriggerThreshold = new FVector(80f, 80f, 80f);

	public const float TriggerTransitionTime = 3.5f;

	public const float LandscapeHardness = 0.0001f;

	public const string MarkFightingStart1 = "FightingStart1";

	public const string MarkFightingCycle1 = "FightingCycle1";

	public const string MarkFightingEnd1 = "FightingEnd1";

	public const string MarkFightingStart2 = "FightingStart2";

	public const string MarkFightingCycle2 = "FightingCycle2";

	public const string MarkFightingEnd2 = "FightingEnd2";

	public const string MarkFightingStart3 = "FightingStart3";

	public const string MarkFightingCycle3 = "FightingCycle3";

	public const string MarkFightingEnd3 = "FightingEnd3";

	public const string MarkFightingOverStart = "FightingOverStart";

	public const string MarkFightingOverEnd = "FightingOverEnd";

	static WuYinQuBattleConfig()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	}
}
