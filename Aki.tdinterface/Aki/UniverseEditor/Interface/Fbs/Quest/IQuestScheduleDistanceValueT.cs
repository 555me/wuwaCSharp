using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleDistanceValueT
{
	public EQuestScheduleType Type { get; set; }

	public Aki.UniverseEditor.Interface.Fbs.Action.IPosAT Pos { get; set; }

	public EDistanceMeasureMode DistanceMeasureMode { get; set; }

	public IQuestScheduleDistanceValueT()
	{
		Type = EQuestScheduleType.None;
		Pos = null;
		DistanceMeasureMode = EDistanceMeasureMode.Horizontal;
	}
}
