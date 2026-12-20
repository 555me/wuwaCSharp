using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IThrowAreaFoundation : IItemFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IThrowAreaFoundation Instance;

	private List<IThrowAreaMatchingConfig> _MatchingConfigsCache;

	private bool _MatchingConfigsInited;

	public override EItemFoundation Type => (EItemFoundation)Instance.Type;

	public virtual List<IThrowAreaMatchingConfig> MatchingConfigs
	{
		get
		{
			if (_MatchingConfigsInited)
			{
				return _MatchingConfigsCache;
			}
			_MatchingConfigsInited = true;
			int matchingConfigsLength = Instance.MatchingConfigsLength;
			_MatchingConfigsCache = new List<IThrowAreaMatchingConfig>(matchingConfigsLength);
			for (int i = 0; i < matchingConfigsLength; i++)
			{
				_MatchingConfigsCache.Add(IThrowAreaMatchingConfig.Create(Instance.MatchingConfigs(i)));
			}
			return _MatchingConfigsCache;
		}
	}

	public static IThrowAreaFoundation Create(Aki.UniverseEditor.Interface.Fbs.Component.IThrowAreaFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IThrowAreaFoundation
		{
			Instance = instance.Value
		};
	}
}
