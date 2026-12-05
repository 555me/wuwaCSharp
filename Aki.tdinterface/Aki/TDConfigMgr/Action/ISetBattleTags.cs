using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetBattleTags : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetBattleTags? FbInstance;

	protected new ISetBattleTags_SetValue? PocoInterface;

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

	private ISetBattleTags_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetBattleTags 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetBattleTags_SetValue());
	}

	public static ISetBattleTags Create(Aki.TDConfigMgr.Action.Fb.ISetBattleTags? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetBattleTags
		{
			FbInstance = instance
		};
	}

	public static ISetBattleTags CreateFromSetValue(ISetBattleTags_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetBattleTags
		{
			PocoInterface = value
		};
	}

	public new ISetBattleTags_SetValue ToSetValue()
	{
		return new ISetBattleTags_SetValue
		{
			Type = Type,
			Configs = Configs
		};
	}
}
