using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ClientTriggerComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ClientTriggerComponent? FbInstance;

	protected new ClientTriggerComponent_SetValue? PocoInterface;

	private ITriggerMatchConfig _TriggerMatchCache;

	private bool _TriggerMatchInited;

	private ITriggeredConfig _OnTriggerEnterCache;

	private bool _OnTriggerEnterInited;

	private ITriggeredConfig _OnTriggerExitCache;

	private bool _OnTriggerExitInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual ITriggerMatchConfig TriggerMatch
	{
		get
		{
			if (_TriggerMatchInited)
			{
				return _TriggerMatchCache;
			}
			_TriggerMatchInited = true;
			if (FbInstance != null)
			{
				_TriggerMatchCache = ITriggerMatchConfig.Create(FbInstance.TriggerMatch);
			}
			else
			{
				_TriggerMatchCache = PocoInterface?.TriggerMatch;
			}
			return _TriggerMatchCache;
		}
		set
		{
			GetOrCreatePoco().TriggerMatch = value;
			_TriggerMatchInited = false;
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
			if (FbInstance != null)
			{
				_OnTriggerEnterCache = ITriggeredConfig.Create(FbInstance.OnTriggerEnter);
			}
			else
			{
				_OnTriggerEnterCache = PocoInterface?.OnTriggerEnter;
			}
			return _OnTriggerEnterCache;
		}
		set
		{
			GetOrCreatePoco().OnTriggerEnter = value;
			_OnTriggerEnterInited = false;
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
			if (FbInstance != null)
			{
				_OnTriggerExitCache = ITriggeredConfig.Create(FbInstance.OnTriggerExit);
			}
			else
			{
				_OnTriggerExitCache = PocoInterface?.OnTriggerExit;
			}
			return _OnTriggerExitCache;
		}
		set
		{
			GetOrCreatePoco().OnTriggerExit = value;
			_OnTriggerExitInited = false;
		}
	}

	private ClientTriggerComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientTriggerComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientTriggerComponent_SetValue());
	}

	public static ClientTriggerComponent Create(Aki.TDConfigMgr.Component.Fb.ClientTriggerComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientTriggerComponent
		{
			FbInstance = instance
		};
	}

	public static ClientTriggerComponent CreateFromSetValue(ClientTriggerComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientTriggerComponent
		{
			PocoInterface = value
		};
	}

	public new ClientTriggerComponent_SetValue ToSetValue()
	{
		return new ClientTriggerComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			TriggerMatch = TriggerMatch,
			OnTriggerEnter = OnTriggerEnter,
			OnTriggerExit = OnTriggerExit
		};
	}
}
