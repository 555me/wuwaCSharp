using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimelineTrackControlData
{
	protected Aki.TDConfigMgr.Component.Fb.ITimelineTrackControlData? FbInstance;

	protected ITimelineTrackControlData_SetValue? PocoInterface;

	public virtual ETrackControlMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrackControlMode.Sequence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITimelineTrackControlData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimelineTrackControlData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimelineTrackControlData_SetValue());
	}

	public static ITimelineTrackControlData Create(Aki.TDConfigMgr.Component.Fb.ITimelineTrackControlData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimelineTrackControlData
		{
			FbInstance = instance
		};
	}

	public static ITimelineTrackControlData CreateFromSetValue(ITimelineTrackControlData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimelineTrackControlData
		{
			PocoInterface = value
		};
	}

	public ITimelineTrackControlData_SetValue ToSetValue()
	{
		return new ITimelineTrackControlData_SetValue
		{
			Type = Type
		};
	}
}
