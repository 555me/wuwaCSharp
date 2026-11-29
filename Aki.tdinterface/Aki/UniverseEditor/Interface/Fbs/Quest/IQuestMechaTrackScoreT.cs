using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestMechaTrackScoreT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public int ScoreGroupId { get; set; }

	public List<TMechaTrackScoreDetectionTypeUnion> DetectionTypes { get; set; }

	public IQuestMechaTrackScoreT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		ScoreGroupId = 0;
		DetectionTypes = null;
	}
}
