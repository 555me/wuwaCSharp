using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class InhalationAbilityComponent : IComponentBase
{
	private IInhalationAbilityComponent Instance;

	private List<IInhalationConfig> _InhalationConfigsCache;

	private bool _InhalationConfigsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<IInhalationConfig> InhalationConfigs
	{
		get
		{
			if (_InhalationConfigsInited)
			{
				return _InhalationConfigsCache;
			}
			_InhalationConfigsInited = true;
			int inhalationConfigsLength = Instance.InhalationConfigsLength;
			_InhalationConfigsCache = new List<IInhalationConfig>(inhalationConfigsLength);
			for (int i = 0; i < inhalationConfigsLength; i++)
			{
				_InhalationConfigsCache.Add(IInhalationConfig.Create(Instance.InhalationConfigs(i)));
			}
			return _InhalationConfigsCache;
		}
	}

	public static InhalationAbilityComponent Create(IInhalationAbilityComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new InhalationAbilityComponent
		{
			Instance = instance.Value
		};
	}
}
