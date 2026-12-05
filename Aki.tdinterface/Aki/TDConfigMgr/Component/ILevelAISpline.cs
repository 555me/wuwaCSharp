using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILevelAISpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.ILevelAISpline? FbInstance;

	protected new ILevelAISpline_SetValue? PocoInterface;

	private ILevelAiCycleLooply _CycleOptionCache;

	private bool _CycleOptionInited;

	private List<ILevelAISplinePoint> _PointsCache;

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

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual ILevelAiCycleLooply? CycleOption
	{
		get
		{
			if (_CycleOptionInited)
			{
				return _CycleOptionCache;
			}
			_CycleOptionInited = true;
			if (FbInstance != null)
			{
				_CycleOptionCache = ILevelAiCycleLooply.Create(FbInstance.CycleOption);
			}
			else
			{
				_CycleOptionCache = PocoInterface?.CycleOption;
			}
			return _CycleOptionCache;
		}
		set
		{
			GetOrCreatePoco().CycleOption = value;
			_CycleOptionInited = false;
		}
	}

	public virtual bool? UsePathFinding
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UsePathFinding;
			}
			return PocoInterface?.UsePathFinding;
		}
		set
		{
			GetOrCreatePoco().UsePathFinding = value;
		}
	}

	public virtual bool? IsPassEveryKeyPoint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPassEveryKeyPoint;
			}
			return PocoInterface?.IsPassEveryKeyPoint;
		}
		set
		{
			GetOrCreatePoco().IsPassEveryKeyPoint = value;
		}
	}

	public virtual List<ILevelAISplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.ILevelAISplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<ILevelAISplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(ILevelAISplinePoint.Create(points[i]));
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

	private ILevelAISpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelAISpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelAISpline_SetValue());
	}

	public static ILevelAISpline Create(Aki.TDConfigMgr.Component.Fb.ILevelAISpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelAISpline
		{
			FbInstance = instance
		};
	}

	public static ILevelAISpline CreateFromSetValue(ILevelAISpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelAISpline
		{
			PocoInterface = value
		};
	}

	public new ILevelAISpline_SetValue ToSetValue()
	{
		return new ILevelAISpline_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			CycleOption = CycleOption,
			UsePathFinding = UsePathFinding,
			IsPassEveryKeyPoint = IsPassEveryKeyPoint,
			Points = Points
		};
	}
}
