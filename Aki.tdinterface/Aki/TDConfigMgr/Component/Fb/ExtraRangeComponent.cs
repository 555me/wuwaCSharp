using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ExtraRangeComponent : IComponentBase
{
	private IExtraRangeComponent Instance;

	private List<ISunSpiritBlockExtraRange> _ExtraRangeConfigsCache;

	private bool _ExtraRangeConfigsInited;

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

	public virtual List<ISunSpiritBlockExtraRange> ExtraRangeConfigs
	{
		get
		{
			if (_ExtraRangeConfigsInited)
			{
				return _ExtraRangeConfigsCache;
			}
			_ExtraRangeConfigsInited = true;
			int extraRangeConfigsLength = Instance.ExtraRangeConfigsLength;
			_ExtraRangeConfigsCache = new List<ISunSpiritBlockExtraRange>(extraRangeConfigsLength);
			for (int i = 0; i < extraRangeConfigsLength; i++)
			{
				_ExtraRangeConfigsCache.Add(ISunSpiritBlockExtraRange.Create(Instance.ExtraRangeConfigs(i)));
			}
			return _ExtraRangeConfigsCache;
		}
	}

	public static ExtraRangeComponent Create(IExtraRangeComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExtraRangeComponent
		{
			Instance = instance.Value
		};
	}
}
