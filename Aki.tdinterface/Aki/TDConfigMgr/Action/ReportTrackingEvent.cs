using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ReportTrackingEvent : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ReportTrackingEvent? FbInstance;

	protected ReportTrackingEvent_SetValue? PocoInterface;

	public virtual ITrackingEventTypeBase TrackingEventType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrackingEventType;
			}
			return PocoInterface?.TrackingEventType;
		}
		set
		{
			GetOrCreatePoco().TrackingEventType = value;
		}
	}

	private ReportTrackingEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ReportTrackingEvent_SetValue());
	}

	public static ReportTrackingEvent Create(Aki.TDConfigMgr.Action.Fb.ReportTrackingEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReportTrackingEvent
		{
			FbInstance = instance
		};
	}

	public static ReportTrackingEvent CreateFromSetValue(ReportTrackingEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ReportTrackingEvent
		{
			PocoInterface = value
		};
	}

	public ReportTrackingEvent_SetValue ToSetValue()
	{
		return new ReportTrackingEvent_SetValue
		{
			TrackingEventType = TrackingEventType
		};
	}
}
