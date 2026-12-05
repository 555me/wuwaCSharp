using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISendBattleEvents : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISendBattleEvents? FbInstance;

	protected new ISendBattleEvents_SetValue? PocoInterface;

	private List<ISetBattleTagConfig> _ConfigsCache;

	private bool _ConfigsInited;

	public override EExecBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecBattleActionType.SetBattleTags;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ISetBattleTagConfig> Configs
	{
		get
		{
			if (_ConfigsInited)
			{
				return _ConfigsCache;
			}
			_ConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISetBattleTagConfig> configs = FbInstance.Configs;
				if (configs != null)
				{
					_ConfigsCache = new List<ISetBattleTagConfig>(configs.Count);
					for (int i = 0; i < configs.Count; i++)
					{
						_ConfigsCache.Add(ISetBattleTagConfig.Create(configs[i]));
					}
				}
			}
			else
			{
				_ConfigsCache = PocoInterface?.Configs;
			}
			return _ConfigsCache;
		}
		set
		{
			GetOrCreatePoco().Configs = value;
			_ConfigsInited = false;
		}
	}

	private ISendBattleEvents_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISendBattleEvents 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISendBattleEvents_SetValue());
	}

	public static ISendBattleEvents Create(Aki.TDConfigMgr.Action.Fb.ISendBattleEvents? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISendBattleEvents
		{
			FbInstance = instance
		};
	}

	public static ISendBattleEvents CreateFromSetValue(ISendBattleEvents_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISendBattleEvents
		{
			PocoInterface = value
		};
	}

	public new ISendBattleEvents_SetValue ToSetValue()
	{
		return new ISendBattleEvents_SetValue
		{
			Type = Type,
			Configs = Configs
		};
	}
}
