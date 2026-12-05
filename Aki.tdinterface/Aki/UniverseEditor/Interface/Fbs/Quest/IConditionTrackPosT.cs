using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IConditionTrackPosT
{
	public IConditionGroupT Condition { get; set; }

	public IVectorInfoT TrackPos { get; set; }

	public IConditionTrackPosT()
	{
		Condition = null;
		TrackPos = null;
	}
}
