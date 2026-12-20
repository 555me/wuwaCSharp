using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicCameraSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicCameraSpline Instance;

	private List<int> _LastCache;

	private bool _LastInited;

	private List<int> _NextCache;

	private bool _NextInited;

	private List<ICommonSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual List<int> Last
	{
		get
		{
			if (_LastInited)
			{
				return _LastCache;
			}
			_LastInited = true;
			int lastLength = Instance.LastLength;
			_LastCache = new List<int>(lastLength);
			for (int i = 0; i < lastLength; i++)
			{
				_LastCache.Add(Instance.Last(i));
			}
			return _LastCache;
		}
	}

	public virtual List<int> Next
	{
		get
		{
			if (_NextInited)
			{
				return _NextCache;
			}
			_NextInited = true;
			int nextLength = Instance.NextLength;
			_NextCache = new List<int>(nextLength);
			for (int i = 0; i < nextLength; i++)
			{
				_NextCache.Add(Instance.Next(i));
			}
			return _NextCache;
		}
	}

	public virtual float ArrivalRatio => Instance.ArrivalRatio;

	public virtual float BoundaryHysteresis => Instance.BoundaryHysteresis;

	public virtual string? CameraFollowConfig => Instance.CameraFollowConfig;

	public virtual string? CameraConfig => Instance.CameraConfig;

	public virtual string? CameraShot => Instance.CameraShot;

	public virtual List<ICommonSplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<ICommonSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(ICommonSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static IDynamicCameraSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicCameraSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicCameraSpline
		{
			Instance = instance.Value
		};
	}
}
