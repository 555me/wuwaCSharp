using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartSkillT
{
	public IDartSkillConditionGroupT ConditionGroup { get; set; }

	public TDartSkillResultUnion Result { get; set; }

	public IBubbleIndexT Bubble { get; set; }

	public IDartSkillT()
	{
		ConditionGroup = null;
		Result = null;
		Bubble = null;
	}
}
