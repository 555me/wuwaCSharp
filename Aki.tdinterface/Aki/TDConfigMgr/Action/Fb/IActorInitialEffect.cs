using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorInitialEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorInitialEffect Instance;

	private List<int> _EffectIdsCache;

	private bool _EffectIdsInited;

	private List<int>? _EffectIdsMaleVariantCache;

	private bool _EffectIdsMaleVariantInited;

	public virtual List<int> EffectIds
	{
		get
		{
			if (_EffectIdsInited)
			{
				return _EffectIdsCache;
			}
			_EffectIdsInited = true;
			int effectIdsLength = Instance.EffectIdsLength;
			_EffectIdsCache = new List<int>(effectIdsLength);
			for (int i = 0; i < effectIdsLength; i++)
			{
				_EffectIdsCache.Add(Instance.EffectIds(i));
			}
			return _EffectIdsCache;
		}
	}

	public virtual List<int>? EffectIdsMaleVariant
	{
		get
		{
			if (_EffectIdsMaleVariantInited)
			{
				return _EffectIdsMaleVariantCache;
			}
			_EffectIdsMaleVariantInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int effectIdsMaleVariantLength = Instance.EffectIdsMaleVariantLength;
			_EffectIdsMaleVariantCache = new List<int>(effectIdsMaleVariantLength);
			for (int i = 0; i < effectIdsMaleVariantLength; i++)
			{
				_EffectIdsMaleVariantCache.Add(Instance.EffectIdsMaleVariant(i));
			}
			return _EffectIdsMaleVariantCache;
		}
	}

	public static IActorInitialEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorInitialEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorInitialEffect
		{
			Instance = instance.Value
		};
	}
}
