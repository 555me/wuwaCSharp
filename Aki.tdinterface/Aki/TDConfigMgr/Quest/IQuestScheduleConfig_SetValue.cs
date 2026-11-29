using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleConfig_SetValue
{
	public EQuestScheduleUiType UiType;

	public IQuestScheduleMainTitle MainTitle;

	public List<IQuestScheduleSubTitle> SubTitles;

	public ITrackTarget? TrackTarget;

	public ILevelPlayTrackRadius? TrackRadius;
}
