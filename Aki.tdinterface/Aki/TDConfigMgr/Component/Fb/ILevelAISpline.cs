using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILevelAISpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILevelAISpline Instance;

	private ILevelAiCycleLooply? _CycleOptionCache;

	private bool _CycleOptionInited;

	private List<ILevelAISplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual ILevelAiCycleLooply? CycleOption
	{
		get
		{
			if (_CycleOptionInited)
			{
				return _CycleOptionCache;
			}
			_CycleOptionInited = true;
			_CycleOptionCache = ILevelAiCycleLooply.Create(Instance.CycleOption);
			return _CycleOptionCache;
		}
	}

	public virtual bool? UsePathFinding
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.UsePathFinding;
		}
	}

	public virtual bool? IsPassEveryKeyPoint
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsPassEveryKeyPoint;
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
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<ILevelAISplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(ILevelAISplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static ILevelAISpline Create(Aki.UniverseEditor.Interface.Fbs.Component.ILevelAISpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelAISpline
		{
			Instance = instance.Value
		};
	}
}
