using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcPerformStateConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcPerformStateConfig Instance;

	private List<int>? _BuffEffectIdsCache;

	private bool _BuffEffectIdsInited;

	public virtual string State => Instance.State;

	public virtual string? MaterialDa => Instance.MaterialDa;

	public virtual List<int>? BuffEffectIds
	{
		get
		{
			if (_BuffEffectIdsInited)
			{
				return _BuffEffectIdsCache;
			}
			_BuffEffectIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int buffEffectIdsLength = Instance.BuffEffectIdsLength;
			_BuffEffectIdsCache = new List<int>(buffEffectIdsLength);
			for (int i = 0; i < buffEffectIdsLength; i++)
			{
				_BuffEffectIdsCache.Add(Instance.BuffEffectIds(i));
			}
			return _BuffEffectIdsCache;
		}
	}

	public static INpcPerformStateConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcPerformStateConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcPerformStateConfig
		{
			Instance = instance.Value
		};
	}
}
