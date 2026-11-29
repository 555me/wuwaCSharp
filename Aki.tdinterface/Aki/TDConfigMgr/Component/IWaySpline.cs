using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWaySpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IWaySpline? FbInstance;

	protected new IWaySpline_SetValue? PocoInterface;

	private IPavedWayConfig _PavedWayConfigCache;

	private bool _PavedWayConfigInited;

	private List<IWaySplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int RoadZoneId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RoadZoneId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RoadZoneId;
		}
		set
		{
			GetOrCreatePoco().RoadZoneId = value;
		}
	}

	public virtual string? PcgRoadPathName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PcgRoadPathName;
			}
			return PocoInterface?.PcgRoadPathName;
		}
		set
		{
			GetOrCreatePoco().PcgRoadPathName = value;
		}
	}

	public virtual bool? NoEntry
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NoEntry;
			}
			return PocoInterface?.NoEntry;
		}
		set
		{
			GetOrCreatePoco().NoEntry = value;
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
			if (FbInstance != null)
			{
				_PavedWayConfigCache = IPavedWayConfig.Create(FbInstance.PavedWayConfig);
			}
			else
			{
				_PavedWayConfigCache = PocoInterface?.PavedWayConfig;
			}
			return _PavedWayConfigCache;
		}
		set
		{
			GetOrCreatePoco().PavedWayConfig = value;
			_PavedWayConfigInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IWaySplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<IWaySplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(IWaySplinePoint.Create(points[i]));
					}
				}
			}
			else
			{
				_PointsCache = PocoInterface?.Points;
			}
			return _PointsCache;
		}
		set
		{
			GetOrCreatePoco().Points = value;
			_PointsInited = false;
		}
	}

	public virtual List<int>? Last
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Last;
			}
			return PocoInterface?.Last;
		}
		set
		{
			GetOrCreatePoco().Last = value;
		}
	}

	public virtual List<int>? Next
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Next;
			}
			return PocoInterface?.Next;
		}
		set
		{
			GetOrCreatePoco().Next = value;
		}
	}

	public virtual int? Opposite
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Opposite;
			}
			return PocoInterface?.Opposite;
		}
		set
		{
			GetOrCreatePoco().Opposite = value;
		}
	}

	public virtual float Width
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Width;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Width;
		}
		set
		{
			GetOrCreatePoco().Width = value;
		}
	}

	private IWaySpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWaySpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWaySpline_SetValue());
	}

	public static IWaySpline Create(Aki.TDConfigMgr.Component.Fb.IWaySpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWaySpline
		{
			FbInstance = instance
		};
	}

	public static IWaySpline CreateFromSetValue(IWaySpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWaySpline
		{
			PocoInterface = value
		};
	}

	public new IWaySpline_SetValue ToSetValue()
	{
		return new IWaySpline_SetValue
		{
			Type = Type,
			RoadZoneId = RoadZoneId,
			PcgRoadPathName = PcgRoadPathName,
			NoEntry = NoEntry,
			PavedWayConfig = PavedWayConfig,
			Points = Points,
			Last = Last,
			Next = Next,
			Opposite = Opposite,
			Width = Width
		};
	}
}
