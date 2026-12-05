using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INotifyMonsterPlayStandbyTags : ISendBattleStateType
{
	protected new Aki.TDConfigMgr.Action.Fb.INotifyMonsterPlayStandbyTags? FbInstance;

	protected new INotifyMonsterPlayStandbyTags_SetValue? PocoInterface;

	private List<IMonsterStandByConfig>? _StandbyConfigsCache;

	private bool _StandbyConfigsInited;

	public override ESetBattleStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetBattleStateType.SetBattleTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IMonsterStandByConfig>? StandbyConfigs
	{
		get
		{
			if (_StandbyConfigsInited)
			{
				return _StandbyConfigsCache;
			}
			_StandbyConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IMonsterStandByConfig> standbyConfigs = FbInstance.StandbyConfigs;
				if (standbyConfigs != null)
				{
					_StandbyConfigsCache = new List<IMonsterStandByConfig>(standbyConfigs.Count);
					for (int i = 0; i < standbyConfigs.Count; i++)
					{
						_StandbyConfigsCache.Add(IMonsterStandByConfig.Create(standbyConfigs[i]));
					}
				}
			}
			else
			{
				_StandbyConfigsCache = PocoInterface?.StandbyConfigs;
			}
			return _StandbyConfigsCache;
		}
		set
		{
			GetOrCreatePoco().StandbyConfigs = value;
			_StandbyConfigsInited = false;
		}
	}

	private INotifyMonsterPlayStandbyTags_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INotifyMonsterPlayStandbyTags 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INotifyMonsterPlayStandbyTags_SetValue());
	}

	public static INotifyMonsterPlayStandbyTags Create(Aki.TDConfigMgr.Action.Fb.INotifyMonsterPlayStandbyTags? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INotifyMonsterPlayStandbyTags
		{
			FbInstance = instance
		};
	}

	public static INotifyMonsterPlayStandbyTags CreateFromSetValue(INotifyMonsterPlayStandbyTags_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INotifyMonsterPlayStandbyTags
		{
			PocoInterface = value
		};
	}

	public new INotifyMonsterPlayStandbyTags_SetValue ToSetValue()
	{
		return new INotifyMonsterPlayStandbyTags_SetValue
		{
			Type = Type,
			StandbyConfigs = StandbyConfigs
		};
	}
}
