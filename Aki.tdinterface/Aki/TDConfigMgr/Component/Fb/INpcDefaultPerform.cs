using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcDefaultPerform
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcDefaultPerform Instance;

	private List<int>? _BuffEffectIdsCache;

	private bool _BuffEffectIdsInited;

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

	public static INpcDefaultPerform Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcDefaultPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcDefaultPerform
		{
			Instance = instance.Value
		};
	}
}
