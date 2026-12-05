using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class WaitBattleCondition : ActionParams
{
	private IWaitBattleCondition Instance;

	private IDetectBattleTag? _StateOptionCache;

	private bool _StateOptionInited;

	public virtual IDetectBattleTag StateOption
	{
		get
		{
			if (_StateOptionInited)
			{
				return _StateOptionCache;
			}
			_StateOptionInited = true;
			_StateOptionCache = IDetectBattleTag.Create(Instance.StateOption);
			return _StateOptionCache;
		}
	}

	public static WaitBattleCondition Create(IWaitBattleCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new WaitBattleCondition
		{
			Instance = instance.Value
		};
	}
}
