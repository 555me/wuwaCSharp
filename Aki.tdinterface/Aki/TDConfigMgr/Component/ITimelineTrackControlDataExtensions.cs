using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public static class ITimelineTrackControlDataExtensions
{
	public static IReadOnlyList<object> GetControlPoints(this ITimelineTrackControlData p)
	{
		if (!(p is IEntityTrackControl entityTrackControl))
		{
			if (p is ISequenceTrackControl sequenceTrackControl)
			{
				return sequenceTrackControl.ControlPoints;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的ControlPoints的字段失败");
		}
		return entityTrackControl.ControlPoints;
	}
}
