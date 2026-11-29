using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideRecoverHpPotion : ActionParams
{
	private IDarkTideRecoverHpPotion Instance;

	private IDarkTideHpPotionRecoverRefillFull? _RecoverConfigCache;

	private bool _RecoverConfigInited;

	public virtual IDarkTideHpPotionRecoverRefillFull RecoverConfig
	{
		get
		{
			if (_RecoverConfigInited)
			{
				return _RecoverConfigCache;
			}
			_RecoverConfigInited = true;
			_RecoverConfigCache = IDarkTideHpPotionRecoverRefillFull.Create(Instance.RecoverConfig);
			return _RecoverConfigCache;
		}
	}

	public static DarkTideRecoverHpPotion Create(IDarkTideRecoverHpPotion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideRecoverHpPotion
		{
			Instance = instance.Value
		};
	}
}
