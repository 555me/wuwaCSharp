using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleChildQuestCompletedT
{
	public EQuestScheduleType Type { get; set; }

	public int ChildQuestId { get; set; }

	public bool ShowTracking { get; set; }

	public bool ShowComplete { get; set; }

	public bool OnlyShowWhileRunning { get; set; }

	public List<TVarRefUnion> Vars { get; set; }

	public int CustomIcon { get; set; }

	public ITitlePreStateT TitlePreState { get; set; }

	public byte NullMask { get; set; }

	public IQuestScheduleChildQuestCompletedT()
	{
		Type = EQuestScheduleType.None;
		ChildQuestId = 0;
		ShowTracking = false;
		ShowComplete = false;
		OnlyShowWhileRunning = false;
		Vars = null;
		CustomIcon = 0;
		TitlePreState = null;
		NullMask = 0;
	}
}
