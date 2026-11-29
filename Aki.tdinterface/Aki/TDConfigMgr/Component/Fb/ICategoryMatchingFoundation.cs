using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICategoryMatchingFoundation : IItemFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingFoundation Instance;

	private List<ICategoryMatchingConfig> _MatchingConfigsCache;

	private bool _MatchingConfigsInited;

	public override EItemFoundation Type => (EItemFoundation)Instance.Type;

	public virtual int? InitMatchEntity
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.InitMatchEntity;
		}
	}

	public virtual List<ICategoryMatchingConfig> MatchingConfigs
	{
		get
		{
			if (_MatchingConfigsInited)
			{
				return _MatchingConfigsCache;
			}
			_MatchingConfigsInited = true;
			int matchingConfigsLength = Instance.MatchingConfigsLength;
			_MatchingConfigsCache = new List<ICategoryMatchingConfig>(matchingConfigsLength);
			for (int i = 0; i < matchingConfigsLength; i++)
			{
				_MatchingConfigsCache.Add(ICategoryMatchingConfig.Create(Instance.MatchingConfigs(i)));
			}
			return _MatchingConfigsCache;
		}
	}

	public static ICategoryMatchingFoundation Create(Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICategoryMatchingFoundation
		{
			Instance = instance.Value
		};
	}
}
