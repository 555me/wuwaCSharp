using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWaySpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWaySpline Instance;

	private IPavedWayConfig? _PavedWayConfigCache;

	private bool _PavedWayConfigInited;

	private List<IWaySplinePoint> _PointsCache;

	private bool _PointsInited;

	private List<int>? _LastCache;

	private bool _LastInited;

	private List<int>? _NextCache;

	private bool _NextInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual int RoadZoneId => Instance.RoadZoneId;

	public virtual string? PcgRoadPathName => Instance.PcgRoadPathName;

	public virtual bool? NoEntry
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.NoEntry;
		}
	}

	public virtual IPavedWayConfig? PavedWayConfig
	{
		get
		{
			if (_PavedWayConfigInited)
			{
				return _PavedWayConfigCache;
			}
			_PavedWayConfigInited = true;
			_PavedWayConfigCache = IPavedWayConfig.Create(Instance.PavedWayConfig);
			return _PavedWayConfigCache;
		}
	}

	public virtual List<IWaySplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<IWaySplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(IWaySplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public virtual List<int>? Last
	{
		get
		{
			if (_LastInited)
			{
				return _LastCache;
			}
			_LastInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int lastLength = Instance.LastLength;
			_LastCache = new List<int>(lastLength);
			for (int i = 0; i < lastLength; i++)
			{
				_LastCache.Add(Instance.Last(i));
			}
			return _LastCache;
		}
	}

	public virtual List<int>? Next
	{
		get
		{
			if (_NextInited)
			{
				return _NextCache;
			}
			_NextInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int nextLength = Instance.NextLength;
			_NextCache = new List<int>(nextLength);
			for (int i = 0; i < nextLength; i++)
			{
				_NextCache.Add(Instance.Next(i));
			}
			return _NextCache;
		}
	}

	public virtual int? Opposite
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.Opposite;
		}
	}

	public virtual float Width => Instance.Width;

	public static IWaySpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IWaySpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWaySpline
		{
			Instance = instance.Value
		};
	}
}
