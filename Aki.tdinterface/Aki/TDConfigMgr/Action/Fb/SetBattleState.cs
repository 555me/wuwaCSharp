using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetBattleState : ActionParams
{
	private ISetBattleState Instance;

	private Aki.TDConfigMgr.Action.ISendBattleStateType _StateOptionCache;

	private bool _StateOptionInited;

	public virtual Aki.TDConfigMgr.Action.ISendBattleStateType StateOption
	{
		get
		{
			if (_StateOptionInited)
			{
				return _StateOptionCache;
			}
			_StateOptionInited = true;
			_StateOptionCache = ActionReadHelper.ReadSetBattleState_StateOption(Instance);
			return _StateOptionCache;
		}
	}

	public static SetBattleState Create(ISetBattleState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetBattleState
		{
			Instance = instance.Value
		};
	}
}
