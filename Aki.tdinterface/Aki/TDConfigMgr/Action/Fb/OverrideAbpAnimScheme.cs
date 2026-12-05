using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class OverrideAbpAnimScheme : ActionParams
{
	private IOverrideAbpAnimScheme Instance;

	private List<IOverrideAbpAnimSchemeConfig> _OverrideConfigsCache;

	private bool _OverrideConfigsInited;

	public virtual List<IOverrideAbpAnimSchemeConfig> OverrideConfigs
	{
		get
		{
			if (_OverrideConfigsInited)
			{
				return _OverrideConfigsCache;
			}
			_OverrideConfigsInited = true;
			int overrideConfigsLength = Instance.OverrideConfigsLength;
			_OverrideConfigsCache = new List<IOverrideAbpAnimSchemeConfig>(overrideConfigsLength);
			for (int i = 0; i < overrideConfigsLength; i++)
			{
				_OverrideConfigsCache.Add(IOverrideAbpAnimSchemeConfig.Create(Instance.OverrideConfigs(i)));
			}
			return _OverrideConfigsCache;
		}
	}

	public static OverrideAbpAnimScheme Create(IOverrideAbpAnimScheme? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new OverrideAbpAnimScheme
		{
			Instance = instance.Value
		};
	}
}
