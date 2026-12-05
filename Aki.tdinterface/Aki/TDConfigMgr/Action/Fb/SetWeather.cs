using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetWeather : ActionParams
{
	private ISetWeather Instance;

	private List<int>? _AreaIdsCache;

	private bool _AreaIdsInited;

	public virtual int WeatherId => Instance.WeatherId;

	public virtual List<int>? AreaIds
	{
		get
		{
			if (_AreaIdsInited)
			{
				return _AreaIdsCache;
			}
			_AreaIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int areaIdsLength = Instance.AreaIdsLength;
			_AreaIdsCache = new List<int>(areaIdsLength);
			for (int i = 0; i < areaIdsLength; i++)
			{
				_AreaIdsCache.Add(Instance.AreaIds(i));
			}
			return _AreaIdsCache;
		}
	}

	public static SetWeather Create(ISetWeather? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetWeather
		{
			Instance = instance.Value
		};
	}
}
