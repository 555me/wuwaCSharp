using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExecClientBattleAction : ActionParams
{
	private IExecClientBattleAction Instance;

	private Aki.TDConfigMgr.Action.IExecClientBattleActionType _ClientBattleOptionCache;

	private bool _ClientBattleOptionInited;

	public virtual Aki.TDConfigMgr.Action.IExecClientBattleActionType ClientBattleOption
	{
		get
		{
			if (_ClientBattleOptionInited)
			{
				return _ClientBattleOptionCache;
			}
			_ClientBattleOptionInited = true;
			_ClientBattleOptionCache = ActionReadHelper.ReadExecClientBattleAction_ClientBattleOption(Instance);
			return _ClientBattleOptionCache;
		}
	}

	public static ExecClientBattleAction Create(IExecClientBattleAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExecClientBattleAction
		{
			Instance = instance.Value
		};
	}
}
