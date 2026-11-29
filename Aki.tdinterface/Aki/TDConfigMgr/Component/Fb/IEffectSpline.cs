using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEffectSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEffectSpline Instance;

	private Aki.TDConfigMgr.Component.IEffectSplineCreationMode _CreateOptionCache;

	private bool _CreateOptionInited;

	private List<ICommonSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual string Effect => Instance.Effect;

	public virtual Aki.TDConfigMgr.Component.IEffectSplineCreationMode CreateOption
	{
		get
		{
			if (_CreateOptionInited)
			{
				return _CreateOptionCache;
			}
			_CreateOptionInited = true;
			_CreateOptionCache = ComponentReadHelper.ReadIEffectSpline_CreateOption(Instance);
			return _CreateOptionCache;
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
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<ICommonSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(ICommonSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static IEffectSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IEffectSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEffectSpline
		{
			Instance = instance.Value
		};
	}
}
