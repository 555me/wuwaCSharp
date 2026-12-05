using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IParkourSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IParkourSpline? FbInstance;

	protected new IParkourSpline_SetValue? PocoInterface;

	private List<IParkourSplinePoint> _PointsCache;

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

	public virtual bool IsRequireToEnd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRequireToEnd;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsRequireToEnd;
		}
		set
		{
			GetOrCreatePoco().IsRequireToEnd = value;
		}
	}

	public virtual int CheckPointsRequire
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CheckPointsRequire;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CheckPointsRequire;
		}
		set
		{
			GetOrCreatePoco().CheckPointsRequire = value;
		}
	}

	public virtual string CheckPointResource
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CheckPointResource;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CheckPointResource;
		}
		set
		{
			GetOrCreatePoco().CheckPointResource = value;
		}
	}

	public virtual string? CheckPointsDestroyRes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CheckPointsDestroyRes;
			}
			return PocoInterface?.CheckPointsDestroyRes;
		}
		set
		{
			GetOrCreatePoco().CheckPointsDestroyRes = value;
		}
	}

	public virtual string? StartResource
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartResource;
			}
			return PocoInterface?.StartResource;
		}
		set
		{
			GetOrCreatePoco().StartResource = value;
		}
	}

	public virtual string? EndResource
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndResource;
			}
			return PocoInterface?.EndResource;
		}
		set
		{
			GetOrCreatePoco().EndResource = value;
		}
	}

	public virtual List<IParkourSplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.IParkourSplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<IParkourSplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(IParkourSplinePoint.Create(points[i]));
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

	private IParkourSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IParkourSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IParkourSpline_SetValue());
	}

	public static IParkourSpline Create(Aki.TDConfigMgr.Component.Fb.IParkourSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IParkourSpline
		{
			FbInstance = instance
		};
	}

	public static IParkourSpline CreateFromSetValue(IParkourSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IParkourSpline
		{
			PocoInterface = value
		};
	}

	public new IParkourSpline_SetValue ToSetValue()
	{
		return new IParkourSpline_SetValue
		{
			Type = Type,
			IsRequireToEnd = IsRequireToEnd,
			CheckPointsRequire = CheckPointsRequire,
			CheckPointResource = CheckPointResource,
			CheckPointsDestroyRes = CheckPointsDestroyRes,
			StartResource = StartResource,
			EndResource = EndResource,
			Points = Points
		};
	}
}
