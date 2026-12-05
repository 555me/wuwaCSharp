using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionMaker : ILevelConditionMaker
{
	public LevelConditionBase LevelCondition { get; set; }

	public List<EEventName> EventNames { get; set; } = new List<EEventName>();
}
