using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMechaTrackScoreMechanismStateT
{
	public EMechaTrackScoreDetectionType Type { get; set; }

	public List<IMechaTrackScoreMechanismStateTypeT> MechanismStateTypes { get; set; }

	public IMechaTrackScoreMechanismStateT()
	{
		Type = EMechaTrackScoreDetectionType.StuntAction;
		MechanismStateTypes = null;
	}
}
