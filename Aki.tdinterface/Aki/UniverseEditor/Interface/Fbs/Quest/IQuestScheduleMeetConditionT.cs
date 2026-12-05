using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleMeetConditionT
{
	public EQuestScheduleType Type { get; set; }

	public IConditionGroupT Condition { get; set; }

	public List<TVarRefUnion> Vars { get; set; }

	public ETimeLeftIconType IconType { get; set; }

	public byte NullMask { get; set; }

	public IQuestScheduleMeetConditionT()
	{
		Type = EQuestScheduleType.None;
		Condition = null;
		Vars = null;
		IconType = ETimeLeftIconType.AkiWorld;
		NullMask = 0;
	}
}
