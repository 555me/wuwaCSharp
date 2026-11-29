using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExecClientMonsterNpcInteract : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.IExecClientMonsterNpcInteract? FbInstance;

	protected IExecClientMonsterNpcInteract_SetValue? PocoInterface;

	private IMonsterNpcInteractTriggerHook _ConfigCache;

	private bool _ConfigInited;

	public virtual int MonsterNpcEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MonsterNpcEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MonsterNpcEntityId;
		}
		set
		{
			GetOrCreatePoco().MonsterNpcEntityId = value;
		}
	}

	public virtual IMonsterNpcInteractTriggerHook Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			if (FbInstance != null)
			{
				_ConfigCache = IMonsterNpcInteractTriggerHook.Create(FbInstance.Config);
			}
			else
			{
				_ConfigCache = PocoInterface?.Config;
			}
			return _ConfigCache;
		}
		set
		{
			GetOrCreatePoco().Config = value;
			_ConfigInited = false;
		}
	}

	private IExecClientMonsterNpcInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExecClientMonsterNpcInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExecClientMonsterNpcInteract_SetValue());
	}

	public static IExecClientMonsterNpcInteract Create(Aki.TDConfigMgr.Action.Fb.IExecClientMonsterNpcInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExecClientMonsterNpcInteract
		{
			FbInstance = instance
		};
	}

	public static IExecClientMonsterNpcInteract CreateFromSetValue(IExecClientMonsterNpcInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExecClientMonsterNpcInteract
		{
			PocoInterface = value
		};
	}

	public IExecClientMonsterNpcInteract_SetValue ToSetValue()
	{
		return new IExecClientMonsterNpcInteract_SetValue
		{
			MonsterNpcEntityId = MonsterNpcEntityId,
			Config = Config
		};
	}
}
