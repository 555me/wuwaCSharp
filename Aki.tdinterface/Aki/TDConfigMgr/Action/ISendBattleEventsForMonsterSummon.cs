using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISendBattleEventsForMonsterSummon : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISendBattleEventsForMonsterSummon? FbInstance;

	protected new ISendBattleEventsForMonsterSummon_SetValue? PocoInterface;

	private List<ISendBattleEventsForMonsterSummonConfig> _ConfigsCache;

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

	public virtual List<ISendBattleEventsForMonsterSummonConfig> Configs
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
				List<Aki.TDConfigMgr.Action.Fb.ISendBattleEventsForMonsterSummonConfig> configs = FbInstance.Configs;
				if (configs != null)
				{
					_ConfigsCache = new List<ISendBattleEventsForMonsterSummonConfig>(configs.Count);
					for (int i = 0; i < configs.Count; i++)
					{
						_ConfigsCache.Add(ISendBattleEventsForMonsterSummonConfig.Create(configs[i]));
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

	private ISendBattleEventsForMonsterSummon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISendBattleEventsForMonsterSummon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISendBattleEventsForMonsterSummon_SetValue());
	}

	public static ISendBattleEventsForMonsterSummon Create(Aki.TDConfigMgr.Action.Fb.ISendBattleEventsForMonsterSummon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISendBattleEventsForMonsterSummon
		{
			FbInstance = instance
		};
	}

	public static ISendBattleEventsForMonsterSummon CreateFromSetValue(ISendBattleEventsForMonsterSummon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISendBattleEventsForMonsterSummon
		{
			PocoInterface = value
		};
	}

	public new ISendBattleEventsForMonsterSummon_SetValue ToSetValue()
	{
		return new ISendBattleEventsForMonsterSummon_SetValue
		{
			Type = Type,
			Configs = Configs
		};
	}
}
