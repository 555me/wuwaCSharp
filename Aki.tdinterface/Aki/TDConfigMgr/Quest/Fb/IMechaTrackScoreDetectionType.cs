using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMechaTrackScoreDetectionType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreDetectionType Instance;

	public virtual EMechaTrackScoreDetectionType Type => (EMechaTrackScoreDetectionType)Instance.Type;

	public static IMechaTrackScoreDetectionType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreDetectionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaTrackScoreDetectionType
		{
			Instance = instance.Value
		};
	}
}
