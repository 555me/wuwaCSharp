using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleConfigT
{
	public EQuestScheduleUiType UiType { get; set; }

	public IQuestScheduleMainTitleT MainTitle { get; set; }

	public List<IQuestScheduleSubTitleT> SubTitles { get; set; }

	public ITrackTargetT TrackTarget { get; set; }

	public ILevelPlayTrackRadiusT TrackRadius { get; set; }

	public IQuestScheduleConfigT()
	{
		UiType = EQuestScheduleUiType.Task;
		MainTitle = null;
		SubTitles = null;
		TrackTarget = null;
		TrackRadius = null;
	}
}
