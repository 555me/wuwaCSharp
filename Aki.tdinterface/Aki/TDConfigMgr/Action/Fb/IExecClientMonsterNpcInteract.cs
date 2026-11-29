using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExecClientMonsterNpcInteract : ActionParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExecClientMonsterNpcInteract Instance;

	private IMonsterNpcInteractTriggerHook? _ConfigCache;

	private bool _ConfigInited;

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

	public static IExecClientMonsterNpcInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IExecClientMonsterNpcInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExecClientMonsterNpcInteract
		{
			Instance = instance.Value
		};
	}
}
