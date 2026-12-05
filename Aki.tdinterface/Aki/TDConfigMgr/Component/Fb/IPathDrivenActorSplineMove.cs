using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPathDrivenActorSplineMove : IPathDrivenActorMoveBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorSplineMove Instance;

	private List<int> _SplineEntityIdsCache;

	private bool _SplineEntityIdsInited;

	public override EPathDrivenActorMoveType Type => (EPathDrivenActorMoveType)Instance.Type;

	public virtual List<int> SplineEntityIds
	{
		get
		{
			if (_SplineEntityIdsInited)
			{
				return _SplineEntityIdsCache;
			}
			_SplineEntityIdsInited = true;
			int splineEntityIdsLength = Instance.SplineEntityIdsLength;
			_SplineEntityIdsCache = new List<int>(splineEntityIdsLength);
			for (int i = 0; i < splineEntityIdsLength; i++)
			{
				_SplineEntityIdsCache.Add(Instance.SplineEntityIds(i));
			}
			return _SplineEntityIdsCache;
		}
	}

	public virtual bool? IsRandomSpline
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsRandomSpline;
		}
	}

	public virtual bool? IsChainedSpline
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsChainedSpline;
		}
	}

	public virtual bool? IsLoop
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsLoop;
		}
	}

	public virtual bool? IsFollowSplineDir
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.IsFollowSplineDir;
		}
	}

	public static IPathDrivenActorSplineMove Create(Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorSplineMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathDrivenActorSplineMove
		{
			Instance = instance.Value
		};
	}
}
