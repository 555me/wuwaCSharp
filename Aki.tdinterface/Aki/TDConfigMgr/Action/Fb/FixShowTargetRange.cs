using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FixShowTargetRange : ActionParams
{
	private IFixShowTargetRange Instance;

	private List<int> _RangeEntitiesCache;

	private bool _RangeEntitiesInited;

	public virtual List<int> RangeEntities
	{
		get
		{
			if (_RangeEntitiesInited)
			{
				return _RangeEntitiesCache;
			}
			_RangeEntitiesInited = true;
			int rangeEntitiesLength = Instance.RangeEntitiesLength;
			_RangeEntitiesCache = new List<int>(rangeEntitiesLength);
			for (int i = 0; i < rangeEntitiesLength; i++)
			{
				_RangeEntitiesCache.Add(Instance.RangeEntities(i));
			}
			return _RangeEntitiesCache;
		}
	}

	public virtual bool DelayShow => Instance.DelayShow;

	public static FixShowTargetRange Create(IFixShowTargetRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FixShowTargetRange
		{
			Instance = instance.Value
		};
	}
}
