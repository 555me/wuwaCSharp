using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMechaTrackScoreTagDetection : IMechaTrackScoreDetectionType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreTagDetection Instance;

	public override EMechaTrackScoreDetectionType Type => (EMechaTrackScoreDetectionType)Instance.Type;

	public static IMechaTrackScoreTagDetection Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreTagDetection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaTrackScoreTagDetection
		{
			Instance = instance.Value
		};
	}
}
