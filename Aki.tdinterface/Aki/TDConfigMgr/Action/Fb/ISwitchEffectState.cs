using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchEffectState : PlayEffect2
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchEffectState Instance;

	private Aki.TDConfigMgr.Action.ISwitchEffectStateEffectBase _EffectTypeCache;

	private bool _EffectTypeInited;

	public override EEffectType Type => (EEffectType)Instance.Type;

	public override string Path => Instance.Path;

	public virtual Aki.TDConfigMgr.Action.ISwitchEffectStateEffectBase EffectType
	{
		get
		{
			if (_EffectTypeInited)
			{
				return _EffectTypeCache;
			}
			_EffectTypeInited = true;
			_EffectTypeCache = ActionReadHelper.ReadISwitchEffectState_EffectType(Instance);
			return _EffectTypeCache;
		}
	}

	public virtual int TargetStateIndex => Instance.TargetStateIndex;

	public static ISwitchEffectState Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchEffectState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchEffectState
		{
			Instance = instance.Value
		};
	}
}
