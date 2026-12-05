using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimelineTrackControlData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimelineTrackControlData Instance;

	public virtual ETrackControlMode Type => (ETrackControlMode)Instance.Type;

	public static ITimelineTrackControlData Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimelineTrackControlData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimelineTrackControlData
		{
			Instance = instance.Value
		};
	}
}
