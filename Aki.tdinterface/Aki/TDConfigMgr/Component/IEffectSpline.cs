using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEffectSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IEffectSpline? FbInstance;

	protected new IEffectSpline_SetValue? PocoInterface;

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

	public virtual string Effect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Effect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Effect;
		}
		set
		{
			GetOrCreatePoco().Effect = value;
		}
	}

	public virtual IEffectSplineCreationMode CreateOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CreateOption;
			}
			return PocoInterface?.CreateOption;
		}
		set
		{
			GetOrCreatePoco().CreateOption = value;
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

	private IEffectSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEffectSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEffectSpline_SetValue());
	}

	public static IEffectSpline Create(Aki.TDConfigMgr.Component.Fb.IEffectSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEffectSpline
		{
			FbInstance = instance
		};
	}

	public static IEffectSpline CreateFromSetValue(IEffectSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEffectSpline
		{
			PocoInterface = value
		};
	}

	public new IEffectSpline_SetValue ToSetValue()
	{
		return new IEffectSpline_SetValue
		{
			Type = Type,
			Effect = Effect,
			CreateOption = CreateOption,
			Points = Points
		};
	}
}
