using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicCameraSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IDynamicCameraSpline? FbInstance;

	protected new IDynamicCameraSpline_SetValue? PocoInterface;

	private List<ICommonSplinePoint> _PointsCache;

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

	public virtual List<int> Last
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

	public virtual List<int> Next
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

	public virtual float ArrivalRatio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ArrivalRatio;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ArrivalRatio;
		}
		set
		{
			GetOrCreatePoco().ArrivalRatio = value;
		}
	}

	public virtual float BoundaryHysteresis
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BoundaryHysteresis;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.BoundaryHysteresis;
		}
		set
		{
			GetOrCreatePoco().BoundaryHysteresis = value;
		}
	}

	public virtual string? CameraFollowConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraFollowConfig;
			}
			return PocoInterface?.CameraFollowConfig;
		}
		set
		{
			GetOrCreatePoco().CameraFollowConfig = value;
		}
	}

	public virtual string? CameraConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraConfig;
			}
			return PocoInterface?.CameraConfig;
		}
		set
		{
			GetOrCreatePoco().CameraConfig = value;
		}
	}

	public virtual string? CameraShot
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraShot;
			}
			return PocoInterface?.CameraShot;
		}
		set
		{
			GetOrCreatePoco().CameraShot = value;
		}
	}

	public virtual List<ICommonSplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.ICommonSplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<ICommonSplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(ICommonSplinePoint.Create(points[i]));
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

	private IDynamicCameraSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicCameraSpline_SetValue());
	}

	public static IDynamicCameraSpline Create(Aki.TDConfigMgr.Component.Fb.IDynamicCameraSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicCameraSpline
		{
			FbInstance = instance
		};
	}

	public static IDynamicCameraSpline CreateFromSetValue(IDynamicCameraSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicCameraSpline
		{
			PocoInterface = value
		};
	}

	public new IDynamicCameraSpline_SetValue ToSetValue()
	{
		return new IDynamicCameraSpline_SetValue
		{
			Type = Type,
			Last = Last,
			Next = Next,
			ArrivalRatio = ArrivalRatio,
			BoundaryHysteresis = BoundaryHysteresis,
			CameraFollowConfig = CameraFollowConfig,
			CameraConfig = CameraConfig,
			CameraShot = CameraShot,
			Points = Points
		};
	}
}
