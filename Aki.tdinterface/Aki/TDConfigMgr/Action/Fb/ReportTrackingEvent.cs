using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ReportTrackingEvent : ActionParams
{
	private IReportTrackingEvent Instance;

	private Aki.TDConfigMgr.Action.ITrackingEventTypeBase _TrackingEventTypeCache;

	private bool _TrackingEventTypeInited;

	public virtual Aki.TDConfigMgr.Action.ITrackingEventTypeBase TrackingEventType
	{
		get
		{
			if (_TrackingEventTypeInited)
			{
				return _TrackingEventTypeCache;
			}
			_TrackingEventTypeInited = true;
			_TrackingEventTypeCache = ActionReadHelper.ReadReportTrackingEvent_TrackingEventType(Instance);
			return _TrackingEventTypeCache;
		}
	}

	public static ReportTrackingEvent Create(IReportTrackingEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReportTrackingEvent
		{
			Instance = instance.Value
		};
	}
}
