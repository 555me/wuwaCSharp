using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPullingCategoryMatchingFoundation : IPullingFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPullingCategoryMatchingFoundation Instance;

	private List<ICategoryMatchingConfigBase> _MatchingConfigsCache;

	private bool _MatchingConfigsInited;

	public override EPullingFoundation Type => (EPullingFoundation)Instance.Type;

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

	public virtual List<ICategoryMatchingConfigBase> MatchingConfigs
	{
		get
		{
			if (_MatchingConfigsInited)
			{
				return _MatchingConfigsCache;
			}
			_MatchingConfigsInited = true;
			int matchingConfigsLength = Instance.MatchingConfigsLength;
			_MatchingConfigsCache = new List<ICategoryMatchingConfigBase>(matchingConfigsLength);
			for (int i = 0; i < matchingConfigsLength; i++)
			{
				_MatchingConfigsCache.Add(ICategoryMatchingConfigBase.Create(Instance.MatchingConfigs(i)));
			}
			return _MatchingConfigsCache;
		}
	}

	public static IPullingCategoryMatchingFoundation Create(Aki.UniverseEditor.Interface.Fbs.Component.IPullingCategoryMatchingFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPullingCategoryMatchingFoundation
		{
			Instance = instance.Value
		};
	}
}
