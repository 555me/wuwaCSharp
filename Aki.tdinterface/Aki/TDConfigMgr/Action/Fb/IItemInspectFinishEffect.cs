using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IItemInspectFinishEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IItemInspectFinishEffect Instance;

	private List<Aki.TDConfigMgr.Action.IInteractEffect> _EffectListCache;

	private bool _EffectListInited;

	public virtual List<Aki.TDConfigMgr.Action.IInteractEffect> EffectList
	{
		get
		{
			if (_EffectListInited)
			{
				return _EffectListCache;
			}
			_EffectListInited = true;
			_EffectListCache = ActionReadHelper.ReadIItemInspectFinishEffect_EffectList(Instance);
			return _EffectListCache;
		}
	}

	public virtual float? ProtectTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ProtectTime;
		}
	}

	public static IItemInspectFinishEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IItemInspectFinishEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemInspectFinishEffect
		{
			Instance = instance.Value
		};
	}
}
