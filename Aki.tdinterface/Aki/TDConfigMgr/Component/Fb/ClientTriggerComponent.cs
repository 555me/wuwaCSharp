using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ClientTriggerComponent : IComponentBase
{
	private IClientTriggerComponent Instance;

	private ITriggerMatchConfig? _TriggerMatchCache;

	private bool _TriggerMatchInited;

	private ITriggeredConfig? _OnTriggerEnterCache;

	private bool _OnTriggerEnterInited;

	private ITriggeredConfig? _OnTriggerExitCache;

	private bool _OnTriggerExitInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual ITriggerMatchConfig TriggerMatch
	{
		get
		{
			if (_TriggerMatchInited)
			{
				return _TriggerMatchCache;
			}
			_TriggerMatchInited = true;
			_TriggerMatchCache = ITriggerMatchConfig.Create(Instance.TriggerMatch);
			return _TriggerMatchCache;
		}
	}

	public virtual ITriggeredConfig OnTriggerEnter
	{
		get
		{
			if (_OnTriggerEnterInited)
			{
				return _OnTriggerEnterCache;
			}
			_OnTriggerEnterInited = true;
			_OnTriggerEnterCache = ITriggeredConfig.Create(Instance.OnTriggerEnter);
			return _OnTriggerEnterCache;
		}
	}

	public virtual ITriggeredConfig OnTriggerExit
	{
		get
		{
			if (_OnTriggerExitInited)
			{
				return _OnTriggerExitCache;
			}
			_OnTriggerExitInited = true;
			_OnTriggerExitCache = ITriggeredConfig.Create(Instance.OnTriggerExit);
			return _OnTriggerExitCache;
		}
	}

	public static ClientTriggerComponent Create(IClientTriggerComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientTriggerComponent
		{
			Instance = instance.Value
		};
	}
}
