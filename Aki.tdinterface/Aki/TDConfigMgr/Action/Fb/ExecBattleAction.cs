using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExecBattleAction : ActionParams
{
	private IExecBattleAction Instance;

	private Aki.TDConfigMgr.Action.IExecBattleActionType _BattleOptionCache;

	private bool _BattleOptionInited;

	public virtual Aki.TDConfigMgr.Action.IExecBattleActionType BattleOption
	{
		get
		{
			if (_BattleOptionInited)
			{
				return _BattleOptionCache;
			}
			_BattleOptionInited = true;
			_BattleOptionCache = ActionReadHelper.ReadExecBattleAction_BattleOption(Instance);
			return _BattleOptionCache;
		}
	}

	public static ExecBattleAction Create(IExecBattleAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExecBattleAction
		{
			Instance = instance.Value
		};
	}
}
