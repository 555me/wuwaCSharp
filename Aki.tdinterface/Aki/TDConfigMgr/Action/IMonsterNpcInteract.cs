using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMonsterNpcInteract : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMonsterNpcInteract? FbInstance;

	protected new IMonsterNpcInteract_SetValue? PocoInterface;

	private IMonsterNpcInteractTriggerHook _ConfigCache;

	private bool _ConfigInited;

	public override EExecClientBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private IMonsterNpcInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteract_SetValue());
	}

	public static IMonsterNpcInteract Create(Aki.TDConfigMgr.Action.Fb.IMonsterNpcInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteract
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteract CreateFromSetValue(IMonsterNpcInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteract
		{
			PocoInterface = value
		};
	}

	public new IMonsterNpcInteract_SetValue ToSetValue()
	{
		return new IMonsterNpcInteract_SetValue
		{
			Type = Type,
			MonsterNpcEntityId = MonsterNpcEntityId,
			Config = Config
		};
	}
}
