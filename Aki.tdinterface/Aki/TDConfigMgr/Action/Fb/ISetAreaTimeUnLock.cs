using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetAreaTimeUnLock : ISetAreaTimeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetAreaTimeUnLock Instance;

	private List<int> _AreaIdsCache;

	private bool _AreaIdsInited;

	public override ESetAreaTime Type => (ESetAreaTime)Instance.Type;

	public virtual List<int> AreaIds
	{
		get
		{
			if (_AreaIdsInited)
			{
				return _AreaIdsCache;
			}
			_AreaIdsInited = true;
			int areaIdsLength = Instance.AreaIdsLength;
			_AreaIdsCache = new List<int>(areaIdsLength);
			for (int i = 0; i < areaIdsLength; i++)
			{
				_AreaIdsCache.Add(Instance.AreaIds(i));
			}
			return _AreaIdsCache;
		}
	}

	public static ISetAreaTimeUnLock Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetAreaTimeUnLock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetAreaTimeUnLock
		{
			Instance = instance.Value
		};
	}
}
