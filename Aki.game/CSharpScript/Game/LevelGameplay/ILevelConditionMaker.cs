using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay;

public interface ILevelConditionMaker
{
	LevelConditionBase LevelCondition { get; set; }

	List<EEventName> EventNames { get; set; }
}
