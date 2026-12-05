using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkEffectStop : ITalkEffectActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkEffectStop Instance;

	private List<string>? _EffectKeysCache;

	private bool _EffectKeysInited;

	public override ETalkEffectActionType Type => (ETalkEffectActionType)Instance.Type;

	public virtual List<string>? EffectKeys
	{
		get
		{
			if (_EffectKeysInited)
			{
				return _EffectKeysCache;
			}
			_EffectKeysInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int effectKeysLength = Instance.EffectKeysLength;
			_EffectKeysCache = new List<string>(effectKeysLength);
			for (int i = 0; i < effectKeysLength; i++)
			{
				_EffectKeysCache.Add(Instance.EffectKeys(i));
			}
			return _EffectKeysCache;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public virtual bool? ImmediatelyDestroy
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.ImmediatelyDestroy;
		}
	}

	public static ITalkEffectStop Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkEffectStop? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkEffectStop
		{
			Instance = instance.Value
		};
	}
}
