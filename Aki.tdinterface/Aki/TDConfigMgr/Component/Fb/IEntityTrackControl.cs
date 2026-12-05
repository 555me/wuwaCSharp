using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityTrackControl : ITimelineTrackControlData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityTrackControl Instance;

	private List<IEntityTrackControlPoint> _ControlPointsCache;

	private bool _ControlPointsInited;

	public override ETrackControlMode Type => (ETrackControlMode)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual List<IEntityTrackControlPoint> ControlPoints
	{
		get
		{
			if (_ControlPointsInited)
			{
				return _ControlPointsCache;
			}
			_ControlPointsInited = true;
			int controlPointsLength = Instance.ControlPointsLength;
			_ControlPointsCache = new List<IEntityTrackControlPoint>(controlPointsLength);
			for (int i = 0; i < controlPointsLength; i++)
			{
				_ControlPointsCache.Add(IEntityTrackControlPoint.Create(Instance.ControlPoints(i)));
			}
			return _ControlPointsCache;
		}
	}

	public static IEntityTrackControl Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityTrackControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityTrackControl
		{
			Instance = instance.Value
		};
	}
}
