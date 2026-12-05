using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetWayOccupancyState : ActionParams
{
	private ISetWayOccupancyState Instance;

	private List<int> _TargetWayCache;

	private bool _TargetWayInited;

	public virtual bool Occupy => Instance.Occupy;

	public virtual List<int> TargetWay
	{
		get
		{
			if (_TargetWayInited)
			{
				return _TargetWayCache;
			}
			_TargetWayInited = true;
			int targetWayLength = Instance.TargetWayLength;
			_TargetWayCache = new List<int>(targetWayLength);
			for (int i = 0; i < targetWayLength; i++)
			{
				_TargetWayCache.Add(Instance.TargetWay(i));
			}
			return _TargetWayCache;
		}
	}

	public static SetWayOccupancyState Create(ISetWayOccupancyState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetWayOccupancyState
		{
			Instance = instance.Value
		};
	}
}
