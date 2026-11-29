using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchTrailChainEffectState : ISwitchEffectStateEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchTrailChainEffectState Instance;

	private Aki.TDConfigMgr.Action.IBasePos2 _PosCache;

	private bool _PosInited;

	public override ESwitchEffectStateEffectType Type => (ESwitchEffectStateEffectType)Instance.Type;

	public virtual int Count => Instance.Count;

	public virtual Aki.TDConfigMgr.Action.IBasePos2 Pos
	{
		get
		{
			if (_PosInited)
			{
				return _PosCache;
			}
			_PosInited = true;
			_PosCache = ActionReadHelper.ReadISwitchTrailChainEffectState_Pos(Instance);
			return _PosCache;
		}
	}

	public static ISwitchTrailChainEffectState Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchTrailChainEffectState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchTrailChainEffectState
		{
			Instance = instance.Value
		};
	}
}
