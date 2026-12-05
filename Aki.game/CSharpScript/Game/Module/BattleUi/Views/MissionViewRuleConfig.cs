using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MissionViewRuleConfig : IStaticVariableResetter
{
	public static TrackingDisplayRuleBase[] specialDungeonRules;

	static MissionViewRuleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		specialDungeonRules = new TrackingDisplayRuleBase[2]
		{
			new HonamiStoryTrackingRule(),
			new SpringManorTrackingRule()
		};
	}

	public static void ResetStaticDefaultValue()
	{
		specialDungeonRules = null;
	}
}
