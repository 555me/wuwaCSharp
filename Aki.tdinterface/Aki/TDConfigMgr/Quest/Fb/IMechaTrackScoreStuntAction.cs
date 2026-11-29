using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMechaTrackScoreStuntAction : IMechaTrackScoreDetectionType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreStuntAction Instance;

	public override EMechaTrackScoreDetectionType Type => (EMechaTrackScoreDetectionType)Instance.Type;

	public static IMechaTrackScoreStuntAction Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreStuntAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaTrackScoreStuntAction
		{
			Instance = instance.Value
		};
	}
}
