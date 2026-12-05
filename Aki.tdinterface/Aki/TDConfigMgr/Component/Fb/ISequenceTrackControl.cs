using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISequenceTrackControl : ITimelineTrackControlData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISequenceTrackControl Instance;

	private List<ISequenceTrackControlPoint> _ControlPointsCache;

	private bool _ControlPointsInited;

	public override ETrackControlMode Type => (ETrackControlMode)Instance.Type;

	public virtual string Sequence => Instance.Sequence;

	public virtual List<ISequenceTrackControlPoint> ControlPoints
	{
		get
		{
			if (_ControlPointsInited)
			{
				return _ControlPointsCache;
			}
			_ControlPointsInited = true;
			int controlPointsLength = Instance.ControlPointsLength;
			_ControlPointsCache = new List<ISequenceTrackControlPoint>(controlPointsLength);
			for (int i = 0; i < controlPointsLength; i++)
			{
				_ControlPointsCache.Add(ISequenceTrackControlPoint.Create(Instance.ControlPoints(i)));
			}
			return _ControlPointsCache;
		}
	}

	public static ISequenceTrackControl Create(Aki.UniverseEditor.Interface.Fbs.Component.ISequenceTrackControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISequenceTrackControl
		{
			Instance = instance.Value
		};
	}
}
