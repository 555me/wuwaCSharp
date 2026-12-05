using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMonsterNpcInteract : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMonsterNpcInteract Instance;

	private IMonsterNpcInteractTriggerHook? _ConfigCache;

	private bool _ConfigInited;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual int MonsterNpcEntityId => Instance.MonsterNpcEntityId;

	public virtual IMonsterNpcInteractTriggerHook Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IMonsterNpcInteractTriggerHook.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static IMonsterNpcInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IMonsterNpcInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteract
		{
			Instance = instance.Value
		};
	}
}
